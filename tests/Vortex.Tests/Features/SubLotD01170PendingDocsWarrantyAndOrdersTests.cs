using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.PacEmulator.Contracts;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01170PendingDocsWarrantyAndOrdersTests
{
    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"SubLotD01170A_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L902_PendingDeliverySupportDocs_ShouldAuthorizeBlockDuplicateAndBlockAuthorizedDelete()
    {
        await using var ctx = CreateDbContext();
        var inv = new InvoiceService(ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<IPacTimbradoService>());
        var today = DateTime.UtcNow.Date;

        var saved = await inv.SavePendingDeliverySupportDocLegacyAsync(new(
            1, 501, "MTY", "BIT-902", "TR-55", "Roberto Silva", "Evidencia POD", today, true, 2, "Faltante firma", "ops"));
        saved.IsSuccess.Should().BeTrue();
        saved.Value!.HasMissingDocuments.Should().BeTrue();

        var invalidWindow = await inv.QueryPendingDeliverySupportDocsLegacyAsync(1, null, null, null, null, today.AddDays(1), today, null);
        invalidWindow.IsSuccess.Should().BeFalse();
        invalidWindow.ErrorCode.Should().Be("INVALID_DATE_RANGE");

        var auth = await inv.AuthorizePendingDeliverySupportDocLegacyAsync(1, saved.Value.Id, "supervisor");
        auth.IsSuccess.Should().BeTrue();
        auth.Value!.IsAuthorized.Should().BeTrue();
        auth.Value.PendingDocumentCount.Should().Be(0);

        var dupAuth = await inv.AuthorizePendingDeliverySupportDocLegacyAsync(1, saved.Value.Id, "supervisor");
        dupAuth.IsSuccess.Should().BeFalse();
        dupAuth.ErrorCode.Should().Be("ALREADY_AUTHORIZED");

        var blockedDel = await inv.DeletePendingDeliverySupportDocLegacyAsync(1, saved.Value.Id, "supervisor");
        blockedDel.IsSuccess.Should().BeFalse();
        blockedDel.ErrorCode.Should().Be("CANNOT_DELETE_AUTHORIZED_DOC");
    }

    [Fact]
    public async Task L903_And_L904_WarrantyAlertsAndPurchaseOrderSupplierGrouping_ShouldEnforceLegacyRules()
    {
        await using var ctx = CreateDbContext();
        var comm = new CommercialAgreementsPricingService(ctx, Mock.Of<ITenantPolicyProvider>(), NullLogger<CommercialAgreementsPricingService>.Instance);

        var expiredKm = await comm.SaveFleetWarrantyClaimLegacyAsync(new(
            1, "GAR-01", "MAD-01", "CASCADIA", "ENG-99", "3AKJHHDR9LSLW0001", 2024, "Freightliner",
            DateTime.UtcNow.Date.AddDays(-5), 620000m, 500000m, 45000m, 30000m, "NC-903", true, "mtto"));
        expiredKm.IsSuccess.Should().BeTrue();
        expiredKm.Value!.IsAlertHighlighted.Should().BeTrue();
        expiredKm.Value.AlertReason.Should().Be("VENCIDA_Y_KM");

        var activeClaim = await comm.SaveFleetWarrantyClaimLegacyAsync(new(
            1, "GAR-02", "MAD-02", "T680", "ENG-88", "1XKAD49X1LJ000002", 2025, "Kenworth",
            DateTime.UtcNow.Date.AddDays(90), 120000m, 500000m, 15000m, 15000m, string.Empty, true, "mtto"));
        activeClaim.IsSuccess.Should().BeTrue();
        activeClaim.Value!.IsAlertHighlighted.Should().BeFalse();

        var deletedActive = await comm.DeleteFleetWarrantyClaimLegacyAsync(1, activeClaim.Value.Id, "mtto");
        deletedActive.IsSuccess.Should().BeTrue();

        var gov = new CorporateGovernanceService(ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(), NullLogger<CorporateGovernanceService>.Instance);
        var po1 = await gov.SavePurchaseOrderMonitorLegacyAsync(new(
            1, "OC-100", "REF-01", "Balatas Traseras", "Proveedor Alfa", "Juan Taller", 10m, 4m, 1250m, "PARCIAL", "compras"));
        await gov.SavePurchaseOrderMonitorLegacyAsync(new(
            1, "OC-101", "REF-02", "Filtro Aceite", "Proveedor Beta", "Juan Taller", 5m, 0m, 400m, "PENDIENTE", "compras"));

        po1.IsSuccess.Should().BeTrue();
        po1.Value!.TotalCostAmount.Should().Be(12500m);
        po1.Value.PendingQuantity.Should().Be(6m);

        var poList = await gov.QueryPurchaseOrderMonitorLegacyAsync(1);
        poList.IsSuccess.Should().BeTrue();
        poList.Value!.Count.Should().Be(2);
        poList.Value[0].SupplierColorGroup.Should().Be(1);
        poList.Value[1].SupplierColorGroup.Should().Be(0);

        await gov.AuthorizePurchaseOrderItemLegacyAsync(1, po1.Value.Id, "jefe-almacen");
        var blockedPoDel = await gov.DeletePurchaseOrderItemLegacyAsync(1, po1.Value.Id, "compras");
        blockedPoDel.IsSuccess.Should().BeFalse();
        blockedPoDel.ErrorCode.Should().Be("CANNOT_DELETE_AUTHORIZED_ITEM");
    }
}
