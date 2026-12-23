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

public class SubLotD01189LegacyParityTests
{
    private const int CompanyOne = 1;

    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"SubLotD01189_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L1016_InvoiceSpareParts_ShouldValidateStockAddAndRemoveUpdatingTotals()
    {
        await using var ctx = CreateDbContext();
        var stock = new WarehouseStockItem
        {
            CompanyId = CompanyOne,
            WarehouseStoreId = 10,
            WarehouseCode = "ALM-TALLER",
            ProductId = 501,
            ProductCode = "FIL-189",
            Description = "Filtro Hidraulico Heavy Duty",
            UnitOfMeasure = "PZA",
            AvailableStock = 5m,
            ReservedStock = 0m,
            AverageUnitCost = 200m,
            IsActive = true
        };
        var invoice = new BillingInvoiceMaster
        {
            CompanyId = CompanyOne,
            Series = "F",
            Folio = "189",
            ClientId = 10,
            ClientRfc = "XAXX010101000",
            ClientBusinessName = "Cliente Taller",
            VatPercentage = 16m,
            SubtotalAmount = 0m,
            VatAmount = 0m,
            TotalAmount = 0m,
            PendingBalance = 0m
        };
        ctx.WarehouseStockItems.Add(stock);
        ctx.BillingInvoiceMasters.Add(invoice);
        await ctx.SaveChangesAsync();

        var svc = new WarehouseInventoryService(ctx, Mock.Of<ITenantPolicyProvider>());

        var catalog = await svc.QueryInvoiceSparePartsCatalogLegacyAsync(CompanyOne, code: "FIL");
        catalog.IsSuccess.Should().BeTrue();
        catalog.Value!.Should().ContainSingle(x => x.ProductCode == "FIL-189" && x.AvailableStock == 5m);

        var badQty = await svc.AddPartToInvoiceLegacyAsync(new AddInvoiceAssociatedPartLegacyRequest(CompanyOne, invoice.Id, stock.Id, 0m));
        badQty.IsSuccess.Should().BeFalse();
        badQty.ErrorCode.Should().Be("INVALID_QUANTITY");

        var overStock = await svc.AddPartToInvoiceLegacyAsync(new AddInvoiceAssociatedPartLegacyRequest(CompanyOne, invoice.Id, stock.Id, 9m));
        overStock.IsSuccess.Should().BeFalse();
        overStock.ErrorCode.Should().Be("INSUFFICIENT_STOCK");

        var added = await svc.AddPartToInvoiceLegacyAsync(new AddInvoiceAssociatedPartLegacyRequest(CompanyOne, invoice.Id, stock.Id, 2m, "TK-189", "almacen1"));
        added.IsSuccess.Should().BeTrue();
        added.Value!.SubtotalAmount.Should().Be(400m);
        added.Value.VatAmount.Should().Be(64m);
        added.Value.TotalAmount.Should().Be(464m);
        stock.AvailableStock.Should().Be(3m);
        stock.ReservedStock.Should().Be(2m);
        invoice.TotalAmount.Should().Be(464m);

        var removed = await svc.RemovePartFromInvoiceLegacyAsync(new RemoveInvoiceAssociatedPartLegacyRequest(CompanyOne, invoice.Id, added.Value.InvoiceItemId, stock.Id, "almacen1"));
        removed.IsSuccess.Should().BeTrue();
        stock.AvailableStock.Should().Be(5m);
        stock.ReservedStock.Should().Be(0m);
        invoice.TotalAmount.Should().Be(0m);
    }

    [Fact]
    public async Task L1017_PolicyRegeneration_ShouldRequireOpenPeriodAndLogBatch()
    {
        await using var ctx = CreateDbContext();
        var closedPeriod = new AccountingFiscalPeriod { CompanyId = CompanyOne, FiscalYear = 2025, FiscalMonth = 12, PeriodStatus = "CERRADO" };
        var openPeriod = new AccountingFiscalPeriod { CompanyId = CompanyOne, FiscalYear = 2026, FiscalMonth = 1, PeriodStatus = "ABIERTO" };
        ctx.AccountingFiscalPeriods.AddRange(closedPeriod, openPeriod);
        await ctx.SaveChangesAsync();

        var vClosed = new AccountingVoucher
        {
            CompanyId = CompanyOne,
            Folio = "POL-1",
            AccountingDateUtc = new DateTime(2025, 12, 15, 0, 0, 0, DateTimeKind.Utc),
            TotalDebit = 1000m,
            TotalCredit = 1000m,
            AccountingFiscalPeriodId = closedPeriod.Id,
            ReferenceOrigin = "FACTURACION",
            ReferenceId = 10
        };
        var vOpen = new AccountingVoucher
        {
            CompanyId = CompanyOne,
            Folio = "POL-2",
            AccountingDateUtc = new DateTime(2026, 1, 15, 0, 0, 0, DateTimeKind.Utc),
            TotalDebit = 1500m,
            TotalCredit = 1500m,
            AccountingFiscalPeriodId = openPeriod.Id,
            ReferenceOrigin = "LIQUIDACION",
            ReferenceId = 20
        };
        ctx.AccountingVouchers.AddRange(vClosed, vOpen);
        await ctx.SaveChangesAsync();

        var svc = new AccountingBudgetAndXmlLedgerService(ctx, Mock.Of<ITenantPolicyProvider>());

        var blocked = await svc.ExecutePolicyRegenerationLegacyAsync(new ExecutePolicyRegenerationLegacyRequest(CompanyOne, vClosed.Id, User: "conta"));
        blocked.IsSuccess.Should().BeFalse();
        blocked.ErrorCode.Should().Be("PERIOD_CLOSED");

        var origin = await svc.GetPolicyRegenerationOriginLegacyAsync(CompanyOne, vOpen.Id);
        origin.IsSuccess.Should().BeTrue();
        origin.Value!.IsPeriodOpen.Should().BeTrue();
        origin.Value.SourceModule.Should().Be("LIQUIDACION");

        var exec = await svc.ExecutePolicyRegenerationLegacyAsync(new ExecutePolicyRegenerationLegacyRequest(CompanyOne, vOpen.Id, User: "conta"));
        exec.IsSuccess.Should().BeTrue();
        exec.Value!.IsBalanced.Should().BeTrue();
        exec.Value.Message.Should().Contain("Poliza regenerada");
    }

    [Fact]
    public async Task L1018_BatchOperatorAgreements_ShouldCreateAndAuthorizeBatch()
    {
        await using var ctx = CreateDbContext();
        var svc = new SavingsAndLoansService(ctx, Mock.Of<ITenantPolicyProvider>(), NullLogger<SavingsAndLoansService>.Instance);

        var emptyCreate = await svc.BatchCreateOperatorAgreementsLegacyAsync(
            new BatchCreateOperatorAgreementsLegacyRequest(CompanyOne, Array.Empty<BatchOperatorAgreementRowLegacyInput>()));
        emptyCreate.IsSuccess.Should().BeFalse();
        emptyCreate.ErrorCode.Should().Be("EMPTY_ROWS");

        var created = await svc.BatchCreateOperatorAgreementsLegacyAsync(new BatchCreateOperatorAgreementsLegacyRequest(
            CompanyOne,
            new[]
            {
                new BatchOperatorAgreementRowLegacyInput(101, "OPERADOR UNO", 1, "ANTICIPO DIESEL", 2000m, 4),
                new BatchOperatorAgreementRowLegacyInput(102, "OPERADOR DOS", 1, "ANTICIPO DIESEL", 3000m, 3)
            },
            "rrhh"));
        created.IsSuccess.Should().BeTrue();
        created.Value!.CreatedCount.Should().Be(2);

        var emptyAuth = await svc.BatchAuthorizeOperatorAgreementsLegacyAsync(
            new BatchAuthorizeOperatorAgreementsLegacyRequest(CompanyOne, Array.Empty<int>()));
        emptyAuth.IsSuccess.Should().BeFalse();
        emptyAuth.ErrorCode.Should().Be("EMPTY_SELECTION");

        var ids = new[] { created.Value.Agreements[0].Id, created.Value.Agreements[1].Id };
        var auth = await svc.BatchAuthorizeOperatorAgreementsLegacyAsync(
            new BatchAuthorizeOperatorAgreementsLegacyRequest(CompanyOne, ids, "gerente"));
        auth.IsSuccess.Should().BeTrue();
        auth.Value!.AuthorizedCount.Should().Be(2);
    }

    [Fact]
    public async Task L1019_L1020_L1021_DamagesToolTransfersAndOwnerOrderLinks_ShouldEnforceLegacyRules()
    {
        await using var ctx = CreateDbContext();
        var tool = new WorkshopToolItem { CompanyId = CompanyOne, ToolCode = "TORQ-01", Name = "Torquimetro", Status = "AVAILABLE", CurrentLocationOrBay = "BODEGA-1" };
        var owner = new FleetOwnerProfile { CompanyId = CompanyOne, FullName = "Permisionario 189", TaxIdRfc = "PERM800101AAA", Status = "ACTIVO" };
        var order = new AssignmentOrder(CompanyOne, "OA", "OA-189", "SENCILLO", "MTY", "GDL");
        ctx.WorkshopToolItems.Add(tool);
        ctx.FleetOwnerProfiles.Add(owner);
        ctx.AssignmentOrders.Add(order);
        await ctx.SaveChangesAsync();

        var carHauler = new CarHaulerService(
            ctx,
            Mock.Of<ITenantPolicyProvider>(),
            Mock.Of<FluentValidation.IValidator<CreateCarHaulerCarrierRequest>>(),
            Mock.Of<FluentValidation.IValidator<CreateVehicleVinMasterRequest>>(),
            Mock.Of<FluentValidation.IValidator<UpdateVinDealershipDestinationRequest>>(),
            Mock.Of<FluentValidation.IValidator<BatchUpdateVinDealershipRequest>>(),
            Mock.Of<FluentValidation.IValidator<CreateCarHaulerLoadingAssignmentRequest>>(),
            Mock.Of<FluentValidation.IValidator<StowVinInCarrierRequest>>(),
            Mock.Of<FluentValidation.IValidator<UnstowVinFromCarrierRequest>>(),
            Mock.Of<FluentValidation.IValidator<CreateAiagDamageClaimRequest>>(),
            Mock.Of<FluentValidation.IValidator<ApproveDamageClaimQualityRequest>>(),
            Mock.Of<FluentValidation.IValidator<AssessDriverDamageLiabilityRequest>>(),
            Mock.Of<FluentValidation.IValidator<CreateVinDeliveryPreManifestRequest>>(),
            Mock.Of<FluentValidation.IValidator<CompleteVinDeliveryRequest>>());
        var noDamage = await carHauler.ConfirmVinNoDamageLegacyAsync(
            new ConfirmVinNoDamageLegacyRequest(CompanyOne, 77, 10, null, "1HGCM82633A189189", "ORIGEN", "patio1"));
        noDamage.IsSuccess.Should().BeTrue();
        noDamage.Value!.DamageCode.Should().Be("SIN_DANO");

        var dupDamage = await carHauler.ConfirmVinNoDamageLegacyAsync(
            new ConfirmVinNoDamageLegacyRequest(CompanyOne, 77, 10, null, "1HGCM82633A189189", "ORIGEN", "patio1"));
        dupDamage.IsSuccess.Should().BeFalse();
        dupDamage.ErrorCode.Should().Be("ALREADY_CONFIRMED");

        var ecl = new EquipmentChecklistService(ctx, Mock.Of<ITenantPolicyProvider>());
        var missingWorker = await ecl.ExecuteBatchToolTransferLegacyAsync(
            CompanyOne, new BatchToolTransferLegacyRequest(CompanyOne, string.Empty, Items: new[] { new BatchToolTransferLineLegacyInput(tool.Id) }));
        missingWorker.IsSuccess.Should().BeFalse();
        missingWorker.ErrorCode.Should().Be("MISSING_WORKER");

        var transferred = await ecl.ExecuteBatchToolTransferLegacyAsync(
            CompanyOne, new BatchToolTransferLegacyRequest(CompanyOne, "MECANICO-1", true, "BIT-9", 10, 5, new[] { new BatchToolTransferLineLegacyInput(tool.Id) }, "jefe"));
        transferred.IsSuccess.Should().BeTrue();
        transferred.Value!.TransferredCount.Should().Be(1);
        tool.Status.Should().Be("ASSIGNED");

        var carrierSvc = new ThirdPartyCarrierService(ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(), NullLogger<ThirdPartyCarrierService>.Instance);
        var noOwner = await carrierSvc.LinkOrderToOwnerLegacyAsync(new RelateOrderOwnerLegacyRequest(CompanyOne, order.Id, 0));
        noOwner.IsSuccess.Should().BeFalse();
        noOwner.ErrorCode.Should().Be("MISSING_OWNER");

        var linked = await carrierSvc.LinkOrderToOwnerLegacyAsync(new RelateOrderOwnerLegacyRequest(CompanyOne, order.Id, owner.Id, "OC-189", "trafico"));
        linked.IsSuccess.Should().BeTrue();
        linked.Value!.OrderId.Should().Be(order.Id);

        var unlinked = await carrierSvc.UnlinkOrderFromOwnerLegacyAsync(new RelateOrderOwnerLegacyRequest(CompanyOne, order.Id, owner.Id, User: "trafico"));
        unlinked.IsSuccess.Should().BeTrue();
    }
}
