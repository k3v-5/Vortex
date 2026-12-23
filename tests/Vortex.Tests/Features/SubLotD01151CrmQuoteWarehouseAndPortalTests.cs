using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01151CrmQuoteWarehouseAndPortalTests
{
    private static (VortexDbContext Db, CommercialAgreementsPricingService CommService, CorporateGovernanceService GovService) CreateSut()
    {
        var db = new VortexDbContext(new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"D01151_CrmGov_{Guid.NewGuid():N}")
            .Options);

        var commService = new CommercialAgreementsPricingService(
            db,
            new Mock<ITenantPolicyProvider>().Object,
            NullLogger<CommercialAgreementsPricingService>.Instance);

        var tenantMock = new Mock<ITenantContext>();
        tenantMock.SetupGet(x => x.CurrentCompanyId).Returns(1);
        tenantMock.SetupGet(x => x.CurrentUser).Returns("tester");

        var govService = new CorporateGovernanceService(
            db,
            new Mock<ITenantPolicyProvider>().Object,
            tenantMock.Object,
            NullLogger<CorporateGovernanceService>.Instance);

        return (db, commService, govService);
    }

    [Fact]
    public async Task L791_CrmQuotation_ShouldForcePesosRateOneAndRecalculateTotalsOnLines()
    {
        var (_, commService, _) = CreateSut();

        var saved = await commService.SaveCrmSalesQuotationLegacyAsync(
            new SaveCrmSalesQuotationLegacyRequest(1, null, 200, "Distribuidora Pacifico", "DPA010101AA1", DateTime.UtcNow, "PESOS", 19.50m, "Flete dedicado", "crmuser"));
        saved.IsSuccess.Should().BeTrue();
        saved.Value!.ExchangeRate.Should().Be(1.0000m);

        var withLine = await commService.AddCrmSalesQuotationLineLegacyAsync(
            new AddCrmSalesQuotationLineLegacyRequest(1, saved.Value.Id, 10, "Flete Nacional", 10000m, 16m, 4m, "crmuser"));
        withLine.IsSuccess.Should().BeTrue();
        withLine.Value!.Subtotal.Should().Be(10000m);
        withLine.Value.IvaAmount.Should().Be(1600m);
        withLine.Value.RetentionAmount.Should().Be(400m);
        withLine.Value.TotalAmount.Should().Be(11200m);

        var lineId = withLine.Value.Lines[0].Id;
        var afterDelLine = await commService.DeleteCrmSalesQuotationLineLegacyAsync(1, lineId, "crmuser");
        afterDelLine.IsSuccess.Should().BeTrue();
        afterDelLine.Value!.TotalAmount.Should().Be(0m);
    }

    [Fact]
    public async Task L792_WarehouseCriticalStock_ShouldRequireWarehouseAndClassifyReorderPoints()
    {
        var (_, _, govService) = CreateSut();

        var noWarehouse = await govService.QueryWarehouseCriticalStockLegacyAsync(1, "");
        noWarehouse.IsSuccess.Should().BeFalse();
        noWarehouse.ErrorCode.Should().Be("WAREHOUSE_REQUIRED");

        await govService.UpsertWarehouseCriticalStockItemLegacyAsync(
            new UpsertWarehouseCriticalStockItemLegacyRequest(1, "ALM-MTY", "Almacen Monterrey", "Juan Perez", "MTY", "FILTROS", "FLT-01", "Filtro Aceite", 3m, 5m, 20m, "P1", "A1", "R2", "almadmin"));
        await govService.UpsertWarehouseCriticalStockItemLegacyAsync(
            new UpsertWarehouseCriticalStockItemLegacyRequest(1, "ALM-MTY", "Almacen Monterrey", "Juan Perez", "MTY", "LLANTAS", "LL-295", "Llanta 295/80", 12m, 4m, 20m, "P2", "B1", "R1", "almadmin"));

        var reorderOnly = await govService.QueryWarehouseCriticalStockLegacyAsync(1, "ALM-MTY", null, null, null, null, "Punto");
        reorderOnly.IsSuccess.Should().BeTrue();
        reorderOnly.Value.Should().ContainSingle(x => x.ProductCode == "FLT-01" && x.StockStatus == "PUNTO_REORDEN" && x.ColorHex == "#DC2626");

        var inRangeOnly = await govService.QueryWarehouseCriticalStockLegacyAsync(1, "ALM-MTY", null, null, null, null, "Dentro");
        inRangeOnly.IsSuccess.Should().BeTrue();
        inRangeOnly.Value.Should().ContainSingle(x => x.ProductCode == "LL-295" && x.StockStatus == "DENTRO" && x.ColorHex == "#16A34A");
    }

    [Fact]
    public async Task L793_VendorPortalAccounts_ShouldEnforceUniqueUsernameAndSoftDelete()
    {
        var (_, _, govService) = CreateSut();

        var created = await govService.UpsertVendorPortalAccountLegacyAsync(
            new UpsertVendorPortalAccountLegacyRequest(1, null, 305, "Refacciones Diesel del Norte", "prov_diesel_norte", "Secret#2026", true, "admin"));
        created.IsSuccess.Should().BeTrue();
        created.Value!.HasPasswordConfigured.Should().BeTrue();

        var duplicate = await govService.UpsertVendorPortalAccountLegacyAsync(
            new UpsertVendorPortalAccountLegacyRequest(1, null, 306, "Otro Proveedor", "prov_diesel_norte", "Secret#2026", true, "admin"));
        duplicate.IsSuccess.Should().BeFalse();
        duplicate.ErrorCode.Should().Be("DUPLICATE_PORTAL_USER");

        var deleted = await govService.DeleteVendorPortalAccountLegacyAsync(1, created.Value.Id, "admin");
        deleted.IsSuccess.Should().BeTrue();
    }
}
