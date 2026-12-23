using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CorporateGovernanceService
{
    public async Task<Result<LoanReturnHeaderLegacyDto>> GetLoanReturnHeaderLegacyAsync(
        int companyId,
        int assignmentId,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || assignmentId <= 0)
            return Result<LoanReturnHeaderLegacyDto>.Failure("CompanyId y AssignmentId son obligatorios.", "VALIDATION_ERROR");

        var row = await (
            from h in _dbContext.ToolAccessoryAssignmentHeaders.AsNoTracking()
            join t in _dbContext.ToolAccessoryTypeCatalogs.AsNoTracking() on h.TypeId equals t.Id into tg
            from t in tg.DefaultIfEmpty()
            join s in _dbContext.ToolAccessorySubTypeCatalogs.AsNoTracking() on h.SubTypeId equals s.Id into sg
            from s in sg.DefaultIfEmpty()
            where !h.IsDeleted && h.CompanyId == companyId && h.Id == assignmentId
            select new { h, TypeName = t != null ? t.Name : string.Empty, SubTypeName = s != null ? s.Name : string.Empty }
        ).FirstOrDefaultAsync(ct);

        if (row == null)
            return Result<LoanReturnHeaderLegacyDto>.Failure("Asignación de préstamo no encontrada.", "NOT_FOUND");

        var detailIds = await _dbContext.ToolAccessoryAssignmentDetails
            .AsNoTracking()
            .Where(d => !d.IsDeleted && d.CompanyId == companyId && d.HeaderId == assignmentId && d.Status != "ELIMINADO")
            .Select(d => d.Id)
            .ToListAsync(ct);

        var items = detailIds.Count == 0
            ? new List<ToolAccessoryAssignmentProductItem>()
            : await _dbContext.ToolAccessoryAssignmentProductItems
                .AsNoTracking()
                .Where(p => !p.IsDeleted && p.CompanyId == companyId && detailIds.Contains(p.DetailId))
                .ToListAsync(ct);

        var assigned = items.Sum(i => i.AssignedQuantity);
        var returned = items.Sum(i => i.ReturnedQuantity);
        var pending = Math.Max(0m, assigned - returned);

        return Result<LoanReturnHeaderLegacyDto>.Success(
            new LoanReturnHeaderLegacyDto(
                row.h.Id,
                row.h.TypeId,
                row.h.SubTypeId,
                row.TypeName,
                row.SubTypeName,
                row.h.DestinationText,
                row.h.Observations,
                row.h.Status,
                detailIds.Count,
                assigned,
                returned,
                pending));
    }

    public async Task<Result<IReadOnlyList<LoanReturnDetailLegacyDto>>> ListLoanReturnDetailsLegacyAsync(
        int companyId,
        int? assignmentId = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<LoanReturnDetailLegacyDto>>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var query = _dbContext.ToolAccessoryAssignmentDetails
            .AsNoTracking()
            .Where(d => !d.IsDeleted && d.CompanyId == companyId && d.Status != "ELIMINADO");

        if (assignmentId is > 0)
            query = query.Where(d => d.HeaderId == assignmentId.Value);

        var details = await query.OrderByDescending(d => d.Id).ToListAsync(ct);
        var detailIds = details.Select(d => d.Id).ToList();

        var items = detailIds.Count == 0
            ? new List<ToolAccessoryAssignmentProductItem>()
            : await _dbContext.ToolAccessoryAssignmentProductItems
                .AsNoTracking()
                .Where(p => !p.IsDeleted && p.CompanyId == companyId && detailIds.Contains(p.DetailId))
                .ToListAsync(ct);

        var grouped = items
            .GroupBy(p => p.DetailId)
            .ToDictionary(
                g => g.Key,
                g => (
                    Assigned: g.Sum(x => x.AssignedQuantity),
                    Confirmed: g.Sum(x => x.ConfirmedQuantity),
                    Returned: g.Sum(x => x.ReturnedQuantity)));

        var dtos = details.Select(d =>
        {
            grouped.TryGetValue(d.Id, out var sums);
            var pending = Math.Max(0m, sums.Assigned - sums.Returned);
            return new LoanReturnDetailLegacyDto(
                d.Id,
                d.HeaderId,
                d.WorkerId,
                d.WorkerName,
                d.UnitId,
                d.UnitEconomicNumber,
                sums.Assigned,
                sums.Confirmed,
                sums.Returned,
                pending,
                d.Status);
        }).ToList();

        return Result<IReadOnlyList<LoanReturnDetailLegacyDto>>.Success(dtos);
    }

    public async Task<Result<IReadOnlyList<LoanReturnProductItemLegacyDto>>> ListLoanReturnProductsLegacyAsync(
        int companyId,
        int detailId,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || detailId <= 0)
            return Result<IReadOnlyList<LoanReturnProductItemLegacyDto>>.Failure("CompanyId y DetailId son obligatorios.", "VALIDATION_ERROR");

        var items = await _dbContext.ToolAccessoryAssignmentProductItems
            .AsNoTracking()
            .Where(p => !p.IsDeleted && p.CompanyId == companyId && p.DetailId == detailId)
            .OrderBy(p => p.Id)
            .Select(p => new LoanReturnProductItemLegacyDto(
                p.Id,
                p.DetailId,
                p.ProductId,
                p.WarehouseId,
                p.RequestedQuantity,
                p.AssignedQuantity,
                p.ConfirmedQuantity,
                p.ReturnedQuantity,
                p.AssignedQuantity - p.ReturnedQuantity > 0m ? p.AssignedQuantity - p.ReturnedQuantity : 0m,
                p.ChargeOperator,
                p.Status))
            .ToListAsync(ct);

        return Result<IReadOnlyList<LoanReturnProductItemLegacyDto>>.Success(items);
    }

    public async Task<Result<LoanReturnOperationResultLegacyDto>> ReturnSingleLoanProductLineLegacyAsync(
        int companyId,
        int productItemId,
        string? performedBy = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || productItemId <= 0)
            return Result<LoanReturnOperationResultLegacyDto>.Failure("CompanyId y ProductItemId son obligatorios.", "VALIDATION_ERROR");

        var item = await _dbContext.ToolAccessoryAssignmentProductItems
            .FirstOrDefaultAsync(p => !p.IsDeleted && p.CompanyId == companyId && p.Id == productItemId, ct);
        if (item == null)
            return Result<LoanReturnOperationResultLegacyDto>.Failure("Ocurrió un error al devolver los productos.", "NOT_FOUND");

        var pending = item.AssignedQuantity - item.ReturnedQuantity;
        if (pending <= 0m && !item.ChargeOperator && item.ConfirmedQuantity <= 0m)
            return Result<LoanReturnOperationResultLegacyDto>.Failure("Ocurrió un error al devolver los productos.", "NOTHING_TO_RETURN");

        var nowUtc = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(performedBy) ? "SYSTEM" : performedBy.Trim();
        var qtyDelta = Math.Max(0m, pending);

        item.ReturnedQuantity = item.AssignedQuantity;
        item.ConfirmedQuantity = 0m;
        item.Status = "DEVUELTO";
        item.UpdatedAtUtc = nowUtc;
        item.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);

        return Result<LoanReturnOperationResultLegacyDto>.Success(
            new LoanReturnOperationResultLegacyDto(1, qtyDelta, "Producto devuelto correctamente."));
    }

    public async Task<Result<LoanReturnOperationResultLegacyDto>> SubmitLoanProductReturnQuantitiesLegacyAsync(
        SubmitLoanProductReturnQuantitiesLegacyRequest request,
        CancellationToken ct = default)
    {
        var validation = await new SubmitLoanProductReturnQuantitiesLegacyRequestValidator().ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<LoanReturnOperationResultLegacyDto>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var itemIds = request.Items.Select(i => i.ProductItemId).Distinct().ToList();
        var dbItems = await _dbContext.ToolAccessoryAssignmentProductItems
            .Where(p => !p.IsDeleted && p.CompanyId == request.CompanyId && p.DetailId == request.DetailId && itemIds.Contains(p.Id))
            .ToListAsync(ct);

        if (dbItems.Count == 0)
            return Result<LoanReturnOperationResultLegacyDto>.Failure("No se encontraron partidas del préstamo.", "NOT_FOUND");

        var nowUtc = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(request.PerformedBy) ? "SYSTEM" : request.PerformedBy.Trim();
        int updated = 0;
        decimal totalDelta = 0m;

        foreach (var lineReq in request.Items)
        {
            if (lineReq.QuantityToReturn == 0m && lineReq.ChargeOperatorQty == 0)
                continue;

            var entity = dbItems.FirstOrDefault(x => x.Id == lineReq.ProductItemId);
            if (entity == null)
                continue;

            var pending = entity.AssignedQuantity - entity.ReturnedQuantity;
            // Legacy guard (brwReporteDevolucionesPrestamos.aspx.cs L227):
            // (cantidadDevolver > 0 || CantidadPendiente > 0) && CantidadPrestada >= (CantidadConfirmada + cantidadDevolver + cantidadEsCobro)
            var validQty = (lineReq.QuantityToReturn > 0m || pending > 0m)
                && entity.AssignedQuantity >= (entity.ConfirmedQuantity + lineReq.QuantityToReturn + lineReq.ChargeOperatorQty);

            if (!validQty)
            {
                return Result<LoanReturnOperationResultLegacyDto>.Failure(
                    "La cantidad a devolver supera la cantidad prestada",
                    "EXCEEDS_LOANED_QTY");
            }

            entity.ReturnedQuantity += lineReq.QuantityToReturn;
            entity.ConfirmedQuantity += lineReq.QuantityToReturn;
            if (lineReq.ChargeOperatorQty > 0)
                entity.ChargeOperator = true;
            entity.Status = (entity.ReturnedQuantity + lineReq.ChargeOperatorQty) >= entity.AssignedQuantity ? "DEVUELTO" : "PARCIAL";
            entity.UpdatedAtUtc = nowUtc;
            entity.UpdatedBy = actor;
            updated++;
            totalDelta += lineReq.QuantityToReturn;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<LoanReturnOperationResultLegacyDto>.Success(
            new LoanReturnOperationResultLegacyDto(updated, totalDelta, "Cantidades de devolución aplicadas."));
    }

    public async Task<Result<LoanReturnOperationResultLegacyDto>> BulkReturnAllLoanProductsLegacyAsync(
        BulkReturnAllLoanProductsLegacyRequest request,
        CancellationToken ct = default)
    {
        var validation = await new BulkReturnAllLoanProductsLegacyRequestValidator().ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<LoanReturnOperationResultLegacyDto>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var detailIds = request.DetailIds.Where(id => id > 0).Distinct().ToList();
        var details = await _dbContext.ToolAccessoryAssignmentDetails
            .Where(d => !d.IsDeleted && d.CompanyId == request.CompanyId && detailIds.Contains(d.Id))
            .ToListAsync(ct);

        if (details.Count == 0)
            return Result<LoanReturnOperationResultLegacyDto>.Failure("Selecciona al menos un registro.", "VALIDATION_ERROR");

        var items = await _dbContext.ToolAccessoryAssignmentProductItems
            .Where(p => !p.IsDeleted && p.CompanyId == request.CompanyId && detailIds.Contains(p.DetailId))
            .ToListAsync(ct);

        foreach (var d in details)
        {
            var pending = items.Where(i => i.DetailId == d.Id).Sum(i => Math.Max(0m, i.AssignedQuantity - i.ReturnedQuantity));
            if (pending <= 0m)
            {
                return Result<LoanReturnOperationResultLegacyDto>.Failure(
                    $"Confirmar cantidad a devolver para poder generar las devoluciones, asignacion: {d.Id}",
                    "PENDING_RETURN_REQUIRED");
            }
        }

        var nowUtc = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(request.PerformedBy) ? "SYSTEM" : request.PerformedBy.Trim();
        decimal totalReturned = 0m;

        foreach (var item in items)
        {
            var pending = Math.Max(0m, item.AssignedQuantity - item.ReturnedQuantity);
            if (pending > 0m)
            {
                item.ReturnedQuantity = item.AssignedQuantity;
                item.Status = "DEVUELTO";
                item.UpdatedAtUtc = nowUtc;
                item.UpdatedBy = actor;
                totalReturned += pending;
            }
        }

        foreach (var d in details)
        {
            d.Status = "DEVUELTO";
            d.UpdatedAtUtc = nowUtc;
            d.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<LoanReturnOperationResultLegacyDto>.Success(
            new LoanReturnOperationResultLegacyDto(details.Count, totalReturned, "Productos devueltos exitosamente"));
    }
}
