using System;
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
    public async Task<Result<TripRouteDetailReportLegacyDto>> QueryTripRouteDetailLegacyAsync(
        int companyId,
        int bitacoraId,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || bitacoraId <= 0)
            return Result<TripRouteDetailReportLegacyDto>.Failure("CompanyId y BitacoraId son obligatorios.", "VALIDATION_ERROR");

        var segments = await _context.TripRouteDetailSegmentRecords
            .AsNoTracking()
            .Where(s => !s.IsDeleted && s.CompanyId == companyId && s.BitacoraId == bitacoraId)
            .OrderBy(s => s.SegmentOrder)
            .ToListAsync(ct);

        var tolls = await _context.TripRouteDetailTollRecords
            .AsNoTracking()
            .Where(t => !t.IsDeleted && t.CompanyId == companyId && t.BitacoraId == bitacoraId)
            .OrderBy(t => t.Id)
            .ToListAsync(ct);

        string tripRef = segments.Count > 0 ? segments[0].TripReference : string.Empty;
        decimal loadedPay = segments.Count > 0 ? segments[0].LoadedDriverPayKms : 0m;
        decimal emptyPay = segments.Count > 0 ? segments[0].EmptyDriverPayKms : 0m;
        decimal totalKms = segments.Sum(s => s.Kms);
        decimal totalTolls = tolls.Sum(t => t.Amount);
        decimal cashTolls = tolls.Where(t => !t.HasAgreement).Sum(t => t.Amount);
        decimal agreementTolls = totalTolls - cashTolls;

        return Result<TripRouteDetailReportLegacyDto>.Success(new TripRouteDetailReportLegacyDto(
            bitacoraId,
            tripRef,
            totalKms,
            loadedPay,
            emptyPay,
            totalTolls,
            cashTolls,
            agreementTolls,
            segments.Select(s => new TripRouteDetailSegmentItemLegacyDto(
                s.Id, s.SegmentOrder, s.SegmentName, s.MovementType, s.Kms, s.IsCriticalRoute, s.FoundRouteId)).ToList(),
            tolls.Select(t => new TripRouteDetailTollItemLegacyDto(
                t.Id, t.SegmentName, t.TollBoothName, t.Amount, t.HasAgreement)).ToList()));
    }

    public async Task<Result<TripRouteDetailReportLegacyDto>> UpsertTripRouteDetailLegacyAsync(
        UpsertTripRouteDetailLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertTripRouteDetailLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<TripRouteDetailReportLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var nowUtc = DateTime.UtcNow;
        var actor = request.User.Trim();

        var oldSegments = await _context.TripRouteDetailSegmentRecords
            .Where(s => !s.IsDeleted && s.CompanyId == request.CompanyId && s.BitacoraId == request.BitacoraId)
            .ToListAsync(ct);
        foreach (var old in oldSegments)
        {
            old.IsDeleted = true;
            old.DeletedAtUtc = nowUtc;
            old.DeletedBy = actor;
        }

        var oldTolls = await _context.TripRouteDetailTollRecords
            .Where(t => !t.IsDeleted && t.CompanyId == request.CompanyId && t.BitacoraId == request.BitacoraId)
            .ToListAsync(ct);
        foreach (var old in oldTolls)
        {
            old.IsDeleted = true;
            old.DeletedAtUtc = nowUtc;
            old.DeletedBy = actor;
        }

        foreach (var seg in request.Segments)
        {
            _context.TripRouteDetailSegmentRecords.Add(new TripRouteDetailSegmentRecord
            {
                CompanyId = request.CompanyId,
                BitacoraId = request.BitacoraId,
                TripReference = request.TripReference.Trim(),
                SegmentOrder = seg.SegmentOrder,
                SegmentName = seg.SegmentName.Trim(),
                MovementType = seg.MovementType.Trim().ToUpperInvariant(),
                Kms = seg.Kms,
                IsCriticalRoute = seg.IsCriticalRoute,
                FoundRouteId = seg.FoundRouteId,
                LoadedDriverPayKms = request.LoadedDriverPayKms,
                EmptyDriverPayKms = request.EmptyDriverPayKms,
                CreatedBy = actor,
                CreatedAtUtc = nowUtc
            });
        }

        foreach (var toll in request.Tolls)
        {
            _context.TripRouteDetailTollRecords.Add(new TripRouteDetailTollRecord
            {
                CompanyId = request.CompanyId,
                BitacoraId = request.BitacoraId,
                SegmentName = toll.SegmentName.Trim(),
                TollBoothName = toll.TollBoothName.Trim(),
                Amount = toll.Amount,
                HasAgreement = toll.HasAgreement,
                CreatedBy = actor,
                CreatedAtUtc = nowUtc
            });
        }

        await _context.SaveChangesAsync(ct);
        return await QueryTripRouteDetailLegacyAsync(request.CompanyId, request.BitacoraId, ct);
    }
}
