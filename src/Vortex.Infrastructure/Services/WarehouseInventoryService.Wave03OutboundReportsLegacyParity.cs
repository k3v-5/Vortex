using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class WarehouseInventoryService
{
    public async Task<Result<WarehouseOutboundReportWave03Dto>> QueryWarehouseOutboundReportWave03Async(
        int companyId,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? unitCode = null,
        string? requestedBy = null,
        string? status = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<WarehouseOutboundReportWave03Dto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        long cid = companyId;
        var query = _dbContext.WarehouseOutboundDispatches
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(d => !d.IsDeleted && d.CompanyId == cid);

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

        if (!string.IsNullOrWhiteSpace(unitCode))
            query = query.Where(d => d.VehicleEconomicNumber.Contains(unitCode.Trim()));

        if (!string.IsNullOrWhiteSpace(requestedBy))
            query = query.Where(d => d.RequestedByEmployeeName.Contains(requestedBy.Trim()));

        var rows = await query.OrderByDescending(d => d.DispatchDateUtc).ToListAsync(ct);

        if (!string.IsNullOrWhiteSpace(status))
            rows = rows.Where(d => string.Equals(d.Status.ToString(), status.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();

        var ids = rows.Select(r => r.Id).ToList();
        var itemCounts = ids.Count == 0
            ? new Dictionary<long, int>()
            : await _dbContext.WarehouseOutboundItems
                .IgnoreQueryFilters()
                .AsNoTracking()
                .Where(i => !i.IsDeleted && ids.Contains(i.WarehouseOutboundDispatchId))
                .GroupBy(i => i.WarehouseOutboundDispatchId)
                .Select(g => new { g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Key, x => x.Count, ct);

        var items = rows.Select(d => new WarehouseOutboundItemWave03Dto(
            d.Id,
            d.DispatchFolio,
            d.DispatchType.ToString(),
            d.VehicleEconomicNumber,
            d.RequestedByEmployeeName,
            d.DispatchedByEmployeeName,
            d.DispatchDateUtc,
            d.Status.ToString(),
            d.TotalCostValue,
            itemCounts.TryGetValue(d.Id, out var c) ? c : 0)).ToList();

        return Result<WarehouseOutboundReportWave03Dto>.Success(
            new WarehouseOutboundReportWave03Dto(companyId, items.Count, items.Sum(i => i.TotalCostValue), items));
    }

    public async Task<Result<WarehouseOutboundMasterReportWave03Dto>> QueryWarehouseOutboundMasterReportWave03Async(
        int companyId,
        string? groupBy = "UNIT",
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        CancellationToken ct = default)
    {
        var baseRes = await QueryWarehouseOutboundReportWave03Async(companyId, startDateUtc, endDateUtc, ct: ct);
        if (!baseRes.IsSuccess)
            return Result<WarehouseOutboundMasterReportWave03Dto>.Failure(baseRes.Error ?? "Error.", baseRes.ErrorCode ?? "ERROR");

        var gb = string.IsNullOrWhiteSpace(groupBy) ? "UNIT" : groupBy.Trim().ToUpperInvariant();
        var groups = baseRes.Value!.Items
            .GroupBy(i => gb switch
            {
                "USER" => string.IsNullOrWhiteSpace(i.RequestedByEmployeeName) ? "SIN_USUARIO" : i.RequestedByEmployeeName,
                "DISPATCH_TYPE" => i.DispatchType,
                _ => string.IsNullOrWhiteSpace(i.VehicleEconomicNumber) ? "SIN_UNIDAD" : i.VehicleEconomicNumber
            })
            .OrderBy(g => g.Key)
            .Select(g => new WarehouseOutboundMasterGroupWave03Dto(
                g.Key,
                g.Count(),
                g.Sum(x => x.ItemCount),
                g.Sum(x => x.TotalCostValue)))
            .ToList();

        return Result<WarehouseOutboundMasterReportWave03Dto>.Success(
            new WarehouseOutboundMasterReportWave03Dto(companyId, gb, groups.Count, groups.Sum(g => g.TotalCostValue), groups));
    }
}
