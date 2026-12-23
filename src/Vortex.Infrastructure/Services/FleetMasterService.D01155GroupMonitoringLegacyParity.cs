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

public partial class FleetMasterService
{
    public async Task<Result<FleetUnitMonitoringResultLegacyDto>> QueryTrailerAvailabilityMonitoringLegacyAsync(
        int companyId,
        string? trailerType = null,
        string? unitNumber = null,
        string? clientName = null,
        string? originLocation = null,
        string? destinationLocation = null,
        DateTime? movementDateUtc = null,
        int? unitGroupId = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<FleetUnitMonitoringResultLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var baseQuery = _context.FleetUnitGroupMonitoringRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.UnitCategory == "REMOLQUE");

        var groups = await baseQuery
            .Select(x => new UnitGroupOptionLegacyDto(x.UnitGroupId, x.UnitGroupName))
            .Distinct()
            .OrderBy(g => g.UnitGroupName)
            .ToListAsync(ct);

        var query = baseQuery;
        if (!string.IsNullOrWhiteSpace(trailerType))
            query = query.Where(x => x.ClassificationOrType.Contains(trailerType.Trim()));
        if (!string.IsNullOrWhiteSpace(unitNumber))
            query = query.Where(x => x.EconomicNumber.Contains(unitNumber.Trim()));
        if (!string.IsNullOrWhiteSpace(clientName))
            query = query.Where(x => x.ClientName != null && x.ClientName.Contains(clientName.Trim()));
        if (!string.IsNullOrWhiteSpace(originLocation))
            query = query.Where(x => x.OriginLocation != null && x.OriginLocation.Contains(originLocation.Trim()));
        if (!string.IsNullOrWhiteSpace(destinationLocation))
            query = query.Where(x => x.DestinationLocation != null && x.DestinationLocation.Contains(destinationLocation.Trim()));
        if (movementDateUtc.HasValue)
        {
            var day = movementDateUtc.Value.Date;
            query = query.Where(x => x.MovementOrDispatchDateUtc.HasValue && x.MovementOrDispatchDateUtc.Value.Date == day);
        }
        if (unitGroupId.HasValue && unitGroupId.Value > 0)
            query = query.Where(x => x.UnitGroupId == unitGroupId.Value);

        var rows = await query.OrderBy(x => x.EconomicNumber).ToListAsync(ct);
        return Result<FleetUnitMonitoringResultLegacyDto>.Success(new FleetUnitMonitoringResultLegacyDto(
            groups, rows.Select(MapMonitoringDto).ToList()));
    }

    public async Task<Result<FleetUnitMonitoringResultLegacyDto>> QueryTractorAvailabilityMonitoringLegacyAsync(
        int companyId,
        string? classification = null,
        string? economicNumber = null,
        string? operatorName = null,
        string? routeName = null,
        DateTime? dispatchDateFromUtc = null,
        DateTime? dispatchDateToUtc = null,
        DateTime? routeEndDateFromUtc = null,
        DateTime? routeEndDateToUtc = null,
        string? clientName = null,
        int? unitGroupId = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<FleetUnitMonitoringResultLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var baseQuery = _context.FleetUnitGroupMonitoringRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.UnitCategory == "TRACTO");

        var groups = await baseQuery
            .Select(x => new UnitGroupOptionLegacyDto(x.UnitGroupId, x.UnitGroupName))
            .Distinct()
            .OrderBy(g => g.UnitGroupName)
            .ToListAsync(ct);

        var query = baseQuery;
        if (!string.IsNullOrWhiteSpace(classification))
            query = query.Where(x => x.ClassificationOrType.Contains(classification.Trim()));
        if (!string.IsNullOrWhiteSpace(economicNumber))
            query = query.Where(x => x.EconomicNumber.Contains(economicNumber.Trim()));
        if (!string.IsNullOrWhiteSpace(operatorName))
            query = query.Where(x => x.OperatorName != null && x.OperatorName.Contains(operatorName.Trim()));
        if (!string.IsNullOrWhiteSpace(routeName))
            query = query.Where(x => x.RouteName != null && x.RouteName.Contains(routeName.Trim()));
        if (dispatchDateFromUtc.HasValue)
            query = query.Where(x => x.MovementOrDispatchDateUtc >= dispatchDateFromUtc.Value);
        if (dispatchDateToUtc.HasValue)
            query = query.Where(x => x.MovementOrDispatchDateUtc <= dispatchDateToUtc.Value);
        if (routeEndDateFromUtc.HasValue)
            query = query.Where(x => x.RouteEndDateUtc >= routeEndDateFromUtc.Value);
        if (routeEndDateToUtc.HasValue)
            query = query.Where(x => x.RouteEndDateUtc <= routeEndDateToUtc.Value);
        if (!string.IsNullOrWhiteSpace(clientName))
            query = query.Where(x => x.ClientName != null && x.ClientName.Contains(clientName.Trim()));
        if (unitGroupId.HasValue && unitGroupId.Value > 0)
            query = query.Where(x => x.UnitGroupId == unitGroupId.Value);

        var rows = await query.OrderBy(x => x.EconomicNumber).ToListAsync(ct);
        return Result<FleetUnitMonitoringResultLegacyDto>.Success(new FleetUnitMonitoringResultLegacyDto(
            groups, rows.Select(MapMonitoringDto).ToList()));
    }

    public async Task<Result<FleetUnitMonitoringRowLegacyDto>> UpsertUnitMonitoringSnapshotLegacyAsync(
        UpsertFleetUnitMonitoringLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertFleetUnitMonitoringLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<FleetUnitMonitoringRowLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var nowUtc = DateTime.UtcNow;
        var category = request.UnitCategory.Trim().ToUpperInvariant();
        var eco = request.EconomicNumber.Trim().ToUpperInvariant();

        var existing = await _context.FleetUnitGroupMonitoringRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId
                && x.UnitCategory == category && x.EconomicNumber == eco, ct);

        if (existing == null)
        {
            existing = new FleetUnitGroupMonitoringRecord
            {
                CompanyId = request.CompanyId,
                UnitCategory = category,
                EconomicNumber = eco,
                CreatedBy = request.User.Trim(),
                CreatedAtUtc = nowUtc
            };
            _context.FleetUnitGroupMonitoringRecords.Add(existing);
        }

        existing.UnitGroupId = request.UnitGroupId;
        existing.UnitGroupName = request.UnitGroupName.Trim();
        existing.ClassificationOrType = request.ClassificationOrType.Trim();
        existing.OperatorName = request.OperatorName?.Trim();
        existing.ClientName = request.ClientName?.Trim();
        existing.RouteName = request.RouteName?.Trim();
        existing.OriginLocation = request.OriginLocation?.Trim();
        existing.DestinationLocation = request.DestinationLocation?.Trim();
        existing.MovementOrDispatchDateUtc = request.MovementOrDispatchDateUtc;
        existing.RouteEndDateUtc = request.RouteEndDateUtc;
        existing.RowColorHex = request.RowColorHex?.Trim();
        existing.MonitoringStatus = request.MonitoringStatus.Trim().ToUpperInvariant();
        existing.UpdatedBy = request.User.Trim();
        existing.UpdatedAtUtc = nowUtc;

        await _context.SaveChangesAsync(ct);
        return Result<FleetUnitMonitoringRowLegacyDto>.Success(MapMonitoringDto(existing));
    }

    private static FleetUnitMonitoringRowLegacyDto MapMonitoringDto(FleetUnitGroupMonitoringRecord x)
    {
        return new FleetUnitMonitoringRowLegacyDto(
            x.Id, x.CompanyId, x.UnitGroupId, x.UnitGroupName, x.UnitCategory,
            x.ClassificationOrType, x.EconomicNumber, x.OperatorName, x.ClientName,
            x.RouteName, x.OriginLocation, x.DestinationLocation,
            x.MovementOrDispatchDateUtc, x.RouteEndDateUtc, x.RowColorHex, x.MonitoringStatus);
    }
}
