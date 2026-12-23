using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Vortex.Application.Features.TerminalYardControl.DTOs;
using Vortex.Application.Features.TerminalYardControl.Services;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;

namespace Vortex.Tests.Features;

public class TerminalYardWorkflowTests
{
    private readonly VortexDbContext _context;
    private readonly ITenantContext _tenantContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly TerminalYardControlService _service;

    public TerminalYardWorkflowTests()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"TerminalYardWorkflowDb_{Guid.NewGuid()}")
            .Options;

        _tenantContext = new MockTenantContext(companyId: 1);

        var services = new ServiceCollection();
        services.AddTransient<DefaultTerminalYardControlPolicy>();
        services.AddTransient<StrictProfileTerminalYardControlPolicy>();
        var sp = services.BuildServiceProvider();

        _policyProvider = new TenantPolicyProvider(sp);
        _context = new VortexDbContext(options, _tenantContext);
        _service = new TerminalYardControlService(_context, _policyProvider, NullLogger<TerminalYardControlService>.Instance);
    }

    [Fact]
    public async Task RegisterGateAccessAsync_GateIn_ShouldCreateEventWithSha256Signature_AndOccupySpot()
    {
        var fac = await _service.CreateFacilityAsync(new CreateTerminalYardFacilityRequest(
            "PAT-PUE-01", "Terminal Puebla Chachapa", "Parque Chachapa", 19.0m, -98.1m, 10, false, true, "24/7", "Jefe PUE"), 1, "Admin");

        var spots = await _service.GetParkingSpotsAsync(fac.Value.Id, 1);
        var assignedSpot = spots.Value.First();

        var gateInReq = new RegisterTerminalGateAccessRequest(
            YardFacilityId: fac.Value.Id,
            EventType: TerminalGateEventType.GateIn,
            TractorUnitNumber: "TR-7001",
            TractorPlates: "77-AB-1C",
            TrailerNumber: "R-5301",
            ContainerNumber: "CONT-9901",
            SealNumber: "SEAL-889911",
            SecondarySealNumber: null,
            DriverName: "Ernesto Zedillo",
            DriverLicense: "LIC-FED-884422",
            CarrierName: "Transportes Modernos Vortex",
            DispatchOrderFolio: "OD-2026-9001",
            CustomerName: "Volkswagen México",
            OriginOrDestination: "Planta Cuautlancingo",
            AssignedParkingSpotId: assignedSpot.Id,
            Observations: "Ingreso en orden y sin daño exterior",
            ChecklistItems: new List<TerminalChecklistItemInput>
            {
                new("CABINA", "Vidrios y espejos sin estrelladuras", true, "INFO", null, null),
                new("LUCES", "Faros principales y direccionales operativas", true, "INFO", null, null),
                new("LLANTAS", "Profundidad de piso > 3mm", true, "INFO", null, null),
                new("SELLOS", "Sello perno ISO 17712 intacto", true, "INFO", null, null)
            }
        );

        var accessResult = await _service.CreateGateAccessAsync(gateInReq, 1, "GuardiaCaseta");

        accessResult.IsSuccess.Should().BeTrue();
        accessResult.Value.Should().NotBeNull();
        accessResult.Value.Folio.Should().StartWith("GATE-");
        accessResult.Value.DigitalSignatureHash.Should().NotBeNullOrWhiteSpace();
        accessResult.Value.DigitalSignatureHash.Should().HaveLength(64); 
        accessResult.Value.InspectionStatus.Should().Be(TerminalGateInspectionStatus.Passed);
        accessResult.Value.ChecklistItems.Should().HaveCount(4);

        var updatedSpots = await _service.GetParkingSpotsAsync(fac.Value.Id, 1);
        var spotAfterGate = updatedSpots.Value.First(s => s.Id == assignedSpot.Id);
        spotAfterGate.OccupancyStatus.Should().Be(TerminalSpotOccupancyStatus.Occupied);
        spotAfterGate.OccupyingUnitNumber.Should().Be("TR-7001");
    }

    [Fact]
    public async Task RegisterGateAccessAsync_CriticalHazard_ShouldRejectGateIn()
    {
        var fac = await _service.CreateFacilityAsync(new CreateTerminalYardFacilityRequest(
            "PAT-VER-01", "Terminal Puerto Veracruz", "Recinto Portuario", 19.2m, -96.1m, 10, false, true, "24/7", "Jefe VER"), 1, "Admin");

        var gateInHazardReq = new RegisterTerminalGateAccessRequest(
            YardFacilityId: fac.Value.Id,
            EventType: TerminalGateEventType.GateIn,
            TractorUnitNumber: "TR-PELIGRO",
            TractorPlates: "00-XX-00",
            TrailerNumber: "R-9999",
            ContainerNumber: null,
            SealNumber: null,
            SecondarySealNumber: null,
            DriverName: "Operador Riesgoso",
            DriverLicense: "LIC-99999",
            CarrierName: "Línea Externa",
            DispatchOrderFolio: null,
            CustomerName: null,
            OriginOrDestination: null,
            AssignedParkingSpotId: null,
            Observations: "Fuga severa de combustible y frenos inoperantes",
            ChecklistItems: new List<TerminalChecklistItemInput>
            {
                new("MECANICO", "Fuga activa de diésel en tanque", false, "CRITICAL", "Riesgo inminente de ignición", null)
            }
        );

        var result = await _service.CreateGateAccessAsync(gateInHazardReq, 1, "GuardiaCaseta");

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("YARD_CRITICAL_HAZARD_REJECTED");
    }

    [Fact]
    public async Task RegisterGateAccessAsync_GateOut_ShouldLiberateSpot()
    {
        var fac = await _service.CreateFacilityAsync(new CreateTerminalYardFacilityRequest(
            "PAT-TOL-01", "Terminal Toluca 2000", "Parque Toluca 2000", 19.3m, -99.6m, 10, false, true, "24/7", "Jefe TOL"), 1, "Admin");

        var spots = await _service.GetParkingSpotsAsync(fac.Value.Id, 1);
        var spot = spots.Value.First();

        await _service.UpdateParkingSpotStatusAsync(new UpdateTerminalParkingSpotStatusRequest(
            spot.Id, TerminalSpotOccupancyStatus.Occupied, "TR-3300", null, "REM-8800", "MOV-PREV"), 1, "Admin");

        var gateOutReq = new RegisterTerminalGateAccessRequest(
            YardFacilityId: fac.Value.Id,
            EventType: TerminalGateEventType.GateOut,
            TractorUnitNumber: "TR-3300",
            TractorPlates: "55-ZA-99",
            TrailerNumber: "REM-8800",
            ContainerNumber: null,
            SealNumber: "SEAL-OUT-77",
            SecondarySealNumber: null,
            DriverName: "Operador Salida",
            DriverLicense: "LIC-SALIDA-01",
            CarrierName: "Vortex Fleet",
            DispatchOrderFolio: "OD-DESPACHO-77",
            CustomerName: "Nestlé",
            OriginOrDestination: "Ruta México - Toluca",
            AssignedParkingSpotId: spot.Id,
            Observations: "Salida autorizada con documentación en regla",
            ChecklistItems: new List<TerminalChecklistItemInput>
            {
                new("DOCUMENTACION", "Carta Porte Digital CFDI verificada", true, "INFO", null, null)
            }
        );

        var outRes = await _service.CreateGateAccessAsync(gateOutReq, 1, "GuardiaSalida");
        outRes.IsSuccess.Should().BeTrue();
        outRes.Value.EventType.Should().Be(TerminalGateEventType.GateOut);

        var updatedSpots = await _service.GetParkingSpotsAsync(fac.Value.Id, 1);
        var spotAfterOut = updatedSpots.Value.First(s => s.Id == spot.Id);
        spotAfterOut.OccupancyStatus.Should().Be(TerminalSpotOccupancyStatus.Available);
        spotAfterOut.OccupyingUnitNumber.Should().BeNull();
    }

    [Fact]
    public async Task SpottingMovement_Lifecycle_CreateStartCompleteAndExpense_ShouldReallocateSpots()
    {
        var fac = await _service.CreateFacilityAsync(new CreateTerminalYardFacilityRequest(
            "PAT-MTY-MANIOBRAS", "Terminal Maniobras Escobedo", "Parque Stiva", 25.8m, -100.3m, 10, false, true, "24/7", "Jefe Maniobras"), 1, "Admin");

        var spots = await _service.GetParkingSpotsAsync(fac.Value.Id, 1);
        var spotSource = spots.Value[0];
        var spotTarget = spots.Value[1];

        await _service.UpdateParkingSpotStatusAsync(new UpdateTerminalParkingSpotStatusRequest(
            spotSource.Id, TerminalSpotOccupancyStatus.Occupied, "R-9900", null, null, "INIT"), 1, "Admin");

        var createMoveReq = new CreateTerminalSpottingMovementRequest(
            YardFacilityId: fac.Value.Id,
            MovementType: TerminalMovementType.CrossDockStaging,
            UnitOrTrailerIdentifier: "R-9900",
            SourceSpotId: spotSource.Id,
            TargetSpotId: spotTarget.Id,
            HostlerOperatorId: 88,
            HostlerOperatorName: "Agustín Melgar",
            SpotterTruckUnitNumber: "MULA-01",
            SpottingFeeAmount: 400.00m,
            DispatchOrderFolio: "OD-MANIOBRA-01",
            Observations: "Acomodo en rampa 2 para carga prioritaria"
        );

        var moveCreated = await _service.CreateSpottingMovementAsync(createMoveReq, 1, "DespachadorPatio");
        moveCreated.IsSuccess.Should().BeTrue();
        moveCreated.Value.Status.Should().Be(TerminalMovementStatus.Requested);
        moveCreated.Value.Folio.Should().StartWith("SPOT-");
        var moveId = moveCreated.Value.Id;

        var startRes = await _service.StartSpottingMovementAsync(moveId, 1, "MulaOperador", startOdometer: 14500.5m);
        startRes.IsSuccess.Should().BeTrue();
        startRes.Value.Status.Should().Be(TerminalMovementStatus.InProgress);
        startRes.Value.InitialOdometer.Should().Be(14500.5m);
        startRes.Value.StartedAtUtc.Should().NotBeNull();

        var expReq = new RegisterTerminalOperationExpenseRequest(
            YardSpottingMovementId: moveId,
            ExpenseType: "COMBUSTIBLE_MULA",
            Amount: 180.00m,
            Currency: "MXN",
            AuthorizedBy: "Supervisor Patio",
            ReceiptOrTicketNumber: "TKT-DIESEL-889",
            ExpenseDescription: "Recarga de 7.5L diésel a mula operativa"
        );
        var expRes = await _service.CreateOperationExpenseAsync(expReq, 1, "SupervisorPatio");
        expRes.IsSuccess.Should().BeTrue();
        expRes.Value.Amount.Should().Be(180.00m);

        var compReq = new CompleteTerminalSpottingMovementRequest(
            MovementId: moveId,
            FinalOdometer: 14502.8m,
            Observations: "Maniobra concluida sin contratiempos. Unidad posicionada en rampa."
        );
        var compRes = await _service.CompleteSpottingMovementAsync(compReq, 1, "MulaOperador");
        compRes.IsSuccess.Should().BeTrue();
        compRes.Value.Status.Should().Be(TerminalMovementStatus.Completed);
        compRes.Value.FinalOdometer.Should().Be(14502.8m);

        var refreshedSpots = await _service.GetParkingSpotsAsync(fac.Value.Id, 1);
        var sourceAfter = refreshedSpots.Value.First(s => s.Id == spotSource.Id);
        var targetAfter = refreshedSpots.Value.First(s => s.Id == spotTarget.Id);

        sourceAfter.OccupancyStatus.Should().Be(TerminalSpotOccupancyStatus.Available);
        sourceAfter.OccupyingUnitNumber.Should().BeNull();

        targetAfter.OccupancyStatus.Should().Be(TerminalSpotOccupancyStatus.Occupied);
        targetAfter.OccupyingUnitNumber.Should().Be("R-9900");
    }

    private class MockTenantContext : ITenantContext
    {
        public MockTenantContext(int companyId)
        {
            CurrentCompanyId = companyId;
            CurrentUser = "SYSTEM";
        }

        public int CurrentCompanyId { get; private set; }
        public string CurrentUser { get; private set; } = "SYSTEM";

        public void SetTenant(int companyId, string user = "SYSTEM")
        {
            CurrentCompanyId = companyId;
            CurrentUser = user;
        }
    }
}
