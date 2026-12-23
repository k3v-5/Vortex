using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Moq;
using Vortex.Application.Features.Payroll;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01174SeveranceRayaAndObligationsTests
{
    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"SubLotD01174A_{Guid.NewGuid():N}")
            .Options);

    private static PayrollService CreatePayrollService(VortexDbContext ctx) => new(
        ctx,
        Mock.Of<ITenantPolicyProvider>(),
        Mock.Of<ITenantContext>(),
        Mock.Of<IValidator<CreatePayrollEnginePeriodRequest>>(),
        Mock.Of<IValidator<AuthorizePayrollEnginePeriodRequest>>(),
        Mock.Of<IValidator<CalculatePayrollEngineReceiptRequest>>(),
        Mock.Of<IValidator<CreatePayrollEnginePerceptionRequest>>(),
        Mock.Of<IValidator<CreatePayrollEngineDeductionRequest>>(),
        Mock.Of<IValidator<PayrollEngineGrossNetSimulationRequest>>());

    [Fact]
    public async Task L926_SeveranceRayaList_ShouldComputeTotalsAndFilterByFiscalSchemeAndRfc()
    {
        await using var ctx = CreateDbContext();
        var service = CreatePayrollService(ctx);
        var start = new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc);
        var end = new DateTime(2026, 3, 15, 0, 0, 0, DateTimeKind.Utc);

        var fiscalSave = await service.SavePayrollSeveranceRayaLineLegacyAsync(new(
            1, "FIN-101", 2, "OPERADORES", "Vortex Logistics", "Carlos Mendez", "MECA850101AB1",
            start, end, 1, 12000m, 8000m, 1400m, 600m, 500m, null, "rh"));
        fiscalSave.IsSuccess.Should().BeTrue();
        fiscalSave.Value!.TotalPerceptions.Should().Be(20000m);
        fiscalSave.Value.TotalDeductions.Should().Be(2500m);
        fiscalSave.Value.NetSettlementAmount.Should().Be(17500m);

        var nonFiscalSave = await service.SavePayrollSeveranceRayaLineLegacyAsync(new(
            1, "FIN-102", 2, "ADMINISTRACION", "Vortex Logistics", "Ana Ruiz", "RUIA900202CD2",
            start, end, 2, 5000m, 0m, 0m, 0m, 200m, null, "rh"));
        nonFiscalSave.IsSuccess.Should().BeTrue();

        var invalidRange = await service.QueryPayrollSeveranceRayaListLegacyAsync(1, end, start);
        invalidRange.IsSuccess.Should().BeFalse();
        invalidRange.ErrorCode.Should().Be("INVALID_DATE_RANGE");

        var allRows = await service.QueryPayrollSeveranceRayaListLegacyAsync(1, start, end, fiscalScheme: 3);
        allRows.IsSuccess.Should().BeTrue();
        allRows.Value!.TotalRows.Should().Be(2);
        allRows.Value.TotalPerceptionsSum.Should().Be(25000m);
        allRows.Value.NetSettlementAmountTotal.Should().Be(22300m);

        var onlyFiscal = await service.QueryPayrollSeveranceRayaListLegacyAsync(1, start, end, rfc: "MECA", fiscalScheme: 1);
        onlyFiscal.IsSuccess.Should().BeTrue();
        onlyFiscal.Value!.Items.Should().ContainSingle(x => x.PayrollNumber == "FIN-101");
    }

    [Fact]
    public async Task L927_SeveranceEmployerObligations_ShouldAggregateColumnsAndRespectFilters()
    {
        await using var ctx = CreateDbContext();
        var service = CreatePayrollService(ctx);
        var start = new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc);
        var end = new DateTime(2026, 3, 15, 0, 0, 0, DateTimeKind.Utc);

        var s1 = await service.SavePayrollSeveranceEmployerObligationLegacyAsync(new(
            1, "FIN-201", 3, "TALLER", "Vortex Logistics", "Luis Gomez", "GOLL880303EF3",
            start, end, 1, 1800m, 750m, 450m, 300m, 100m, "rh"));
        s1.IsSuccess.Should().BeTrue();
        s1.Value!.TotalEmployerObligation.Should().Be(3400m);

        var s2 = await service.SavePayrollSeveranceEmployerObligationLegacyAsync(new(
            1, "FIN-202", 3, "TALLER", "Vortex Logistics", "Pedro Diaz", "DIAP910404GH4",
            start, end, 2, 0m, 0m, 150m, 0m, 50m, "rh"));
        s2.IsSuccess.Should().BeTrue();

        var summary = await service.QueryPayrollSeveranceEmployerObligationsLegacyAsync(1, start, end, payrollCatalogId: 3, fiscalScheme: 3);
        summary.IsSuccess.Should().BeTrue();
        summary.Value!.TotalRows.Should().Be(2);
        summary.Value.ImssEmployerTotal.Should().Be(1800m);
        summary.Value.InfonavitEmployerTotal.Should().Be(750m);
        summary.Value.StatePayrollTaxTotal.Should().Be(600m);
        summary.Value.TotalEmployerObligationSum.Should().Be(3600m);

        var nonFiscalOnly = await service.QueryPayrollSeveranceEmployerObligationsLegacyAsync(1, employeeName: "Pedro", fiscalScheme: 2);
        nonFiscalOnly.IsSuccess.Should().BeTrue();
        nonFiscalOnly.Value!.Items.Should().ContainSingle(x => x.PayrollNumber == "FIN-202");
    }
}
