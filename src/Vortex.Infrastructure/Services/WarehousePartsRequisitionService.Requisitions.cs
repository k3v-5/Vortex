using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.WarehousePartsRequisition.Dtos;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class WarehousePartsRequisitionService
{
    public async Task<IReadOnlyList<WarehouseRequisitionDto>> GetRequisitionsAsync(int companyId, int? warehouseId = null, string? status = null, CancellationToken ct = default)
    {
        await EnsureSeedDataAsync(companyId, ct);

        var query = _dbContext.WarehouseRequisitions
            .AsNoTracking()
            .Where(r => r.CompanyId == companyId);

        if (warehouseId.HasValue && warehouseId.Value > 0)
        {
            query = query.Where(r => r.WarehouseId == warehouseId.Value);
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(r => r.RequisitionStatus == status.Trim().ToUpperInvariant());
        }

        var reqs = await query.OrderByDescending(r => r.CreatedAtUtc).ToListAsync(ct);
        var reqIds = reqs.Select(r => r.Id).ToList();

        var items = await _dbContext.WarehouseRequisitionItems
            .AsNoTracking()
            .Where(i => i.CompanyId == companyId && reqIds.Contains(i.RequisitionId))
            .ToListAsync(ct);

        var itemsGroup = items.GroupBy(i => i.RequisitionId)
            .ToDictionary(g => g.Key, g => g.Select(i => new WarehouseRequisitionItemDto(
                i.Id,
                i.RequisitionId,
                i.PartItemId,
                i.PartNumber,
                i.Description,
                i.RequestedQuantity,
                i.DispatchedQuantity,
                i.UnitCost,
                i.LineTotal,
                i.ItemStatus
            )).ToList());

        return reqs.Select(r => new WarehouseRequisitionDto(
            r.Id,
            r.CompanyId,
            r.RequisitionFolio,
            r.WarehouseId,
            r.WorkOrderId,
            r.WorkOrderFolio,
            r.UnitEconomicNumber,
            r.RequestedBy,
            r.Priority,
            r.RequisitionStatus,
            r.TotalEstimatedCost,
            r.Notes,
            r.AuthorizedBy,
            r.AuthorizationDateUtc,
            r.CreatedAtUtc,
            itemsGroup.TryGetValue(r.Id, out var itms) ? itms : new List<WarehouseRequisitionItemDto>()
        )).ToList();
    }

    public async Task<WarehouseRequisitionDto> CreateRequisitionAsync(int companyId, CreateWarehouseRequisitionRequest request, CancellationToken ct = default)
    {
        var count = await _dbContext.WarehouseRequisitions.CountAsync(r => r.CompanyId == companyId, ct);
        var folio = $"REQ-{DateTime.UtcNow:yyyyMM}-{count + 1:D4}";
        var policy = _policyProvider.GetPolicy<IWarehousePartsRequisitionPolicy>(companyId);

        decimal totalCost = 0m;
        foreach (var item in request.Items)
        {
            totalCost += item.RequestedQuantity * item.UnitCost;
        }

        bool autoApproved = policy.CanAutoApproveRequisition(totalCost, request.Priority);

        var entity = new WarehouseRequisition
        {
            CompanyId = companyId,
            RequisitionFolio = folio,
            WarehouseId = request.WarehouseId,
            WorkOrderId = request.WorkOrderId,
            WorkOrderFolio = request.WorkOrderFolio,
            UnitEconomicNumber = request.UnitEconomicNumber,
            RequestedBy = request.RequestedBy.Trim(),
            Priority = request.Priority.Trim().ToUpperInvariant(),
            RequisitionStatus = autoApproved ? "APPROVED" : "PENDING_APPROVAL",
            TotalEstimatedCost = totalCost,
            Notes = request.Notes?.Trim() ?? string.Empty,
            AuthorizedBy = autoApproved ? "AUTO-POLICY" : null,
            AuthorizationDateUtc = autoApproved ? DateTime.UtcNow : null,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        _dbContext.WarehouseRequisitions.Add(entity);
        await _dbContext.SaveChangesAsync(ct);

        var itemDtos = new List<WarehouseRequisitionItemDto>();
        foreach (var item in request.Items)
        {
            var lineTotal = item.RequestedQuantity * item.UnitCost;
            var itemEntity = new WarehouseRequisitionItem
            {
                CompanyId = companyId,
                RequisitionId = entity.Id,
                PartItemId = item.PartItemId,
                PartNumber = item.PartNumber.Trim().ToUpperInvariant(),
                Description = item.Description.Trim(),
                RequestedQuantity = item.RequestedQuantity,
                DispatchedQuantity = 0m,
                UnitCost = item.UnitCost,
                LineTotal = lineTotal,
                ItemStatus = autoApproved ? "APPROVED" : "PENDING",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "SYSTEM"
            };

            _dbContext.WarehouseRequisitionItems.Add(itemEntity);
            await _dbContext.SaveChangesAsync(ct);

            itemDtos.Add(new WarehouseRequisitionItemDto(
                itemEntity.Id,
                itemEntity.RequisitionId,
                itemEntity.PartItemId,
                itemEntity.PartNumber,
                itemEntity.Description,
                itemEntity.RequestedQuantity,
                itemEntity.DispatchedQuantity,
                itemEntity.UnitCost,
                itemEntity.LineTotal,
                itemEntity.ItemStatus
            ));
        }

        return new WarehouseRequisitionDto(
            entity.Id,
            entity.CompanyId,
            entity.RequisitionFolio,
            entity.WarehouseId,
            entity.WorkOrderId,
            entity.WorkOrderFolio,
            entity.UnitEconomicNumber,
            entity.RequestedBy,
            entity.Priority,
            entity.RequisitionStatus,
            entity.TotalEstimatedCost,
            entity.Notes,
            entity.AuthorizedBy,
            entity.AuthorizationDateUtc,
            entity.CreatedAtUtc,
            itemDtos
        );
    }

    public async Task<WarehouseRequisitionDto> ApproveRequisitionAsync(int companyId, int requisitionId, string authorizedBy, CancellationToken ct = default)
    {
        var req = await _dbContext.WarehouseRequisitions
            .FirstOrDefaultAsync(r => r.CompanyId == companyId && r.Id == requisitionId, ct);

        if (req == null)
        {
            throw new InvalidOperationException($"Requisición con id {requisitionId} no encontrada.");
        }

        req.RequisitionStatus = "APPROVED";
        req.AuthorizedBy = authorizedBy.Trim();
        req.AuthorizationDateUtc = DateTime.UtcNow;
        req.UpdatedAtUtc = DateTime.UtcNow;

        var items = await _dbContext.WarehouseRequisitionItems
            .Where(i => i.CompanyId == companyId && i.RequisitionId == requisitionId)
            .ToListAsync(ct);

        foreach (var item in items)
        {
            item.ItemStatus = "APPROVED";
            item.UpdatedAtUtc = DateTime.UtcNow;
        }

        await _dbContext.SaveChangesAsync(ct);

        var itemDtos = items.Select(i => new WarehouseRequisitionItemDto(
            i.Id,
            i.RequisitionId,
            i.PartItemId,
            i.PartNumber,
            i.Description,
            i.RequestedQuantity,
            i.DispatchedQuantity,
            i.UnitCost,
            i.LineTotal,
            i.ItemStatus
        )).ToList();

        return new WarehouseRequisitionDto(
            req.Id,
            req.CompanyId,
            req.RequisitionFolio,
            req.WarehouseId,
            req.WorkOrderId,
            req.WorkOrderFolio,
            req.UnitEconomicNumber,
            req.RequestedBy,
            req.Priority,
            req.RequisitionStatus,
            req.TotalEstimatedCost,
            req.Notes,
            req.AuthorizedBy,
            req.AuthorizationDateUtc,
            req.CreatedAtUtc,
            itemDtos
        );
    }
}
