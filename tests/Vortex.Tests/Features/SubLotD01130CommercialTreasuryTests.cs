using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Treasury.DTOs;
using Vortex.Application.Features.Treasury.Services;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.PacEmulator.Contracts;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01130CommercialTreasuryTests
{
    private static VortexDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: "SubLotD01130CT_" + Guid.NewGuid().ToString())
            .Options;
        var context = new VortexDbContext(options);

        context.Companies.Add(new Company(1, "Vortex Logistics Uno SA", "Vortex Uno", "VLU010101AAA", "VL1"));
        context.Companies.Add(new Company(2, "Vortex Logistics Dos SA", "Vortex Dos", "VLD020202BBB", "VL2"));
        context.SaveChanges();

        return context;
    }

    private static (CommercialAgreementsPricingService Service, VortexDbContext Context) CreateCommercialPricingService()
    {
        var context = CreateInMemoryDbContext();
        var policyProvider = new Mock<ITenantPolicyProvider>();
        var service = new CommercialAgreementsPricingService(
            context,
            policyProvider.Object,
            NullLogger<CommercialAgreementsPricingService>.Instance);
        return (service, context);
    }

    private static (TreasuryService Service, VortexDbContext Context) CreateTreasuryService()
    {
        var context = CreateInMemoryDbContext();
        var policyProvider = new Mock<ITenantPolicyProvider>();
        var tenantContext = new Mock<ITenantContext>();
        tenantContext.Setup(c => c.CurrentCompanyId).Returns(1);
        var pacService = new Mock<IPacTimbradoService>();
        var logger = new Mock<ILogger<TreasuryService>>();

        var v1 = new Mock<IValidator<CreateBankAccountRequest>>();
        var v2 = new Mock<IValidator<CreateBankMovementRequest>>();
        var v3 = new Mock<IValidator<ReconcileBankMovementRequest>>();
        var v4 = new Mock<IValidator<CreatePaymentComplementRequest>>();

        var service = new TreasuryService(
            context,
            policyProvider.Object,
            tenantContext.Object,
            pacService.Object,
            logger.Object,
            v1.Object,
            v2.Object,
            v3.Object,
            v4.Object);

        return (service, context);
    }

    [Fact]
    public async Task L662_SupplierQuote_AuthorizeAndDeauthorize_FollowsBusinessRules()
    {
        var (service, context) = CreateCommercialPricingService();

        var quote = new SupplierQuotePurchaseOrderAuthorizationRecord
        {
            CompanyId = 1,
            RequisitionId = 101,
            SupplierQuoteFolio = "COT-2026-001",
            SupplierName = "PROVEEDOR INDUSTRIAL S.A.",
            SupplierRfc = "PIS800101XYZ",
            QuotedAmount = 45000.0000m,
            Currency = "MXN",
            RequesterName = "JUAN PEREZ",
            DestinationType = "TALLER",
            SpecificDestination = "ALMACEN CENTRAL",
            Status = "PENDIENTE",
            HasAuthorizedItems = false
        };
        context.SupplierQuotePurchaseOrderAuthorizationRecords.Add(quote);
        await context.SaveChangesAsync();

        // 1. Authorize
        var authResult = await service.AuthorizeSupplierQuoteAsync(new AuthorizeSupplierQuoteRequest(1, quote.Id, "admin"));
        authResult.IsSuccess.Should().BeTrue();
        authResult.Value.GeneratedPurchaseOrderId.Should().BeGreaterThan(0);

        var updatedQuote = await context.SupplierQuotePurchaseOrderAuthorizationRecords.FindAsync(quote.Id);
        updatedQuote!.Status.Should().Be("AUTORIZADO");
        updatedQuote.GeneratedPurchaseOrderId.Should().Be(authResult.Value.GeneratedPurchaseOrderId);

        // 2. Guard: Cannot deauthorize if order has authorized items
        updatedQuote.HasAuthorizedItems = true;
        await context.SaveChangesAsync();

        var deauthFail = await service.DeauthorizeSupplierQuoteAsync(new DeauthorizeSupplierQuoteRequest(1, quote.Id, "admin"));
        deauthFail.IsSuccess.Should().BeFalse();
        deauthFail.Error.Should().Contain("tiene artículos autorizados");

        // 3. Deauthorize when no items authorized
        updatedQuote.HasAuthorizedItems = false;
        await context.SaveChangesAsync();

        var deauthSuccess = await service.DeauthorizeSupplierQuoteAsync(new DeauthorizeSupplierQuoteRequest(1, quote.Id, "admin"));
        deauthSuccess.IsSuccess.Should().BeTrue();

        var deauthQuote = await context.SupplierQuotePurchaseOrderAuthorizationRecords.FindAsync(quote.Id);
        deauthQuote!.Status.Should().Be("DESAUTORIZADO");
        deauthQuote.GeneratedPurchaseOrderId.Should().BeNull();
    }

    [Fact]
    public async Task L663_PettyCashReplenishment_AuthorizeAndReject_FollowsStatusGuard()
    {
        var (service, context) = CreateTreasuryService();

        var rep1 = new PettyCashReplenishmentAuthorizationRecord
        {
            CompanyId = 1,
            PettyCashBoxName = "CAJA CHICA MONTERREY",
            BranchName = "SUCURSAL NORTE",
            ReplenishmentAmount = 7500.0000m,
            Status = "ACTIVO",
            RequestedBy = "CARLOS LOPEZ"
        };
        var rep2 = new PettyCashReplenishmentAuthorizationRecord
        {
            CompanyId = 1,
            PettyCashBoxName = "CAJA CHICA GUADALAJARA",
            BranchName = "SUCURSAL OCCIDENTE",
            ReplenishmentAmount = 5200.0000m,
            Status = "ACTIVO",
            RequestedBy = "ANA GOMEZ"
        };
        context.PettyCashReplenishmentAuthorizationRecords.AddRange(rep1, rep2);
        await context.SaveChangesAsync();

        // 1. Authorize rep1
        var authResult = await service.AuthorizePettyCashReplenishmentAsync(new AuthorizePettyCashReplenishmentRequest(1, rep1.Id, 1, "supervisor"));
        authResult.IsSuccess.Should().BeTrue();
        authResult.Value.Status.Should().Be("AUTORIZADA");

        // Guard: cannot re-authorize
        var reauth = await service.AuthorizePettyCashReplenishmentAsync(new AuthorizePettyCashReplenishmentRequest(1, rep1.Id, 1, "supervisor"));
        reauth.IsSuccess.Should().BeFalse();
        reauth.Error.Should().Contain("ya fue autorizada");

        // 2. Reject rep2
        var rejResult = await service.AuthorizePettyCashReplenishmentAsync(new AuthorizePettyCashReplenishmentRequest(1, rep2.Id, 0, "supervisor", "Faltan facturas"));
        rejResult.IsSuccess.Should().BeTrue();
        rejResult.Value.Status.Should().Be("CANCELADA");

        var updatedRep2 = await context.PettyCashReplenishmentAuthorizationRecords.FindAsync(rep2.Id);
        updatedRep2!.RejectionReason.Should().Be("Faltan facturas");
    }

    [Fact]
    public async Task L665_ExtraordinaryExpense_BatchAuthorization_AndRevertGuards()
    {
        var (service, context) = CreateTreasuryService();

        var exp = new ExtraordinaryExpenseApprovalRecord
        {
            CompanyId = 1,
            Folio = "GEX-1001",
            OperatorName = "ROBERTO SANCHEZ",
            OperatorNumber = "OP-044",
            UnitCode = "TRK-102",
            ExpenseConcept = "REPARACION DE LLANTA EN RUTA",
            ExpenseAmount = 1850.0000m,
            ExpenseDate = DateTime.UtcNow,
            Status = "PENDIENTE",
            HasAccountingVoucher = false
        };
        context.ExtraordinaryExpenseApprovalRecords.Add(exp);
        await context.SaveChangesAsync();

        // 1. Authorize batch
        var authResult = await service.AuthorizeExtraordinaryExpenseBatchAsync(new AuthorizeExtraordinaryExpenseBatchRequest(1, new List<int> { exp.Id }, "control_gastos"));
        authResult.IsSuccess.Should().BeTrue();
        authResult.Value.AuthorizedCount.Should().Be(1);
        authResult.Value.PolicyCreatedCount.Should().Be(1);

        var updatedExp = await context.ExtraordinaryExpenseApprovalRecords.FindAsync(exp.Id);
        updatedExp!.Status.Should().Be("AUTORIZADO");
        updatedExp.HasAccountingVoucher.Should().BeTrue();

        // 2. Revert guard: fails if voucher is not canceled
        var revertFail = await service.RevertExtraordinaryExpenseToPendingAsync(new RevertExtraordinaryExpenseRequest(1, exp.Id, "control_gastos"));
        revertFail.IsSuccess.Should().BeFalse();
        revertFail.Error.Should().Contain("favor cancelar la póliza para poder continuar");

        // 3. Clear voucher and revert succeeds
        updatedExp.HasAccountingVoucher = false;
        updatedExp.AccountingVoucherNumber = null;
        await context.SaveChangesAsync();

        var revertSuccess = await service.RevertExtraordinaryExpenseToPendingAsync(new RevertExtraordinaryExpenseRequest(1, exp.Id, "control_gastos"));
        revertSuccess.IsSuccess.Should().BeTrue();

        var pendingExp = await context.ExtraordinaryExpenseApprovalRecords.FindAsync(exp.Id);
        pendingExp!.Status.Should().Be("PENDIENTE");
    }
}
