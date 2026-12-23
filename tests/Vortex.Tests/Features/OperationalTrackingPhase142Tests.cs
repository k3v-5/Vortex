using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;
using Vortex.Application.Features.OperationalTracking.Dtos;
using Vortex.Application.Features.OperationalTracking.Validators;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Tenancy;

namespace Vortex.Tests.Features;

public class OperationalTrackingPhase142Tests
{
    private VortexDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new VortexDbContext(options);
    }

    [Fact]
    public void DefaultOperationalTripLogPolicy_StandardTolerance_ShouldAllowTolerableDeviations()
    {
        var policy = new DefaultOperationalTripLogPolicy();
        policy.MaxTemperatureDeviationCelsius.Should().Be(3.0m);
        policy.RequireGpsCoordinatesOnCheckpoint.Should().BeFalse();

        policy.IsTemperatureSafe(4.0m, 6.5m).Should().BeTrue();

        policy.IsTemperatureSafe(4.0m, 8.0m).Should().BeFalse();

        var (valid, _) = policy.ValidateOdometer(10000, 10200);
        valid.Should().BeTrue();

        var (invalid, msg) = policy.ValidateOdometer(10000, 9500);
        invalid.Should().BeFalse();
        msg.Should().Contain("no puede ser menor");
    }

    [Fact]
    public void SpecializedTripTrackingPolicy_StrictAudit_ShouldEnforceColdChainAndGps()
    {
        var policy = new StrictProfileOperationalTripLogPolicy();
        policy.MaxTemperatureDeviationCelsius.Should().Be(1.0m);
        policy.RequireGpsCoordinatesOnCheckpoint.Should().BeTrue();
        policy.RequireStrictPositiveOdometerDelta.Should().BeTrue();

        policy.IsTemperatureSafe(4.0m, 5.5m).Should().BeFalse();

        policy.IsTemperatureSafe(4.0m, 4.8m).Should().BeTrue();

        var (invalid, msg) = policy.ValidateOdometer(10000, 10000);
        invalid.Should().BeFalse();
        msg.Should().Contain("estrictamente mayor");
    }

    [Fact]
    public async Task CreateTripLogAsync_ShouldCreateHeaderAndInitialCheckpoint()
    {
        var context = CreateInMemoryDbContext();
        var policyMock = new Mock<ITenantPolicyProvider>();
        policyMock.Setup(p => p.GetPolicy<IOperationalTripLogPolicy>(It.IsAny<int>()))
            .Returns(new DefaultOperationalTripLogPolicy());

        var service = new OperationalTrackingService(
            context,
            policyMock.Object,
            NullLogger<OperationalTrackingService>.Instance,
            new CreateTripLogValidator(),
            new AddTripCheckpointValidator(),
            new AddTripObservationValidator(),
            new RecordRouteDeviationValidator(),
            new TruncateRouteValidator(),
            new FinishRouteValidator()
        );

        var request = new CreateTripLogRequest(
            CompanyId: 1,
            AssignmentOrderId: 101,
            AssignmentOrderFolio: "OA-2026-00101",
            TractorUnitId: 5,
            TractorEconomicNumber: "TR-105",
            TrailerUnitId: 12,
            TrailerEconomicNumber: "REM-302",
            DriverEmployeeId: 44,
            DriverFullName: "Roberto Martínez Garza",
            Origin: "Monterrey, N.L.",
            Destination: "Nuevo Laredo, Tamps.",
            RouteName: "Ruta MTY-NLD Directa",
            RouteDistanceKm: 220.0m,
            ScheduledDepartureUtc: DateTime.UtcNow,
            ScheduledArrivalUtc: DateTime.UtcNow.AddHours(4),
            InitialOdometer: 145000,
            IsRefrigerated: true,
            TargetTemperatureCelsius: 2.0m
        );

        var result = await service.CreateTripLogAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.AssignmentOrderFolio.Should().Be("OA-2026-00101");
        result.Value.InitialOdometer.Should().Be(145000);
        result.Value.IsRefrigerated.Should().BeTrue();

        var dbLog = await context.TripLogs.Include(t => t.Checkpoints).FirstOrDefaultAsync(t => t.Id == result.Value.Id);
        dbLog.Should().NotBeNull();
        dbLog!.Checkpoints.Should().HaveCount(1);
        dbLog.Checkpoints.First().EventType.Should().Be(CheckpointEventType.SALIDA_ORIGEN);
    }

    [Fact]
    public async Task AddCheckpointAsync_ShouldUpdateOdometerAndRecordTelemetrics()
    {
        var context = CreateInMemoryDbContext();
        var policyMock = new Mock<ITenantPolicyProvider>();
        policyMock.Setup(p => p.GetPolicy<IOperationalTripLogPolicy>(It.IsAny<int>()))
            .Returns(new DefaultOperationalTripLogPolicy());

        var service = new OperationalTrackingService(
            context,
            policyMock.Object,
            NullLogger<OperationalTrackingService>.Instance,
            new CreateTripLogValidator(),
            new AddTripCheckpointValidator(),
            new AddTripObservationValidator(),
            new RecordRouteDeviationValidator(),
            new TruncateRouteValidator(),
            new FinishRouteValidator()
        );

        var createReq = new CreateTripLogRequest(
            1, 202, "OA-2026-00202", 7, "TR-107", 15, "REM-315", 55, "Juan Pérez López",
            "Saltillo, Coah.", "Querétaro, Qro.", "Ruta SLT-QRO", 650.0m,
            DateTime.UtcNow, DateTime.UtcNow.AddHours(8), 85000, true, 4.0m
        );
        var created = await service.CreateTripLogAsync(createReq);

        var checkpointReq = new AddTripCheckpointRequest(
            TripLogId: created.Value!.Id,
            EventType: "CHECKPOINT_RUTA",
            LocationName: "Matehuala, S.L.P.",
            Latitude: 23.6521m,
            Longitude: -100.6433m,
            Odometer: 85280,
            TemperatureCelsius: 4.8m,
            ThermoFuelLevelPercent: 88.5m,
            ThermoAlarmCode: "OK_NORMAL",
            Notes: "Tránsito fluido sin novedades",
            ReportedBy: "OPERADOR_CABINA"
        );

        var chkResult = await service.CreateCheckpointAsync(checkpointReq);

        chkResult.IsSuccess.Should().BeTrue();
        chkResult.Value!.Odometer.Should().Be(85280);
        chkResult.Value.StatusIndicator.Should().Be("OK");

        var updatedTrip = await context.TripLogs.FindAsync(created.Value.Id);
        updatedTrip!.CurrentOdometer.Should().Be(85280);
        updatedTrip.CurrentLocationName.Should().Be("Matehuala, S.L.P.");
        updatedTrip.CurrentTemperatureCelsius.Should().Be(4.8m);
    }

    [Fact]
    public async Task AddObservationAndResolve_ShouldMaintainIncidentAuditTrail()
    {
        var context = CreateInMemoryDbContext();
        var policyMock = new Mock<ITenantPolicyProvider>();
        policyMock.Setup(p => p.GetPolicy<IOperationalTripLogPolicy>(It.IsAny<int>()))
            .Returns(new DefaultOperationalTripLogPolicy());

        var service = new OperationalTrackingService(
            context,
            policyMock.Object,
            NullLogger<OperationalTrackingService>.Instance,
            new CreateTripLogValidator(),
            new AddTripCheckpointValidator(),
            new AddTripObservationValidator(),
            new RecordRouteDeviationValidator(),
            new TruncateRouteValidator(),
            new FinishRouteValidator()
        );

        var createReq = new CreateTripLogRequest(
            1, 303, "OA-2026-00303", 8, "TR-108", null, string.Empty, 60, "Carlos Mendoza",
            "Guadalajara, Jal.", "Manzanillo, Col.", "Ruta GDL-ZLO", 300.0m,
            DateTime.UtcNow, DateTime.UtcNow.AddHours(5), 210000, false, null
        );
        var created = await service.CreateTripLogAsync(createReq);

        var obsReq = new AddTripObservationRequest(
            TripLogId: created.Value!.Id,
            Category: "TRAFICO",
            Severity: "ADVERTENCIA",
            Title: "Bloqueo temporal en caseta Sayula",
            Comments: "Retraso estimado de 45 minutos por mantenimiento en carril de cobro",
            RecordedBy: "MONITOREO_GPS"
        );
        var obsResult = await service.CreateObservationAsync(obsReq);

        obsResult.IsSuccess.Should().BeTrue();
        obsResult.Value!.IsResolved.Should().BeFalse();

        var resolveResult = await service.ResolveObservationAsync(obsResult.Value.Id, "Libre paso reportado por el operador");
        resolveResult.IsSuccess.Should().BeTrue();

        var dbObs = await context.TripLogObservations.FindAsync(obsResult.Value.Id);
        dbObs!.IsResolved.Should().BeTrue();
        dbObs.ResolutionNotes.Should().Be("Libre paso reportado por el operador");
    }

    [Fact]
    public async Task RouteDeviationAndTruncate_ShouldRecordOperationalExceptions()
    {
        var context = CreateInMemoryDbContext();
        var policyMock = new Mock<ITenantPolicyProvider>();
        policyMock.Setup(p => p.GetPolicy<IOperationalTripLogPolicy>(It.IsAny<int>()))
            .Returns(new DefaultOperationalTripLogPolicy());

        var service = new OperationalTrackingService(
            context,
            policyMock.Object,
            NullLogger<OperationalTrackingService>.Instance,
            new CreateTripLogValidator(),
            new AddTripCheckpointValidator(),
            new AddTripObservationValidator(),
            new RecordRouteDeviationValidator(),
            new TruncateRouteValidator(),
            new FinishRouteValidator()
        );

        var createReq = new CreateTripLogRequest(
            1, 404, "OA-2026-00404", 9, "TR-109", 20, "REM-420", 70, "Ignacio Ruiz",
            "Puebla, Pue.", "Veracruz, Ver.", "Ruta PUE-VER", 280.0m,
            DateTime.UtcNow, DateTime.UtcNow.AddHours(4), 190000, false, null
        );
        var created = await service.CreateTripLogAsync(createReq);

        var devReq = new RecordRouteDeviationRequest(
            TripLogId: created.Value!.Id,
            OriginalRouteName: "Ruta PUE-VER por Cumbres de Maltrata",
            DeviatedRouteName: "Ruta PUE-VER vía Xalapa",
            Reason: "Cierre de autopista por deslave en cumbres",
            AdditionalDistanceKm: 45.0m,
            AdditionalTollCost: 350.0m,
            AuthorizedBy: "JEFE_TRAFICO"
        );
        var devResult = await service.CreateRouteDeviationAsync(devReq);
        devResult.IsSuccess.Should().BeTrue();

        var tripAfterDev = await context.TripLogs.FindAsync(created.Value.Id);
        tripAfterDev!.RouteDistanceKm.Should().Be(325.0m);

        var truncReq = new TruncateRouteRequest(
            TripLogId: created.Value.Id,
            ReasonCategory: "FALLA_MECANICA",
            Description: "Avería mayor en diferencial de tractocamión",
            SalvageAction: "Envío de tracto de auxilio TR-112 para rescate de remolque",
            AuthorizedBy: "GERENCIA_OPERACIONES"
        );
        var truncResult = await service.TruncateRouteAsync(truncReq);
        truncResult.IsSuccess.Should().BeTrue();

        var tripAfterTrunc = await context.TripLogs.FindAsync(created.Value.Id);
        tripAfterTrunc!.IsTruncated.Should().BeTrue();
        tripAfterTrunc.CurrentStatus.Should().Be(OperationalTripStatus.TRUNCADO);
    }

    [Fact]
    public async Task FinishRouteAsync_ShouldValidateLoadingUnloadingAndFinalOdometer()
    {
        var context = CreateInMemoryDbContext();
        var policyMock = new Mock<ITenantPolicyProvider>();
        policyMock.Setup(p => p.GetPolicy<IOperationalTripLogPolicy>(It.IsAny<int>()))
            .Returns(new DefaultOperationalTripLogPolicy());

        var service = new OperationalTrackingService(
            context,
            policyMock.Object,
            NullLogger<OperationalTrackingService>.Instance,
            new CreateTripLogValidator(),
            new AddTripCheckpointValidator(),
            new AddTripObservationValidator(),
            new RecordRouteDeviationValidator(),
            new TruncateRouteValidator(),
            new FinishRouteValidator()
        );

        var createReq = new CreateTripLogRequest(
            1, 505, "OA-2026-00505", 10, "TR-110", 25, "REM-525", 85, "Armando Solís",
            "Toluca, EdoMex", "León, Gto.", "Ruta TOL-LEO", 380.0m,
            DateTime.UtcNow, DateTime.UtcNow.AddHours(5), 310000, false, null
        );
        var created = await service.CreateTripLogAsync(createReq);

        var finishAttempt1 = await service.FinishRouteAsync(new FinishRouteRequest(created.Value!.Id, 310385, "SUPERVISOR", "Entrega"));
        finishAttempt1.IsSuccess.Should().BeFalse();
        finishAttempt1.Error.Should().Contain("Carga y Descarga");

        await service.UpdateLoadingStatusAsync(new UpdateLoadingStatusRequest(created.Value.Id, true, "PATIO_ORIGEN"));
        await service.UpdateUnloadingStatusAsync(new UpdateUnloadingStatusRequest(created.Value.Id, true, "PATIO_DESTINO"));

        var finishResult = await service.FinishRouteAsync(new FinishRouteRequest(created.Value.Id, 310390, "SUPERVISOR", "Entrega completa a satisfacción"));
        finishResult.IsSuccess.Should().BeTrue();

        var dbLog = await context.TripLogs.FindAsync(created.Value.Id);
        dbLog!.IsRouteFinished.Should().BeTrue();
        dbLog.CurrentStatus.Should().Be(OperationalTripStatus.FINALIZADO);
        dbLog.FinalOdometer.Should().Be(310390);

        var summary = await service.GetTrackingSummaryAsync(1);
        summary.IsSuccess.Should().BeTrue();
        summary.Value!.RoutesCompletedToday.Should().BeGreaterThanOrEqualTo(1);
    }
}
