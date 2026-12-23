using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.ProcurementWorkflow.Dtos;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class ProcurementWorkflowService
{
    public async Task<List<ProcurementPurchaseOrderDto>> GetPurchaseOrdersAsync(
        string? status = null,
        int? vendorId = null,
        int companyId = 1,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.ProcurementPurchaseOrders
            .Include(o => o.Items)
            .Include(o => o.ApprovalSteps)
            .Where(o => o.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(o => o.ApprovalStatus == status);
        }

        if (vendorId.HasValue && vendorId.Value > 0)
        {
            query = query.Where(o => o.VendorId == vendorId.Value);
        }

        var orders = await query
            .OrderByDescending(o => o.Id)
            .ToListAsync(cancellationToken);

        return orders.Select(MapOrderToDto).ToList();
    }

    public async Task<ProcurementPurchaseOrderDto?> GetPurchaseOrderByIdAsync(
        int id,
        int companyId = 1,
        CancellationToken cancellationToken = default)
    {
        var order = await _dbContext.ProcurementPurchaseOrders
            .Include(o => o.Items)
            .Include(o => o.ApprovalSteps)
            .FirstOrDefaultAsync(o => o.Id == id && o.CompanyId == companyId, cancellationToken);

        return order == null ? null : MapOrderToDto(order);
    }

    public async Task<ProcurementPurchaseOrderDto> CreatePurchaseOrderAsync(
        CreateProcurementWorkflowOrderRequest request,
        int companyId = 1,
        CancellationToken cancellationToken = default)
    {
        var policy = _policyProvider.GetPolicy<IProcurementApprovalPolicy>(companyId);

        var count = await _dbContext.ProcurementPurchaseOrders
            .CountAsync(o => o.CompanyId == companyId, cancellationToken);
        var orderFolio = $"OC-{DateTime.UtcNow:yyyy}-{(count + 1):D5}";

        decimal subtotal = 0;
        decimal taxTotal = 0;
        decimal retentionTotal = 0;

        var items = new List<ProcurementPurchaseOrderItem>();
        foreach (var itemReq in request.Items)
        {
            var itemSubtotal = itemReq.Quantity * itemReq.UnitPrice;
            var itemTax = itemSubtotal * itemReq.VatRate;
            var itemRetention = itemSubtotal * itemReq.RetentionRate;
            var itemLineTotal = itemSubtotal + itemTax - itemRetention;

            subtotal += itemSubtotal;
            taxTotal += itemTax;
            retentionTotal += itemRetention;

            items.Add(new ProcurementPurchaseOrderItem
            {
                PartItemId = itemReq.PartItemId,
                PartNumber = itemReq.PartNumber.Trim(),
                Description = itemReq.Description.Trim(),
                WarehouseId = itemReq.WarehouseId,
                WarehouseName = itemReq.WarehouseName?.Trim() ?? string.Empty,
                Quantity = itemReq.Quantity,
                UnitOfMeasure = string.IsNullOrWhiteSpace(itemReq.UnitOfMeasure) ? "PZA" : itemReq.UnitOfMeasure.Trim(),
                UnitPrice = itemReq.UnitPrice,
                VatRate = itemReq.VatRate,
                VatAmount = itemTax,
                RetentionRate = itemReq.RetentionRate,
                RetentionAmount = itemRetention,
                Subtotal = itemSubtotal,
                LineTotal = itemLineTotal,
                PendingQuantity = itemReq.Quantity,
                ItemStatus = "PENDING",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "PURCHASING_AGENT"
            });
        }

        var totalAmount = subtotal + taxTotal - retentionTotal;
        var requiredLevels = policy.CalculateRequiredApprovalLevels(totalAmount);
        var autoApprove = policy.CanAutoApprovePurchaseOrder(totalAmount);

        var order = new ProcurementPurchaseOrder
        {
            CompanyId = companyId,
            OrderFolio = orderFolio,
            RequisitionId = request.RequisitionId,
            RequisitionFolio = request.RequisitionFolio?.Trim(),
            VendorId = request.VendorId,
            VendorName = request.VendorName.Trim(),
            VendorRfc = request.VendorRfc?.Trim() ?? string.Empty,
            DestinationType = string.IsNullOrWhiteSpace(request.DestinationType) ? "ALMACEN" : request.DestinationType.Trim(),
            DestinationId = request.DestinationId,
            DestinationName = request.DestinationName?.Trim() ?? string.Empty,
            OrderDateUtc = DateTime.UtcNow,
            PromisedDeliveryDateUtc = request.PromisedDeliveryDateUtc,
            Subtotal = subtotal,
            TaxAmount = taxTotal,
            RetentionAmount = retentionTotal,
            TotalAmount = totalAmount,
            Currency = string.IsNullOrWhiteSpace(request.Currency) ? "MXN" : request.Currency.Trim(),
            PaymentTerms = string.IsNullOrWhiteSpace(request.PaymentTerms) ? "CREDITO_30_DIAS" : request.PaymentTerms.Trim(),
            ApprovalStatus = autoApprove ? "AUTHORIZED" : "PENDING",
            CurrentApprovalLevel = autoApprove ? requiredLevels : 1,
            RequiredApprovalLevels = requiredLevels,
            AuthorizedBy = autoApprove ? "AUTO_POLICY" : null,
            AuthorizedAtUtc = autoApprove ? DateTime.UtcNow : null,
            Notes = request.Notes?.Trim() ?? string.Empty,
            Items = items,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "PURCHASING_AGENT"
        };

        for (int i = 1; i <= requiredLevels; i++)
        {
            var role = i switch
            {
                1 => "JEFE_COMPRAS",
                2 => "GERENTE_OPERACIONES",
                _ => "DIRECTOR_FINANZAS"
            };

            order.ApprovalSteps.Add(new ProcurementApprovalStep
            {
                StepOrder = i,
                ApproverRole = role,
                Decision = autoApprove ? "APPROVED" : "PENDING",
                DecisionDateUtc = autoApprove ? DateTime.UtcNow : null,
                Comments = autoApprove ? "Auto-aprobado por política estándar de compras" : string.Empty,
                MaxAuthorizedAmount = i == 1 ? policy.SingleLevelApprovalThreshold : (i == 2 ? policy.TwoLevelApprovalThreshold : 999999999m),
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "PURCHASING_AGENT"
            });
        }

        _dbContext.ProcurementPurchaseOrders.Add(order);
        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Orden de compra creada: Folio={Folio}, Monto={Amount}, Niveles={Levels}, Estatus={Status}",
            order.OrderFolio, order.TotalAmount, requiredLevels, order.ApprovalStatus);

        return MapOrderToDto(order);
    }

    public async Task<ProcurementPurchaseOrderDto> AuthorizePurchaseOrderAsync(
        int id,
        AuthorizePurchaseOrderRequest request,
        int companyId = 1,
        CancellationToken cancellationToken = default)
    {
        var order = await _dbContext.ProcurementPurchaseOrders
            .Include(o => o.Items)
            .Include(o => o.ApprovalSteps)
            .FirstOrDefaultAsync(o => o.Id == id && o.CompanyId == companyId, cancellationToken);

        if (order == null)
            throw new KeyNotFoundException($"Orden de compra con ID {id} no encontrada.");

        var currentStep = order.ApprovalSteps
            .OrderBy(s => s.StepOrder)
            .FirstOrDefault(s => s.StepOrder == order.CurrentApprovalLevel && s.Decision == "PENDING");

        if (currentStep != null)
        {
            currentStep.Decision = "APPROVED";
            currentStep.ApproverUserId = request.ApproverUserId;
            currentStep.ApproverUserName = request.ApproverUserName.Trim();
            currentStep.DecisionDateUtc = DateTime.UtcNow;
            currentStep.Comments = request.Comments?.Trim() ?? "Aprobación otorgada";
        }

        if (order.CurrentApprovalLevel >= order.RequiredApprovalLevels)
        {
            order.ApprovalStatus = "AUTHORIZED";
            order.AuthorizedBy = request.ApproverUserName.Trim();
            order.AuthorizedAtUtc = DateTime.UtcNow;
        }
        else
        {
            order.CurrentApprovalLevel++;
            order.ApprovalStatus = "IN_REVIEW";
        }

        order.UpdatedAtUtc = DateTime.UtcNow;
        order.UpdatedBy = request.ApproverUserName.Trim();

        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Orden de compra {Folio} autorizada en nivel {Level}. Estatus final: {Status}",
            order.OrderFolio, order.CurrentApprovalLevel, order.ApprovalStatus);

        return MapOrderToDto(order);
    }

    public async Task<ProcurementPurchaseOrderDto> RejectPurchaseOrderAsync(
        int id,
        AuthorizePurchaseOrderRequest request,
        int companyId = 1,
        CancellationToken cancellationToken = default)
    {
        var order = await _dbContext.ProcurementPurchaseOrders
            .Include(o => o.Items)
            .Include(o => o.ApprovalSteps)
            .FirstOrDefaultAsync(o => o.Id == id && o.CompanyId == companyId, cancellationToken);

        if (order == null)
            throw new KeyNotFoundException($"Orden de compra con ID {id} no encontrada.");

        var currentStep = order.ApprovalSteps
            .OrderBy(s => s.StepOrder)
            .FirstOrDefault(s => s.StepOrder == order.CurrentApprovalLevel);

        if (currentStep != null)
        {
            currentStep.Decision = "REJECTED";
            currentStep.ApproverUserId = request.ApproverUserId;
            currentStep.ApproverUserName = request.ApproverUserName.Trim();
            currentStep.DecisionDateUtc = DateTime.UtcNow;
            currentStep.Comments = request.Comments?.Trim() ?? "Rechazada por política interna";
        }

        order.ApprovalStatus = "REJECTED";
        order.UpdatedAtUtc = DateTime.UtcNow;
        order.UpdatedBy = request.ApproverUserName.Trim();

        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogWarning("Orden de compra {Folio} RECHAZADA por {User}. Motivo: {Reason}",
            order.OrderFolio, request.ApproverUserName, request.Comments);

        return MapOrderToDto(order);
    }

    public async Task<List<ProcurementPurchaseOrderItemDto>> GetPurchaseOrderItemsAsync(
        int purchaseOrderId,
        CancellationToken cancellationToken = default)
    {
        var items = await _dbContext.ProcurementPurchaseOrderItems
            .Where(i => i.PurchaseOrderId == purchaseOrderId)
            .OrderBy(i => i.Id)
            .ToListAsync(cancellationToken);

        return items.Select(MapItemToDto).ToList();
    }
}
