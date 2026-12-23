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
    public async Task<Result<List<LocalityGeoMapLegacyDto>>> QueryLocalitiesGeoMapLegacyAsync(
        int companyId,
        string? filter = null,
        string? state = null,
        bool? hasGeofence = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<LocalityGeoMapLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _context.LocalityGeoMapLegacyRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.Latitude.HasValue && x.Longitude.HasValue);

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var term = filter.Trim();
            query = query.Where(x =>
                x.LocalityCode.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                x.Name.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                x.State.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(state))
            query = query.Where(x => x.State.Equals(state.Trim(), StringComparison.OrdinalIgnoreCase));

        if (hasGeofence.HasValue)
            query = query.Where(x => x.HasGeofence == hasGeofence.Value);

        var rows = await query.OrderBy(x => x.State).ThenBy(x => x.Name).ToListAsync(ct);
        var items = rows.Select(x => new LocalityGeoMapLegacyDto(
            x.Id, x.CompanyId, x.LocalityCode, x.Name, x.State, x.PostalCode, x.HubType,
            x.Latitude!.Value, x.Longitude!.Value, x.HasGeofence, x.IsActive)).ToList();

        return Result<List<LocalityGeoMapLegacyDto>>.Success(items);
    }

    public async Task<Result<LocalityGeoMapLegacyDto>> UpsertLocalityGeoMapLegacyAsync(
        UpsertLocalityGeoMapLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertLocalityGeoMapLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<LocalityGeoMapLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        if (!request.Latitude.HasValue || !request.Longitude.HasValue)
            return Result<LocalityGeoMapLegacyDto>.Failure("Latitud y Longitud son obligatorias para localizar el nodo.", "MISSING_COORDINATES");

        var code = request.LocalityCode.Trim().ToUpperInvariant();
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var entity = await _context.LocalityGeoMapLegacyRecords
            .FirstOrDefaultAsync(x => x.CompanyId == request.CompanyId && x.LocalityCode == code && !x.IsDeleted, ct);

        if (entity == null)
        {
            entity = new LocalityGeoMapLegacyRecord
            {
                CompanyId = request.CompanyId,
                LocalityCode = code,
                CreatedBy = actor
            };
            _context.LocalityGeoMapLegacyRecords.Add(entity);
        }

        entity.Name = request.Name.Trim();
        entity.State = request.State.Trim();
        entity.PostalCode = request.PostalCode.Trim();
        entity.HubType = string.IsNullOrWhiteSpace(request.HubType) ? "OPERATIVO" : request.HubType.Trim().ToUpperInvariant();
        entity.Latitude = request.Latitude;
        entity.Longitude = request.Longitude;
        entity.HasGeofence = request.HasGeofence;
        entity.IsActive = request.IsActive;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = actor;

        await _context.SaveChangesAsync(ct);
        return Result<LocalityGeoMapLegacyDto>.Success(new LocalityGeoMapLegacyDto(
            entity.Id, entity.CompanyId, entity.LocalityCode, entity.Name, entity.State, entity.PostalCode,
            entity.HubType, entity.Latitude!.Value, entity.Longitude!.Value, entity.HasGeofence, entity.IsActive));
    }

    public async Task<Result<PreBitacoraRouteSummaryLegacyDto>> QueryPreBitacoraRouteSummaryLegacyAsync(
        int companyId,
        int preBitacoraId,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || preBitacoraId <= 0)
            return Result<PreBitacoraRouteSummaryLegacyDto>.Failure("CompanyId y PreBitacoraId son obligatorios.", "VALIDATION_ERROR");

        var rows = await _context.PreBitacoraRouteSegmentLegacyRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.PreBitacoraId == preBitacoraId)
            .OrderBy(x => x.SequenceOrder).ThenBy(x => x.Id)
            .ToListAsync(ct);

        return Result<PreBitacoraRouteSummaryLegacyDto>.Success(BuildRouteSummary(preBitacoraId, rows));
    }

    public async Task<Result<PreBitacoraRouteSummaryLegacyDto>> AddPreBitacoraRouteSegmentLegacyAsync(
        AddPreBitacoraRouteSegmentLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new AddPreBitacoraRouteSegmentLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<PreBitacoraRouteSummaryLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var nextSeq = await _context.PreBitacoraRouteSegmentLegacyRecords
            .CountAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.PreBitacoraId == request.PreBitacoraId, ct) + 1;

        var cashToll = Math.Max(0m, request.TotalTollAmount - request.AgreementTollAmount);
        var entity = new PreBitacoraRouteSegmentLegacyRecord
        {
            CompanyId = request.CompanyId,
            PreBitacoraId = request.PreBitacoraId,
            SegmentId = request.SegmentId,
            SegmentCode = request.SegmentCode.Trim().ToUpperInvariant(),
            OriginLocalityName = request.OriginLocalityName.Trim(),
            DestinationLocalityName = request.DestinationLocalityName.Trim(),
            MovementType = string.Equals(request.MovementType, "VACIO", StringComparison.OrdinalIgnoreCase) ? "VACIO" : "CARGADO",
            DistanceKm = request.DistanceKm,
            TotalTollAmount = request.TotalTollAmount,
            AgreementTollAmount = request.AgreementTollAmount,
            CashTollAmount = cashToll,
            IsCriticalRoute = request.IsCriticalRoute,
            SequenceOrder = nextSeq,
            CreatedBy = actor,
            UpdatedAtUtc = DateTime.UtcNow,
            UpdatedBy = actor
        };

        _context.PreBitacoraRouteSegmentLegacyRecords.Add(entity);
        await _context.SaveChangesAsync(ct);
        return await QueryPreBitacoraRouteSummaryLegacyAsync(request.CompanyId, request.PreBitacoraId, ct);
    }

    public async Task<Result<PreBitacoraRouteSummaryLegacyDto>> RegeneratePreBitacoraRouteLegacyAsync(
        RegeneratePreBitacoraRouteLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || request.PreBitacoraId <= 0)
            return Result<PreBitacoraRouteSummaryLegacyDto>.Failure("CompanyId y PreBitacoraId son obligatorios.", "VALIDATION_ERROR");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var existing = await _context.PreBitacoraRouteSegmentLegacyRecords
            .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.PreBitacoraId == request.PreBitacoraId)
            .ToListAsync(ct);

        foreach (var item in existing)
        {
            item.IsDeleted = true;
            item.DeletedAtUtc = DateTime.UtcNow;
            item.DeletedBy = actor;
        }

        int seq = 1;
        foreach (var seg in request.SuggestedSegments)
        {
            var cashToll = Math.Max(0m, seg.TotalTollAmount - seg.AgreementTollAmount);
            _context.PreBitacoraRouteSegmentLegacyRecords.Add(new PreBitacoraRouteSegmentLegacyRecord
            {
                CompanyId = request.CompanyId,
                PreBitacoraId = request.PreBitacoraId,
                SegmentId = seg.SegmentId,
                SegmentCode = seg.SegmentCode.Trim().ToUpperInvariant(),
                OriginLocalityName = seg.OriginLocalityName.Trim(),
                DestinationLocalityName = seg.DestinationLocalityName.Trim(),
                MovementType = string.Equals(seg.MovementType, "VACIO", StringComparison.OrdinalIgnoreCase) ? "VACIO" : "CARGADO",
                DistanceKm = seg.DistanceKm,
                TotalTollAmount = seg.TotalTollAmount,
                AgreementTollAmount = seg.AgreementTollAmount,
                CashTollAmount = cashToll,
                IsCriticalRoute = seg.IsCriticalRoute,
                SequenceOrder = seq++,
                CreatedBy = actor,
                UpdatedAtUtc = DateTime.UtcNow,
                UpdatedBy = actor
            });
        }

        await _context.SaveChangesAsync(ct);
        return await QueryPreBitacoraRouteSummaryLegacyAsync(request.CompanyId, request.PreBitacoraId, ct);
    }

    public async Task<Result<PreBitacoraRouteSummaryLegacyDto>> DeletePreBitacoraRouteSegmentLegacyAsync(
        int companyId,
        int segmentRecordId,
        string user,
        CancellationToken ct = default)
    {
        var entity = await _context.PreBitacoraRouteSegmentLegacyRecords
            .FirstOrDefaultAsync(x => x.Id == segmentRecordId && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (entity == null)
            return Result<PreBitacoraRouteSummaryLegacyDto>.Failure($"Tramo #{segmentRecordId} no encontrado.", "NOT_FOUND");

        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _context.SaveChangesAsync(ct);
        return await QueryPreBitacoraRouteSummaryLegacyAsync(companyId, entity.PreBitacoraId, ct);
    }

    private static PreBitacoraRouteSummaryLegacyDto BuildRouteSummary(int preBitacoraId, List<PreBitacoraRouteSegmentLegacyRecord> rows)
    {
        var items = rows.Select(x => new PreBitacoraRouteSegmentLegacyDto(
            x.Id, x.CompanyId, x.PreBitacoraId, x.SegmentId, x.SegmentCode, x.OriginLocalityName,
            x.DestinationLocalityName, x.MovementType, x.DistanceKm, x.TotalTollAmount,
            x.CashTollAmount, x.AgreementTollAmount, x.IsCriticalRoute, x.SequenceOrder)).ToList();

        return new PreBitacoraRouteSummaryLegacyDto(
            preBitacoraId,
            items.Count,
            items.Sum(i => i.DistanceKm),
            items.Sum(i => i.TotalTollAmount),
            items.Sum(i => i.CashTollAmount),
            items.Sum(i => i.AgreementTollAmount),
            items);
    }
}
