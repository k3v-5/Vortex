using Vortex.Application.Features.Telemetry.DTOs;
using Vortex.Application.Features.Telemetry.Services;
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

public class TelemetryAndGeofencingTests
{
    private readonly DefaultTelemetryMonitoringPolicy _defaultPolicy = new();
    private readonly StrictProfileTelemetryMonitoringPolicy _vortexPolicy = new();

    private static (VortexDbContext Context, ITelemetryService Service, ITenantPolicyProvider Provider) CreateTestEnvironment(int companyId = 1)
    {
        var services = new ServiceCollection();
        var dbName = Guid.NewGuid().ToString();
        services.AddDbContext<VortexDbContext>(options =>
            options.UseInMemoryDatabase(dbName));

        services.AddScoped<ITenantContext>(_ =>
        {
            var tc = new TenantContext();
            tc.SetTenant(companyId);
            return tc;
        });
        services.AddTransient<DefaultTelemetryMonitoringPolicy>();
        services.AddTransient<StrictProfileTelemetryMonitoringPolicy>();
        services.AddScoped<ITenantPolicyProvider, TenantPolicyProvider>();
        services.AddScoped<ITelemetryService, TelemetryService>();

        var provider = Vortex.Tests.Helpers.TenantTestRuleHelper.AddStrictProfileCache(services, 2).BuildServiceProvider();
        var context = provider.GetRequiredService<VortexDbContext>();
        var service = provider.GetRequiredService<ITelemetryService>();
        var policyProvider = provider.GetRequiredService<ITenantPolicyProvider>();

        return (context, service, policyProvider);
    }

    [Fact]
    public void EvaluateSpeedLimit_DefaultPolicy_AllowsHighwayUnder95KmH()
    {

        var result = _defaultPolicy.EvaluateSpeedLimit(90.0, null);

        result.IsExceeded.Should().BeFalse();
        result.MaxAllowedSpeedKmH.Should().Be(95.0);
        result.Severity.Should().Be("INFO");
    }

    [Fact]
    public void EvaluateSpeedLimit_DefaultPolicy_GeneratesWarningWhenOver95KmH()
    {

        var result = _defaultPolicy.EvaluateSpeedLimit(98.5, null);

        result.IsExceeded.Should().BeTrue();
        result.Severity.Should().Be("ADVERTENCIA");
        result.Message.Should().Contain("Exceso de velocidad");
    }

    [Fact]
    public void EvaluateSpeedLimit_DefaultPolicy_GeneratesCriticalWhenOver110KmH()
    {

        var result = _defaultPolicy.EvaluateSpeedLimit(112.0, null);

        result.IsExceeded.Should().BeTrue();
        result.Severity.Should().Be("CRITICA");
    }

    [Fact]
    public void EvaluateSpeedLimit_VortexPolicy_StrictGreenFleetLimit85KmH()
    {

        var result = _vortexPolicy.EvaluateSpeedLimit(88.0, null);

        result.IsExceeded.Should().BeTrue();
        result.MaxAllowedSpeedKmH.Should().Be(85.0);
        result.Message.Should().Contain("Política Vortex");
    }

    [Fact]
    public void EvaluatePositionAlerts_PanicButtonPressed_GeneratesCriticalPanicAlert()
    {

        var fix = new VehiclePositionFix(1, 1, 1, "TR-101", "IMEI-001", 25.6866, -100.3161, 65.0)
        {
            PanicButtonPressed = true,
            LocationDescription = "Autopista Monterrey - Saltillo Km 22"
        };

        var alerts = _defaultPolicy.EvaluatePositionAlerts(fix, null, Array.Empty<Geofence>());

        alerts.Should().ContainSingle(a => a.AlertType == "BOTON_PANICO");
        var panicAlert = alerts.First(a => a.AlertType == "BOTON_PANICO");
        panicAlert.Severity.Should().Be("CRITICA");
        panicAlert.Message.Should().Contain("Botón de pánico activado");
    }

    [Fact]
    public void EvaluatePositionAlerts_DefaultPolicy_DetectsGeofenceEntry()
    {

        var geo = new Geofence(1, 1, "GEO-MTY", "Patio Monterrey", 25.6866, -100.3161, 600.0, "PATIO_PROPIO", 20.0);

        var fix = new VehiclePositionFix(1, 1, 1, "TR-101", "IMEI-001", 25.6866, -100.3161, 15.0);

        var alerts = _defaultPolicy.EvaluatePositionAlerts(fix, null, new[] { geo });

        alerts.Should().ContainSingle(a => a.AlertType == "ENTRADA_GEOCERCA");
        var entryAlert = alerts.First();
        entryAlert.GeofenceId.Should().Be(1);
        entryAlert.GeofenceName.Should().Be("Patio Monterrey");
    }

    [Fact]
    public void EvaluatePositionAlerts_VortexPolicy_GeneratesCriticalOnRiskZoneEntry()
    {

        var geoRisk = new Geofence(2, 2, "GEO-RISK", "Libramiento Celaya", 20.5280, -100.8140, 1000.0, "ZONA_RIESGO", 80.0);

        var fix = new VehiclePositionFix(2, 2, 4, "TR-201", "IMEI-201", 20.5280, -100.8140, 75.0);

        var alerts = _vortexPolicy.EvaluatePositionAlerts(fix, null, new[] { geoRisk });

        alerts.Should().Contain(a => a.AlertType == "ZONA_RIESGO_DETECTADA");
        var riskAlert = alerts.First(a => a.AlertType == "ZONA_RIESGO_DETECTADA");
        riskAlert.Severity.Should().Be("CRITICA");
        riskAlert.Message.Should().Contain("zona de riesgo delictivo");
    }

    [Fact]
    public void EvaluatePositionAlerts_BatteryVoltage_TriggersLowBatteryAlert()
    {
        var fix = new VehiclePositionFix(1, 1, 1, "TR-101", "IMEI-001", 25.6866, -100.3161, 0.0);
        var engine = new VehicleEngineTelemetry(1, 1, 120000, 80, batteryVoltage: 11.1); 

        var alerts = _defaultPolicy.EvaluatePositionAlerts(fix, engine, Array.Empty<Geofence>());

        alerts.Should().ContainSingle(a => a.AlertType == "BATERIA_BAJA");
        var batteryAlert = alerts.First();
        batteryAlert.Severity.Should().Be("ADVERTENCIA");
        batteryAlert.Message.Should().Contain("Voltaje de batería bajo");
    }

    [Fact]
    public async Task TelemetryService_RecordPositionFix_PersistsAndEvaluatesAlerts()
    {

        var (context, service, _) = CreateTestEnvironment(companyId: 1);

        var geo = new Geofence(1, 1, "GEO-MTY", "Patio Monterrey", 25.6866, -100.3161, 500.0, "PATIO_PROPIO", 20.0);
        context.Geofences.Add(geo);
        await context.SaveChangesAsync();

        var request = new RecordPositionFixRequest(
            UnitId: 1,
            UnitEconomicNumber: "TR-101",
            DeviceId: "IMEI-8670001",
            ProviderName: "SAMSARA",
            Latitude: 25.6866,
            Longitude: -100.3161,
            SpeedKmH: 35.0, 
            HeadingDegrees: 90.0,
            LocationDescription: "Ingresando a Patio Monterrey",
            IsIgnitionOn: true,
            PanicButtonPressed: false,
            OdometerKm: 154200.0,
            FuelLevelPercent: 78.0,
            EngineRpm: 1250,
            CoolantTemperatureCelsius: 85.0,
            BatteryVoltage: 12.6);

        var result = await service.CreatePositionFixAsync(companyId: 1, request);

        result.IsSuccess.Should().BeTrue();
        result.Value.UnitEconomicNumber.Should().Be("TR-101");
        result.Value.EngineMetrics.Should().NotBeNull();
        result.Value.EngineMetrics!.OdometerKm.Should().Be(154200.0);

        var savedFix = await context.VehiclePositionFixes
            .Include(f => f.EngineMetrics)
            .Include(f => f.Alerts)
            .FirstOrDefaultAsync(f => f.UnitId == 1);

        savedFix.Should().NotBeNull();
        savedFix!.Alerts.Should().Contain(a => a.AlertType == "EXCESO_VELOCIDAD");
        savedFix.Alerts.Should().Contain(a => a.AlertType == "ENTRADA_GEOCERCA");
    }

    [Fact]
    public async Task TelemetryService_GetFleetLiveSummary_ReturnsAggregatedMetrics()
    {

        var (context, service, _) = CreateTestEnvironment(companyId: 1);

        var fix1 = new VehiclePositionFix(1, 1, 1, "TR-101", "IMEI-1", 25.68, -100.31, 0.0); 
        var fix2 = new VehiclePositionFix(2, 1, 2, "TR-102", "IMEI-2", 25.40, -100.90, 85.0); 
        var alert = new TelemetryAlertEvent(1, 1, 1, "TR-101", "BOTON_PANICO", "CRITICA", "Alerta pánico", 25.68, -100.31, 0.0);

        context.VehiclePositionFixes.AddRange(fix1, fix2);
        context.TelemetryAlertEvents.Add(alert);
        await context.SaveChangesAsync();

        var result = await service.GetFleetLiveSummaryAsync(companyId: 1);

        result.IsSuccess.Should().BeTrue();
        result.Value.TotalUnitsTracked.Should().Be(2);
        result.Value.UnitsInMotion.Should().Be(1);
        result.Value.UnitsStopped.Should().Be(1);
        result.Value.ActivePanicAlerts.Should().Be(1);
    }

    [Fact]
    public async Task TelemetryService_AcknowledgeAlert_UpdatesStatus()
    {

        var (context, service, _) = CreateTestEnvironment(companyId: 1);
        var alert = new TelemetryAlertEvent(1, 1, 1, "TR-101", "EXCESO_VELOCIDAD", "ADVERTENCIA", "Exceso 105 km/h", 25.68, -100.31, 105.0);
        context.TelemetryAlertEvents.Add(alert);
        await context.SaveChangesAsync();

        var request = new AcknowledgeAlertRequest(1, "Operador_Monitoreo_01");

        var result = await service.AcknowledgeAlertAsync(companyId: 1, request);

        result.IsSuccess.Should().BeTrue();
        var updated = await context.TelemetryAlertEvents.FindAsync(1);
        updated!.IsAcknowledged.Should().BeTrue();
        updated.AcknowledgedBy.Should().Be("Operador_Monitoreo_01");
        updated.AcknowledgedAtUtc.Should().NotBeNull();
    }

    [Fact]
    public void TenantPolicyProvider_ResolvesCorrectTelemetryPolicyPerCompany()
    {
        var (_, _, provider) = CreateTestEnvironment();

        var policyComp1 = provider.GetPolicy<ITelemetryMonitoringPolicy>(1);
        var policyComp2 = provider.GetPolicy<ITelemetryMonitoringPolicy>(2);

        policyComp1.Should().BeOfType<DefaultTelemetryMonitoringPolicy>();
        policyComp2.Should().BeOfType<StrictProfileTelemetryMonitoringPolicy>();
    }
}
