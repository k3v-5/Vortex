using System;
using System.Collections.Generic;
using System.Linq;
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
    public async Task<Result<PurchaseRequisitionDto>> CreateRequisitionAsync(CreatePurchaseRequisitionRequest request, CancellationToken ct = default)
    {
        var validation = await _requisitionValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<PurchaseRequisitionDto>.Failure(validation.Errors.First().ErrorMessage);

        var companyId = ResolveCompanyId(request.CompanyId);
        var policy = _policyProvider.GetPolicy<IProcurementPolicy>(companyId);

        if (policy.RequiresStrictCostCenterOrUnit &&
            string.IsNullOrWhiteSpace(request.CostCenterCode) &&
            string.IsNullOrWhiteSpace(request.TargetUnitNumber))
        {
            return Result<PurchaseRequisitionDto>.Failure(
                "La política corporativa exige asignar un centro de costos o número de unidad para esta requisición.");
        }

        var year = DateTime.UtcNow.Year;
        var existingCount = await _dbContext.PurchaseRequisitions
            .IgnoreQueryFilters()
            .CountAsync(r => r.CompanyId == companyId && r.Folio.StartsWith($"REQ-{year}-"), ct);

        var folio = $"REQ-{year}-{(existingCount + 1):D6}";

        var requisition = new PurchaseRequisition
        {
            CompanyId = companyId,
            Folio = folio,
            RequestedByEmployeeId = request.RequestedByEmployeeId,
            RequestedByEmployeeName = request.RequestedByEmployeeName.Trim(),
            Department = request.Department?.Trim() ?? string.Empty,
            DestinationType = request.DestinationType,
            TargetUnitNumber = request.TargetUnitNumber?.Trim() ?? string.Empty,
            CostCenterCode = request.CostCenterCode?.Trim() ?? string.Empty,
            RequestDateUtc = DateTime.UtcNow,
            RequiredDateUtc = request.RequiredDateUtc,
            Justification = request.Justification.Trim(),
            Status = RequisitionStatus.Solicitada,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = request.RequestedByEmployeeName
        };

        decimal subtotal = 0m;
        foreach (var itemReq in request.Items)
        {
            var lineTotal = itemReq.QuantityRequested * itemReq.EstimatedUnitPrice;
            subtotal += lineTotal;

            requisition.Items.Add(new PurchaseRequisitionItem
            {
                CompanyId = companyId,
                ItemCode = itemReq.ItemCode.Trim(),
                Description = itemReq.Description.Trim(),
                PartNumber = itemReq.PartNumber?.Trim() ?? string.Empty,
                QuantityRequested = itemReq.QuantityRequested,
                QuantityApproved = itemReq.QuantityRequested,
                QuantityFilled = 0m,
                UnitOfMeasure = string.IsNullOrWhiteSpace(itemReq.UnitOfMeasure) ? "PZA" : itemReq.UnitOfMeasure.Trim(),
                EstimatedUnitPrice = itemReq.EstimatedUnitPrice,
                EstimatedTotal = lineTotal,
                Notes = itemReq.Notes?.Trim() ?? string.Empty,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = request.RequestedByEmployeeName
            });
        }

        requisition.EstimatedSubtotal = subtotal;
        requisition.EstimatedTax = Math.Round(subtotal * 0.16m, 2);
        requisition.EstimatedTotal = requisition.EstimatedSubtotal + requisition.EstimatedTax;

        _dbContext.PurchaseRequisitions.Add(requisition);
        await _dbContext.SaveChangesAsync(ct);

        return Result<PurchaseRequisitionDto>.Success(MapRequisitionToDto(requisition));
    }

    public async Task<Result<PurchaseRequisitionDto>> GetRequisitionByIdAsync(int id, CancellationToken ct = default)
    {
        var requisition = await _dbContext.PurchaseRequisitions
            .Include(r => r.Items)
            .FirstOrDefaultAsync(r => r.Id == id, ct);

        if (requisition == null)
            return Result<PurchaseRequisitionDto>.Failure($"Requisición con ID {id} no encontrada.");

        return Result<PurchaseRequisitionDto>.Success(MapRequisitionToDto(requisition));
    }

    public async Task<Result<List<PurchaseRequisitionDto>>> GetRequisitionsAsync(int companyId, int? status = null, CancellationToken ct = default)
    {
        var resolvedCompany = ResolveCompanyId(companyId);
        var query = _dbContext.PurchaseRequisitions
            .Include(r => r.Items)
            .Where(r => r.CompanyId == resolvedCompany);

        if (status.HasValue)
        {
            var reqStatus = (RequisitionStatus)status.Value;
            query = query.Where(r => r.Status == reqStatus);
        }

        var list = await query.OrderByDescending(r => r.CreatedAtUtc).ToListAsync(ct);
        return Result<List<PurchaseRequisitionDto>>.Success(list.Select(MapRequisitionToDto).ToList());
    }

    public async Task<Result<PurchaseRequisitionDto>> FulfillRequisitionItemsAsync(FulfillRequisitionItemsRequest request, CancellationToken ct = default)
    {
        var requisition = await _dbContext.PurchaseRequisitions
            .Include(r => r.Items)
            .FirstOrDefaultAsync(r => r.Id == request.RequisitionId, ct);

        if (requisition == null)
            return Result<PurchaseRequisitionDto>.Failure($"Requisición con ID {request.RequisitionId} no existe.");

        foreach (var entry in request.Items)
        {
            var line = requisition.Items.FirstOrDefault(i => i.Id == entry.RequisitionItemId);
            if (line != null)
            {
                line.QuantityFilled = Math.Min(line.QuantityRequested, line.QuantityFilled + entry.QuantityToFulfill);
                line.UpdatedAtUtc = DateTime.UtcNow;
                line.UpdatedBy = request.WarehouseUser;
            }
        }

        var allFilled = requisition.Items.All(i => i.QuantityFilled >= i.QuantityRequested);
        var anyFilled = requisition.Items.Any(i => i.QuantityFilled > 0);

        if (allFilled)
            requisition.Status = RequisitionStatus.SurtidaTotal;
        else if (anyFilled)
            requisition.Status = RequisitionStatus.SurtidaParcial;

        requisition.UpdatedAtUtc = DateTime.UtcNow;
        requisition.UpdatedBy = request.WarehouseUser;

        await _dbContext.SaveChangesAsync(ct);
        return Result<PurchaseRequisitionDto>.Success(MapRequisitionToDto(requisition));
    }
}
