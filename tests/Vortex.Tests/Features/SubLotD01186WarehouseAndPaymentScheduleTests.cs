using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01186WarehouseAndPaymentScheduleTests
{
    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"SubLotD01186_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L998_L999_ProductBarcodesAndGeneralWarehouseStock_ShouldEnforceFiltersAndLabels()
    {
        const int companyId = 1;
        await using var ctx = CreateDbContext();
        var whSvc = new WarehouseInventoryService(ctx, Mock.Of<ITenantPolicyProvider>());

        var fam = new ProductFamily { CompanyId = companyId, Code = "LLN", Name = "LLANTAS", CreatedBy = "seed" };
        ctx.ProductFamilies.Add(fam);
        await ctx.SaveChangesAsync();

        var prod = new ProductMasterLegacyRecord { CompanyId = companyId, Code = "L-295", Description = "Llanta 295/80R22.5", FamilyId = fam.Id, IsActive = true, CreatedBy = "seed" };
        ctx.ProductMasterLegacyRecords.Add(prod);
        await ctx.SaveChangesAsync();

        ctx.ProductBarcodeRecords.Add(new ProductBarcodeRecord { CompanyId = companyId, ProductId = prod.Id, Barcode = "7501234567890", IsPrimary = true, CreatedBy = "seed" });
        ctx.ProductWarehouseAssignmentRecords.Add(new ProductWarehouseAssignmentRecord { CompanyId = companyId, ProductId = prod.Id, WarehouseId = 10, WarehouseName = "Almacén Central", CurrentStock = 18m, MinimumStock = 4m, MaximumStock = 40m, LocationBin = "R2-N1", CreatedBy = "seed" });
        await ctx.SaveChangesAsync();

        (await whSvc.ListProductBarcodeFamiliesLegacyAsync(companyId)).Value!.Should().ContainSingle(f => f.Name == "LLANTAS");
        var search = await whSvc.SearchProductBarcodesLegacyAsync(companyId, partNo: "7501234", familyName: "LLANTAS");
        search.Value!.Should().ContainSingle(r => r.Code == "L-295" && r.LocationBin == "R2-N1");

        var noLabels = await whSvc.GenerateProductBarcodeLabelsLegacyAsync(companyId, Array.Empty<int>());
        noLabels.ErrorCode.Should().Be("NO_PRODUCTS_FOUND");
        var labels = await whSvc.GenerateProductBarcodeLabelsLegacyAsync(companyId, [prod.Id]);
        labels.Value!.Should().ContainSingle(l => l.BarcodeValue == "7501234567890" && l.WarehouseName == "Almacén Central");

        // L999 requires at least one filter
        var missingFilter = await whSvc.QueryGeneralWarehouseStockLegacyAsync(companyId);
        missingFilter.ErrorCode.Should().Be("MISSING_FILTER");
        var stock = await whSvc.QueryGeneralWarehouseStockLegacyAsync(companyId, warehouseName: "Central");
        stock.Value!.Should().ContainSingle(s => s.CurrentStock == 18m);
    }

    [Fact]
    public async Task L1001_To_L1003_PaymentSchedulingAndAging_ShouldEnforceBankAccountBalanceAndWorkflow()
    {
        const int companyId = 1;
        await using var ctx = CreateDbContext();
        var policyMock = new Mock<ITenantPolicyProvider>();
        policyMock.Setup(p => p.IsRuleActiveAsync(companyId, "AUTORIZA_PROGRAMACION_DE_PAGOS_A_PROVEEDOR", default)).ReturnsAsync(true);
        policyMock.Setup(p => p.IsRuleActiveAsync(companyId, "PUEDE_AUTORIZAR_PROGRAMACION_DE_PAGOS", default)).ReturnsAsync(false);

        var apSvc = new AccountsPayableService(ctx, policyMock.Object);
        var today = DateTime.UtcNow.Date;

        var inv1 = new VendorInvoice
        {
            CompanyId = companyId, VendorId = 601, VendorRfc = "BEN010101AAA", VendorLegalName = "Llantacentro",
            Series = "A", Folio = "1001", Uuid = Guid.NewGuid().ToString(), IssueDateUtc = today.AddDays(-45),
            DueDateUtc = today.AddDays(-15), TotalAmount = 5000m, CurrentBalance = 5000m, Status = "RECIBIDA",
            ContraReciboFolio = "CR-01"
        };
        var invNoBank = new VendorInvoice
        {
            CompanyId = companyId, VendorId = 602, VendorRfc = "SIN010101BBB", VendorLegalName = "Sin Cuenta SA",
            Series = "B", Folio = "1002", Uuid = Guid.NewGuid().ToString(), IssueDateUtc = today,
            DueDateUtc = today.AddDays(10), TotalAmount = 2000m, CurrentBalance = 2000m, Status = "RECIBIDA"
        };
        ctx.VendorInvoices.AddRange(inv1, invNoBank);
        ctx.BeneficiaryBankAccounts.Add(new BeneficiaryBankAccount { CompanyId = companyId, BeneficiaryId = 601, BeneficiaryName = "Llantacentro", BankId = 1, AccountNumber = "1234567890", Status = "ACTIVA", CreatedBy = "seed" });
        await ctx.SaveChangesAsync();

        var grid = await apSvc.QueryPaymentSchedulingLegacyAsync(companyId);
        grid.Value!.VigentesCount.Should().Be(1);
        grid.Value.VencidasCount.Should().Be(1);
        grid.Value.RequiresApprovalRule.Should().BeTrue();
        grid.Value.UserCanAuthorize.Should().BeFalse();

        // L1002 vendor aging RANGO_1 (1..30 days overdue) + contra-recibo filter
        var aging = await apSvc.QueryVendorAgingDetailLegacyAsync(companyId, 601, agingBucket: "RANGO_1", withContraRecibo: true);
        aging.Value!.Items.Should().ContainSingle(i => i.Folio == "1001");

        // Reject missing beneficiary bank account and overpayment
        var noBank = await apSvc.ExecutePaymentScheduleBatchLegacyAsync(new(companyId, "APLICAR_PAGO", [new(invNoBank.Id, 1000m)], "tesoreria"));
        noBank.ErrorCode.Should().Be("MISSING_BENEFICIARY_BANK_ACCOUNT");

        var overpay = await apSvc.ExecutePaymentScheduleBatchLegacyAsync(new(companyId, "APLICAR_PAGO", [new(inv1.Id, 6000m)], "tesoreria"));
        overpay.ErrorCode.Should().Be("PAYMENT_EXCEEDS_BALANCE");

        // SOLICITAR keeps balance intact; AUTORIZAR_SOLICITUD reduces balance and marks PAGADO
        var reqRes = await apSvc.ExecutePaymentScheduleBatchLegacyAsync(new(companyId, "SOLICITAR", [new(inv1.Id, 5000m)], "analista"));
        reqRes.IsSuccess.Should().BeTrue();
        (await ctx.VendorInvoices.FindAsync(inv1.Id))!.CurrentBalance.Should().Be(5000m);

        var authRes = await apSvc.ExecutePaymentScheduleBatchLegacyAsync(new(companyId, "AUTORIZAR_SOLICITUD", [new(inv1.Id, 5000m)], "director"));
        authRes.IsSuccess.Should().BeTrue();
        var updated = await ctx.VendorInvoices.FindAsync(inv1.Id);
        updated!.CurrentBalance.Should().Be(0m);
        updated.Status.Should().Be("PAGADO");
    }
}
