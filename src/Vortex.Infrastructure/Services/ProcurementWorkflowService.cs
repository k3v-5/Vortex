using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.ProcurementWorkflow;
using Vortex.Application.Features.ProcurementWorkflow.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class ProcurementWorkflowService : IProcurementWorkflowService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ILogger<ProcurementWorkflowService> _logger;

    public ProcurementWorkflowService(
        VortexDbContext dbContext,
        ITenantPolicyProvider policyProvider,
        ILogger<ProcurementWorkflowService> logger)
    {
        _dbContext = dbContext;
        _policyProvider = policyProvider;
        _logger = logger;
    }

    public async Task<ProcurementKpiSummaryDto> GetProcurementKpiSummaryAsync(
        int companyId = 1,
        CancellationToken cancellationToken = default)
    {
        var totalAmount = await _dbContext.ProcurementPurchaseOrders
            .Where(o => o.CompanyId == companyId)
            .SumAsync(o => (decimal?)o.TotalAmount, cancellationToken) ?? 0m;

        var pendingOrders = await _dbContext.ProcurementPurchaseOrders
            .CountAsync(o => o.CompanyId == companyId && (o.ApprovalStatus == "PENDING" || o.ApprovalStatus == "IN_REVIEW"), cancellationToken);

        var registeredInvoices = await _dbContext.ProcurementVendorInvoices
            .CountAsync(i => i.CompanyId == companyId, cancellationToken);

        var scheduledPaymentsAmount = await _dbContext.ProcurementPurchasePayments
            .Where(p => p.CompanyId == companyId && p.Status == "SCHEDULED")
            .SumAsync(p => (decimal?)p.PaymentAmount, cancellationToken) ?? 0m;

        var activeWarrantyProviders = await _dbContext.ProcurementWarrantyProviders
            .CountAsync(p => p.CompanyId == companyId && p.Status == "ACTIVE", cancellationToken);

        var activePriceLists = await _dbContext.ProcurementVendorPriceLists
            .CountAsync(l => l.CompanyId == companyId && l.Status == "ACTIVE", cancellationToken);

        return new ProcurementKpiSummaryDto(
            totalAmount,
            pendingOrders,
            registeredInvoices,
            scheduledPaymentsAmount,
            activeWarrantyProviders,
            activePriceLists
        );
    }

    private static ProcurementPurchaseOrderDto MapOrderToDto(ProcurementPurchaseOrder o)
    {
        return new ProcurementPurchaseOrderDto(
            o.Id,
            o.CompanyId,
            o.OrderFolio,
            o.RequisitionId,
            o.RequisitionFolio,
            o.VendorId,
            o.VendorName,
            o.VendorRfc,
            o.DestinationType,
            o.DestinationId,
            o.DestinationName,
            o.OrderDateUtc,
            o.PromisedDeliveryDateUtc,
            o.Subtotal,
            o.TaxAmount,
            o.RetentionAmount,
            o.TotalAmount,
            o.Currency,
            o.PaymentTerms,
            o.ApprovalStatus,
            o.CurrentApprovalLevel,
            o.RequiredApprovalLevels,
            o.AuthorizedBy,
            o.AuthorizedAtUtc,
            o.Notes,
            o.CreatedAtUtc,
            o.Items.Select(MapItemToDto).ToList(),
            o.ApprovalSteps.OrderBy(s => s.StepOrder).Select(s => new ProcurementApprovalStepDto(
                s.Id,
                s.PurchaseOrderId,
                s.StepOrder,
                s.ApproverRole,
                s.ApproverUserId,
                s.ApproverUserName,
                s.Decision,
                s.DecisionDateUtc,
                s.Comments,
                s.MaxAuthorizedAmount
            )).ToList()
        );
    }

    private static ProcurementPurchaseOrderItemDto MapItemToDto(ProcurementPurchaseOrderItem i)
    {
        return new ProcurementPurchaseOrderItemDto(
            i.Id,
            i.PurchaseOrderId,
            i.PartItemId,
            i.PartNumber,
            i.Description,
            i.WarehouseId,
            i.WarehouseName,
            i.Quantity,
            i.UnitOfMeasure,
            i.UnitPrice,
            i.VatRate,
            i.VatAmount,
            i.RetentionRate,
            i.RetentionAmount,
            i.Subtotal,
            i.LineTotal,
            i.DeliveredQuantity,
            i.PendingQuantity,
            i.ItemStatus
        );
    }
}
