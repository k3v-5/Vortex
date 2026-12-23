using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01160ExpensesAndWarehouseRecoveryTests
{
    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"D01160_ExpRec_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L842_ExtraordinaryExpenseAuth_ShouldAuthorizeOnlyGcOrigin()
    {
        await using var db = CreateDbContext();
        var svc = new FleetMasterService(
            db, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(), NullLogger<FleetMasterService>.Instance,
            new Vortex.Application.Features.FleetMaster.Validators.CreateUnitValidator(),
            new Vortex.Application.Features.FleetMaster.Validators.UpdateUnitValidator(),
            new Vortex.Application.Features.FleetMaster.Validators.CreateCompanyValidator(),
            new Vortex.Application.Features.FleetMaster.Validators.UpdateCompanyValidator());

        var gc = await svc.UpsertExtraordinaryExpenseApprovalLegacyAsync(new UpsertExtraordinaryExpenseApprovalLegacyRequest(
            0, 1, 10, "Caseta Extra", "GC", "LUIS TORRES", "VJ-100", "T-09", DateTime.UtcNow, 1500m, "ops"));
        var nonGc = await svc.UpsertExtraordinaryExpenseApprovalLegacyAsync(new UpsertExtraordinaryExpenseApprovalLegacyRequest(
            0, 1, 11, "Maniobra Directa", "OTRO", "MARIO RUIZ", "VJ-101", "T-10", DateTime.UtcNow, 800m, "ops"));

        var auth = await svc.AuthorizeExtraordinaryExpensesLegacyAsync(
            new AuthorizeExtraordinaryExpensesBatchLegacyRequest(1, [gc.Value!.Id, nonGc.Value!.Id], "supervisor"));
        auth.IsSuccess.Should().BeTrue();
        auth.Value!.AuthorizedCount.Should().Be(1);
        auth.Value.SkippedNonGcCount.Should().Be(1);
        auth.Value.TotalAuthorizedAmount.Should().Be(1500m);

        var onlyNonGc = await svc.AuthorizeExtraordinaryExpensesLegacyAsync(
            new AuthorizeExtraordinaryExpensesBatchLegacyRequest(1, [nonGc.Value!.Id], "supervisor"));
        onlyNonGc.IsSuccess.Should().BeFalse();
        onlyNonGc.ErrorCode.Should().Be("NONE_AUTHORIZED");
    }

    [Fact]
    public async Task L843_WarehouseRecovery_ShouldRejectMissingUnitPriceAndSupportCancel()
    {
        await using var db = CreateDbContext();
        var tenantCtx = new Mock<ITenantContext>();
        tenantCtx.Setup(t => t.CurrentCompanyId).Returns(1);
        var svc = new CorporateGovernanceService(
            db, Mock.Of<ITenantPolicyProvider>(), tenantCtx.Object, NullLogger<CorporateGovernanceService>.Instance);

        var zeroPrice = await svc.UpsertWarehouseRecoveryEntryLegacyAsync(new UpsertWarehouseRecoveryEntryLegacyRequest(
            0, 1, 2, "Almacén Central", "REF-01", "Filtro sin costo", DateTime.UtcNow, 5m, 0m, "almacen"));
        var denyZero = await svc.AuthorizeWarehouseRecoveryEntryLegacyAsync(
            new AuthorizeWarehouseRecoveryEntryLegacyRequest(1, zeroPrice.Value!.Id, true, "auditor"));
        denyZero.IsSuccess.Should().BeFalse();
        denyZero.ErrorCode.Should().Be("MISSING_UNIT_PRICE");

        var priced = await svc.UpsertWarehouseRecoveryEntryLegacyAsync(new UpsertWarehouseRecoveryEntryLegacyRequest(
            zeroPrice.Value.Id, 1, 2, "Almacén Central", "REF-01", "Filtro con costo", DateTime.UtcNow, 5m, 250m, "almacen"));
        priced.Value!.TotalCost.Should().Be(1250m);

        var approve = await svc.AuthorizeWarehouseRecoveryEntryLegacyAsync(
            new AuthorizeWarehouseRecoveryEntryLegacyRequest(1, priced.Value.Id, true, "auditor"));
        approve.IsSuccess.Should().BeTrue();
        approve.Value!.AuthorizationStatus.Should().Be("ACTIVO");

        var cancel = await svc.AuthorizeWarehouseRecoveryEntryLegacyAsync(
            new AuthorizeWarehouseRecoveryEntryLegacyRequest(1, priced.Value.Id, false, "auditor"));
        cancel.Value!.AuthorizationStatus.Should().Be("CANCELADO");
    }

    [Fact]
    public async Task L844_ExtraordinaryExpenseReceipt_ShouldGroupSelectedAndGenerateFolio()
    {
        await using var db = CreateDbContext();
        var svc = new ExecutiveBiService(
            db,
            Mock.Of<ITenantPolicyProvider>(),
            Mock.Of<IValidator<CreateKpiTargetRequest>>(),
            Mock.Of<IValidator<ResolveControlTowerAlertRequest>>(),
            NullLogger<ExecutiveBiService>.Instance);

        var e1 = await svc.UpsertExtraordinaryExpenseForReceiptLegacyAsync(new UpsertExtraordinaryExpenseForReceiptLegacyRequest(
            0, 1, 3, "Viático Ruta", "JORGE PEREZ", "LOTE-48", DateTime.UtcNow, 450m));
        var e2 = await svc.UpsertExtraordinaryExpenseForReceiptLegacyAsync(new UpsertExtraordinaryExpenseForReceiptLegacyRequest(
            0, 1, 3, "Viático Ruta", "JORGE PEREZ", "LOTE-48", DateTime.UtcNow, 550m));

        var gen = await svc.GenerateExtraordinaryExpenseReceiptLegacyAsync(
            new GenerateExtraordinaryExpenseReceiptLegacyRequest(1, [e1.Value!.Id, e2.Value!.Id], "caja"));
        gen.IsSuccess.Should().BeTrue();
        gen.Value!.IncludedCount.Should().Be(2);
        gen.Value.TotalReceiptAmount.Should().Be(1000m);
        gen.Value.ReceiptFolio.Should().StartWith("REC-GE-");

        var pendingAfter = await svc.ListExtraordinaryExpenseForReceiptLegacyAsync(1, onlyUnreceipted: true);
        pendingAfter.Value.Should().BeEmpty();
    }
}
