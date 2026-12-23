using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01185PricingAndVendorProcessTests
{
    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"SubLotD01185_{Guid.NewGuid():N}")
            .Options);

    private static CommercialAgreementsPricingService CreatePricingService(VortexDbContext ctx) => new(
        ctx, Mock.Of<ITenantPolicyProvider>(), NullLogger<CommercialAgreementsPricingService>.Instance);

    private static VendorInvoicingService CreateVendorInvoicingService(VortexDbContext ctx)
    {
        var tenant = new Mock<ITenantContext>();
        tenant.Setup(t => t.CurrentCompanyId).Returns(1);
        return new(ctx, Mock.Of<ITenantPolicyProvider>(), tenant.Object, NullLogger<VendorInvoicingService>.Instance);
    }

    [Fact]
    public async Task L993_L995_ParameterValuesAndTariffPerKm_ShouldEnforcePositiveValueDuplicatesAndCrud()
    {
        const int companyId = 1;
        await using var ctx = CreateDbContext();
        var svc = CreatePricingService(ctx);

        // Ensure default parameters seeded via L993 list
        await svc.ListPricingSystemParameterValuesLegacyAsync(companyId);
        var sysParam = await ctx.PricingSystemParameterExtendedRecords.FirstAsync(p => p.CompanyId == companyId && p.Code == "KMS_RUTA");

        var zeroVal = await svc.SavePricingSystemParameterValueLegacyAsync(new(0, companyId, sysParam.Id, DateTime.UtcNow.Date, 0m, "REF", "pricing"));
        zeroVal.ErrorCode.Should().Be("INVALID_VALUE");

        var savedVal = await svc.SavePricingSystemParameterValueLegacyAsync(new(0, companyId, sysParam.Id, DateTime.UtcNow.Date, 24.75m, "Tarifa Base", "pricing"));
        savedVal.IsSuccess.Should().BeTrue();
        (await svc.GetPricingSystemParameterValueHistoryLegacyAsync(companyId, sysParam.Id)).Value!.Should().ContainSingle(v => v.Value == 24.75m);

        // L995 Tariff per KM
        var catalogs = await svc.GetPricingTariffPerKmCatalogsLegacyAsync(companyId);
        catalogs.Value!.TripTypes.Should().NotBeEmpty();

        var tariff = await svc.SavePricingTariffPerKmLegacyAsync(new(0, companyId, 2, "Foráneo", 1, "Carga General", 1, "Sencillo", 32.50m, 4.25m, 1500m, 12m, "pricing"));
        tariff.IsSuccess.Should().BeTrue();

        var dup = await svc.SavePricingTariffPerKmLegacyAsync(new(0, companyId, 2, "Foráneo", 1, "Carga General", 1, "Sencillo", 33m, 4m, 0m, 0m, "pricing"));
        dup.ErrorCode.Should().Be("DUPLICATE_TARIFF");

        var deleted = await svc.DeletePricingTariffPerKmLegacyAsync(companyId, tariff.Value!.Id, "pricing");
        deleted.IsSuccess.Should().BeTrue();
        (await svc.ListPricingTariffsPerKmLegacyAsync(companyId)).Value!.Should().BeEmpty();
    }

    [Fact]
    public async Task L997_ProcessVendorInvoicesBatch_ShouldCreateCxpConcept2AndApplyAccountingPolicy()
    {
        const int companyId = 1;
        await using var ctx = CreateDbContext();
        var svc = CreateVendorInvoicingService(ctx);
        var today = DateTime.UtcNow.Date;

        var invValid = new VendorTaxInvoice
        {
            CompanyId = companyId, VendorId = 21, VendorRfc = "PROV010101AAA", VendorLegalName = "Llantas Norte",
            InternalFolio = "INT-1", Series = "F", InvoiceFolio = "991", FiscalUuid = Guid.NewGuid().ToString(),
            IssuedAtUtc = today, SubtotalAmount = 10000m, IvaAmount = 1600m, TotalAmount = 11600m,
            ApprovalStatus = VendorInvoiceApprovalStatus.Aprobada, CreatedBy = "seed"
        };
        var invNoVendor = new VendorTaxInvoice
        {
            CompanyId = companyId, VendorId = 0, VendorRfc = string.Empty, VendorLegalName = string.Empty,
            InternalFolio = "INT-2", Series = "F", InvoiceFolio = "992", FiscalUuid = Guid.NewGuid().ToString(),
            IssuedAtUtc = today, SubtotalAmount = 500m, IvaAmount = 80m, TotalAmount = 580m,
            ApprovalStatus = VendorInvoiceApprovalStatus.Aprobada, CreatedBy = "seed"
        };
        ctx.VendorTaxInvoices.AddRange(invValid, invNoVendor);
        await ctx.SaveChangesAsync();

        var found = await svc.QueryVendorInvoicesToProcessLegacyAsync(companyId);
        found.Value!.Should().HaveCount(2);

        var batch1 = await svc.ProcessVendorInvoicesBatchLegacyAsync(new(companyId, [invValid.Id, invNoVendor.Id], AccountingEnabled: true, "cxp"));
        batch1.Value!.SucceededCount.Should().Be(1);
        batch1.Value.FailedCount.Should().Be(1);
        batch1.Value.Results.Should().Contain(r => r.VendorTaxInvoiceId == invValid.Id && r.Status == "Procesado" && r.CxpId > 0 && r.JournalVoucherId > 0);
        batch1.Value.Results.Should().Contain(r => r.VendorTaxInvoiceId == invNoVendor.Id && r.ErrorCode == -3);

        var cxpCreated = await ctx.VendorPayableInvoices.FirstAsync(c => c.CompanyId == companyId && c.UuidFiscal == invValid.FiscalUuid);
        cxpCreated.ExpenseConceptId.Should().Be(2);
        cxpCreated.ExpenseConceptName.Should().Be("COMPRA DE ARTICULOS Y SERVICIOS");

        var voucher = await ctx.JournalVouchers.FirstAsync(v => v.CompanyId == companyId && v.SourceModule == "CXP");
        voucher.Status.Should().Be("APLICADA");
        voucher.IsBalanced.Should().BeTrue();

        // Reprocessing same invoice returns -1
        var dupRun = await svc.ProcessVendorInvoicesBatchLegacyAsync(new(companyId, [invValid.Id], AccountingEnabled: true, "cxp"));
        dupRun.Value!.Results[0].ErrorCode.Should().Be(-1);
    }
}
