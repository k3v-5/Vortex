using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;
using Vortex.Application.Features.YardDockGateControl.Dtos;
using Vortex.Application.Features.YardDockGateControl.Validators;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;

namespace Vortex.Tests.Features;

internal class YardDockGateControlTestTenantContext : ITenantContext
{
    public int CurrentCompanyId { get; set; } = 1;
    public string CurrentUser { get; set; } = "tester";
    public void SetTenant(int companyId, string user = "SYSTEM")
    {
        CurrentCompanyId = companyId;
        CurrentUser = user;
    }
}

internal class YardDockGateControlTestPolicyProvider : ITenantPolicyProvider
{
    public TPolicy GetPolicy<TPolicy>(int companyId) where TPolicy : class
    {
        if (typeof(TPolicy) == typeof(IYardDockGateControlPolicy))
        {
            return (companyId == TenantPolicyDefaults.SpecializedProfileId
                ? new StrictProfileYardDockGateControlPolicy() as TPolicy
                : new DefaultYardDockGateControlPolicy() as TPolicy)!;
        }
        throw new NotSupportedException();
    }
}

internal static class YardDockGateControlTestFactory
{
    public static (VortexDbContext db, YardDockGateControlService service, YardDockGateControlTestTenantContext tenant) CreateService(string dbName)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        var tenant = new YardDockGateControlTestTenantContext();
        var db = new VortexDbContext(options, tenant);
        var policyProvider = new YardDockGateControlTestPolicyProvider();

        var service = new YardDockGateControlService(
            db,
            tenant,
            policyProvider,
            new CreateYardLocationPayloadValidator(),
            new ConfigureDockBayPayloadValidator(),
            new RegisterGateAccessPayloadValidator(),
            new RegisterSecuritySealInspectionPayloadValidator(),
            new CreateYardManeuverPayloadValidator(),
            new RecordDockDemurragePayloadValidator(),
            new RegisterEquipmentToolInspectionPayloadValidator()
        );

        return (db, service, tenant);
    }
}

public class YardDockGateControlPhase144Tests
{
    [Fact]
    public async Task CreateYardLocation_ValidPayload_ReturnsSuccessAndCalculatesSlots()
    {
        var (db, service, _) = YardDockGateControlTestFactory.CreateService(nameof(CreateYardLocation_ValidPayload_ReturnsSuccessAndCalculatesSlots));

        var payload = new CreateYardLocationPayload(
            Code: "YARD-MTY",
            Name: "Terminal Monterrey Norte",
            Address: "Carretera a Laredo Km 14.5",
            City: "Monterrey",
            State: "Nuevo León",
            PostalCode: "66050",
            Latitude: 25.750000m,
            Longitude: -100.300000m,
            TotalCapacity: 80,
            ContactName: "Ing. Carlos Mendoza",
            Phone: "8181234567"
        );

        var result = await service.CreateYardLocationAsync(payload);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Code.Should().Be("YARD-MTY");
        result.Value.TotalCapacity.Should().Be(80);
        result.Value.AvailableSlots.Should().Be(80);
        result.Value.OccupiedSlots.Should().Be(0);
    }

    [Fact]
    public async Task ConfigureDockBay_ValidBay_ReturnsSuccessAndUpdatesActiveDocks()
    {
        var (db, service, _) = YardDockGateControlTestFactory.CreateService(nameof(ConfigureDockBay_ValidBay_ReturnsSuccessAndUpdatesActiveDocks));

        var yardResult = await service.CreateYardLocationAsync(new CreateYardLocationPayload(
            "YARD-QRO", "Terminal Querétaro", "Parque Industrial Bernardo Quintana", "Querétaro", "Querétaro", "76246",
            20.600000m, -100.400000m, 50, "Lic. Fernando Ruiz", "4421234567"
        ));

        var bayPayload = new ConfigureDockBayPayload(
            YardLocationId: yardResult.Value!.Id,
            BayNumber: "ANDEN-01",
            Section: "ZONA_NORTE",
            DockType: DockType.RAMPA_HIDRAULICA,
            Notes: "Rampa de alta capacidad para fulles"
        );

        var bayResult = await service.ConfigureDockBayAsync(bayPayload);

        bayResult.IsSuccess.Should().BeTrue();
        bayResult.Value!.BayNumber.Should().Be("ANDEN-01");
        bayResult.Value.Status.Should().Be(DockBayStatus.DISPONIBLE.ToString());

        var updatedYard = await db.YardDockFacilities.FindAsync(yardResult.Value.Id);
        updatedYard!.ActiveDocksCount.Should().Be(1);
    }

    [Fact]
    public async Task RegisterGateAccess_Entrance_SuccessAndIncreasesOccupiedSlots()
    {
        var (db, service, _) = YardDockGateControlTestFactory.CreateService(nameof(RegisterGateAccess_Entrance_SuccessAndIncreasesOccupiedSlots));

        var yard = await service.CreateYardLocationAsync(new CreateYardLocationPayload(
            "YARD-GDL", "Terminal Guadalajara", "Periférico Sur", "Guadalajara", "Jalisco", "44100",
            20.650000m, -103.350000m, 40, "Lic. Héctor Torres", "3331234567"
        ));

        var gatePayload = new RegisterGateAccessPayload(
            YardLocationId: yard.Value!.Id,
            MovementType: GateMovementType.ENTRADA,
            UnitEconomicNumber: "TR-501",
            UnitPlate: "88-AA-1B",
            Trailer1Number: "REM-101",
            Trailer1Plate: "99-BB-2C",
            Trailer2Number: null,
            Trailer2Plate: null,
            DollyNumber: null,
            OperatorEmployeeId: 101,
            OperatorName: "Juan Pérez García",
            GuardEmployeeId: 901,
            GuardName: "Vigilante Andrés Soto",
            OdometerKm: 145200.5m,
            FuelLevelPercentage: 85.0m,
            TripFolio: "VIAJE-2026-001",
            AssignmentOrderId: 4501,
            PhysicalConditionNotes: "Unidad limpia sin abolladuras",
            HasDiscrepancies: false,
            DiscrepancyDetails: null
        );

        var accessResult = await service.CreateGateAccessAsync(gatePayload);

        accessResult.IsSuccess.Should().BeTrue();
        accessResult.Value!.Folio.Should().StartWith("ENT-YARD-GDL");
        accessResult.Value.MovementType.Should().Be("ENTRADA");

        var updatedYard = await db.YardDockFacilities.FindAsync(yard.Value.Id);
        updatedYard!.OccupiedSlots.Should().Be(1);
        updatedYard.AvailableSlots.Should().Be(39);
    }

    [Fact]
    public async Task RegisterGateAccess_Exit_ReducesOccupancy()
    {
        var (db, service, _) = YardDockGateControlTestFactory.CreateService(nameof(RegisterGateAccess_Exit_ReducesOccupancy));

        var yard = await service.CreateYardLocationAsync(new CreateYardLocationPayload(
            "YARD-SLP", "Terminal San Luis", "Eje 140", "San Luis Potosí", "SLP", "78395",
            22.150000m, -100.980000m, 30, "Ing. Mario Gómez", "4441234567"
        ));

        await service.CreateGateAccessAsync(new RegisterGateAccessPayload(
            yard.Value!.Id, GateMovementType.ENTRADA, "TR-602", "11-CC-3D", "REM-202", "22-DD-4E",
            null, null, null, 102, "Roberto Sánchez", 902, "Vigilante Pedro", 80000m, 90m,
            "VIA-882", 4502, "OK", false, null
        ));

        var exitResult = await service.CreateGateAccessAsync(new RegisterGateAccessPayload(
            yard.Value.Id, GateMovementType.SALIDA, "TR-602", "11-CC-3D", "REM-202", "22-DD-4E",
            null, null, null, 102, "Roberto Sánchez", 902, "Vigilante Pedro", 80050m, 88m,
            "VIA-882", 4502, "Salida a ruta autorizada", false, null
        ));

        exitResult.IsSuccess.Should().BeTrue();
        exitResult.Value!.Folio.Should().StartWith("SAL-YARD-SLP");

        var updatedYard = await db.YardDockFacilities.FindAsync(yard.Value.Id);
        updatedYard!.OccupiedSlots.Should().Be(0);
        updatedYard.AvailableSlots.Should().Be(30);
    }

    [Fact]
    public async Task SpecializedPolicy_Company2_RejectsMissingExtinguisherOnGateExit()
    {
        var (db, service, tenant) = YardDockGateControlTestFactory.CreateService(nameof(SpecializedPolicy_Company2_RejectsMissingExtinguisherOnGateExit));
        tenant.SetTenant(2, "specialized-auditor");

        var inspectionPayload = new RegisterEquipmentToolInspectionPayload(
            GateAccessLogId: null,
            UnitEconomicNumber: "TR-2002",
            TrailerNumber: "REM-2002",
            OperatorName: "Operador Segura",
            HasTarpaulins: true,
            TarpaulinsCount: 2,
            HasChains: true,
            ChainsCount: 4,
            HasBinders: true,
            BindersCount: 4,
            HasExtinguisher: false,
            HasReflectiveTriangles: true,
            HasToolkit: true,
            InspectionResult: InspectionApprovalStatus.RECHAZADO,
            Observations: "Extintor descargado"
        );

        var result = await service.CreateEquipmentToolInspectionAsync(inspectionPayload);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("extintor vigente");
    }

    [Fact]
    public async Task GetYardControlSummary_CalculatesAggregatesCorrectly()
    {
        var (db, service, _) = YardDockGateControlTestFactory.CreateService(nameof(GetYardControlSummary_CalculatesAggregatesCorrectly));

        var yard = await service.CreateYardLocationAsync(new CreateYardLocationPayload(
            "YARD-AGS", "Terminal Aguascalientes", "Parque Chichimeco", "Aguascalientes", "AGS", "20900",
            21.900000m, -102.300000m, 60, "Ing. Gabriel Soto", "4491234567"
        ));

        await service.ConfigureDockBayAsync(new ConfigureDockBayPayload(
            yard.Value!.Id, "ANDEN-AGS-01", "ZONA_A", DockType.RAMPA_HIDRAULICA, null
        ));

        await service.CreateGateAccessAsync(new RegisterGateAccessPayload(
            yard.Value.Id, GateMovementType.ENTRADA, "TR-3003", "77-II-9J", "REM-3003", null,
            null, null, null, 105, "Operador AGS", 905, "Vigilante AGS", 50000m, 80m,
            null, null, "Normal", false, null
        ));

        var summary = await service.GetYardControlSummaryAsync(yard.Value.Id);

        summary.IsSuccess.Should().BeTrue();
        summary.Value!.TotalUnitsInYard.Should().Be(1);
        summary.Value.TotalActiveDocks.Should().Be(1);
        summary.Value.TodayGateMovementsCount.Should().Be(1);
    }
}
