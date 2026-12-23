using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Vortex.Application.Features.YardManagement;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Vortex.Tests.Features;

public class YardManagementSystemTests
{
    private readonly DefaultYardManagementPolicy _defaultPolicy = new();
    private readonly StrictProfileYardManagementPolicy _specializedPolicy = new();

    private static (VortexDbContext Context, IYardManagementService Service, ITenantPolicyProvider PolicyProvider) CreateTestEnvironment(int companyId = 1)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        var dbName = Guid.NewGuid().ToString();
        services.AddDbContext<VortexDbContext>(options =>
            options.UseInMemoryDatabase(dbName));

        services.AddScoped<ITenantContext>(_ =>
        {
            var tc = new TenantContext();
            tc.SetTenant(companyId);
            return tc;
        });

        services.AddTransient<DefaultYardManagementPolicy>();
        services.AddTransient<StrictProfileYardManagementPolicy>();
        services.AddScoped<ITenantPolicyProvider, TenantPolicyProvider>();
        services.AddScoped<IYardManagementService, YardManagementService>();

        var provider = services.BuildServiceProvider();
        var context = provider.GetRequiredService<VortexDbContext>();
        var service = provider.GetRequiredService<IYardManagementService>();
        var policyProvider = provider.GetRequiredService<ITenantPolicyProvider>();

        return (context, service, policyProvider);
    }

    [Fact]
    public void DefaultPolicy_ValidateCheckIn_WhenStandardData_ShouldAuthorize()
    {
        var checkIn = new YardVehicleCheckIn
        {
            CompanyId = 1,
            YardFacilityId = 1,
            GatePassFolio = "GP-20261014-001",
            AccessType = YardAccessType.Entry,
            VehicleType = YardVehicleType.LoadedCombo,
            EconomicNumber = "TR-101",
            LicensePlate = "55-AA-1K",
            Trailer1Number = "REM-501",
            DriverName = "Juan Pérez",
            Inspection17PointsPassed = true
        };

        var isAuth = _defaultPolicy.CanAuthorizeGatePass(checkIn, out var error);

        isAuth.Should().BeTrue();
        error.Should().BeEmpty();
        _defaultPolicy.StandardFreeDemurrageHours.Should().Be(4);
        _defaultPolicy.DefaultDemurrageHourlyRate.Should().Be(350.00m);
    }

    [Fact]
    public void SpecializedPolicy_ValidateCheckIn_When17PointsFailed_ShouldReject()
    {
        var checkIn = new YardVehicleCheckIn
        {
            CompanyId = 2,
            YardFacilityId = 1,
            GatePassFolio = "GP-20261014-002",
            AccessType = YardAccessType.Entry,
            VehicleType = YardVehicleType.LoadedCombo,
            EconomicNumber = "TR-201",
            LicensePlate = "99-BB-2K",
            Trailer1Number = "REM-801",
            DriverName = "Roberto Garza",
            Inspection17PointsPassed = false
        };

        var isAuth = _specializedPolicy.CanAuthorizeGatePass(checkIn, out var error);

        isAuth.Should().BeFalse();
        error.Should().Contain("17 puntos");
        _specializedPolicy.StandardFreeDemurrageHours.Should().Be(2);
        _specializedPolicy.DefaultDemurrageHourlyRate.Should().Be(850.00m);
    }

    [Fact]
    public void SpecializedPolicy_ValidateCheckIn_WhenValidCtpat_ShouldAuthorize()
    {
        var checkIn = new YardVehicleCheckIn
        {
            CompanyId = 2,
            YardFacilityId = 1,
            GatePassFolio = "GP-20261014-003",
            AccessType = YardAccessType.Exit,
            VehicleType = YardVehicleType.LoadedCombo,
            EconomicNumber = "TR-201",
            LicensePlate = "99-BB-2K",
            Trailer1Number = "REM-801",
            DriverName = "Roberto Garza",
            SecuritySealNumber = "ISO17712-998811",
            Inspection17PointsPassed = true
        };

        var isAuth = _specializedPolicy.CanAuthorizeGatePass(checkIn, out var error);

        isAuth.Should().BeTrue();
        error.Should().BeEmpty();
    }

    [Fact]
    public async Task CreateYardAsync_ShouldPersistAndGenerateSha256Signature()
    {
        var (context, service, _) = CreateTestEnvironment(1);

        var cmd = new CreateYardFacilityCommand(
            YardCode: "PAT-MTY-01",
            YardName: "Cedis y Patio Logístico Monterrey",
            BaseLocationId: 1,
            BaseLocationName: "Monterrey, NL",
            Latitude: 25.6866m,
            Longitude: -100.3161m,
            TotalSlotCapacity: 50,
            TotalDockBays: 10,
            IsCrossDockFacility: true,
            Address: "Carretera a Colombia Km 14",
            SecurityContactPhone: "81-8000-1122",
            Comments: "Patio principal de maniobras y pernocta"
        );

        var result = await service.CreateYardAsync(cmd);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.YardCode.Should().Be("PAT-MTY-01");
        result.Value.TotalSlotCapacity.Should().Be(50);
        result.Value.TotalDockBays.Should().Be(10);
        result.Value.YardSignatureSha256.Should().NotBeNullOrWhiteSpace();

        var slots = await context.YardParkingSlots.Where(s => s.YardFacilityId == result.Value.Id).ToListAsync();
        slots.Count.Should().Be(20);
        slots.Count(s => s.IsDockBay).Should().Be(10);
        slots.All(s => s.Status == YardParkingSlotStatus.Available).Should().BeTrue();
    }

    [Fact]
    public async Task RegisterGatePassAsync_ShouldRecordCheckInAndSignSha256()
    {
        var (context, service, _) = CreateTestEnvironment(1);

        var yardResult = await service.CreateYardAsync(new CreateYardFacilityCommand(
            "PAT-CDMX", "Cedis Vallejo CDMX", 2, "CDMX", 19.4326m, -99.1332m, 20, 5, true, "Vallejo Norte", "55-1234-5678", ""));

        var cmd = new RegisterGatePassCommand(
            YardFacilityId: yardResult.Value.Id,
            GatePassFolio: "GP-CDMX-001",
            AccessType: YardAccessType.Entry,
            VehicleType: YardVehicleType.LoadedCombo,
            EconomicNumber: "T-505",
            LicensePlate: "88-CC-4K",
            Trailer1Number: "R-909",
            Trailer2Number: string.Empty,
            DollyNumber: string.Empty,
            DriverId: 101,
            DriverName: "Mario Moreno",
            CarrierCompany: "Vortex Transportes",
            EventDateTimeUtc: DateTime.UtcNow,
            OdometerKm: 180000m,
            SecuritySealNumber: "SEAL-8899",
            Inspection17PointsPassed: true,
            HasCargoDiscrepancy: false,
            GateGuardUser: "Guardia Caseta",
            Observations: "Ingreso sin novedad"
        );

        var result = await service.CreateGatePassAsync(cmd);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.GatePassFolio.Should().Be("GP-CDMX-001");
        result.Value.EconomicNumber.Should().Be("T-505");
        result.Value.CheckInSignatureSha256.Should().NotBeNullOrWhiteSpace();

        var dbCheckIn = await context.YardVehicleCheckIns.FindAsync(result.Value.Id);
        dbCheckIn.Should().NotBeNull();
        dbCheckIn!.EconomicNumber.Should().Be("T-505");
    }

    [Fact]
    public async Task AssignAndReleaseParkingSlotAsync_ShouldTrackOccupancyCorrectly()
    {
        var (context, service, _) = CreateTestEnvironment(1);

        var yardResult = await service.CreateYardAsync(new CreateYardFacilityCommand(
            "PAT-QRO", "Patio Querétaro", 3, "Querétaro", 20.5888m, -100.3899m, 10, 2, false, "Parque Industrial Benito Juárez", "442-123-4567", ""));

        var slots = await context.YardParkingSlots.Where(s => s.YardFacilityId == yardResult.Value.Id).ToListAsync();
        var targetSlot = slots.First();

        var assignCmd = new AssignParkingSlotCommand(
            SlotId: targetSlot.Id,
            OccupyingEquipmentNumber: "REM-777",
            OccupyingVin: "3H2REM777ABC12345",
            AssignedCustomerName: "Bimbo México",
            Notes: "Acomodo en bahía para descarga matutina"
        );

        var assignResult = await service.AssignParkingSlotAsync(assignCmd);
        assignResult.IsSuccess.Should().BeTrue();
        assignResult.Value.Status.Should().Be(YardParkingSlotStatus.Occupied);
        assignResult.Value.OccupyingEquipmentNumber.Should().Be("REM-777");

        var releaseCmd = new ReleaseParkingSlotCommand(
            SlotId: targetSlot.Id,
            Notes: "Remolque retirado por tractocamión"
        );

        var releaseResult = await service.ReleaseParkingSlotAsync(releaseCmd);
        releaseResult.IsSuccess.Should().BeTrue();
        releaseResult.Value.Status.Should().Be(YardParkingSlotStatus.Available);
        releaseResult.Value.OccupyingEquipmentNumber.Should().BeEmpty();
    }

    [Fact]
    public async Task CreateAndCompleteShuntMovementAsync_ShouldTrackManeuverAndDuration()
    {
        var (context, service, _) = CreateTestEnvironment(1);

        var yardResult = await service.CreateYardAsync(new CreateYardFacilityCommand(
            "PAT-GDL", "Patio Guadalajara El Salto", 4, "Guadalajara", 20.6597m, -103.3496m, 15, 3, true, "Corredor Industrial El Salto", "33-3000-4455", ""));

        var createCmd = new CreateShuntMovementCommand(
            YardFacilityId: yardResult.Value.Id,
            MovementFolio: "MULA-20261014-001",
            MovementType: "ACOMODO_RAMPA",
            TargetEquipmentNumber: "R-1001",
            OriginNode: "CAJON-05",
            DestinationNode: "RAMPA-01",
            HostlerDriverId: 50,
            HostlerDriverName: "Armando Manzanero",
            HostlerEconomicNumber: "MULA-01",
            AssociatedTripId: 8890,
            AssociatedCustomerId: 10,
            CustomerName: "Walmart México",
            Remarks: "Mover a rampa 1 para carga prioritaria"
        );

        var createResult = await service.CreateShuntMovementAsync(createCmd);
        createResult.IsSuccess.Should().BeTrue();
        createResult.Value.Status.Should().Be(YardMovementStatus.Assigned);
        createResult.Value.MovementSignatureSha256.Should().NotBeNullOrWhiteSpace();

        var completeCmd = new CompleteShuntMovementCommand(
            Id: createResult.Value.Id,
            CompletedTimeUtc: DateTime.UtcNow.AddMinutes(25),
            IsFalseMove: false,
            FalseMoveReason: string.Empty,
            Remarks: "Maniobra finalizada exitosamente en tiempo récord"
        );

        var completeResult = await service.CompleteShuntMovementAsync(completeCmd);
        completeResult.IsSuccess.Should().BeTrue();
        completeResult.Value.Status.Should().Be(YardMovementStatus.Completed);
        completeResult.Value.CompletedTimeUtc.Should().NotBeNull();
    }

    [Fact]
    public async Task RecordMovementTrackingAsync_ShouldCalculateFuelAndTariff()
    {
        var (context, service, _) = CreateTestEnvironment(1);

        var yardResult = await service.CreateYardAsync(new CreateYardFacilityCommand(
            "PAT-SLP", "Patio San Luis Potosí", 5, "SLP", 22.1565m, -100.9855m, 12, 2, false, "Zona Industrial SLP", "444-800-9900", ""));

        var shunt = new YardShuntMovement
        {
            CompanyId = 1,
            YardFacilityId = yardResult.Value.Id,
            MovementFolio = "MOV-SLP-001",
            TargetEquipmentNumber = "R-555",
            OriginNode = "CAJON-01",
            DestinationNode = "CAJON-09",
            HostlerEconomicNumber = "MULA-02",
            HostlerDriverName = "Carlos Santana",
            Status = YardMovementStatus.Completed
        };
        context.YardShuntMovements.Add(shunt);
        await context.SaveChangesAsync();

        var trackingCmd = new RecordMovementTrackingCommand(
            YardShuntMovementId: shunt.Id,
            TrackingDateUtc: DateTime.UtcNow,
            HandoverType: "MULA_A_OPERADOR",
            UnitNumber: "MULA-02",
            OperatorName: "Carlos Santana",
            StartKm: 1200.5m,
            EndKm: 1204.5m,
            DurationMinutes: 45,
            IsPayableToOperator: true,
            SettlementRateAmount: 450.00m,
            InternalComments: "Turno nocturno completado sin contratiempos"
        );

        var trackingResult = await service.CreateMovementTrackingAsync(trackingCmd);

        trackingResult.IsSuccess.Should().BeTrue();
        trackingResult.Value.Should().NotBeNull();
        trackingResult.Value.SettlementRateAmount.Should().Be(450.00m);
        trackingResult.Value.DurationMinutes.Should().Be(45);
        trackingResult.Value.InternalComments.Should().Contain("nocturno");
    }

    [Fact]
    public async Task CalculateDemurrageAsync_ShouldApplyFreeHoursAndRate()
    {
        var (context, service, _) = CreateTestEnvironment(1);

        var yardResult = await service.CreateYardAsync(new CreateYardFacilityCommand(
            "PAT-VER", "Patio Puerto Veracruz", 6, "Veracruz", 19.1738m, -96.1342m, 25, 4, true, "Recinto Portuario", "229-980-1122", ""));

        var tariffCmd = new SaveYardDemurrageTariffCommand(
            YardFacilityId: yardResult.Value.Id,
            TariffCode: "TAR-DEM-01",
            ConceptDescription: "Estadía Excedente en Patio Puerto",
            CustomerId: 501,
            CustomerName: "Cervecería Modelo",
            FreeHoursAllowed: 4,
            RatePerHourAfterFreeTime: 350.00m,
            Currency: "MXN",
            AutomaticBilling: true,
            Notes: "Tarifa para remolques 53ft"
        );

        var tariffResult = await service.UpdateDemurrageTariffAsync(tariffCmd);
        tariffResult.IsSuccess.Should().BeTrue();

        var baseTime = new DateTime(2026, 10, 14, 18, 0, 0, DateTimeKind.Utc);
        var arrival = baseTime.AddHours(-10);
        var departure = baseTime;

        var calcResult = await service.CalculateDemurrageAsync(
            yardResult.Value.Id, 501, "REM-MOD-01", arrival, departure);

        calcResult.IsSuccess.Should().BeTrue();
        calcResult.Value.Should().NotBeNull();
        calcResult.Value.TotalHoursElapsed.Should().Be(10.0m);
        calcResult.Value.FreeHoursAllowed.Should().Be(4);
        calcResult.Value.BillableHours.Should().Be(6.0m);
        calcResult.Value.TotalDemurrageAmount.Should().Be(2100.00m);
        calcResult.Value.Currency.Should().Be("MXN");
    }

    [Fact]
    public async Task GetKpisAsync_ShouldReturnConsistentYardMetrics()
    {
        var (context, service, _) = CreateTestEnvironment(1);

        await service.CreateYardAsync(new CreateYardFacilityCommand(
            "PAT-TOL", "Patio Toluca Industrial", 7, "Toluca", 19.2826m, -99.6557m, 30, 5, false, "Parque Toluca 2000", "722-123-4567", ""));

        var kpisResult = await service.GetKpisAsync();

        kpisResult.IsSuccess.Should().BeTrue();
        kpisResult.Value.Should().NotBeNull();
        kpisResult.Value.TotalYards.Should().BeGreaterThanOrEqualTo(1);
        kpisResult.Value.TotalSlots.Should().BeGreaterThanOrEqualTo(20);
    }
}
