using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Features.Treasury.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.PacEmulator.Contracts;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01178CxpInstallmentsAndReportTests
{
    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"SubLotD01178B_{Guid.NewGuid():N}")
            .Options);

    private static TreasuryService CreateTreasuryService(VortexDbContext ctx) => new(
        ctx,
        Mock.Of<ITenantPolicyProvider>(),
        Mock.Of<ITenantContext>(),
        Mock.Of<IPacTimbradoService>(),
        NullLogger<TreasuryService>.Instance,
        Mock.Of<IValidator<CreateBankAccountRequest>>(),
        Mock.Of<IValidator<CreateBankMovementRequest>>(),
        Mock.Of<IValidator<ReconcileBankMovementRequest>>(),
        Mock.Of<IValidator<CreatePaymentComplementRequest>>());

    [Fact]
    public async Task L953_CxpInstallments_ShouldSplitAutoInstallmentsValidateClosedPeriodAndDelete()
    {
        await using var ctx = CreateDbContext();
        var treasury = CreateTreasuryService(ctx);
        var openDate = new DateTime(2026, 11, 15, 0, 0, 0, DateTimeKind.Utc);
        var closedDate = new DateTime(2026, 10, 15, 0, 0, 0, DateTimeKind.Utc);

        ctx.ErpAccountingPeriods.Add(new ErpAccountingPeriod
        {
            CompanyId = 1,
            FiscalYear = 2026,
            PeriodMonth = 10,
            PeriodName = "OCT-2026",
            StartDateUtc = new DateTime(2026, 10, 1, 0, 0, 0, DateTimeKind.Utc),
            EndDateUtc = new DateTime(2026, 10, 31, 0, 0, 0, DateTimeKind.Utc),
            IsClosed = true
        });
        await ctx.SaveChangesAsync();

        var invalidAuto = await treasury.SaveCxpInstallmentLegacyAsync(new(
            null, 1, 5501, 3000m, openDate, 101, "2101-01", 201, "1102-01", IsAutomaticInstallments: true, NumberOfInstallments: 0, User: "cxp"));
        invalidAuto.IsSuccess.Should().BeFalse();
        invalidAuto.ErrorCode.Should().Be("INVALID_INSTALLMENT_COUNT");

        var createdAuto = await treasury.SaveCxpInstallmentLegacyAsync(new(
            null, 1, 5501, 1000m, openDate, 101, "2101-01", 201, "1102-01", IsAutomaticInstallments: true, NumberOfInstallments: 3, User: "cxp"));
        createdAuto.IsSuccess.Should().BeTrue();
        createdAuto.Value!.Should().HaveCount(3);
        createdAuto.Value.Should().OnlyContain(x => x.ShowGeneratePolicyButton && !x.ShowPolicyPdfLink);

        decimal sum = 0m;
        foreach (var item in createdAuto.Value)
            sum += item.DeferredAmount;
        sum.Should().Be(1000m);

        var genPolicy = await treasury.GenerateCxpInstallmentPolicyLegacyAsync(1, createdAuto.Value[0].Id, "contador");
        genPolicy.IsSuccess.Should().BeTrue();
        genPolicy.Value!.AccountingPolicyId.Should().BeGreaterThan(10000);
        genPolicy.Value.ShowGeneratePolicyButton.Should().BeFalse();
        genPolicy.Value.ShowPolicyPdfLink.Should().BeTrue();

        var closedEdit = await treasury.SaveCxpInstallmentLegacyAsync(new(
            createdAuto.Value[1].Id, 1, 5501, 400m, closedDate, 101, "2101-01", 201, "1102-01", User: "cxp"));
        closedEdit.IsSuccess.Should().BeFalse();
        closedEdit.ErrorCode.Should().Be("CLOSED_ACCOUNTING_PERIOD");

        var emptyDel = await treasury.DeleteCxpInstallmentsLegacyAsync(new(1, 5501, new(), "cxp"));
        emptyDel.ErrorCode.Should().Be("EMPTY_DELETE_SELECTION");

        var del = await treasury.DeleteCxpInstallmentsLegacyAsync(new(1, 5501, new() { createdAuto.Value[2].Id }, "cxp"));
        del.IsSuccess.Should().BeTrue();
        del.Value.Should().Be(1);
    }

    [Fact]
    public async Task L955_PurchaseOrderLineReport_ShouldFilterDefault30DayWindowSumFooterAndRejectEmptyExport()
    {
        await using var ctx = CreateDbContext();
        var gov = new CorporateGovernanceService(
            ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(), NullLogger<CorporateGovernanceService>.Instance);
        var today = DateTime.UtcNow.Date;

        await gov.SavePurchaseOrderLineReportLegacyAsync(new(
            1, 801, today.AddDays(-5), "Proveedora Industrial", "Filtro Aceite HD", "FLT-100", "PZA", 4m, 250m, 1000m, "FAC-A1", "ENT-A1", "comp"));
        await gov.SavePurchaseOrderLineReportLegacyAsync(new(
            1, 802, today.AddDays(-10), "Llantas del Norte", "Llanta 295/75R22.5", "LLT-295", "PZA", 2m, 5500m, 11000m, "FAC-B1", "ENT-B1", "comp"));
        await gov.SavePurchaseOrderLineReportLegacyAsync(new(
            1, 803, today.AddDays(-45), "Proveedora Industrial", "Filtro Antiguo", "FLT-090", "PZA", 10m, 100m, 1000m, "FAC-C1", "ENT-C1", "comp"));

        var defaultReport = await gov.QueryPurchaseOrderLineReportLegacyAsync(1);
        defaultReport.IsSuccess.Should().BeTrue();
        defaultReport.Value!.RowCount.Should().Be(2);
        defaultReport.Value.TotalQuantity.Should().Be(6m);
        defaultReport.Value.SumUnitPrices.Should().Be(5750m);
        defaultReport.Value.TotalAmount.Should().Be(12000m);

        var filtered = await gov.QueryPurchaseOrderLineReportLegacyAsync(1, productCode: "LLT-295");
        filtered.Value!.Items.Should().ContainSingle(x => x.OrderNumber == 802);

        var emptyExport = await gov.ExportPurchaseOrderLineReportLegacyAsync(1, productCode: "INEXISTENTE");
        emptyExport.IsSuccess.Should().BeFalse();
        emptyExport.ErrorCode.Should().Be("NO_ROWS_TO_EXPORT");

        var okExport = await gov.ExportPurchaseOrderLineReportLegacyAsync(1, supplierName: "Llantas");
        okExport.IsSuccess.Should().BeTrue();
        okExport.Value!.Should().ContainSingle(x => x.OrderNumber == 802);
    }
}
