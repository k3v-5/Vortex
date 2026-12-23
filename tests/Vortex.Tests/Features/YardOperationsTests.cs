using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using FluentValidation;
using FluentAssertions;
using Xunit;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using Microsoft.Extensions.DependencyInjection;

namespace Vortex.Tests.Features;

public class YardOperationsTests
{
    private static (VortexDbContext context, YardOperationsService service) CreateTestContext(int companyId = 1)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var context = new VortexDbContext(options);

        var services = new ServiceCollection();
        services.AddTransient<DefaultYardOperationsPolicy>();
        services.AddTransient<StrictProfileYardOperationsPolicy>();
        var sp = Vortex.Tests.Helpers.TenantTestRuleHelper.AddStrictProfileCache(services, 2).BuildServiceProvider();

        var policyProvider = new TenantPolicyProvider(sp);

        var service = new YardOperationsService(
            context,
            policyProvider,
            new CreateYardBayTerminalValidator(),
            new UpdateYardBayTerminalValidator(),
            new CreateYardBaySlotValidator(),
            new UpdateYardBaySlotValidator(),
            new AssignSlotOccupantValidator(),
            new CreateYardGateAccessValidator(),
            new CreateYardMovementOrderValidator(),
            new StartMovementOrderValidator(),
            new CompleteMovementOrderValidator(),
            new CreateYardManeuverRateValidator()
        );

        return (context, service);
    }

    [Fact]
    public void DefaultPolicy_ShouldHaveStandardDwellAndManeuverCost()
    {
        var policy = new DefaultYardOperationsPolicy();

        policy.GetMaxRampDwellTimeMinutes().Should().Be(180);
        policy.GetMaxYardDwellTimeHours().Should().Be(24);
        policy.Requires17PointCtpatInspection().Should().BeFalse();
        policy.GetDefaultManeuverCost("POSICIONAR_RAMPA").Should().Be(250.0m);

        policy.IsDwellTimeExceeded(TimeSpan.FromMinutes(120), "RAMPA_CARGA").Should().BeFalse();
        policy.IsDwellTimeExceeded(TimeSpan.FromMinutes(200), "RAMPA_CARGA").Should().BeTrue();
    }

    [Fact]
    public void SpecializedPolicy_ShouldEnforceCtpatAndJitDwell()
    {
        var policy = new StrictProfileYardOperationsPolicy();

        policy.GetMaxRampDwellTimeMinutes().Should().Be(90);
        policy.GetMaxYardDwellTimeHours().Should().Be(8);
        policy.Requires17PointCtpatInspection().Should().BeTrue();
        policy.GetDefaultManeuverCost("POSICIONAR_RAMPA").Should().Be(450.0m);

        policy.IsDwellTimeExceeded(TimeSpan.FromMinutes(70), "RAMPA_CARGA").Should().BeFalse();
        policy.IsDwellTimeExceeded(TimeSpan.FromMinutes(100), "RAMPA_CARGA").Should().BeTrue();
    }

    [Fact]
    public async Task CreateYardLocation_ShouldPersistSuccessfully()
    {
        var (context, service) = CreateTestContext(1);

        var dto = new CreateYardBayTerminalDto(
            YardCode: "PAT-TEST-01",
            YardName: "Patio Prueba Apodaca",
            Address: "Carretera Miguel Alemán Km 12",
            City: "Apodaca",
            State: "Nuevo León",
            TotalSlotsCapacity: 50,
            TotalRampBaysCapacity: 10,
            YardType: "CROSSDOCK",
            ManagerContactName: "Ing. Prueba",
            ContactPhone: "8180001122",
            Notes: "Patio de prueba automatizada"
        );

        var created = await service.CreateYardLocationAsync(dto, 1);

        created.Id.Should().BeGreaterThan(0);
        created.YardCode.Should().Be("PAT-TEST-01");
        created.TotalSlotsCapacity.Should().Be(50);
        created.Status.Should().Be("ACTIVO");
    }

    [Fact]
    public async Task CreateYardBaySlot_And_AssignOccupant_ShouldTrackDwellTime()
    {
        var (context, service) = CreateTestContext(1);

        var slotDto = new CreateYardBaySlotDto(
            YardLocationId: 1,
            SlotNumber: "RAMPA-A01",
            BlockZone: "ANDEN_NORTE",
            SlotType: "RAMPA_CARGA",
            Notes: "Rampa principal de crossdock"
        );

        var slot = await service.CreateYardBaySlotAsync(slotDto, 1);
        slot.OccupancyStatus.Should().Be("DISPONIBLE");

        var assignDto = new AssignSlotOccupantDto(
            CurrentUnitEconomicNumber: "T-101",
            CurrentTrailerEconomicNumber: "R-101",
            CurrentVinOrContainer: "CAJA-53-NAL",
            Notes: "Estiba programada"
        );

        var occupied = await service.AssignSlotOccupantAsync(slot.Id, assignDto, 1);
        occupied.OccupancyStatus.Should().Be("OCUPADO");
        occupied.CurrentTrailerEconomicNumber.Should().Be("R-101");
        occupied.OccupiedSinceUtc.Should().NotBeNull();

        var released = await service.ReleaseSlotAsync(slot.Id, 1);
        released.OccupancyStatus.Should().Be("DISPONIBLE");
        released.CurrentTrailerEconomicNumber.Should().BeNull();
    }

    [Fact]
    public async Task GateAccess_ShouldGenerateSequentialFolio()
    {
        var (context, service) = CreateTestContext(1);

        var dto = new CreateYardGateAccessDto(
            YardLocationId: 1,
            AccessType: "ENTRADA",
            UnitEconomicNumber: "T-101",
            Trailer1EconomicNumber: "R-101",
            Trailer2EconomicNumber: null,
            DollyEconomicNumber: null,
            DriverFullName: "Juan Pérez",
            DriverLicenseNumber: "LIC-1234",
            OdometerKm: 120500.0,
            FuelLevelPercentage: 75.0,
            SecuritySealNumber: "SEAL-001",
            Inspection17PointsPassed: true,
            InspectionObservations: "Todo en orden",
            VisitReason: "CARGA_PROGRAMADA",
            Notes: null
        );

        var gate = await service.CreateGateAccessAsync(dto, 1);

        gate.Id.Should().BeGreaterThan(0);
        gate.AccessFolio.Should().StartWith($"ACC-{DateTime.UtcNow.Year}-");
        gate.Status.Should().Be("EN_PATIO");
    }

    [Fact]
    public async Task GateAccess_Company2_ShouldThrowIf17PointsInspectionFailed()
    {
        var (context, service) = CreateTestContext(2);

        var dto = new CreateYardGateAccessDto(
            YardLocationId: 1,
            AccessType: "ENTRADA",
            UnitEconomicNumber: "T-201",
            Trailer1EconomicNumber: "R-201",
            Trailer2EconomicNumber: null,
            DollyEconomicNumber: null,
            DriverFullName: "Arnulfo Garza",
            DriverLicenseNumber: "LIC-9988",
            OdometerKm: 95000.0,
            FuelLevelPercentage: 80.0,
            SecuritySealNumber: "SEAL-VTXSEC-001",
            Inspection17PointsPassed: false, 
            InspectionObservations: "Sello no coincide con manifiesto",
            VisitReason: "CARGA_PROGRAMADA",
            Notes: null
        );

        var act = async () => await service.CreateGateAccessAsync(dto, 2);
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*Protocolo Seguridad*");
    }

    [Fact]
    public async Task MovementOrder_FullCycle_ShouldUpdateDestinationSlotAtomically()
    {
        var (context, service) = CreateTestContext(1);

        var origSlot = await service.CreateYardBaySlotAsync(new CreateYardBaySlotDto(1, "CAJON-B01", "ZONA_B", "CAJON_ESPERA", null), 1);
        var destSlot = await service.CreateYardBaySlotAsync(new CreateYardBaySlotDto(1, "RAMPA-R01", "ANDEN", "RAMPA_CARGA", null), 1);

        await service.AssignSlotOccupantAsync(origSlot.Id, new AssignSlotOccupantDto(null, "R-88", "CONT-88", null), 1);

        var moveDto = new CreateYardMovementOrderDto(
            YardLocationId: 1,
            UnitOrTrailerIdentifier: "R-88",
            ContainerOrBooking: "CONT-88",
            OriginSlotId: origSlot.Id,
            OriginSlotCode: "CAJON-B01",
            DestinationSlotId: destSlot.Id,
            DestinationSlotCode: "RAMPA-R01",
            MovementReason: "POSICIONAR_RAMPA",
            YardMuleEconomicNumber: "MULA-01",
            YardOperatorFullName: "Pedro Maniobrista",
            Notes: "Mover a rampa para descarga"
        );

        var order = await service.CreateMovementOrderAsync(moveDto, 1);
        order.Status.Should().Be("PENDIENTE");
        order.MovementFolio.Should().StartWith($"MAN-{DateTime.UtcNow.Year}-");
        order.CostAmount.Should().Be(250.0m);

        var started = await service.StartMovementOrderAsync(order.Id, new StartMovementOrderDto(null, null, null), 1);
        started.Status.Should().Be("EN_PROCESO");

        var completed = await service.CompleteMovementOrderAsync(order.Id, new CompleteMovementOrderDto(12, "Finalizado sin novedad"), 1);
        completed.Status.Should().Be("COMPLETADO");
        completed.CycleDurationMinutes.Should().Be(12);

        var updatedDest = await service.GetYardBaySlotByIdAsync(destSlot.Id, 1);
        updatedDest!.OccupancyStatus.Should().Be("OCUPADO");
        updatedDest.CurrentTrailerEconomicNumber.Should().Be("R-88");

        var updatedOrig = await service.GetYardBaySlotByIdAsync(origSlot.Id, 1);
        updatedOrig!.OccupancyStatus.Should().Be("DISPONIBLE");
    }

    [Fact]
    public async Task CreateManeuverRate_ShouldComputeTaxAndTotalCorrectly()
    {
        var (context, service) = CreateTestContext(1);

        var dto = new CreateYardManeuverRateDto(
            RateCode: "TAR-PRUEBA",
            ServiceDescription: "Maniobra de prueba",
            BaseAmount: 1000.0m,
            TaxVatPercentage: 16.0m,
            Currency: "MXN",
            IsCustomerBillable: true,
            Notes: null
        );

        var created = await service.CreateManeuverRateAsync(dto, 1);

        created.BaseAmount.Should().Be(1000.0m);
        created.TaxVatAmount.Should().Be(160.0m);
        created.TotalAmount.Should().Be(1160.0m);
        created.Status.Should().Be("ACTIVO");
    }

    [Fact]
    public async Task DashboardSummary_ShouldCalculateMetricsAccurately()
    {
        var (context, service) = CreateTestContext(1);

        await service.CreateYardLocationAsync(new CreateYardBayTerminalDto("Y1", "Yard 1", "Addr", "City", "State", 10, 2, "CROSSDOCK", null, null, null), 1);
        var s1 = await service.CreateYardBaySlotAsync(new CreateYardBaySlotDto(1, "S-01", "Z1", "RAMPA_CARGA", null), 1);
        var s2 = await service.CreateYardBaySlotAsync(new CreateYardBaySlotDto(1, "S-02", "Z1", "CAJON_ESPERA", null), 1);

        await service.AssignSlotOccupantAsync(s1.Id, new AssignSlotOccupantDto(null, "R-01", null, null), 1);

        var summary = await service.GetDashboardSummaryAsync(1, 1);

        summary.TotalYards.Should().Be(1);
        summary.TotalBaysAndSlots.Should().Be(2);
        summary.OccupiedSlots.Should().Be(1);
        summary.AvailableSlots.Should().Be(1);
        summary.OverallOccupancyRatePercentage.Should().Be(50.0);
    }
}
