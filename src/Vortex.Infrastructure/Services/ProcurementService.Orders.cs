using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.Procurement;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class ProcurementService
{
    public async Task<Result<ProcurementOrderDto>> CreatePurchaseOrderAsync(CreateProcurementOrderRequest request, CancellationToken ct = default)
    {
        var validation = await _orderValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<ProcurementOrderDto>.Failure(validation.Errors.First().ErrorMessage);

        var companyId = ResolveCompanyId(request.CompanyId);
        var policy = _policyProvider.GetPolicy<IProcurementPolicy>(companyId);

        var year = DateTime.UtcNow.Year;
        var count = await _dbContext.ProcurementOrders
            .IgnoreQueryFilters()
            .CountAsync(o => o.CompanyId == companyId && o.Folio.StartsWith($"OC-{year}-"), ct);

        var folio = $"OC-{year}-{(count + 1):D6}";

        var order = new ProcurementOrder
        {
            CompanyId = companyId,
            Folio = folio,
            PurchaseRequisitionId = request.PurchaseRequisitionId,
            VendorQuotationId = request.VendorQuotationId,
            VendorId = request.VendorId,
            VendorName = request.VendorName.Trim(),
            VendorRfc = request.VendorRfc?.Trim() ?? string.Empty,
            VendorEmail = request.VendorEmail?.Trim() ?? string.Empty,
            VendorPhone = request.VendorPhone?.Trim() ?? string.Empty,
            OrderDateUtc = DateTime.UtcNow,
            PromisedDeliveryDateUtc = request.PromisedDeliveryDateUtc,
            DestinationType = request.DestinationType,
            TargetUnitNumber = request.TargetUnitNumber?.Trim() ?? string.Empty,
            CostCenterCode = request.CostCenterCode?.Trim() ?? string.Empty,
            Currency = string.IsNullOrWhiteSpace(request.Currency) ? "MXN" : request.Currency.Trim(),
            ExchangeRate = request.ExchangeRate > 0 ? request.ExchangeRate : 1.0m,
            PaymentTerms = request.PaymentTerms?.Trim() ?? "Crédito 30 días",
            Observations = request.Observations?.Trim() ?? string.Empty,
            Status = PurchaseOrderStatus.PorAutorizar,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        decimal subtotal = 0m;
        decimal tax = 0m;

        foreach (var item in request.Items)
        {
            var lineSubtotal = Math.Round(item.QuantityOrdered * item.UnitPrice * (1.0m - (item.DiscountPercent / 100.0m)), 2);
            var lineTax = Math.Round(lineSubtotal * (item.TaxPercent / 100.0m), 2);
            var lineTotal = lineSubtotal + lineTax;

            subtotal += lineSubtotal;
            tax += lineTax;

            order.Items.Add(new ProcurementOrderItem
            {
                CompanyId = companyId,
                RequisitionItemId = item.RequisitionItemId,
                ItemCode = item.ItemCode.Trim(),
                Description = item.Description.Trim(),
                PartNumber = item.PartNumber?.Trim() ?? string.Empty,
                QuantityOrdered = item.QuantityOrdered,
                QuantityReceived = 0m,
                UnitOfMeasure = string.IsNullOrWhiteSpace(item.UnitOfMeasure) ? "PZA" : item.UnitOfMeasure.Trim(),
                UnitPrice = item.UnitPrice,
                DiscountPercent = item.DiscountPercent,
                TaxPercent = item.TaxPercent,
                Subtotal = lineSubtotal,
                TaxAmount = lineTax,
                TotalAmount = lineTotal,
                WarehouseId = item.WarehouseId > 0 ? item.WarehouseId : 1,
                Notes = item.Notes?.Trim() ?? string.Empty,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "SYSTEM"
            });
        }

        order.Subtotal = subtotal;
        order.TaxAmount = tax;
        order.TotalAmount = subtotal + tax;
        order.RequiresDualApproval = policy.RequiresDualApproval(order.TotalAmount);

        _dbContext.ProcurementOrders.Add(order);
        await _dbContext.SaveChangesAsync(ct);

        return Result<ProcurementOrderDto>.Success(MapOrderToDto(order));
    }

    public async Task<Result<ProcurementOrderDto>> ConvertRequisitionToOrderAsync(ConvertRequisitionToOrderRequest request, CancellationToken ct = default)
    {
        var requisition = await _dbContext.PurchaseRequisitions
            .Include(r => r.Items)
            .FirstOrDefaultAsync(r => r.Id == request.RequisitionId, ct);

        if (requisition == null)
            return Result<ProcurementOrderDto>.Failure($"Requisición con ID {request.RequisitionId} no existe.");

        if (requisition.Status == RequisitionStatus.Cancelada || requisition.Status == RequisitionStatus.Rechazada)
            return Result<ProcurementOrderDto>.Failure($"La requisición está en estatus {requisition.Status} y no puede convertirse.");

        var orderItems = requisition.Items.Select(i => new CreateProcurementOrderItemRequest(
            i.Id,
            i.ItemCode,
            i.Description,
            i.PartNumber,
            i.QuantityRequested,
            i.UnitOfMeasure,
            i.EstimatedUnitPrice,
            0m,
            16.0m,
            1,
            i.Notes
        )).ToList();

        var orderRequest = new CreateProcurementOrderRequest(
            requisition.CompanyId,
            requisition.Id,
            null,
            request.VendorId,
            request.VendorName,
            request.VendorRfc,
            request.VendorEmail,
            request.VendorPhone,
            request.PromisedDeliveryDateUtc,
            requisition.DestinationType,
            requisition.TargetUnitNumber,
            requisition.CostCenterCode,
            "MXN",
            1.0m,
            request.PaymentTerms,
            request.Observations,
            orderItems
        );

        var result = await CreatePurchaseOrderAsync(orderRequest, ct);
        if (!result.IsSuccess)
            return result;

        requisition.Status = RequisitionStatus.ConvertidaAOrden;
        requisition.UpdatedAtUtc = DateTime.UtcNow;
        requisition.UpdatedBy = request.CreatedBy;
        await _dbContext.SaveChangesAsync(ct);

        return result;
    }

    public async Task<Result<ProcurementOrderDto>> GetPurchaseOrderByIdAsync(int id, CancellationToken ct = default)
    {
        var order = await _dbContext.ProcurementOrders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == id, ct);

        if (order == null)
            return Result<ProcurementOrderDto>.Failure($"Orden de compra con ID {id} no encontrada.");

        return Result<ProcurementOrderDto>.Success(MapOrderToDto(order));
    }

    public async Task<Result<List<ProcurementOrderDto>>> GetPurchaseOrdersAsync(int companyId, int? status = null, CancellationToken ct = default)
    {
        var resolvedCompany = ResolveCompanyId(companyId);
        var query = _dbContext.ProcurementOrders
            .Include(o => o.Items)
            .Where(o => o.CompanyId == resolvedCompany);

        if (status.HasValue)
        {
            var ordStatus = (PurchaseOrderStatus)status.Value;
            query = query.Where(o => o.Status == ordStatus);
        }

        var list = await query.OrderByDescending(o => o.CreatedAtUtc).ToListAsync(ct);
        return Result<List<ProcurementOrderDto>>.Success(list.Select(MapOrderToDto).ToList());
    }

    public async Task<Result<ProcurementOrderDto>> ApprovePurchaseOrderAsync(ApproveProcurementOrderRequest request, CancellationToken ct = default)
    {
        var validation = await _approveValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<ProcurementOrderDto>.Failure(validation.Errors.First().ErrorMessage);

        var order = await _dbContext.ProcurementOrders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == request.OrderId, ct);

        if (order == null)
            return Result<ProcurementOrderDto>.Failure($"Orden de compra con ID {request.OrderId} no encontrada.");

        if (order.Status == PurchaseOrderStatus.Autorizada)
            return Result<ProcurementOrderDto>.Failure("La orden de compra ya ha sido completamente autorizada.");

        var policy = _policyProvider.GetPolicy<IProcurementPolicy>(order.CompanyId);

        if (request.IsSecondApproval)
        {
            if (!order.RequiresDualApproval)
                return Result<ProcurementOrderDto>.Failure("Esta orden de compra no requiere segunda autorización por política.");

            if (string.IsNullOrWhiteSpace(order.FirstApprovedByUser))
                return Result<ProcurementOrderDto>.Failure("La orden requiere la primera autorización antes de registrar la segunda.");

            if (string.Equals(order.FirstApprovedByUser.Trim(), request.ApprovedByUser.Trim(), StringComparison.OrdinalIgnoreCase))
                return Result<ProcurementOrderDto>.Failure("La segunda autorización debe ser realizada por un directivo distinto al primer autorizador.");

            order.SecondApprovedByUser = request.ApprovedByUser.Trim();
            order.SecondApprovedAtUtc = DateTime.UtcNow;
            order.Status = PurchaseOrderStatus.Autorizada;

            var rawData = $"{order.Folio}|{order.VendorRfc}|{order.TotalAmount:F2}|{order.FirstApprovedByUser}|{order.SecondApprovedByUser}|{DateTime.UtcNow:O}";
                        order.ApprovalDigestSha256 = Vortex.Common.Security.AuditDigestHelper.ComputeHexUpper(rawData);
        }
        else
        {
            order.FirstApprovedByUser = request.ApprovedByUser.Trim();
            order.FirstApprovedAtUtc = DateTime.UtcNow;

            if (order.RequiresDualApproval)
            {
                order.Status = PurchaseOrderStatus.PorAutorizar;
            }
            else
            {
                order.Status = PurchaseOrderStatus.Autorizada;
                var rawData = $"{order.Folio}|{order.VendorRfc}|{order.TotalAmount:F2}|{order.FirstApprovedByUser}|{DateTime.UtcNow:O}";
                                order.ApprovalDigestSha256 = Vortex.Common.Security.AuditDigestHelper.ComputeHexUpper(rawData);
            }
        }

        order.UpdatedAtUtc = DateTime.UtcNow;
        order.UpdatedBy = request.ApprovedByUser;

        await _dbContext.SaveChangesAsync(ct);
        return Result<ProcurementOrderDto>.Success(MapOrderToDto(order));
    }
}
