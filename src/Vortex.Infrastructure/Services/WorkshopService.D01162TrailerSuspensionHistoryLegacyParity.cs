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

public partial class WorkshopService
{
    public async Task<Result<List<TrailerSuspensionHistoryLegacyDto>>> QueryTrailerSuspensionHistoryLegacyAsync(
        int companyId,
        string? trailerNumber = null,
        string? status = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<TrailerSuspensionHistoryLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.TrailerSuspensionHistoryRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(trailerNumber))
            query = query.Where(x => x.TrailerNumber.Contains(trailerNumber.Trim()));

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(x => x.Status == status.Trim().ToUpperInvariant());

        var rows = await query.OrderByDescending(x => x.InspectionDateUtc).ThenByDescending(x => x.Id).ToListAsync(ct);
        return Result<List<TrailerSuspensionHistoryLegacyDto>>.Success(rows.Select(MapSuspensionHistoryDto).ToList());
    }

    public async Task<Result<TrailerSuspensionHistoryLegacyDto>> UpsertTrailerSuspensionHistoryLegacyAsync(
        UpsertTrailerSuspensionHistoryLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertTrailerSuspensionHistoryLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<TrailerSuspensionHistoryLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        TrailerSuspensionHistoryRecord entity;
        if (request.Id > 0)
        {
            var existing = await _dbContext.TrailerSuspensionHistoryRecords
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
            if (existing == null)
                return Result<TrailerSuspensionHistoryLegacyDto>.Failure($"Historial de suspensión #{request.Id} no encontrado.", "NOT_FOUND");
            entity = existing;
        }
        else
        {
            entity = new TrailerSuspensionHistoryRecord
            {
                CompanyId = request.CompanyId,
                CreatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim()
            };
            _dbContext.TrailerSuspensionHistoryRecords.Add(entity);
        }

        entity.Folio = request.Folio.Trim();
        entity.TrailerNumber = request.TrailerNumber.Trim().ToUpperInvariant();
        entity.SuspensionType = request.SuspensionType.Trim();
        entity.RideHeightTargetMm = request.RideHeightTargetMm;
        entity.RideHeightActualMm = request.RideHeightActualMm;
        entity.AirBagCondition = request.AirBagCondition.Trim().ToUpperInvariant();
        entity.ShockAbsorberStatus = request.ShockAbsorberStatus.Trim().ToUpperInvariant();
        entity.AxleAlignmentDeviationDegrees = request.AxleAlignmentDeviationDegrees;
        entity.CalibratedBy = request.CalibratedBy.Trim();
        entity.InspectionDateUtc = request.InspectionDateUtc;
        entity.Status = string.IsNullOrWhiteSpace(request.Status) ? "CALIBRADA" : request.Status.Trim().ToUpperInvariant();
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        await _dbContext.SaveChangesAsync(ct);
        return Result<TrailerSuspensionHistoryLegacyDto>.Success(MapSuspensionHistoryDto(entity));
    }

    private static TrailerSuspensionHistoryLegacyDto MapSuspensionHistoryDto(TrailerSuspensionHistoryRecord x)
    {
        var variance = Math.Abs(x.RideHeightActualMm - x.RideHeightTargetMm);
        var requiresAdjustment = variance > 10m || x.AxleAlignmentDeviationDegrees > 0.5m || x.AirBagCondition != "BUENA";
        return new TrailerSuspensionHistoryLegacyDto(
            x.Id,
            x.CompanyId,
            x.Folio,
            x.TrailerNumber,
            x.SuspensionType,
            x.RideHeightTargetMm,
            x.RideHeightActualMm,
            variance,
            x.AirBagCondition,
            x.ShockAbsorberStatus,
            x.AxleAlignmentDeviationDegrees,
            requiresAdjustment,
            x.CalibratedBy,
            x.InspectionDateUtc,
            x.Status);
    }
}
