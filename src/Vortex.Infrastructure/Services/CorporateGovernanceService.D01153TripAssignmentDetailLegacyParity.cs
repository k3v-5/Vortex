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
    public async Task<Result<List<TripAssignmentDetailLegacyDto>>> ListTripAssignmentDetailsLegacyAsync(
        int companyId,
        string? tripNumber = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<TripAssignmentDetailLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.TripAssignmentDetailHeaderRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(tripNumber))
        {
            var term = tripNumber.Trim();
            query = query.Where(x => x.TripNumber.Contains(term));
        }

        var headers = await query.OrderByDescending(x => x.Id).ToListAsync(ct);
        var results = new List<TripAssignmentDetailLegacyDto>(headers.Count);
        foreach (var h in headers)
        {
            results.Add(await BuildTripAssignmentDtoAsync(companyId, h, ct));
        }

        return Result<List<TripAssignmentDetailLegacyDto>>.Success(results);
    }

    public async Task<Result<TripAssignmentDetailLegacyDto>> GetTripAssignmentDetailByIdLegacyAsync(
        int companyId,
        int headerId,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || headerId <= 0)
            return Result<TripAssignmentDetailLegacyDto>.Failure("CompanyId y HeaderId son obligatorios.", "VALIDATION_ERROR");

        var header = await _dbContext.TripAssignmentDetailHeaderRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == headerId, ct);

        if (header == null)
            return Result<TripAssignmentDetailLegacyDto>.Failure("No se encontró el detalle de asignación.", "NOT_FOUND");

        return Result<TripAssignmentDetailLegacyDto>.Success(await BuildTripAssignmentDtoAsync(companyId, header, ct));
    }

    public async Task<Result<TripAssignmentDetailLegacyDto>> UpsertTripAssignmentDetailLegacyAsync(
        UpsertTripAssignmentDetailLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertTripAssignmentDetailLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<TripAssignmentDetailLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var nowUtc = DateTime.UtcNow;
        var trip = request.TripNumber.Trim();
        var existing = await _dbContext.TripAssignmentDetailHeaderRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.TripNumber == trip, ct);

        decimal loadedKms = 0m;
        decimal emptyKms = 0m;
        var segmentIdsIncluded = new HashSet<int>();
        foreach (var seg in request.Segments)
        {
            segmentIdsIncluded.Add(seg.SegmentId);
            if (string.Equals(seg.MovementType.Trim(), "CARGADO", StringComparison.OrdinalIgnoreCase))
                loadedKms += seg.Kms;
            else
                emptyKms += seg.Kms;
        }

        // Legacy rule: Casetas already included within an assigned segment (DeductedFromSegmentId present in segments) are deducted.
        var activeTolls = request.TollBooths
            .Where(t => !t.DeductedFromSegmentId.HasValue || !segmentIdsIncluded.Contains(t.DeductedFromSegmentId.Value))
            .ToList();
        var totalTollsCost = activeTolls.Sum(t => t.TollCost);
        var totalKms = loadedKms + emptyKms;

        if (existing == null)
        {
            existing = new TripAssignmentDetailHeaderRecord
            {
                CompanyId = request.CompanyId,
                TripNumber = trip,
                CreatedBy = request.User.Trim(),
                CreatedAtUtc = nowUtc
            };
            _dbContext.TripAssignmentDetailHeaderRecords.Add(existing);
        }

        existing.UnitCode = request.UnitCode.Trim();
        existing.DollyCode = request.DollyCode?.Trim();
        existing.BusinessUnit = request.BusinessUnit?.Trim();
        existing.Trailer1Code = request.Trailer1Code?.Trim();
        existing.Trailer2Code = request.Trailer2Code?.Trim();
        existing.DriverName = request.DriverName.Trim();
        existing.DriverAdvanceAmount = request.DriverAdvanceAmount;
        existing.AssistantName = request.AssistantName?.Trim();
        existing.AssistantAdvanceAmount = request.AssistantAdvanceAmount;
        existing.LoadedKms = loadedKms;
        existing.EmptyKms = emptyKms;
        existing.TotalKms = totalKms;
        existing.DieselCost = request.DieselCost;
        existing.TotalTollsCost = totalTollsCost;
        existing.EstimatedDepartureUtc = request.EstimatedDepartureUtc;
        existing.EstimatedArrivalUtc = request.EstimatedArrivalUtc;
        existing.IsMatchedEmpate = request.IsMatchedEmpate;
        existing.SpecialConsiderations = request.SpecialConsiderations?.Trim();
        existing.Comments = request.Comments?.Trim();
        existing.UpdatedBy = request.User.Trim();
        existing.UpdatedAtUtc = nowUtc;
        await _dbContext.SaveChangesAsync(ct);

        var oldSegments = await _dbContext.TripAssignmentDetailSegmentRecords
            .Where(s => !s.IsDeleted && s.CompanyId == request.CompanyId && s.TripAssignmentDetailHeaderId == existing.Id)
            .ToListAsync(ct);
        foreach (var old in oldSegments)
        {
            old.IsDeleted = true;
            old.DeletedAtUtc = nowUtc;
            old.DeletedBy = request.User.Trim();
        }

        var oldTolls = await _dbContext.TripAssignmentDetailTollBoothRecords
            .Where(t => !t.IsDeleted && t.CompanyId == request.CompanyId && t.TripAssignmentDetailHeaderId == existing.Id)
            .ToListAsync(ct);
        foreach (var old in oldTolls)
        {
            old.IsDeleted = true;
            old.DeletedAtUtc = nowUtc;
            old.DeletedBy = request.User.Trim();
        }

        foreach (var seg in request.Segments)
        {
            _dbContext.TripAssignmentDetailSegmentRecords.Add(new TripAssignmentDetailSegmentRecord
            {
                CompanyId = request.CompanyId,
                TripAssignmentDetailHeaderId = existing.Id,
                SegmentId = seg.SegmentId,
                SegmentOrder = seg.SegmentOrder,
                SegmentName = seg.SegmentName.Trim(),
                MovementType = seg.MovementType.Trim().ToUpperInvariant(),
                Kms = seg.Kms,
                IsCriticalRoute = seg.IsCriticalRoute,
                CreatedBy = request.User.Trim(),
                CreatedAtUtc = nowUtc
            });
        }

        foreach (var toll in request.TollBooths)
        {
            bool activeInSummary = !toll.DeductedFromSegmentId.HasValue || !segmentIdsIncluded.Contains(toll.DeductedFromSegmentId.Value);
            _dbContext.TripAssignmentDetailTollBoothRecords.Add(new TripAssignmentDetailTollBoothRecord
            {
                CompanyId = request.CompanyId,
                TripAssignmentDetailHeaderId = existing.Id,
                TollBoothId = toll.TollBoothId,
                TollBoothName = toll.TollBoothName.Trim(),
                TollCost = toll.TollCost,
                DeductedFromSegmentId = toll.DeductedFromSegmentId,
                IsActiveInSummary = activeInSummary,
                CreatedBy = request.User.Trim(),
                CreatedAtUtc = nowUtc
            });
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<TripAssignmentDetailLegacyDto>.Success(await BuildTripAssignmentDtoAsync(request.CompanyId, existing, ct));
    }

    public async Task<Result<List<ContainerSizeCatalogLegacyDto>>> ListContainerSizesLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<ContainerSizeCatalogLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var rows = await _dbContext.ContainerSizeCatalogRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.IsActive)
            .OrderBy(x => x.SizeCode)
            .ToListAsync(ct);

        return Result<List<ContainerSizeCatalogLegacyDto>>.Success(rows
            .Select(x => new ContainerSizeCatalogLegacyDto(x.Id, x.CompanyId, x.SizeCode, x.Description, x.IsActive))
            .ToList());
    }

    public async Task<Result<ContainerSizeCatalogLegacyDto>> UpsertContainerSizeLegacyAsync(
        UpsertContainerSizeCatalogLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertContainerSizeCatalogLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<ContainerSizeCatalogLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var code = request.SizeCode.Trim().ToUpperInvariant();
        var nowUtc = DateTime.UtcNow;
        var existing = await _dbContext.ContainerSizeCatalogRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.SizeCode == code, ct);

        if (existing == null)
        {
            existing = new ContainerSizeCatalogRecord
            {
                CompanyId = request.CompanyId,
                SizeCode = code,
                CreatedBy = request.User.Trim(),
                CreatedAtUtc = nowUtc
            };
            _dbContext.ContainerSizeCatalogRecords.Add(existing);
        }

        existing.Description = request.Description.Trim();
        existing.IsActive = request.IsActive;
        existing.UpdatedBy = request.User.Trim();
        existing.UpdatedAtUtc = nowUtc;
        await _dbContext.SaveChangesAsync(ct);

        return Result<ContainerSizeCatalogLegacyDto>.Success(new ContainerSizeCatalogLegacyDto(
            existing.Id, existing.CompanyId, existing.SizeCode, existing.Description, existing.IsActive));
    }

    private async Task<TripAssignmentDetailLegacyDto> BuildTripAssignmentDtoAsync(
        int companyId,
        TripAssignmentDetailHeaderRecord h,
        CancellationToken ct)
    {
        var segments = await _dbContext.TripAssignmentDetailSegmentRecords
            .AsNoTracking()
            .Where(s => !s.IsDeleted && s.CompanyId == companyId && s.TripAssignmentDetailHeaderId == h.Id)
            .OrderBy(s => s.SegmentOrder)
            .ToListAsync(ct);

        var tolls = await _dbContext.TripAssignmentDetailTollBoothRecords
            .AsNoTracking()
            .Where(t => !t.IsDeleted && t.CompanyId == companyId && t.TripAssignmentDetailHeaderId == h.Id)
            .OrderBy(t => t.Id)
            .ToListAsync(ct);

        return new TripAssignmentDetailLegacyDto(
            h.Id, h.CompanyId, h.TripNumber, h.UnitCode, h.DollyCode, h.BusinessUnit,
            h.Trailer1Code, h.Trailer2Code, h.DriverName, h.DriverAdvanceAmount,
            h.AssistantName, h.AssistantAdvanceAmount, h.LoadedKms, h.EmptyKms, h.TotalKms,
            h.DieselCost, h.TotalTollsCost, h.EstimatedDepartureUtc, h.EstimatedArrivalUtc,
            h.IsMatchedEmpate, h.SpecialConsiderations, h.Comments, h.Status,
            segments.Select(s => new TripAssignmentSegmentItemLegacyDto(s.Id, s.SegmentId, s.SegmentOrder, s.SegmentName, s.MovementType, s.Kms, s.IsCriticalRoute)).ToList(),
            tolls.Select(t => new TripAssignmentTollBoothItemLegacyDto(t.Id, t.TollBoothId, t.TollBoothName, t.TollCost, t.DeductedFromSegmentId, t.IsActiveInSummary)).ToList());
    }
}
