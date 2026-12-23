using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using FluentValidation;
using Vortex.Application.Features.Procurement.Dtos;
using Vortex.Application.Features.Procurement.Services;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class ProcurementPaymentService : IProcurementPaymentService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly IValidator<CreatePurchaseOrderAuthorizationRequest> _authValidator;
    private readonly IValidator<DecidePurchaseOrderAuthorizationRequest> _decideValidator;
    private readonly IValidator<CreatePurchaseOrderLineItemRequest> _lineItemValidator;
    private readonly IValidator<LinkInvoicePurchaseOrderRequest> _linkValidator;
    private readonly IValidator<CreatePaymentSchedulingBatchRequest> _batchValidator;
    private readonly IValidator<AddPaymentSchedulingItemRequest> _itemValidator;
    private readonly IValidator<ExecuteMassivePaymentDisbursementRequest> _disbursementValidator;
    private readonly IValidator<CreateWarehousePurchaseRequisitionRequest> _requisitionValidator;
    private readonly IValidator<CreateGoodsReceiptConfirmationRequest> _receiptValidator;

    public ProcurementPaymentService(
        VortexDbContext dbContext,
        ITenantPolicyProvider policyProvider,
        IValidator<CreatePurchaseOrderAuthorizationRequest> authValidator,
        IValidator<DecidePurchaseOrderAuthorizationRequest> decideValidator,
        IValidator<CreatePurchaseOrderLineItemRequest> lineItemValidator,
        IValidator<LinkInvoicePurchaseOrderRequest> linkValidator,
        IValidator<CreatePaymentSchedulingBatchRequest> batchValidator,
        IValidator<AddPaymentSchedulingItemRequest> itemValidator,
        IValidator<ExecuteMassivePaymentDisbursementRequest> disbursementValidator,
        IValidator<CreateWarehousePurchaseRequisitionRequest> requisitionValidator,
        IValidator<CreateGoodsReceiptConfirmationRequest> receiptValidator)
    {
        _dbContext = dbContext;
        _policyProvider = policyProvider;
        _authValidator = authValidator;
        _decideValidator = decideValidator;
        _lineItemValidator = lineItemValidator;
        _linkValidator = linkValidator;
        _batchValidator = batchValidator;
        _itemValidator = itemValidator;
        _disbursementValidator = disbursementValidator;
        _requisitionValidator = requisitionValidator;
        _receiptValidator = receiptValidator;
    }

    public async Task<ProcurementPaymentKpisDto> GetKpisAsync(int companyId, CancellationToken ct = default)
    {

        var pendingAuths = await _dbContext.PurchaseOrderAuthorizations
            .CountAsync(a => a.CompanyId == companyId && a.AuthorizationStatus == "PENDIENTE" && !a.IsDeleted, ct);

        var approvedAuths = await _dbContext.PurchaseOrderAuthorizations
            .CountAsync(a => a.CompanyId == companyId && a.AuthorizationStatus == "AUTORIZADA" && !a.IsDeleted, ct);

        var linkedInvoices = await _dbContext.InvoicePurchaseOrderLinks
            .CountAsync(l => l.CompanyId == companyId && !l.IsDeleted, ct);

        var scheduledBatches = await _dbContext.PaymentSchedulingBatches
            .CountAsync(b => b.CompanyId == companyId && !b.IsDeleted, ct);

        var totalScheduledAmount = await _dbContext.PaymentSchedulingBatches
            .Where(b => b.CompanyId == companyId && !b.IsDeleted)
            .SumAsync(b => b.TotalBatchAmountMxn, ct);

        var totalDisbursedAmount = await _dbContext.MassivePaymentDisbursements
            .Where(d => d.CompanyId == companyId && !d.IsDeleted)
            .SumAsync(d => d.TotalDisbursedMxn, ct);

        var pendingReqs = await _dbContext.WarehousePurchaseRequisitions
            .CountAsync(r => r.CompanyId == companyId && r.Status == "PENDIENTE" && !r.IsDeleted, ct);

        var completedReceipts = await _dbContext.GoodsReceiptConfirmations
            .CountAsync(r => r.CompanyId == companyId && r.IsLiberated && !r.IsDeleted, ct);

        return new ProcurementPaymentKpisDto(
            pendingAuths,
            approvedAuths,
            linkedInvoices,
            scheduledBatches,
            totalScheduledAmount,
            totalDisbursedAmount,
            pendingReqs,
            completedReceipts
        );
    }
}
