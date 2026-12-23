using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Payroll;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01160DynamicChartsAndExecutiveKpisTests
{
    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"D01160_ChartsKpi_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L845_DynamicReportCharts_ShouldParseSeparatorAndPersistChartConfig()
    {
        CorporateGovernanceService.ExtractDynamicChartNumericValue("<b>Total</b>||<span>1450.75</span>")
            .Should().Be(1450.75m);
        CorporateGovernanceService.ExtractDynamicChartNumericValue("SinSeparador")
            .Should().Be(0m);

        await using var db = CreateDbContext();
        var tenantCtx = new Mock<ITenantContext>();
        tenantCtx.Setup(t => t.CurrentCompanyId).Returns(1);
        var svc = new CorporateGovernanceService(
            db, Mock.Of<ITenantPolicyProvider>(), tenantCtx.Object, NullLogger<CorporateGovernanceService>.Instance);

        var saved = await svc.SaveDynamicReportChartConfigLegacyAsync(new SaveDynamicReportChartConfigLegacyRequest(
            0, 1, 42, "Ventas Mensuales", "BAR", "2D", "Mes", "Importe", "[{\"Mes\":\"Nov\",\"Importe\":1450.75}]", 7, "admin"));
        saved.IsSuccess.Should().BeTrue();
        saved.Value!.ChartType.Should().Be("BAR");

        var list = await svc.ListDynamicReportChartConfigsLegacyAsync(1, 42);
        list.Value.Should().ContainSingle(x => x.Id == saved.Value.Id);

        var deleted = await svc.DeleteDynamicReportChartConfigLegacyAsync(1, saved.Value.Id, 7);
        deleted.IsSuccess.Should().BeTrue();
        (await svc.ListDynamicReportChartConfigsLegacyAsync(1, 42)).Value.Should().BeEmpty();
    }

    [Fact]
    public async Task L846_And_L847_ExecutiveKpisAndUserAssignments_ShouldFilterByUserAuthorization()
    {
        await using var db = CreateDbContext();
        var tenantCtx = new Mock<ITenantContext>();
        tenantCtx.Setup(t => t.CurrentCompanyId).Returns(1);

        var biSvc = new ExecutiveBiService(
            db,
            Mock.Of<ITenantPolicyProvider>(),
            Mock.Of<IValidator<CreateKpiTargetRequest>>(),
            Mock.Of<IValidator<ResolveControlTowerAlertRequest>>(),
            NullLogger<ExecutiveBiService>.Instance);

        var payrollSvc = new PayrollService(
            db, Mock.Of<ITenantPolicyProvider>(), tenantCtx.Object,
            Mock.Of<IValidator<CreatePayrollEnginePeriodRequest>>(),
            Mock.Of<IValidator<AuthorizePayrollEnginePeriodRequest>>(),
            Mock.Of<IValidator<CalculatePayrollEngineReceiptRequest>>(),
            Mock.Of<IValidator<CreatePayrollEnginePerceptionRequest>>(),
            Mock.Of<IValidator<CreatePayrollEngineDeductionRequest>>(),
            Mock.Of<IValidator<PayrollEngineGrossNetSimulationRequest>>());

        await biSvc.UpsertExecutiveKpiChartSeriesLegacyAsync(new UpsertExecutiveKpiChartSeriesLegacyRequest(
            0, 1, "stp_GraficasKPI_rentabilidadHistorico_v1", "Rentabilidad Histórica", "Nov", "Margen", 250000m, "MXN", "2026-11", 1));
        await biSvc.UpsertExecutiveKpiChartSeriesLegacyAsync(new UpsertExecutiveKpiChartSeriesLegacyRequest(
            0, 1, "stp_GraficasKPI_antiguedadSaldos_v1", "Antigüedad de Saldos", "0-30d", "Cartera", 90000m, "MXN", "2026-11", 1));

        var assignedCount = await payrollSvc.AssignKpiChartsToUserLegacyAsync(new AssignKpiChartsToUserLegacyRequest(
            1, 88, "J.LOPEZ", "DIRECCION",
            [new UserKpiChartCatalogItemLegacyDto(1, "stp_GraficasKPI_rentabilidadHistorico_v1", "Rentabilidad Histórica")], "admin"));
        assignedCount.IsSuccess.Should().BeTrue();
        assignedCount.Value.Should().Be(1);

        var bundlesForUser = await biSvc.QueryExecutiveKpiChartBundlesLegacyAsync(1, filterByUserId: 88);
        bundlesForUser.Value.Should().ContainSingle(b => b.StoredProcedureKey == "stp_GraficasKPI_rentabilidadHistorico_v1");

        var matrix = await payrollSvc.GetUserKpiChartAssignmentsLegacyAsync(1, 88);
        matrix.Value!.Assigned.Should().ContainSingle(c => c.KpiChartId == 1);
        matrix.Value.Universe.Should().HaveCount(5);

        var unassigned = await payrollSvc.UnassignKpiChartsFromUserLegacyAsync(
            new UnassignKpiChartsFromUserLegacyRequest(1, 88, [1], "admin"));
        unassigned.Value.Should().Be(1);
    }
}
