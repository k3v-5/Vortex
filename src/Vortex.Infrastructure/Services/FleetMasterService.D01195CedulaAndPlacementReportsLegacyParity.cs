using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class FleetMasterService
{
    public async Task<Result<TripCostCedulaReportResultLegacyDto>> QueryTripCostCedulaReportLegacyAsync(
        int companyId,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<TripCostCedulaReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var today = DateTime.UtcNow.Date;
        var start = DateTime.SpecifyKind((startDateUtc ?? new DateTime(today.Year, today.Month, 1)).Date, DateTimeKind.Utc);
        var rawEnd = endDateUtc ?? today.AddDays(1);
        var end = DateTime.SpecifyKind(rawEnd.TimeOfDay == TimeSpan.Zero ? rawEnd.Date.AddDays(1).AddTicks(-1) : rawEnd, DateTimeKind.Utc);

        var items = await _context.TripProfitabilities
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.CreatedAtUtc >= start && x.CreatedAtUtc <= end)
            .OrderByDescending(x => x.CreatedAtUtc)
            .ThenByDescending(x => x.Id)
            .Select(x => new TripCostCedulaReportItemLegacyDto(
                x.Id,
                x.CompanyId,
                x.TripFolio,
                x.AssignmentOrderId,
                x.FreightOrderId,
                x.CustomerName,
                x.Origin,
                x.Destination,
                x.TractorUnitCode,
                x.DriverFullName,
                x.TotalDistanceKm,
                x.FreightRevenue,
                x.DriverPayrollCost,
                x.DieselFuelCost,
                x.TollCost,
                x.AdministrativeExpensesCost,
                x.MaintenanceProjectedCost,
                x.TotalOperatingCost,
                x.ContributionMargin,
                x.NetProfitMarginPercentage,
                x.ClosureStatus.ToString(),
                x.CreatedAtUtc))
            .ToListAsync(ct);

        return Result<TripCostCedulaReportResultLegacyDto>.Success(
            new TripCostCedulaReportResultLegacyDto(
                companyId,
                start,
                end,
                items.Count,
                items.Sum(i => i.SubTotal),
                items.Sum(i => i.CostoBase),
                items.Sum(i => i.CostoDiesel),
                items.Sum(i => i.CostoCasetas),
                items.Sum(i => i.CostoStops),
                items));
    }

    public async Task<Result<IReadOnlyList<string>>> GetEquipmentPlacementOriginOptionsLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<string>>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var origins = await _context.FleetEquipmentPlacements
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && !string.IsNullOrEmpty(x.OriginLocationName))
            .Select(x => x.OriginLocationName)
            .Distinct()
            .OrderBy(x => x)
            .ToListAsync(ct);

        return Result<IReadOnlyList<string>>.Success(origins);
    }

    public async Task<Result<EquipmentPlacementReportResultLegacyDto>> QueryEquipmentPlacementsReportLegacyAsync(
        int companyId,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? unitCode = null,
        string? customerName = null,
        string? originLocation = null,
        string? destinationLocation = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<EquipmentPlacementReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var today = DateTime.UtcNow.Date;
        var start = DateTime.SpecifyKind((startDateUtc ?? new DateTime(today.Year, today.Month, 1)).Date, DateTimeKind.Utc);
        var rawEnd = endDateUtc ?? today.AddDays(1);
        var end = DateTime.SpecifyKind(rawEnd.TimeOfDay == TimeSpan.Zero ? rawEnd.Date.AddDays(1).AddTicks(-1) : rawEnd, DateTimeKind.Utc);

        var query = _context.FleetEquipmentPlacements
            .AsNoTracking()
            .Where(x => !x.IsDeleted
                && x.CompanyId == companyId
                && x.PlacementDateUtc >= start
                && x.PlacementDateUtc <= end);

        if (!string.IsNullOrWhiteSpace(unitCode))
        {
            var term = unitCode.Trim();
            query = query.Where(x => x.UnitCode.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(customerName))
        {
            var term = customerName.Trim();
            query = query.Where(x => x.CustomerName.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(originLocation))
        {
            var term = originLocation.Trim();
            query = query.Where(x => x.OriginLocationName.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(destinationLocation))
        {
            var term = destinationLocation.Trim();
            query = query.Where(x => x.DestinationLocationName.Contains(term));
        }

        var placements = await query
            .OrderByDescending(x => x.PlacementDateUtc)
            .ThenByDescending(x => x.Id)
            .ToListAsync(ct);

        var placementIds = placements.Select(p => p.Id).ToList();
        var operatorByPlacement = await _context.FleetEquipmentPlacementLegacyExtensions
            .AsNoTracking()
            .Where(e => !e.IsDeleted && e.CompanyId == companyId && placementIds.Contains(e.FleetEquipmentPlacementId))
            .OrderByDescending(e => e.Id)
            .ToListAsync(ct);

        var operatorLookup = operatorByPlacement
            .GroupBy(e => e.FleetEquipmentPlacementId)
            .ToDictionary(g => g.Key, g => g.First().OperatorName);

        var items = placements
            .Select(p => new EquipmentPlacementReportItemLegacyDto(
                p.Id,
                p.CompanyId,
                p.PlacementFolio,
                p.CustomerId,
                p.CustomerName,
                p.OriginLocationId,
                p.OriginLocationName,
                p.DestinationLocationName,
                p.UnitCode,
                p.TrailerCode,
                operatorLookup.TryGetValue(p.Id, out var opName) ? opName : string.Empty,
                p.PlacementDateUtc,
                p.TargetLoadingDateUtc,
                p.Status,
                p.TariffAmount,
                p.Currency,
                p.Observations))
            .ToList();

        var summary = items
            .GroupBy(i => new { i.CustomerName, i.OriginLocationName })
            .OrderBy(g => g.Key.CustomerName)
            .ThenBy(g => g.Key.OriginLocationName)
            .Select(g => new EquipmentPlacementSummaryItemLegacyDto(
                g.Key.CustomerName,
                g.Key.OriginLocationName,
                g.Count(),
                g.Count(x => string.Equals(x.Status, "PROGRAMADO", StringComparison.OrdinalIgnoreCase)),
                g.Count(x => string.Equals(x.Status, "DESPACHADO", StringComparison.OrdinalIgnoreCase)),
                g.Sum(x => x.TariffAmount)))
            .ToList();

        return Result<EquipmentPlacementReportResultLegacyDto>.Success(
            new EquipmentPlacementReportResultLegacyDto(
                companyId,
                start,
                end,
                items.Count,
                items.Count(i => string.Equals(i.Status, "DESPACHADO", StringComparison.OrdinalIgnoreCase)),
                items.Sum(i => i.TariffAmount),
                items,
                summary));
    }

    public async Task<Result<DispatchEquipmentPlacementResultLegacyDto>> DispatchEquipmentPlacementLegacyAsync(
        int companyId,
        int placementId,
        string? performedBy = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || placementId <= 0)
            return Result<DispatchEquipmentPlacementResultLegacyDto>.Failure("CompanyId y PlacementId son obligatorios.", "VALIDATION_ERROR");

        var entity = await _context.FleetEquipmentPlacements
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == placementId, ct);

        if (entity == null)
            return Result<DispatchEquipmentPlacementResultLegacyDto>.Failure("Registro de colocación no encontrado.", "NOT_FOUND");

        if (string.Equals(entity.Status, "CANCELADO", StringComparison.OrdinalIgnoreCase))
            return Result<DispatchEquipmentPlacementResultLegacyDto>.Failure("No se puede despachar una colocación cancelada.", "INVALID_STATUS");

        var actor = string.IsNullOrWhiteSpace(performedBy) ? "SYSTEM" : performedBy.Trim();
        var nowUtc = DateTime.UtcNow;

        entity.Status = "DESPACHADO";
        entity.UpdatedAtUtc = nowUtc;
        entity.UpdatedBy = actor;

        var extensions = await _context.FleetEquipmentPlacementLegacyExtensions
            .Where(e => !e.IsDeleted && e.CompanyId == companyId && e.FleetEquipmentPlacementId == placementId)
            .ToListAsync(ct);

        foreach (var ext in extensions)
        {
            ext.Status = "DESPACHADO";
            ext.UpdatedAtUtc = nowUtc;
            ext.UpdatedBy = actor;
        }

        await _context.SaveChangesAsync(ct);

        return Result<DispatchEquipmentPlacementResultLegacyDto>.Success(
            new DispatchEquipmentPlacementResultLegacyDto(
                entity.Id,
                entity.Status,
                "El registro fue despachado correctamente"));
    }
}
