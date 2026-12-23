using Vortex.Application.Features.TrafficControlAndTripTracking.DTOs;
using Vortex.Application.Features.TrafficControlAndTripTracking.Services;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using FluentAssertions;
using Xunit;

namespace Vortex.Tests.Features;

public class TrafficControlAndTripTrackingPhase175Tests
{
    private readonly VortexDbContext _dbContext;
    private readonly TrafficControlAndTripTrackingService _service;

    public TrafficControlAndTripTrackingPhase175Tests()
    {
        _dbContext = TrafficControlAndTripTrackingTestHelper.CreateInMemoryDbContext($"TestDb_Phase175_{Guid.NewGuid()}");
        var tenantPolicyProvider = TrafficControlAndTripTrackingTestHelper.CreateTenantPolicyProvider();
        _service = TrafficControlAndTripTrackingTestHelper.CreateService(_dbContext, tenantPolicyProvider);
    }

    [Fact]
    public async Task TripTrackingLog_Record_And_Query_Success()
    {
        var request = new RecordTripTrackingLogRequest(
            CompanyId: 1,
            TripFolio: "VIAJE-2026-17501",
            AssignmentOrderId: 101,
            UnitCode: "T-501",
            OperatorName: "Carlos Méndez",
            CheckpointName: "Caseta Querétaro Palmillas",
            EventType: "CHECKPOINT_PASO",
            Latitude: 20.3541m,
            Longitude: -99.9823m,
            OdometerKm: 125430m,
            SpeedKmh: 75.5m,
            FuelLevelPercent: 82.0m,
            Comments: "Paso puntual conforme a itinerario sin novedades",
            SeverityLevel: "NORMAL",
            ReportedBySource: "DespachoVortex"
        );

        var result = await _service.CreateTripTrackingLogAsync(request);
        var logs = await _service.GetTripTrackingLogsAsync(new TripTrackingFilterDto(
            CompanyId: 1,
            TripFolio: "VIAJE-2026-17501",
            UnitCode: null,
            EventType: null,
            FromDate: null,
            ToDate: null
        ));

        result.IsSuccess.Should().BeTrue();
        result.Value.TripFolio.Should().Be("VIAJE-2026-17501");
        result.Value.CheckpointName.Should().Be("Caseta Querétaro Palmillas");

        logs.IsSuccess.Should().BeTrue();
        logs.Value.Should().HaveCount(1);
        logs.Value[0].UnitCode.Should().Be("T-501");
        logs.Value[0].OdometerKm.Should().Be(125430m);
    }

    [Fact]
    public async Task MasterTrafficMonitoring_UpdateStatus_And_Alert_Triggering()
    {
        var monitoringItem = new MasterTrafficMonitoringItem
        {
            CompanyId = 1,
            TripFolio = "VIAJE-2026-17502",
            AssignmentOrderId = 102,
            CustomerName = "Cervecería Modelo del Norte",
            OriginCity = "Monterrey",
            DestinationCity = "Guadalajara",
            UnitCode = "T-802",
            TrailerCode = "R-302",
            OperatorName = "Roberto Gómez",
            OperatorPhone = "8112345678",
            CurrentStatus = "EN_TRANSITO",
            DepartureTimeUtc = DateTime.UtcNow.AddHours(-4),
            EtaUtc = DateTime.UtcNow.AddHours(2),
            DelayMinutes = 0,
            LastReportUtc = DateTime.UtcNow.AddHours(-1),
            LastReportLocation = "Matehuala",
            ProgressPercent = 30m,
            IsLoaded = true,
            IsLate = false,
            IsPanicTriggered = false,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "Despacho"
        };
        await _dbContext.MasterTrafficMonitoringItems.AddAsync(monitoringItem);
        await _dbContext.SaveChangesAsync();

        var updateRequest = new UpdateTrafficMonitoringStatusRequest(
            Id: monitoringItem.Id,
            CompanyId: 1,
            CurrentStatus: "EN_RUTA",
            DelayMinutes: 95,
            LastReportLocation: "San Luis Potosí Km 120",
            ProgressPercent: 55.0m,
            IsPanicTriggered: true
        );

        var updateResult = await _service.UpdateTrafficMonitoringStatusAsync(updateRequest);
        var monitoringList = await _service.GetMasterTrafficMonitoringAsync(new TrafficControlTowerFilterDto(
            CompanyId: 1,
            Status: "EN_RUTA",
            CustomerName: null,
            OnlyLate: null,
            OnlyAlerts: null
        ));
        var alerts = await _service.GetOperationalAlertsAsync(new OperationalAlertFilterDto(
            CompanyId: 1,
            AlertCategory: null,
            AlertSeverity: "CRITICA",
            OnlyUnresolved: true
        ));

        updateResult.IsSuccess.Should().BeTrue();
        updateResult.Value.TripFolio.Should().Be("VIAJE-2026-17502");
        updateResult.Value.IsPanicTriggered.Should().BeTrue();
        updateResult.Value.IsLate.Should().BeTrue();

        monitoringList.IsSuccess.Should().BeTrue();
        monitoringList.Value.Should().HaveCount(1);
        monitoringList.Value[0].DelayMinutes.Should().Be(95);

        alerts.IsSuccess.Should().BeTrue();
        alerts.Value.Should().Contain(a => a.TripFolio == "VIAJE-2026-17502" && a.AlertCategory == "BOTON_PANICO");
    }

    [Fact]
    public async Task TripReShipment_Lifecycle_Success_And_InterCompany_Validation()
    {
        var invalidReq = new CreateTripReShipmentRequest(
            CompanyId: 1,
            Folio: "REEMB-2026-001",
            OriginalAssignmentOrderId: 501,
            OriginalTripFolio: "VIAJE-2026-17503",
            NewAssignmentOrderId: null,
            NewTripFolio: null,
            OriginUnitCode: "T-300",
            TargetUnitCode: "T-300",
            TransferTerminal: "Patio Querétaro",
            TransferReason: "FALLA MECANICA",
            AuthorizedBy: "GerenteOperaciones",
            ScheduledTransferUtc: DateTime.UtcNow.AddHours(3),
            TransferredPalletsCount: 24,
            TransferredWeightTons: 26.5m
        );

        var invalidRes = await _service.CreateReShipmentAsync(invalidReq);
        invalidRes.IsSuccess.Should().BeFalse();
        invalidRes.Error.Should().Contain("no puede ser idéntica");

        var validReq = invalidReq with { TargetUnitCode = "T-301" };
        var createRes = await _service.CreateReShipmentAsync(validReq);
        createRes.IsSuccess.Should().BeTrue();
        createRes.Value.Status.Should().Be("PROGRAMADO");

        var completeReq = new CompleteTripReShipmentRequest(
            Id: createRes.Value.Id,
            CompanyId: 1,
            NewAssignmentOrderId: 502,
            NewTripFolio: "VIAJE-2026-17503-TRANS",
            CompletedByNotes: "Transbordo exitoso de 24 pallets completos con precintos intactos"
        );

        var completeRes = await _service.CompleteReShipmentAsync(completeReq);
        completeRes.IsSuccess.Should().BeTrue();
        completeRes.Value.Status.Should().Be("COMPLETADO");
        completeRes.Value.NewTripFolio.Should().Be("VIAJE-2026-17503-TRANS");
    }

    [Fact]
    public async Task OperationalAlert_Acknowledge_And_Resolve()
    {
        var alertReq = new TriggerTripAlertRequest(
            CompanyId: 1,
            AlertCode: "ALT-DESVIO-01",
            TripFolio: "VIAJE-2026-17504",
            UnitCode: "T-404",
            AlertCategory: "DESVIO_RUTA",
            AlertSeverity: "ALTA",
            Description: "Tractor salió de la autopista de cuota sin autorización en tramo Celaya",
            Location: "Carretera Federal 45 Km 34"
        );

        var alert = await _service.TriggerTripAlertAsync(alertReq);
        alert.IsSuccess.Should().BeTrue();
        alert.Value.AcknowledgedAtUtc.Should().BeNull();
        alert.Value.IsResolved.Should().BeFalse();

        var ackReq = new AcknowledgeTrafficAlertRequest(
            Id: alert.Value.Id,
            CompanyId: 1,
            AcknowledgedBy: "OperadorMonitoreo1"
        );
        var ackRes = await _service.AcknowledgeAlertAsync(ackReq);
        ackRes.IsSuccess.Should().BeTrue();
        ackRes.Value.AcknowledgedBy.Should().Be("OperadorMonitoreo1");
        ackRes.Value.AcknowledgedAtUtc.Should().NotBeNull();

        var resolveReq = new ResolveTrafficAlertRequest(
            Id: alert.Value.Id,
            CompanyId: 1,
            ResolvedBy: "SupervisorSeguridad",
            ResolutionNotes: "Se estableció contacto telefónico con operador; desvío temporal por bloqueo en autopista"
        );
        var resolveRes = await _service.ResolveAlertAsync(resolveReq);

        resolveRes.IsSuccess.Should().BeTrue();
        resolveRes.Value.IsResolved.Should().BeTrue();
        resolveRes.Value.ResolvedBy.Should().Be("SupervisorSeguridad");
    }

    [Fact]
    public async Task FleetEquipmentPlacement_Lifecycle()
    {
        var request = new CreateFleetEquipmentPlacementRequest(
            CompanyId: 1,
            PlacementFolio: "COL-2026-001",
            CustomerId: 55,
            CustomerName: "Walmart México Cedis Chalco",
            OriginLocationId: 10,
            OriginLocationName: "Patio Norte Ecatepec",
            DestinationLocationName: "Cedis Walmart Chalco",
            UnitCode: "T-110",
            TrailerCode: "R-220",
            PlacementDateUtc: DateTime.UtcNow,
            TargetLoadingDateUtc: DateTime.UtcNow.AddHours(6),
            TariffAmount: 3500.00m,
            Currency: "MXN",
            Observations: "Colocación de remolque seco de 53 pies para carga nocturna"
        );

        var createRes = await _service.CreateEquipmentPlacementAsync(request);
        var placements = await _service.GetEquipmentPlacementsAsync(1);

        createRes.IsSuccess.Should().BeTrue();
        createRes.Value.Status.Should().Be("PROGRAMADO");
        placements.IsSuccess.Should().BeTrue();
        placements.Value.Should().HaveCount(1);

        var updateRes = await _service.UpdateEquipmentPlacementStatusAsync(
            new UpdateEquipmentPlacementStatusRequest(
                Id: createRes.Value.Id,
                CompanyId: 1,
                Status: "COLOCADO",
                UnitCode: "T-110",
                TrailerCode: "R-220",
                Observations: "Caja colocada en rampa 14 con patines calzados"
            )
        );

        updateRes.IsSuccess.Should().BeTrue();
        updateRes.Value.Status.Should().Be("COLOCADO");
    }

    [Fact]
    public async Task TripProofOfDelivery_Submit_And_Audit()
    {
        var submitReq = new SubmitTripProofOfDeliveryRequest(
            CompanyId: 1,
            TripFolio: "VIAJE-2026-17505",
            AssignmentOrderId: 901,
            WaybillFolio: "CP-9901",
            DocumentType: "POD",
            ReceivedByName: "Ing. Esteban Morales",
            ReceivedDateUtc: DateTime.UtcNow,
            FileStorageUri: "https://storage.vortex.com/pods/2026/04/pod_viaje_17505.pdf",
            FileSizeBytes: 1048576,
            IsSignedPod: true,
            HasStamp: true
        );

        var submitRes = await _service.SubmitProofOfDeliveryAsync(submitReq);
        submitRes.IsSuccess.Should().BeTrue();
        submitRes.Value.ValidationStatus.Should().Be("PENDIENTE_AUDITORIA");

        var auditReq = new AuditProofOfDeliveryRequest(
            Id: submitRes.Value.Id,
            CompanyId: 1,
            ValidationStatus: "APROBADO",
            AuditedBy: "AuditorFacturacion",
            AuditNotes: "Recepción de mercancía a satisfacción con sellos válidos"
        );

        var auditRes = await _service.AuditProofOfDeliveryAsync(auditReq);

        auditRes.IsSuccess.Should().BeTrue();
        auditRes.Value.ValidationStatus.Should().Be("APROBADO");
        auditRes.Value.AuditedBy.Should().Be("AuditorFacturacion");

        var podList = await _service.GetProofOfDeliveryDocumentsAsync(1, "VIAJE-2026-17505");
        podList.IsSuccess.Should().BeTrue();
        podList.Value.Should().HaveCount(1);
        podList.Value[0].ValidationStatus.Should().Be("APROBADO");
    }

    [Fact]
    public async Task KpiMetrics_Calculation_Accurate()
    {
        await _dbContext.MasterTrafficMonitoringItems.AddRangeAsync(
            new MasterTrafficMonitoringItem
            {
                CompanyId = 1,
                TripFolio = "V-101",
                AssignmentOrderId = 1,
                CustomerName = "Cliente A",
                OriginCity = "CDMX",
                DestinationCity = "MTY",
                UnitCode = "T-1",
                TrailerCode = "R-1",
                OperatorName = "Op 1",
                OperatorPhone = "5512345678",
                CurrentStatus = "EN_TRANSITO",
                DepartureTimeUtc = DateTime.UtcNow,
                EtaUtc = DateTime.UtcNow.AddHours(2),
                DelayMinutes = 0,
                LastReportUtc = DateTime.UtcNow,
                LastReportLocation = "Querétaro",
                ProgressPercent = 30.0m,
                IsLoaded = true,
                IsLate = false,
                IsPanicTriggered = false,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "Test"
            },
            new MasterTrafficMonitoringItem
            {
                CompanyId = 1,
                TripFolio = "V-102",
                AssignmentOrderId = 2,
                CustomerName = "Cliente B",
                OriginCity = "GDL",
                DestinationCity = "MTY",
                UnitCode = "T-2",
                TrailerCode = "R-2",
                OperatorName = "Op 2",
                OperatorPhone = "3312345678",
                CurrentStatus = "EN_TRANSITO",
                DepartureTimeUtc = DateTime.UtcNow,
                EtaUtc = DateTime.UtcNow.AddHours(1),
                DelayMinutes = 60,
                LastReportUtc = DateTime.UtcNow,
                LastReportLocation = "Matehuala",
                ProgressPercent = 60.0m,
                IsLoaded = true,
                IsLate = true,
                IsPanicTriggered = false,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "Test"
            }
        );
        await _dbContext.SaveChangesAsync();

        await _service.TriggerTripAlertAsync(new TriggerTripAlertRequest(
            1, "ALT-CRIT-01", "V-102", "T-2", "DEMORA_CRITICA", "CRITICA", "Retraso crítico en carretera", "Matehuala"
        ));

        await _service.CreateReShipmentAsync(new CreateTripReShipmentRequest(
            1, "REEMB-01", 2, "V-102", null, null, "T-2", "T-3", "Patio San Luis", "FALLA MECANICA", "Gerente", DateTime.UtcNow.AddHours(2), 20, 22.5m
        ));

        await _service.SubmitProofOfDeliveryAsync(new SubmitTripProofOfDeliveryRequest(
            1, "V-101", 1, "CP-1", "POD", "Cliente A", DateTime.UtcNow, "https://vortex.com/pod.pdf", 1024, true, true
        ));

        var kpis = await _service.GetKpiMetricsAsync(1);

        kpis.IsSuccess.Should().BeTrue();
        kpis.Value.ActiveTripsInTransit.Should().Be(2);
        kpis.Value.DelayedTripsCount.Should().Be(1);
        kpis.Value.ActiveCriticalAlerts.Should().Be(1);
        kpis.Value.ScheduledReShipments.Should().Be(1);
        kpis.Value.PendingPodAudits.Should().Be(1);
        kpis.Value.OnTimeArrivalRatePercent.Should().Be(50.00m);
    }
}
