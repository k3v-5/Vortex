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

public partial class WorkshopService
{
    public async Task<Result<IReadOnlyList<DollyMaintenanceAlertRowDto>>> ListDollyMaintenanceAlertsLegacyAsync(
        int companyId,
        string? dollyNumber = null,
        string? operationalStatus = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<DollyMaintenanceAlertRowDto>>.Failure("Empresa requerida.");

        var query = _dbContext.DollyMaintenanceAlertRecords
            .AsNoTracking()
            .Where(d => d.CompanyId == companyId && !d.IsDeleted);

        if (!string.IsNullOrWhiteSpace(dollyNumber))
        {
            string dn = dollyNumber.Trim();
            query = query.Where(d => d.DollyNumber.Contains(dn));
        }

        if (!string.IsNullOrWhiteSpace(operationalStatus) && !string.Equals(operationalStatus.Trim(), "TODOS", StringComparison.OrdinalIgnoreCase))
        {
            string st = operationalStatus.Trim().ToUpperInvariant();
            query = query.Where(d => d.OperationalStatus.ToUpper() == st);
        }

        var rows = await query
            .OrderBy(d => d.IsResolved)
            .ThenBy(d => d.DollyNumber)
            .Select(d => MapDollyAlertDto(d))
            .ToListAsync(ct);

        return Result<IReadOnlyList<DollyMaintenanceAlertRowDto>>.Success(rows);
    }

    public async Task<Result<DollyMaintenanceAlertRowDto>> ResolveDollyMaintenanceAlertLegacyAsync(
        int companyId,
        int alertId,
        string actor,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<DollyMaintenanceAlertRowDto>.Failure("Empresa requerida.");

        var alert = await _dbContext.DollyMaintenanceAlertRecords
            .FirstOrDefaultAsync(d => d.CompanyId == companyId && d.Id == alertId && !d.IsDeleted, ct);
        if (alert is null)
            return Result<DollyMaintenanceAlertRowDto>.Failure("Alerta de mantenimiento de dolly no encontrada.", "NOT_FOUND");

        string cleanActor = string.IsNullOrWhiteSpace(actor) ? "SYSTEM" : actor.Trim();
        var now = DateTime.UtcNow;

        alert.IsResolved = true;
        alert.OperationalStatus = "ATENDIDA";
        alert.ResolvedBy = cleanActor;
        alert.ResolvedAtUtc = now;
        alert.UpdatedBy = cleanActor;
        alert.UpdatedAtUtc = now;

        await _dbContext.SaveChangesAsync(ct);
        return Result<DollyMaintenanceAlertRowDto>.Success(MapDollyAlertDto(alert));
    }

    public async Task<Result<IReadOnlyList<TireWarehouseOptionDto>>> ListTireWarehousesLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<TireWarehouseOptionDto>>.Failure("Empresa requerida.");

        long cidLong = companyId;
        var storeOptions = await _dbContext.WarehouseStores
            .AsNoTracking()
            .Where(w => w.CompanyId == cidLong && !w.IsDeleted && w.IsActive)
            .Select(w => new { Id = (int)w.Id, w.Name })
            .ToListAsync(ct);

        var stockOptions = await _dbContext.TireWarehouseStockLegacyRecords
            .AsNoTracking()
            .Where(t => t.CompanyId == companyId && !t.IsDeleted && t.IsActive)
            .Select(t => new { Id = t.WarehouseId, Name = t.WarehouseName })
            .Distinct()
            .ToListAsync(ct);

        var merged = storeOptions
            .Concat(stockOptions)
            .GroupBy(x => x.Id)
            .Select(g => new TireWarehouseOptionDto(g.Key, g.First().Name))
            .OrderBy(x => x.Name)
            .ToList();

        return Result<IReadOnlyList<TireWarehouseOptionDto>>.Success(merged);
    }

    public async Task<Result<IReadOnlyList<TireWarehouseStockRowDto>>> ListTireWarehouseStockLegacyAsync(
        TireWarehouseStockFilterRequest filter,
        CancellationToken ct = default)
    {
        if (filter.CompanyId <= 0)
            return Result<IReadOnlyList<TireWarehouseStockRowDto>>.Failure("Empresa requerida.");

        var query = _dbContext.TireWarehouseStockLegacyRecords
            .AsNoTracking()
            .Where(t => t.CompanyId == filter.CompanyId && !t.IsDeleted && t.IsActive);

        if (filter.WarehouseId.HasValue && filter.WarehouseId.Value > 0)
            query = query.Where(t => t.WarehouseId == filter.WarehouseId.Value);

        if (!string.IsNullOrWhiteSpace(filter.SubWarehouse))
        {
            string sw = StripLegacyCommas(filter.SubWarehouse);
            query = query.Where(t => t.SubWarehouseName.Contains(sw));
        }

        if (filter.TireRecordId.HasValue && filter.TireRecordId.Value > 0)
            query = query.Where(t => t.Id == filter.TireRecordId.Value);

        if (!string.IsNullOrWhiteSpace(filter.Code))
        {
            string code = StripLegacyCommas(filter.Code);
            query = query.Where(t => t.TireCode.Contains(code));
        }

        if (!string.IsNullOrWhiteSpace(filter.Dot))
        {
            string dot = StripLegacyCommas(filter.Dot);
            query = query.Where(t => t.DotSerialNumber.Contains(dot));
        }

        if (!string.IsNullOrWhiteSpace(filter.Name))
        {
            string name = StripLegacyCommas(filter.Name);
            query = query.Where(t => t.TireName.Contains(name));
        }

        if (!string.IsNullOrWhiteSpace(filter.Brand))
        {
            string brand = StripLegacyCommas(filter.Brand);
            query = query.Where(t => t.Brand.Contains(brand));
        }

        if (!string.IsNullOrWhiteSpace(filter.Supplier))
        {
            string supplier = StripLegacyCommas(filter.Supplier);
            query = query.Where(t => t.SupplierName.Contains(supplier));
        }

        if (!string.IsNullOrWhiteSpace(filter.UnitEconomicNumber))
        {
            string unit = StripLegacyCommas(filter.UnitEconomicNumber);
            query = query.Where(t => t.UnitEconomicNumber != null && t.UnitEconomicNumber.Contains(unit));
        }

        if (filter.StartDate.HasValue)
        {
            var start = filter.StartDate.Value.Date;
            query = query.Where(t => t.EntryDateUtc >= start);
        }

        if (filter.EndDate.HasValue)
        {
            var end = filter.EndDate.Value.Date.AddDays(1).AddTicks(-1);
            query = query.Where(t => t.EntryDateUtc <= end);
        }

        var rows = await query
            .OrderByDescending(t => t.EntryDateUtc)
            .ThenBy(t => t.TireCode)
            .Select(t => new TireWarehouseStockRowDto(
                t.Id,
                t.CompanyId,
                t.WarehouseId,
                t.WarehouseName,
                t.SubWarehouseName,
                t.TireCode,
                t.DotSerialNumber,
                t.TireName,
                t.Brand,
                t.SupplierName,
                t.UnitEconomicNumber,
                t.EntryDateUtc,
                t.TreadDepthMm,
                t.UnitCost,
                t.Status))
            .ToListAsync(ct);

        return Result<IReadOnlyList<TireWarehouseStockRowDto>>.Success(rows);
    }

    private static string StripLegacyCommas(string value) =>
        value.Replace(",", string.Empty, StringComparison.Ordinal).Trim();

    private static DollyMaintenanceAlertRowDto MapDollyAlertDto(DollyMaintenanceAlertRecord d) => new(
        d.Id,
        d.CompanyId,
        d.DollyId,
        d.DollyNumber,
        d.DollyType,
        d.FifthWheelSlackMm,
        d.DrawbarEyeCondition,
        d.SafetyChainsStatus,
        d.AirBrakeResponseMs,
        d.OperationalStatus,
        d.IsResolved,
        d.ResolvedBy,
        d.ResolvedAtUtc);
}
