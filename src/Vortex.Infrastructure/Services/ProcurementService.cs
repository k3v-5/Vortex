using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.Procurement;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class ProcurementService : IProcurementService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ITenantContext _tenantContext;
    private readonly IValidator<CreatePurchaseRequisitionRequest> _requisitionValidator;
    private readonly IValidator<CreateVendorQuotationRequest> _quotationValidator;
    private readonly IValidator<CreateProcurementOrderRequest> _orderValidator;
    private readonly IValidator<ApproveProcurementOrderRequest> _approveValidator;

    public ProcurementService(
        VortexDbContext dbContext,
        ITenantPolicyProvider policyProvider,
        ITenantContext tenantContext,
        IValidator<CreatePurchaseRequisitionRequest> requisitionValidator,
        IValidator<CreateVendorQuotationRequest> quotationValidator,
        IValidator<CreateProcurementOrderRequest> orderValidator,
        IValidator<ApproveProcurementOrderRequest> approveValidator)
    {
        _dbContext = dbContext;
        _policyProvider = policyProvider;
        _tenantContext = tenantContext;
        _requisitionValidator = requisitionValidator;
        _quotationValidator = quotationValidator;
        _orderValidator = orderValidator;
        _approveValidator = approveValidator;
    }

    private int ResolveCompanyId(int? companyId)
    {
        return companyId ?? (_tenantContext.CurrentCompanyId != 0 ? _tenantContext.CurrentCompanyId : 1);
    }

    public async Task<Result<ProcurementDashboardSummaryDto>> GetDashboardSummaryAsync(int companyId, CancellationToken ct = default)
    {
        var resolvedCompany = ResolveCompanyId(companyId);

        var openReqs = await _dbContext.PurchaseRequisitions
            .Where(r => r.CompanyId == resolvedCompany && r.Status != RequisitionStatus.SurtidaTotal && r.Status != RequisitionStatus.Cancelada)
            .CountAsync(ct);

        var pendingQuotes = await _dbContext.VendorQuotations
            .Where(q => q.CompanyId == resolvedCompany && q.Status == VendorQuotationStatus.EnRevision)
            .CountAsync(ct);

        var ordersToApprove = await _dbContext.ProcurementOrders
            .Where(o => o.CompanyId == resolvedCompany && o.Status == PurchaseOrderStatus.PorAutorizar)
            .CountAsync(ct);

        var startOfMonth = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var monthlyPurchases = await _dbContext.ProcurementOrders
            .Where(o => o.CompanyId == resolvedCompany && o.OrderDateUtc >= startOfMonth && o.Status == PurchaseOrderStatus.Autorizada)
            .SumAsync(o => (decimal?)o.TotalAmount, ct) ?? 0m;

        var pendingDelivery = await _dbContext.ProcurementOrders
            .Where(o => o.CompanyId == resolvedCompany && (o.Status == PurchaseOrderStatus.Autorizada || o.Status == PurchaseOrderStatus.EnviadaProveedor))
            .SumAsync(o => (decimal?)o.TotalAmount, ct) ?? 0m;

        var activeSuppliers = await _dbContext.ProcurementOrders
            .Where(o => o.CompanyId == resolvedCompany)
            .Select(o => o.VendorId)
            .Distinct()
            .CountAsync(ct);

        return Result<ProcurementDashboardSummaryDto>.Success(new ProcurementDashboardSummaryDto(
            openReqs,
            pendingQuotes,
            ordersToApprove,
            monthlyPurchases,
            pendingDelivery,
            activeSuppliers
        ));
    }

    private static PurchaseRequisitionDto MapRequisitionToDto(PurchaseRequisition r) => new(
        r.Id,
        r.CompanyId,
        r.Folio,
        r.RequestedByEmployeeId,
        r.RequestedByEmployeeName,
        r.Department,
        r.DestinationType,
        r.TargetUnitNumber,
        r.CostCenterCode,
        r.RequestDateUtc,
        r.RequiredDateUtc,
        r.Justification,
        r.Status,
        r.AuthorizedByUser,
        r.AuthorizedAtUtc,
        r.EstimatedSubtotal,
        r.EstimatedTax,
        r.EstimatedTotal,
        r.Items.Select(i => new PurchaseRequisitionItemDto(
            i.Id,
            i.PurchaseRequisitionId,
            i.ItemCode,
            i.Description,
            i.PartNumber,
            i.QuantityRequested,
            i.QuantityApproved,
            i.QuantityFilled,
            i.UnitOfMeasure,
            i.EstimatedUnitPrice,
            i.EstimatedTotal,
            i.Notes
        )).ToList()
    );

    private static VendorQuotationDto MapQuotationToDto(VendorQuotation q) => new(
        q.Id,
        q.CompanyId,
        q.PurchaseRequisitionId,
        q.Folio,
        q.VendorId,
        q.VendorName,
        q.VendorRfc,
        q.QuotationDateUtc,
        q.ExpirationDateUtc,
        q.Currency,
        q.ExchangeRate,
        q.Subtotal,
        q.TaxAmount,
        q.TotalAmount,
        q.CreditDays,
        q.DeliveryDays,
        q.PaymentTerms,
        q.Status,
        q.SelectionNotes,
        q.SelectedByUser,
        q.SelectedAtUtc,
        q.Items.Select(i => new VendorQuotationItemDto(
            i.Id,
            i.VendorQuotationId,
            i.RequisitionItemId,
            i.ItemCode,
            i.Description,
            i.Quantity,
            i.UnitPrice,
            i.DiscountPercent,
            i.TaxPercent,
            i.Subtotal,
            i.TotalAmount,
            i.IsAvailable
        )).ToList()
    );

    private static ProcurementOrderDto MapOrderToDto(ProcurementOrder o) => new(
        o.Id,
        o.CompanyId,
        o.Folio,
        o.PurchaseRequisitionId,
        o.VendorQuotationId,
        o.VendorId,
        o.VendorName,
        o.VendorRfc,
        o.VendorEmail,
        o.VendorPhone,
        o.OrderDateUtc,
        o.PromisedDeliveryDateUtc,
        o.DestinationType,
        o.TargetUnitNumber,
        o.CostCenterCode,
        o.Currency,
        o.ExchangeRate,
        o.Subtotal,
        o.TaxAmount,
        o.TotalAmount,
        o.PaymentTerms,
        o.Status,
        o.Observations,
        o.FirstApprovedByUser,
        o.FirstApprovedAtUtc,
        o.SecondApprovedByUser,
        o.SecondApprovedAtUtc,
        o.RequiresDualApproval,
        o.ApprovalDigestSha256,
        o.SupplierInvoiceFolio,
        o.SupplierInvoiceUuid,
        o.IsSentToVendor,
        o.Items.Select(i => new ProcurementOrderItemDto(
            i.Id,
            i.ProcurementOrderId,
            i.RequisitionItemId,
            i.ItemCode,
            i.Description,
            i.PartNumber,
            i.QuantityOrdered,
            i.QuantityReceived,
            i.UnitOfMeasure,
            i.UnitPrice,
            i.DiscountPercent,
            i.TaxPercent,
            i.Subtotal,
            i.TaxAmount,
            i.TotalAmount,
            i.WarehouseId,
            i.Notes
        )).ToList()
    );
}
