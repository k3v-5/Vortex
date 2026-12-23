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
    public async Task<Result<List<AvlAssetLastPositionLegacyDto>>> QueryAvlAssetLastPositionsLegacyAsync(
        int companyId,
        string? assetName = null,
        int? ignitionState = null,
        string? locationFilter = null,
        decimal? maxDistanceKm = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<AvlAssetLastPositionLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _context.AvlAssetLastPositionLegacyRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(assetName))
        {
            var term = assetName.Trim().ToUpperInvariant();
            query = query.Where(x => x.AssetName.ToUpper().Contains(term));
        }

        if (ignitionState == 1)
            query = query.Where(x => x.IgnitionOn);
        else if (ignitionState == 0)
            query = query.Where(x => !x.IgnitionOn);

        if (!string.IsNullOrWhiteSpace(locationFilter))
        {
            var loc = locationFilter.Trim().ToUpperInvariant();
            query = query.Where(x => x.LocationDescription.ToUpper().Contains(loc));
        }

        if (maxDistanceKm.HasValue && maxDistanceKm.Value > 0)
            query = query.Where(x => x.DistanceKm <= maxDistanceKm.Value);

        var rows = await query.OrderBy(x => x.AssetName).ThenByDescending(x => x.PositionTimestampUtc).ToListAsync(ct);
        return Result<List<AvlAssetLastPositionLegacyDto>>.Success(rows.Select(MapAvlDto).ToList());
    }

    public async Task<Result<AvlAssetLastPositionLegacyDto>> SaveAvlAssetLastPositionLegacyAsync(
        SaveAvlAssetLastPositionLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SaveAvlAssetLastPositionLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<AvlAssetLastPositionLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        AvlAssetLastPositionLegacyRecord? entity = null;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            entity = await _context.AvlAssetLastPositionLegacyRecords
                .FirstOrDefaultAsync(x => x.Id == request.Id.Value && x.CompanyId == request.CompanyId, ct);
        }

        var actor = string.IsNullOrWhiteSpace(request.PerformedBy) ? "SYSTEM" : request.PerformedBy.Trim();
        if (entity is null)
        {
            entity = new AvlAssetLastPositionLegacyRecord
            {
                CompanyId = request.CompanyId,
                CreatedBy = actor
            };
            _context.AvlAssetLastPositionLegacyRecords.Add(entity);
        }
        else
        {
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = actor;
        }

        entity.MobileAssetId = request.MobileAssetId;
        entity.AssetName = request.AssetName.Trim().ToUpperInvariant();
        entity.IgnitionOn = request.IgnitionOn;
        entity.LocationDescription = request.LocationDescription?.Trim() ?? string.Empty;
        entity.Latitude = request.Latitude;
        entity.Longitude = request.Longitude;
        entity.RowColor = string.IsNullOrWhiteSpace(request.RowColor) ? "#" : request.RowColor.Trim();
        entity.PanicButtonCount = request.PanicButtonCount;
        entity.GsmSignalLevel = request.GsmSignalLevel;
        entity.DistanceKm = request.DistanceKm;
        entity.PositionTimestampUtc = request.PositionTimestampUtc ?? DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);
        return Result<AvlAssetLastPositionLegacyDto>.Success(MapAvlDto(entity));
    }

    private static AvlAssetLastPositionLegacyDto MapAvlDto(AvlAssetLastPositionLegacyRecord x) => new(
        x.Id, x.CompanyId, x.MobileAssetId, x.AssetName, x.IgnitionOn, x.LocationDescription,
        x.Latitude, x.Longitude, x.RowColor, x.PanicButtonCount, x.GsmSignalLevel, x.DistanceKm,
        x.PositionTimestampUtc,
        x.PanicButtonCount > 0 ? "PANIC" : !string.Equals(x.RowColor, "#", StringComparison.Ordinal) ? "COLOR_TAGGED" : "NORMAL");
}
