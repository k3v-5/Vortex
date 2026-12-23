using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace Vortex.Tests.Features;

public class ExecutiveBiTests
{
    private readonly DefaultExecutiveBiPolicy _defaultPolicy = new();
    private readonly StrictProfileExecutiveBiPolicy _specializedPolicy = new();

    private static (VortexDbContext Context, IExecutiveBiService Service, ITenantPolicyProvider PolicyProvider) CreateTestEnvironment(int companyId = 1)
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

        services.AddTransient<DefaultExecutiveBiPolicy>();
        services.AddTransient<StrictProfileExecutiveBiPolicy>();
        services.AddScoped<ITenantPolicyProvider, TenantPolicyProvider>();

        services.AddScoped<IValidator<CreateKpiTargetRequest>, CreateKpiTargetValidator>();
        services.AddScoped<IValidator<ResolveControlTowerAlertRequest>, ResolveControlTowerAlertValidator>();

        services.AddScoped<IExecutiveBiService, ExecutiveBiService>();

        var loggerMock = new Mock<ILogger<ExecutiveBiService>>();
        services.AddSingleton(loggerMock.Object);

        var provider = services.BuildServiceProvider();
        var context = provider.GetRequiredService<VortexDbContext>();
        var service = provider.GetRequiredService<IExecutiveBiService>();
        var policyProvider = provider.GetRequiredService<ITenantPolicyProvider>();

        return (context, service, policyProvider);
    }

    [Fact]
    public void MultiTenant_Policy_DefaultVsSpecialized_ShouldApplyCorrectTargets()
    {

        _defaultPolicy.TargetOtdPercentage.Should().Be(92.0m);
        _defaultPolicy.MaxEmptyKilometerPercentage.Should().Be(15.0m);
        _defaultPolicy.TargetDieselEfficiencyKmPerLiter.Should().Be(2.45m);
        _defaultPolicy.MinimumGrossMarginPercentage.Should().Be(15.0m);
        _defaultPolicy.MinimumCurrentRatio.Should().Be(1.10m);
        _defaultPolicy.HighRiskCorridorMaxSpeed.Should().Be(80.0m);

        _specializedPolicy.TargetOtdPercentage.Should().Be(98.5m);
        _specializedPolicy.MaxEmptyKilometerPercentage.Should().Be(8.0m);
        _specializedPolicy.TargetDieselEfficiencyKmPerLiter.Should().Be(2.85m);
        _specializedPolicy.MinimumGrossMarginPercentage.Should().Be(22.0m);
        _specializedPolicy.MinimumCurrentRatio.Should().Be(1.50m);
        _specializedPolicy.HighRiskCorridorMaxSpeed.Should().Be(70.0m);
    }

    [Theory]
    [InlineData("OTD_PCT", 97.0, 92.0, "OPTIMO")]
    [InlineData("OTD_PCT", 92.5, 92.0, "EN_META")]
    [InlineData("OTD_PCT", 85.0, 92.0, "ALERTA_PREVENTIVA")]
    [InlineData("OTD_PCT", 75.0, 92.0, "CRITICO")]
    [InlineData("DIESEL_KM_L", 2.60, 2.45, "OPTIMO")]
    [InlineData("DIESEL_KM_L", 2.45, 2.45, "EN_META")]
    [InlineData("DIESEL_KM_L", 2.25, 2.45, "ALERTA_PREVENTIVA")]
    [InlineData("DIESEL_KM_L", 2.00, 2.45, "CRITICO")]
    public void DefaultPolicy_EvaluateKpiHealth_HigherIsBetter_ShouldCategorizeCorrectly(
        string kpiCode, decimal actual, decimal target, string expectedStatus)
    {
        var status = _defaultPolicy.EvaluateKpiHealth(kpiCode, actual, target);
        status.Should().Be(expectedStatus);
    }

    [Theory]
    [InlineData("EMPTY_KM_PCT", 10.0, 15.0, "OPTIMO")]
    [InlineData("EMPTY_KM_PCT", 14.5, 15.0, "EN_META")]
    [InlineData("EMPTY_KM_PCT", 16.5, 15.0, "ALERTA_PREVENTIVA")]
    [InlineData("EMPTY_KM_PCT", 20.0, 15.0, "CRITICO")]
    public void DefaultPolicy_EvaluateKpiHealth_LowerIsBetter_ShouldCategorizeCorrectly(
        string kpiCode, decimal actual, decimal target, string expectedStatus)
    {
        var status = _defaultPolicy.EvaluateKpiHealth(kpiCode, actual, target);
        status.Should().Be(expectedStatus);
    }

    [Fact]
    public void StrictProfilePolicy_EvaluateKpiHealth_ZeroTolerance_ShouldBeStricter()
    {

        var status = _specializedPolicy.EvaluateKpiHealth("OTD_PCT", 92.0m, 98.5m);
        status.Should().Be("CRITICO");

        var onTarget = _specializedPolicy.EvaluateKpiHealth("OTD_PCT", 98.5m, 98.5m);
        onTarget.Should().Be("EN_META");
    }

    [Fact]
    public void ControlTowerAlert_EvaluateSeverity_ShouldApplyTenancyRiskRules()
    {

        _defaultPolicy.EvaluateControlTowerAlertSeverity("SEGURIDAD", "JAMMER_GPS", 0).Should().Be("CRITICA");
        _defaultPolicy.EvaluateControlTowerAlertSeverity("TRAFICO", "DEMORA_OTD", 0).Should().Be("INFORMATIVA");
        _defaultPolicy.EvaluateControlTowerAlertSeverity("SEGURIDAD", "EXCESO_VELOCIDAD", 85.0m).Should().Be("ADVERTENCIA");

        _specializedPolicy.EvaluateControlTowerAlertSeverity("SEGURIDAD", "DESVIO_RUTA", 0).Should().Be("CRITICA");
        _specializedPolicy.EvaluateControlTowerAlertSeverity("SEGURIDAD", "PANICO", 0).Should().Be("CRITICA");
        _specializedPolicy.EvaluateControlTowerAlertSeverity("SEGURIDAD", "EXCESO_VELOCIDAD", 75.0m).Should().Be("CRITICA");
    }

    [Fact]
    public void FinancialHealth_Ratios_ShouldCalculateCorrectly()
    {
        decimal curAssets = 24600000m;
        decimal curLiab = 18900000m;
        decimal inv = 2400000m;
        decimal totAssets = 58000000m;
        decimal totLiab = 31000000m;
        decimal netInc = 2150000m;
        decimal rev = 19400000m;

        var curRatio = Math.Round(curAssets / curLiab, 2);
        var quickRatio = Math.Round((curAssets - inv) / curLiab, 2);
        var solvencyRatio = Math.Round(totLiab / totAssets, 2);
        var netMargin = Math.Round((netInc / rev) * 100m, 2);
        var workingCapital = curAssets - curLiab;

        curRatio.Should().Be(1.30m);
        quickRatio.Should().Be(1.17m);
        solvencyRatio.Should().Be(0.53m);
        netMargin.Should().Be(11.08m);
        workingCapital.Should().Be(5700000m);
    }

    [Fact]
    public async Task Validation_CreateKpiTarget_ShouldFailWhenTargetNegativeOrEmptyCode()
    {
        var validator = new CreateKpiTargetValidator();

        var invalidReq = new CreateKpiTargetRequest(
            KpiCode: "",
            KpiName: "Test KPI",
            Category: "INVALID_CAT",
            FiscalYear: 2010, 
            FiscalMonth: 15, 
            TargetValue: -5.0m, 
            WarningThreshold: 0,
            CriticalThreshold: 0,
            UnitOfMeasure: "",
            NaturalDays: 0,
            BusinessDays: 0,
            BaseLocationId: null,
            Notes: ""
        );

        var result = await validator.ValidateAsync(invalidReq);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "KpiCode");
        result.Errors.Should().Contain(e => e.PropertyName == "Category");
        result.Errors.Should().Contain(e => e.PropertyName == "FiscalYear");
        result.Errors.Should().Contain(e => e.PropertyName == "FiscalMonth");
        result.Errors.Should().Contain(e => e.PropertyName == "TargetValue");
    }

    [Fact]
    public async Task Validation_ResolveControlTowerAlert_ShouldFailWhenNotesOrActionEmpty()
    {
        var validator = new ResolveControlTowerAlertValidator();
        var invalidReq = new ResolveControlTowerAlertRequest(
            AlertId: 0,
            ActionTaken: "",
            ResolutionNotes: ""
        );

        var result = await validator.ValidateAsync(invalidReq);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "AlertId");
        result.Errors.Should().Contain(e => e.PropertyName == "ActionTaken");
        result.Errors.Should().Contain(e => e.PropertyName == "ResolutionNotes");
    }

    [Fact]
    public async Task Service_CreateKpiTarget_ShouldPersistAndReturnDto()
    {
        var (context, service, _) = CreateTestEnvironment(1);

        var request = new CreateKpiTargetRequest(
            KpiCode: "OTD_TEST",
            KpiName: "Cumplimiento de Citas Test",
            Category: "OPERACIONAL",
            FiscalYear: 2026,
            FiscalMonth: 2,
            TargetValue: 95.00m,
            WarningThreshold: 90.00m,
            CriticalThreshold: 85.00m,
            UnitOfMeasure: "%",
            NaturalDays: 28,
            BusinessDays: 20,
            BaseLocationId: 1,
            Notes: "Prueba unitaria de meta"
        );

        var result = await service.CreateKpiTargetAsync(1, request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.KpiCode.Should().Be("OTD_TEST");
        result.Value.TargetValue.Should().Be(95.00m);

        var inDb = await context.ExecutiveKpiTargets.FirstOrDefaultAsync(t => t.KpiCode == "OTD_TEST");
        inDb.Should().NotBeNull();
        inDb!.CompanyId.Should().Be(1);
    }

    [Fact]
    public async Task Service_ResolveControlTowerAlert_ShouldMarkResolvedAndAuditUser()
    {
        var (context, service, _) = CreateTestEnvironment(1);

        var alert = new ControlTowerAlert
        {
            Id = 1,
            CompanyId = 1,
            AlertCode = "ALERTA_TEST",
            Title = "Alerta de prueba",
            Description = "Descripción de alerta",
            Category = "SEGURIDAD",
            Severity = "CRITICA",
            TriggeredAtUtc = DateTime.UtcNow,
            IsResolved = false
        };
        context.ControlTowerAlerts.Add(alert);
        await context.SaveChangesAsync();

        var request = new ResolveControlTowerAlertRequest(
            AlertId: 1,
            ActionTaken: "Corte de ignición verificado y unidad recuperada.",
            ResolutionNotes: "Dictamen de seguridad favorable."
        );

        var result = await service.ResolveControlTowerAlertAsync(1, request, "AUDITOR_SEGURIDAD");

        result.IsSuccess.Should().BeTrue();
        result.Value!.IsResolved.Should().BeTrue();
        result.Value.ResolvedBy.Should().Be("AUDITOR_SEGURIDAD");
        result.Value.ActionTaken.Should().Be("Corte de ignición verificado y unidad recuperada.");

        var updated = await context.ControlTowerAlerts.FindAsync(1);
        updated!.IsResolved.Should().BeTrue();
        updated.ResolvedAtUtc.Should().NotBeNull();
    }

    [Fact]
    public async Task Service_GetExecutiveSummary_ShouldReturnCompleteKpisAndFleetData()
    {
        var (context, service, _) = CreateTestEnvironment(1);

        context.Units.AddRange(
            new Unit(1, "TR-01", "12345678901234567", "PL-01", "KENWORTH", 2024, "TRACTOCAMION", 1) { Status = "EN_RUTA" },
            new Unit(2, "TR-02", "12345678901234568", "PL-02", "KENWORTH", 2024, "TRACTOCAMION", 1) { Status = "EN_RUTA" },
            new Unit(3, "TR-03", "12345678901234569", "PL-03", "FREIGHTLINER", 2023, "TRACTOCAMION", 1) { Status = "DISPONIBLE" }
        );

        context.ControlTowerAlerts.Add(new ControlTowerAlert
        {
            Id = 10,
            CompanyId = 1,
            AlertCode = "JAMMER_TEST",
            Title = "Jammer detectado",
            Description = "Prueba",
            Category = "SEGURIDAD",
            Severity = "CRITICA",
            TriggeredAtUtc = DateTime.UtcNow,
            IsResolved = false
        });

        await context.SaveChangesAsync();

        var result = await service.GetExecutiveSummaryAsync(1);

        result.IsSuccess.Should().BeTrue();
        var summary = result.Value!;
        summary.CompanyId.Should().Be(1);
        summary.TargetOtd.Should().Be(92.0m);
        summary.FleetUtilization.TotalUnits.Should().Be(3);
        summary.FleetUtilization.InTrip.Should().Be(2);
        summary.FleetUtilization.Available.Should().Be(1);
        summary.FleetUtilization.UtilizationPercentage.Should().Be(66.67m);
        summary.ActiveAlerts.Should().HaveCount(1);
        summary.FinancialHealth.Should().NotBeNull();
    }

    [Fact]
    public async Task MultiTenant_DataIsolation_ControlTowerAlerts_ShouldFilterByCompany()
    {
        var (context, serviceC1, _) = CreateTestEnvironment(1);

        context.ControlTowerAlerts.AddRange(
            new ControlTowerAlert { Id = 101, CompanyId = 1, AlertCode = "A1", Title = "Alerta C1", Description = "D1", Severity = "ADVERTENCIA", IsResolved = false },
            new ControlTowerAlert { Id = 102, CompanyId = 2, AlertCode = "A2", Title = "Alerta C2", Description = "D2", Severity = "CRITICA", IsResolved = false }
        );
        await context.SaveChangesAsync();

        var c1Alerts = await serviceC1.GetControlTowerAlertsAsync(1, onlyActive: true);
        c1Alerts.IsSuccess.Should().BeTrue();
        const int expectedCo1 = 1;
        const int otherCo2 = 2;
        c1Alerts.Value.Should().ContainSingle(a => a.CompanyId == expectedCo1 && a.AlertCode == "A1");
        c1Alerts.Value.Should().NotContain(a => a.CompanyId == otherCo2);
    }
}
