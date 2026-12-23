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
    public async Task<Result<List<TrailerAirBrakeInspectionLegacyDto>>> QueryTrailerAirBrakeInspectionsLegacyAsync(
        int companyId,
        string? trailerNumber = null,
        string? verdict = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<TrailerAirBrakeInspectionLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.TrailerAirBrakeInspectionLegacyRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(trailerNumber))
            query = query.Where(x => x.TrailerNumber.Contains(trailerNumber.Trim()));

        if (!string.IsNullOrWhiteSpace(verdict) && !string.Equals(verdict, "TODOS", StringComparison.OrdinalIgnoreCase))
            query = query.Where(x => x.Verdict == verdict.Trim().ToUpperInvariant());

        var rows = await query.OrderByDescending(x => x.InspectionDateUtc).ThenByDescending(x => x.Id).ToListAsync(ct);
        return Result<List<TrailerAirBrakeInspectionLegacyDto>>.Success(rows.Select(MapAirBrakeDto).ToList());
    }

    public async Task<Result<TrailerAirBrakeInspectionLegacyDto>> UpsertTrailerAirBrakeInspectionLegacyAsync(
        UpsertTrailerAirBrakeInspectionLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertTrailerAirBrakeInspectionLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<TrailerAirBrakeInspectionLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        TrailerAirBrakeInspectionLegacyRecord entity;
        if (request.Id > 0)
        {
            var existing = await _dbContext.TrailerAirBrakeInspectionLegacyRecords
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
            if (existing == null)
                return Result<TrailerAirBrakeInspectionLegacyDto>.Failure($"Inspección de frenos de aire #{request.Id} no encontrada.", "NOT_FOUND");
            entity = existing;
        }
        else
        {
            entity = new TrailerAirBrakeInspectionLegacyRecord
            {
                CompanyId = request.CompanyId,
                CreatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim()
            };
            _dbContext.TrailerAirBrakeInspectionLegacyRecords.Add(entity);
        }

        var compliant = request.AirPressureLeakPsiPerMin <= 2.0m
            && request.StrokeMeasurementMmAxle1 <= 50.8m
            && request.StrokeMeasurementMmAxle2 <= 50.8m
            && request.LiningThicknessMmAxle1 >= 6.4m
            && request.LiningThicknessMmAxle2 >= 6.4m;

        entity.Folio = request.Folio.Trim();
        entity.TrailerNumber = request.TrailerNumber.Trim().ToUpperInvariant();
        entity.InspectionDateUtc = request.InspectionDateUtc;
        entity.InspectorName = request.InspectorName.Trim();
        entity.StrokeMeasurementMmAxle1 = request.StrokeMeasurementMmAxle1;
        entity.StrokeMeasurementMmAxle2 = request.StrokeMeasurementMmAxle2;
        entity.LiningThicknessMmAxle1 = request.LiningThicknessMmAxle1;
        entity.LiningThicknessMmAxle2 = request.LiningThicknessMmAxle2;
        entity.AirPressureLeakPsiPerMin = request.AirPressureLeakPsiPerMin;
        entity.Nom068Compliant = compliant;
        entity.Verdict = compliant ? "APROBADO" : "RECHAZADO";
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        await _dbContext.SaveChangesAsync(ct);
        return Result<TrailerAirBrakeInspectionLegacyDto>.Success(MapAirBrakeDto(entity));
    }

    private static TrailerAirBrakeInspectionLegacyDto MapAirBrakeDto(TrailerAirBrakeInspectionLegacyRecord x) => new(
        x.Id, x.CompanyId, x.Folio, x.TrailerNumber, x.InspectionDateUtc, x.InspectorName,
        x.StrokeMeasurementMmAxle1, x.StrokeMeasurementMmAxle2, x.LiningThicknessMmAxle1,
        x.LiningThicknessMmAxle2, x.AirPressureLeakPsiPerMin, x.Nom068Compliant, x.Verdict);
}
