using System;
using System.Threading.Tasks;
using FluentAssertions;
using Xunit;
using Vortex.Application.Features.YardDockGateControl.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Tests.Features;

public class YardDockGateControlWorkflowTests
{
    [Fact]
    public async Task SecuritySealInspection_ViolatedWithoutNotes_ReturnsValidationError()
    {
        var (db, service, _) = YardDockGateControlTestFactory.CreateService(nameof(SecuritySealInspection_ViolatedWithoutNotes_ReturnsValidationError));

        var yard = await service.CreateYardLocationAsync(new CreateYardLocationPayload(
            "YARD-VER", "Terminal Veracruz", "Km 13.5", "Veracruz", "Veracruz", "91697",
            19.200000m, -96.130000m, 25, "Lic. Raúl Vega", "2291234567"
        ));

        var gate = await service.CreateGateAccessAsync(new RegisterGateAccessPayload(
            yard.Value!.Id, GateMovementType.ENTRADA, "TR-703", "33-EE-5F", "REM-303", "44-FF-6G",
            null, null, null, 103, "Martín Corona", 903, "Vigilante Luis", 120000m, 75m,
            "VIA-991", 4503, "Inspección", false, null
        ));

        var sealPayload = new RegisterSecuritySealInspectionPayload(
            GateAccessLogId: gate.Value!.Id,
            AssignmentOrderId: 4503,
            TrailerNumber: "REM-303",
            SealNumber1: "SAT-987654",
            SealNumber2: null,
            SealNumber3: null,
            SealStatus: SealInspectionStatus.VIOLADO,
            FiscalAuthorityOrigin: "SAT_ADUANA",
            InspectorName: "Inspector Manuel Cruz",
            PhotoEvidenceUrl: null,
            DiscrepancyNotes: ""
        );

        var result = await service.CreateSecuritySealInspectionAsync(sealPayload);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("justificación");
    }

    [Fact]
    public async Task SecuritySealInspection_ValidSeal_CanBeAuditedByMesaControl()
    {
        var (db, service, _) = YardDockGateControlTestFactory.CreateService(nameof(SecuritySealInspection_ValidSeal_CanBeAuditedByMesaControl));

        var yard = await service.CreateYardLocationAsync(new CreateYardLocationPayload(
            "YARD-TOL", "Terminal Toluca", "Toluca 2000", "Toluca", "EdoMex", "50200",
            19.330000m, -99.650000m, 35, "Lic. Sergio Lara", "7221234567"
        ));

        var gate = await service.CreateGateAccessAsync(new RegisterGateAccessPayload(
            yard.Value!.Id, GateMovementType.ENTRADA, "TR-804", "55-GG-7H", "REM-404", "66-HH-8I",
            null, null, null, 104, "Álvaro Morales", 904, "Vigilante Jaime", 95000m, 80m,
            "VIA-992", 4504, "OK", false, null
        ));

        var seal = await service.CreateSecuritySealInspectionAsync(new RegisterSecuritySealInspectionPayload(
            gate.Value!.Id, 4504, "REM-404", "CBP-USA-112233", "SAT-445566", null,
            SealInspectionStatus.INTACTO, "CBP_USA", "Inspector Jaime", "https://evidence.vortex.com/seal-1.jpg", null
        ));

        seal.IsSuccess.Should().BeTrue();
        seal.Value!.IsAuditedByMesaControl.Should().BeFalse();

        var auditResult = await service.AuditSecuritySealByMesaControlAsync(seal.Value.Id, "Lic. Auditoria Central", "Sellos cotejados y conformes con pedimento aduanal");

        auditResult.IsSuccess.Should().BeTrue();
        auditResult.Value!.IsAuditedByMesaControl.Should().BeTrue();
        auditResult.Value.AuditedBy.Should().Be("Lic. Auditoria Central");
    }

    [Fact]
    public async Task YardManeuver_CreateAndUpdateStatus_TracksCycleAndDemurrage()
    {
        var (db, service, _) = YardDockGateControlTestFactory.CreateService(nameof(YardManeuver_CreateAndUpdateStatus_TracksCycleAndDemurrage));

        var yard = await service.CreateYardLocationAsync(new CreateYardLocationPayload(
            "YARD-PUE", "Terminal Puebla", "Finsa", "Puebla", "Puebla", "72000",
            19.050000m, -98.200000m, 45, "Ing. Esteban Bravo", "2221234567"
        ));

        var bay = await service.ConfigureDockBayAsync(new ConfigureDockBayPayload(
            yard.Value!.Id, "ANDEN-PUE-02", "SECTOR_CARGA", DockType.ANDEN_DESCARGA, "Andén principal"
        ));

        var maneuver = await service.CreateYardManeuverAsync(new CreateYardManeuverPayload(
            yard.Value.Id, bay.Value!.Id, "TR-905", "REM-505", "EN_RAMPA_DESCARGA",
            "CUADRILLA_ALFA", "Operador Patio Rogelio", DateTime.UtcNow, 350.00m, "Descarga de autopartes"
        ));

        maneuver.IsSuccess.Should().BeTrue();
        maneuver.Value!.Status.Should().Be(ManeuverStatus.PENDIENTE.ToString());

        var startResult = await service.UpdateManeuverStatusAsync(new UpdateManeuverStatusPayload(
            maneuver.Value.Id, ManeuverStatus.EN_CURSO, DateTime.UtcNow.AddMinutes(-45), 0, false, "Inicia maniobra en tiempo"
        ));

        startResult.IsSuccess.Should().BeTrue();
        startResult.Value!.Status.Should().Be(ManeuverStatus.EN_CURSO.ToString());

        var endResult = await service.UpdateManeuverStatusAsync(new UpdateManeuverStatusPayload(
            maneuver.Value.Id, ManeuverStatus.COMPLETADA, DateTime.UtcNow, 15, true, "Demora por retraso de montacarguista cliente"
        ));

        endResult.IsSuccess.Should().BeTrue();
        endResult.Value!.Status.Should().Be(ManeuverStatus.COMPLETADA.ToString());
        endResult.Value.DemurrageMinutes.Should().Be(15);
        endResult.Value.IsDemurrageImputableToClient.Should().BeTrue();
    }

    [Fact]
    public async Task DockDemurrage_ExcessStay_CalculatesExcessAndRedSemaphore()
    {
        var (db, service, _) = YardDockGateControlTestFactory.CreateService(nameof(DockDemurrage_ExcessStay_CalculatesExcessAndRedSemaphore));

        var yard = await service.CreateYardLocationAsync(new CreateYardLocationPayload(
            "YARD-TIJ", "Terminal Tijuana", "Otay Mesa", "Tijuana", "Baja California", "22510",
            32.530000m, -116.950000m, 50, "Lic. Daniel Silva", "6641234567"
        ));

        var bay = await service.ConfigureDockBayAsync(new ConfigureDockBayPayload(
            yard.Value!.Id, "RAMPA-OTAY-05", "CROSSDOCK", DockType.BAHIA_TRANSFER, "Transfer internacional"
        ));

        var arrival = DateTime.UtcNow.AddHours(-3);
        var departure = DateTime.UtcNow;

        var demurrageResult = await service.CreateDockDemurrageAsync(new RecordDockDemurragePayload(
            YardDockBayId: bay.Value!.Id,
            AssignmentOrderId: 4505,
            UnitEconomicNumber: "TR-1001",
            TrailerNumber: "REM-1001",
            ArrivalAtDockUtc: arrival,
            OperationsStartUtc: arrival.AddMinutes(15),
            OperationsEndUtc: departure.AddMinutes(-10),
            DepartureFromDockUtc: departure,
            AllowedFreeMinutes: 120,
            CustomerChargeAmount: 1500.00m,
            Justification: "Exceso de 60 minutos en andén por documentación de exportación"
        ));

        demurrageResult.IsSuccess.Should().BeTrue();
        demurrageResult.Value!.ExcessDemurrageMinutes.Should().Be(60);
        demurrageResult.Value.ColorSemaphore.Should().Be(DemurrageSemaphore.ROJO.ToString());
        demurrageResult.Value.DemurrageStatus.Should().Be("EXCEDIDO");
        demurrageResult.Value.CustomerChargeAmount.Should().Be(1500.00m);
    }
}
