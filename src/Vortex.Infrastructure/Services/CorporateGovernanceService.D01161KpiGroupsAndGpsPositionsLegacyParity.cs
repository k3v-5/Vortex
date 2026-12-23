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
    public async Task<Result<List<KpiChartGroupSummaryLegacyDto>>> ListKpiChartGroupsForUserLegacyAsync(
        int companyId,
        int userId,
        int? groupId = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || userId <= 0)
            return Result<List<KpiChartGroupSummaryLegacyDto>>.Failure("CompanyId y UserId son obligatorios.", "VALIDATION_ERROR");

        var query = _dbContext.KpiChartGroupPermissionRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.UserId == userId);

        if (groupId is > 0)
            query = query.Where(x => x.GroupId == groupId.Value);

        var rows = await query
            .OrderBy(x => x.GroupId)
            .ThenBy(x => x.DisplayOrder)
            .ThenBy(x => x.KpiChartTitle)
            .ToListAsync(ct);

        var grouped = rows
            .GroupBy(r => new { r.GroupId, r.GroupName })
            .Select(g => new KpiChartGroupSummaryLegacyDto(
                g.Key.GroupId,
                g.Key.GroupName,
                g.Select(c => new KpiChartGroupPermissionLegacyDto(
                    c.Id, c.CompanyId, c.GroupId, c.GroupName, c.UserId, c.KpiChartCode, c.KpiChartTitle, c.DisplayOrder)).ToList()))
            .ToList();

        return Result<List<KpiChartGroupSummaryLegacyDto>>.Success(grouped);
    }

    public async Task<Result<KpiChartGroupPermissionLegacyDto>> SaveKpiChartGroupPermissionLegacyAsync(
        SaveKpiChartGroupPermissionLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SaveKpiChartGroupPermissionLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<KpiChartGroupPermissionLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        KpiChartGroupPermissionRecord entity;
        if (request.Id > 0)
        {
            var existing = await _dbContext.KpiChartGroupPermissionRecords
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
            if (existing == null)
                return Result<KpiChartGroupPermissionLegacyDto>.Failure($"Permiso de grupo KPI #{request.Id} no encontrado.", "NOT_FOUND");
            entity = existing;
        }
        else
        {
            entity = new KpiChartGroupPermissionRecord
            {
                CompanyId = request.CompanyId,
                CreatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim()
            };
            _dbContext.KpiChartGroupPermissionRecords.Add(entity);
        }

        entity.GroupId = request.GroupId;
        entity.GroupName = request.GroupName.Trim();
        entity.UserId = request.UserId;
        entity.KpiChartCode = request.KpiChartCode.Trim();
        entity.KpiChartTitle = request.KpiChartTitle.Trim();
        entity.DisplayOrder = request.DisplayOrder;
        entity.UpdatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        await _dbContext.SaveChangesAsync(ct);
        return Result<KpiChartGroupPermissionLegacyDto>.Success(new KpiChartGroupPermissionLegacyDto(
            entity.Id, entity.CompanyId, entity.GroupId, entity.GroupName, entity.UserId,
            entity.KpiChartCode, entity.KpiChartTitle, entity.DisplayOrder));
    }

    public async Task<Result<GpsUnitPositionRouteSummaryLegacyDto>> QueryGpsUnitPositionHistoryLegacyAsync(
        int companyId,
        int unitId,
        int? bitacoraId = null,
        int? timeWindowHours = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || unitId <= 0)
            return Result<GpsUnitPositionRouteSummaryLegacyDto>.Failure("CompanyId y UnitId son obligatorios.", "VALIDATION_ERROR");

        var query = _dbContext.GpsUnitPositionHistoryRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.UnitId == unitId);

        if (bitacoraId is > 0)
            query = query.Where(x => x.BitacoraId == bitacoraId.Value);

        if (timeWindowHours is > 0)
        {
            var cutoff = DateTime.UtcNow.AddHours(-timeWindowHours.Value);
            query = query.Where(x => x.PositionTimeUtc >= cutoff);
        }

        var rows = await query
            .OrderByDescending(x => x.PositionTimeUtc)
            .ToListAsync(ct);

        var points = rows.Select(MapGpsPositionDto).ToList();
        return Result<GpsUnitPositionRouteSummaryLegacyDto>.Success(new GpsUnitPositionRouteSummaryLegacyDto(
            points.Count,
            points.Count(p => p.SpeedKmh == 0m),
            points.Count > 0 ? points.Min(p => p.Latitude) : null,
            points.Count > 0 ? points.Max(p => p.Latitude) : null,
            points.Count > 0 ? points.Min(p => p.Longitude) : null,
            points.Count > 0 ? points.Max(p => p.Longitude) : null,
            points));
    }

    public async Task<Result<GpsUnitPositionPointLegacyDto>> RecordGpsUnitPositionLegacyAsync(
        RecordGpsUnitPositionLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new RecordGpsUnitPositionLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<GpsUnitPositionPointLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var entity = new GpsUnitPositionHistoryRecord
        {
            CompanyId = request.CompanyId,
            UnitId = request.UnitId,
            UnitNumber = request.UnitNumber.Trim().ToUpperInvariant(),
            BitacoraId = request.BitacoraId,
            BitacoraFolio = string.IsNullOrWhiteSpace(request.BitacoraFolio) ? null : request.BitacoraFolio.Trim(),
            PositionTimeUtc = request.PositionTimeUtc,
            Latitude = decimal.Round(request.Latitude, 4),
            Longitude = decimal.Round(request.Longitude, 4),
            IgnitionStatus = request.IgnitionStatus.Trim().ToUpperInvariant(),
            SpeedKmh = decimal.Round(request.SpeedKmh, 4),
            HeadingDegrees = request.HeadingDegrees,
            CreatedBy = "SYSTEM"
        };

        _dbContext.GpsUnitPositionHistoryRecords.Add(entity);
        await _dbContext.SaveChangesAsync(ct);
        return Result<GpsUnitPositionPointLegacyDto>.Success(MapGpsPositionDto(entity));
    }

    private static GpsUnitPositionPointLegacyDto MapGpsPositionDto(GpsUnitPositionHistoryRecord r) => new(
        r.Id, r.UnitId, r.UnitNumber, r.BitacoraId, r.BitacoraFolio,
        r.PositionTimeUtc, r.Latitude, r.Longitude, r.IgnitionStatus, r.SpeedKmh, r.HeadingDegrees);
}
