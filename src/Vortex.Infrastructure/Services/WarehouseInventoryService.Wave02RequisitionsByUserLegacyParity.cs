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

public partial class WarehouseInventoryService
{
    public async Task<Result<RequisitionsByUserReportWave02Dto>> QueryRequisitionsByUserWave02Async(
        int companyId,
        string? mode = "SOLICITADOS",
        string? requestedBy = null,
        string? articleSearch = null,
        string? destination = null,
        long? requisitionId = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<RequisitionsByUserReportWave02Dto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        long cid = companyId;
        var normalizedMode = string.Equals(mode?.Trim(), "SURTIDOS", StringComparison.OrdinalIgnoreCase)
            ? "SURTIDOS"
            : "SOLICITADOS";

        var query = _dbContext.WarehouseOutboundDispatches
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(d => !d.IsDeleted && d.CompanyId == cid);

        query = normalizedMode == "SURTIDOS"
            ? query.Where(d => d.Status == WarehouseDispatchStatus.Despachado)
            : query.Where(d => d.Status != WarehouseDispatchStatus.Cancelado);

        if (requisitionId is > 0)
            query = query.Where(d => d.Id == requisitionId.Value);

        if (!string.IsNullOrWhiteSpace(requestedBy))
        {
            var term = requestedBy.Trim();
            query = query.Where(d => d.RequestedByEmployeeName.Contains(term) || d.DispatchedByEmployeeName.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(destination))
        {
            var term = destination.Trim();
            query = query.Where(d => d.VehicleEconomicNumber.Contains(term) || d.Notes.Contains(term));
        }

        if (startDateUtc.HasValue)
        {
            var s = DateTime.SpecifyKind(startDateUtc.Value.Date, DateTimeKind.Utc);
            query = query.Where(d => d.DispatchDateUtc >= s);
        }

        if (endDateUtc.HasValue)
        {
            var e = DateTime.SpecifyKind(endDateUtc.Value.Date.AddDays(1).AddTicks(-1), DateTimeKind.Utc);
            query = query.Where(d => d.DispatchDateUtc <= e);
        }

        var dispatches = await query.OrderByDescending(d => d.DispatchDateUtc).ToListAsync(ct);
        var ids = dispatches.Select(d => d.Id).ToList();

        var linesMap = ids.Count == 0
            ? new Dictionary<long, List<WarehouseOutboundItem>>()
            : (await _dbContext.WarehouseOutboundItems
                    .IgnoreQueryFilters()
                    .AsNoTracking()
                    .Where(i => !i.IsDeleted && ids.Contains(i.WarehouseOutboundDispatchId))
                    .ToListAsync(ct))
                .GroupBy(i => i.WarehouseOutboundDispatchId)
                .ToDictionary(g => g.Key, g => g.ToList());

        var items = new List<RequisitionByUserItemWave02Dto>(dispatches.Count);
        foreach (var d in dispatches)
        {
            linesMap.TryGetValue(d.Id, out var dLines);
            dLines ??= [];

            if (!string.IsNullOrWhiteSpace(articleSearch))
            {
                var term = articleSearch.Trim();
                if (!dLines.Any(l => l.ProductCode.Contains(term, StringComparison.OrdinalIgnoreCase)
                    || l.Description.Contains(term, StringComparison.OrdinalIgnoreCase)))
                {
                    continue;
                }
            }

            var summary = string.Join(", ", dLines.Take(3).Select(l => $"{l.ProductCode} ({l.QuantityDispatched:0.##})"));
            items.Add(new RequisitionByUserItemWave02Dto(
                d.Id,
                d.DispatchFolio,
                d.RequestedByEmployeeName,
                d.DispatchedByEmployeeName,
                d.VehicleEconomicNumber,
                d.DispatchDateUtc,
                d.Status.ToString(),
                d.TotalCostValue,
                dLines.Count,
                summary));
        }

        return Result<RequisitionsByUserReportWave02Dto>.Success(
            new RequisitionsByUserReportWave02Dto(companyId, normalizedMode, items.Count, items.Sum(i => i.TotalCostValue), items));
    }
}
