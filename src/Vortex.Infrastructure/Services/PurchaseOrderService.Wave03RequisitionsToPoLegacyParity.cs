using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class PurchaseOrderService
{
    public async Task<Result<RequisitionsToPoReportWave03Dto>> QueryRequisitionsToPoWave03Async(
        int companyId,
        string? source = "REQUISICION",
        string? search = null,
        string? status = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<RequisitionsToPoReportWave03Dto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var normSource = string.Equals(source?.Trim(), "SOLICITUD_ALMACEN", StringComparison.OrdinalIgnoreCase)
            ? "SOLICITUD_ALMACEN"
            : "REQUISICION";

        if (normSource == "SOLICITUD_ALMACEN")
        {
            var rows = await _dbContext.WarehouseRequisitions
                .IgnoreQueryFilters()
                .AsNoTracking()
                .Where(r => !r.IsDeleted && r.CompanyId == companyId)
                .OrderByDescending(r => r.CreatedAtUtc)
                .ToListAsync(ct);

            var items = rows
                .Where(r =>
                    (string.IsNullOrWhiteSpace(search)
                        || r.RequisitionFolio.Contains(search.Trim(), StringComparison.OrdinalIgnoreCase)
                        || r.RequestedBy.Contains(search.Trim(), StringComparison.OrdinalIgnoreCase))
                    && (string.IsNullOrWhiteSpace(status)
                        || string.Equals(r.RequisitionStatus, status.Trim(), StringComparison.OrdinalIgnoreCase)))
                .Select(r => new RequisitionToPoItemWave03Dto(
                    r.Id,
                    r.RequisitionFolio,
                    normSource,
                    r.RequestedBy,
                    r.UnitEconomicNumber ?? r.WorkOrderFolio ?? string.Empty,
                    r.TotalEstimatedCost,
                    r.RequisitionStatus,
                    r.CreatedAtUtc))
                .ToList();

            return Result<RequisitionsToPoReportWave03Dto>.Success(
                new RequisitionsToPoReportWave03Dto(companyId, normSource, items.Count, items.Sum(i => i.EstimatedTotal), items));
        }

        var preqs = await _dbContext.PurchaseRequisitions
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(r => !r.IsDeleted && r.CompanyId == companyId)
            .OrderByDescending(r => r.RequestDateUtc)
            .ToListAsync(ct);

        var prItems = preqs
            .Where(r =>
                (string.IsNullOrWhiteSpace(search)
                    || r.Folio.Contains(search.Trim(), StringComparison.OrdinalIgnoreCase)
                    || r.RequestedByEmployeeName.Contains(search.Trim(), StringComparison.OrdinalIgnoreCase))
                && (string.IsNullOrWhiteSpace(status)
                    || string.Equals(r.Status.ToString(), status.Trim(), StringComparison.OrdinalIgnoreCase)))
            .Select(r => new RequisitionToPoItemWave03Dto(
                r.Id,
                r.Folio,
                normSource,
                r.RequestedByEmployeeName,
                r.Department,
                r.EstimatedTotal,
                r.Status.ToString(),
                r.RequestDateUtc))
            .ToList();

        return Result<RequisitionsToPoReportWave03Dto>.Success(
            new RequisitionsToPoReportWave03Dto(companyId, normSource, prItems.Count, prItems.Sum(i => i.EstimatedTotal), prItems));
    }

    public async Task<Result<GeneratePoFromRequisitionsWave03Response>> GeneratePoFromRequisitionsWave03Async(
        int companyId,
        GeneratePoFromRequisitionsWave03Request request,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || request.RequisitionIds is null || request.RequisitionIds.Count == 0)
            return Result<GeneratePoFromRequisitionsWave03Response>.Failure("No se Genero Orden de Compra", "VALIDATION_ERROR");

        var normSource = string.Equals(request.Source?.Trim(), "SOLICITUD_ALMACEN", StringComparison.OrdinalIgnoreCase)
            ? "SOLICITUD_ALMACEN"
            : "REQUISICION";

        if (request.SingleOrderMode && normSource == "SOLICITUD_ALMACEN" && request.RequisitionIds.Distinct().Count() > 1)
            return Result<GeneratePoFromRequisitionsWave03Response>.Failure("No se puede generar generar una OC con solicitudes diferentes.", "VALIDATION_ERROR");

        var user = string.IsNullOrWhiteSpace(request.PerformedBy) ? "system" : request.PerformedBy.Trim();
        var now = DateTime.UtcNow;
        var curr = string.IsNullOrWhiteSpace(request.Currency) ? "MXN" : request.Currency.Trim().ToUpperInvariant();
        var po = new PurchaseOrder(companyId, $"OC-W03-{now:HHmmssfff}", request.SupplierId, request.SupplierName, 1, user, 1, "ALMACEN_CENTRAL", "TALLER", curr, $"Generada desde {normSource}", user);

        int converted = 0;
        if (normSource == "SOLICITUD_ALMACEN")
        {
            var reqs = await _dbContext.WarehouseRequisitions
                .IgnoreQueryFilters()
                .Where(r => !r.IsDeleted && r.CompanyId == companyId && request.RequisitionIds.Contains(r.Id))
                .ToListAsync(ct);

            if (reqs.Count == 0)
                return Result<GeneratePoFromRequisitionsWave03Response>.Failure("No se Genero Orden de Compra", "NOT_FOUND");

            foreach (var r in reqs)
            {
                po.AddItem(r.Id, r.RequisitionFolio, $"Solicitud Almacén {r.RequisitionFolio}", 1m, r.TotalEstimatedCost, 16m, user);
                r.RequisitionStatus = "CONVERTIDA_OC";
                r.AuthorizationDateUtc ??= now;
                r.AuthorizedBy ??= user;
                r.UpdatedBy = user;
                r.UpdatedAtUtc = now;
                converted++;
            }
        }
        else
        {
            var reqs = await _dbContext.PurchaseRequisitions
                .IgnoreQueryFilters()
                .Where(r => !r.IsDeleted && r.CompanyId == companyId && request.RequisitionIds.Contains(r.Id))
                .ToListAsync(ct);

            if (reqs.Count == 0)
                return Result<GeneratePoFromRequisitionsWave03Response>.Failure("No se encontr la requisicin.", "NOT_FOUND");

            foreach (var r in reqs)
            {
                po.AddItem(r.Id, r.Folio, $"Requisición {r.Folio}", 1m, r.EstimatedSubtotal > 0m ? r.EstimatedSubtotal : r.EstimatedTotal, 16m, user);
                r.Status = RequisitionStatus.ConvertidaAOrden;
                r.AuthorizedAtUtc ??= now;
                r.AuthorizedByUser ??= user;
                r.UpdatedBy = user;
                r.UpdatedAtUtc = now;
                converted++;
            }
        }

        _dbContext.PurchaseOrders.Add(po);
        await _dbContext.SaveChangesAsync(ct);

        return Result<GeneratePoFromRequisitionsWave03Response>.Success(
            new GeneratePoFromRequisitionsWave03Response(po.Id, po.Folio, converted, po.Totals.Total, "Orden de compra generada correctamente."));
    }

    public async Task<Result<PartsRequisitionsReportWave03Dto>> QueryPartsRequisitionsWave03Async(
        int companyId,
        string? mode = "REFACCIONES",
        string? search = null,
        string? status = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PartsRequisitionsReportWave03Dto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var normMode = string.IsNullOrWhiteSpace(mode) ? "REFACCIONES" : mode.Trim().ToUpperInvariant();
        var query = _dbContext.WarehouseRequisitions
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(r => !r.IsDeleted && r.CompanyId == companyId);

        if (normMode == "MTTO")
            query = query.Where(r => r.WorkOrderId.HasValue);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(r => r.RequisitionFolio.Contains(term) || r.RequestedBy.Contains(term) || (r.UnitEconomicNumber != null && r.UnitEconomicNumber.Contains(term)));
        }

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(r => r.RequisitionStatus == status.Trim());

        var rows = await query.OrderByDescending(r => r.CreatedAtUtc).ToListAsync(ct);
        var ids = rows.Select(r => r.Id).ToList();

        var itemCounts = ids.Count == 0
            ? new Dictionary<int, int>()
            : await _dbContext.WarehouseRequisitionItems
                .IgnoreQueryFilters()
                .AsNoTracking()
                .Where(i => !i.IsDeleted && i.CompanyId == companyId && ids.Contains(i.RequisitionId))
                .GroupBy(i => i.RequisitionId)
                .Select(g => new { g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Key, x => x.Count, ct);

        var items = rows
            .Select(r => new PartsRequisitionItemWave03Dto(
                r.Id,
                r.RequisitionFolio,
                r.WorkOrderFolio,
                r.UnitEconomicNumber,
                r.RequestedBy,
                r.Priority,
                r.RequisitionStatus,
                r.TotalEstimatedCost,
                itemCounts.TryGetValue(r.Id, out var c) ? c : 0))
            .Where(i => normMode != "SIN_ARTICULO" || i.ItemCount == 0)
            .ToList();

        return Result<PartsRequisitionsReportWave03Dto>.Success(
            new PartsRequisitionsReportWave03Dto(companyId, normMode, items.Count, items.Sum(i => i.TotalEstimatedCost), items));
    }

    public async Task<Result<DecidePartsRequisitionWave03Response>> DecidePartsRequisitionWave03Async(
        int companyId,
        int requisitionId,
        DecidePartsRequisitionWave03Request request,
        CancellationToken ct = default)
    {
        var req = await _dbContext.WarehouseRequisitions
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(r => !r.IsDeleted && r.CompanyId == companyId && r.Id == requisitionId, ct);

        if (req is null)
            return Result<DecidePartsRequisitionWave03Response>.Failure("El registro no fue actualizado! intente mas tarde o llame a soporte por favor.", "NOT_FOUND");

        var user = string.IsNullOrWhiteSpace(request.PerformedBy) ? "system" : request.PerformedBy.Trim();
        var now = DateTime.UtcNow;
        var act = request.Action.Trim().ToUpperInvariant();
        string msg;

        if (act == "AUTHORIZE")
        {
            req.RequisitionStatus = "AUTORIZADA";
            req.AuthorizedBy = user;
            req.AuthorizationDateUtc = now;
            msg = "Autorizado.";
        }
        else if (act == "CANCEL")
        {
            req.RequisitionStatus = "CANCELADA";
            msg = $"Folio {req.RequisitionFolio} fue Cancelado!.";
        }
        else if (act == "DELETE")
        {
            req.IsDeleted = true;
            req.DeletedBy = user;
            req.DeletedAtUtc = now;
            msg = $"Folio {req.RequisitionFolio} fue eliminado!.";
        }
        else
        {
            return Result<DecidePartsRequisitionWave03Response>.Failure("El registro no fue actualizado! intente mas tarde o llame a soporte por favor.", "VALIDATION_ERROR");
        }

        req.UpdatedBy = user;
        req.UpdatedAtUtc = now;
        await _dbContext.SaveChangesAsync(ct);

        return Result<DecidePartsRequisitionWave03Response>.Success(
            new DecidePartsRequisitionWave03Response(req.Id, req.RequisitionFolio, req.RequisitionStatus, msg));
    }

    public async Task<Result<AddRequisitionItemsToPoWave03Response>> AddRequisitionItemsToPoWave03Async(
        int companyId,
        AddRequisitionItemsToPoWave03Request request,
        CancellationToken ct = default)
    {
        var po = await _dbContext.PurchaseOrders
            .IgnoreQueryFilters()
            .Include(p => p.Totals)
            .Include(p => p.Items)
            .FirstOrDefaultAsync(p => !p.IsDeleted && p.CompanyId == companyId && p.Id == request.PurchaseOrderId, ct);

        if (po is null)
            return Result<AddRequisitionItemsToPoWave03Response>.Failure("No se agrego a Orden de Compra", "NOT_FOUND");

        if (string.Equals(po.Status, "AUTORIZADA", StringComparison.OrdinalIgnoreCase))
            return Result<AddRequisitionItemsToPoWave03Response>.Failure("La Orden de Compra fue Autorizada , favor de revisar", "VALIDATION_ERROR");

        var reqs = await _dbContext.PurchaseRequisitions
            .IgnoreQueryFilters()
            .Where(r => !r.IsDeleted && r.CompanyId == companyId && request.RequisitionIds.Contains(r.Id))
            .ToListAsync(ct);

        var user = string.IsNullOrWhiteSpace(request.PerformedBy) ? "system" : request.PerformedBy.Trim();
        var now = DateTime.UtcNow;

        foreach (var r in reqs)
        {
            po.AddItem(r.Id, r.Folio, $"Requisición {r.Folio}", 1m, r.EstimatedTotal, 0m, user);
            r.Status = RequisitionStatus.ConvertidaAOrden;
            r.UpdatedBy = user;
            r.UpdatedAtUtc = now;
        }

        await _dbContext.SaveChangesAsync(ct);

        return Result<AddRequisitionItemsToPoWave03Response>.Success(
            new AddRequisitionItemsToPoWave03Response(po.Id, po.Folio, reqs.Count, "Partidas agregadas a la Orden de Compra."));
    }

    public async Task<Result<WarehouseReqToPoHistoryReportWave03Dto>> QueryWarehouseReqToPoHistoryWave03Async(
        int companyId,
        string? search = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<WarehouseReqToPoHistoryReportWave03Dto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var query = _dbContext.WarehouseRequisitions
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(r => !r.IsDeleted && r.CompanyId == companyId && (r.RequisitionStatus == "CONVERTIDA_OC" || r.RequisitionStatus == "AUTORIZADA"));

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(r => r.RequisitionFolio.Contains(search.Trim()) || r.RequestedBy.Contains(search.Trim()));

        if (startDateUtc.HasValue)
        {
            var s = DateTime.SpecifyKind(startDateUtc.Value.Date, DateTimeKind.Utc);
            query = query.Where(r => r.CreatedAtUtc >= s);
        }

        if (endDateUtc.HasValue)
        {
            var e = DateTime.SpecifyKind(endDateUtc.Value.Date.AddDays(1).AddTicks(-1), DateTimeKind.Utc);
            query = query.Where(r => r.CreatedAtUtc <= e);
        }

        var items = await query
            .OrderByDescending(r => r.AuthorizationDateUtc ?? r.CreatedAtUtc)
            .Select(r => new WarehouseReqToPoHistoryItemWave03Dto(
                r.Id,
                r.RequisitionFolio,
                r.WorkOrderFolio,
                r.RequestedBy,
                r.TotalEstimatedCost,
                r.RequisitionStatus,
                r.AuthorizationDateUtc))
            .ToListAsync(ct);

        return Result<WarehouseReqToPoHistoryReportWave03Dto>.Success(
            new WarehouseReqToPoHistoryReportWave03Dto(companyId, items.Count, items.Sum(i => i.TotalEstimatedCost), items));
    }
}
