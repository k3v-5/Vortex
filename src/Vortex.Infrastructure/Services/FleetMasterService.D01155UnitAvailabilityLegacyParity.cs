using System;
using System.Collections.Generic;
using System.Globalization;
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
    public async Task<Result<UnitAvailabilityGridResultLegacyDto>> QueryUnitAvailabilityGridLegacyAsync(
        int companyId,
        string? unitNumber = null,
        string? coordinatorName = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? simulatedTimeOfDayHm = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<UnitAvailabilityGridResultLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _context.UnitAvailabilityYardRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(unitNumber))
            query = query.Where(x => x.EconomicNumber.Contains(unitNumber.Trim()));
        if (!string.IsNullOrWhiteSpace(coordinatorName))
            query = query.Where(x => x.CoordinatorName.Contains(coordinatorName.Trim()));
        if (startDateUtc.HasValue)
            query = query.Where(x => x.AvailabilityDateUtc.Date >= startDateUtc.Value.Date);
        if (endDateUtc.HasValue)
            query = query.Where(x => x.AvailabilityDateUtc.Date <= endDateUtc.Value.Date);

        var rows = await query.OrderBy(x => x.AvailabilityDateUtc).ThenBy(x => x.EconomicNumber).ToListAsync(ct);
        var cfg = await GetOrDefaultFollowUpWindowAsync(companyId, ct);
        var checkTime = ParseTimeOfDay(simulatedTimeOfDayHm) ?? DateTime.UtcNow.TimeOfDay;

        return Result<UnitAvailabilityGridResultLegacyDto>.Success(new UnitAvailabilityGridResultLegacyDto(
            IsWithinHmWindow(checkTime, cfg.StartWindowFromHm, cfg.StartWindowToHm),
            IsWithinHmWindow(checkTime, cfg.FinalWindowFromHm, cfg.FinalWindowToHm),
            cfg.StartWindowFromHm,
            cfg.StartWindowToHm,
            cfg.FinalWindowFromHm,
            cfg.FinalWindowToHm,
            rows.Select(MapUnitAvailabilityDto).ToList()));
    }

    public async Task<Result<List<UnitAvailabilityYardRowLegacyDto>>> UpdateUnitAvailabilityZonesBatchLegacyAsync(
        UpdateUnitAvailabilityZonesBatchLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpdateUnitAvailabilityZonesBatchLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<List<UnitAvailabilityYardRowLegacyDto>>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var nowUtc = DateTime.UtcNow;
        var date = request.AvailabilityDateUtc.Date;
        var results = new List<UnitAvailabilityYardRecord>();

        foreach (var rawUnit in request.EconomicNumbers.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            var eco = rawUnit.Trim().ToUpperInvariant();
            var row = await GetOrCreateAvailabilityRowAsync(
                request.CompanyId, eco, date, request.CoordinatorName.Trim(), request.User.Trim(), nowUtc, ct);
            row.ZoneName = request.ClearZone ? null : request.ZoneName!.Trim();
            row.UpdatedBy = request.User.Trim();
            row.UpdatedAtUtc = nowUtc;
            results.Add(row);
        }

        await _context.SaveChangesAsync(ct);
        return Result<List<UnitAvailabilityYardRowLegacyDto>>.Success(results.Select(MapUnitAvailabilityDto).ToList());
    }

    public async Task<Result<List<UnitAvailabilityYardRowLegacyDto>>> UpdateUnitAvailabilityCommentsBatchLegacyAsync(
        UpdateUnitAvailabilityCommentsBatchLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpdateUnitAvailabilityCommentsBatchLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<List<UnitAvailabilityYardRowLegacyDto>>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var nowUtc = DateTime.UtcNow;
        var date = request.AvailabilityDateUtc.Date;
        var results = new List<UnitAvailabilityYardRecord>();

        foreach (var rawUnit in request.EconomicNumbers.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            var eco = rawUnit.Trim().ToUpperInvariant();
            var row = await GetOrCreateAvailabilityRowAsync(
                request.CompanyId, eco, date, request.CoordinatorName.Trim(), request.User.Trim(), nowUtc, ct);
            row.CommentText = request.ClearComment ? null : request.CommentText!.Trim();
            row.UpdatedBy = request.User.Trim();
            row.UpdatedAtUtc = nowUtc;
            results.Add(row);
        }

        await _context.SaveChangesAsync(ct);
        return Result<List<UnitAvailabilityYardRowLegacyDto>>.Success(results.Select(MapUnitAvailabilityDto).ToList());
    }

    public async Task<Result<UnitAvailabilityYardRowLegacyDto>> RegisterUnitAvailabilityFollowUpLegacyAsync(
        RegisterUnitAvailabilityFollowUpLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new RegisterUnitAvailabilityFollowUpLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<UnitAvailabilityYardRowLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var moment = request.Moment.Trim().ToUpperInvariant();
        var cfg = await GetOrDefaultFollowUpWindowAsync(request.CompanyId, ct);
        var checkTime = ParseTimeOfDay(request.SimulatedTimeOfDayHm) ?? DateTime.UtcNow.TimeOfDay;

        if (!request.ClearFollowUp)
        {
            bool open = moment == "INICIO"
                ? IsWithinHmWindow(checkTime, cfg.StartWindowFromHm, cfg.StartWindowToHm)
                : IsWithinHmWindow(checkTime, cfg.FinalWindowFromHm, cfg.FinalWindowToHm);
            if (!open)
                return Result<UnitAvailabilityYardRowLegacyDto>.Failure($"El horario de seguimiento {moment} se encuentra fuera de la ventana configurada.", "WINDOW_CLOSED");
        }

        var nowUtc = DateTime.UtcNow;
        var row = await GetOrCreateAvailabilityRowAsync(
            request.CompanyId, request.EconomicNumber.Trim().ToUpperInvariant(),
            request.AvailabilityDateUtc.Date, request.CoordinatorName.Trim(), request.User.Trim(), nowUtc, ct);

        if (moment == "INICIO")
        {
            row.FollowUpStatusStart = request.ClearFollowUp ? null : request.FollowUpStatus!.Trim();
            row.FollowUpStartAtUtc = request.ClearFollowUp ? null : nowUtc;
        }
        else
        {
            row.FollowUpStatusFinal = request.ClearFollowUp ? null : request.FollowUpStatus!.Trim();
            row.FollowUpFinalAtUtc = request.ClearFollowUp ? null : nowUtc;
        }

        row.UpdatedBy = request.User.Trim();
        row.UpdatedAtUtc = nowUtc;
        await _context.SaveChangesAsync(ct);
        return Result<UnitAvailabilityYardRowLegacyDto>.Success(MapUnitAvailabilityDto(row));
    }

    public async Task<Result<UnitAvailabilityGridResultLegacyDto>> SaveUnitAvailabilityFollowUpWindowConfigLegacyAsync(
        SaveUnitAvailabilityFollowUpWindowConfigLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SaveUnitAvailabilityFollowUpWindowConfigLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<UnitAvailabilityGridResultLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var nowUtc = DateTime.UtcNow;
        var cfg = await _context.UnitAvailabilityFollowUpWindowConfigs
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId, ct);

        if (cfg == null)
        {
            cfg = new UnitAvailabilityFollowUpWindowConfig
            {
                CompanyId = request.CompanyId,
                CreatedBy = request.User.Trim(),
                CreatedAtUtc = nowUtc
            };
            _context.UnitAvailabilityFollowUpWindowConfigs.Add(cfg);
        }

        cfg.StartWindowFromHm = request.StartWindowFromHm;
        cfg.StartWindowToHm = request.StartWindowToHm;
        cfg.FinalWindowFromHm = request.FinalWindowFromHm;
        cfg.FinalWindowToHm = request.FinalWindowToHm;
        cfg.UpdatedBy = request.User.Trim();
        cfg.UpdatedAtUtc = nowUtc;
        await _context.SaveChangesAsync(ct);

        return await QueryUnitAvailabilityGridLegacyAsync(request.CompanyId, ct: ct);
    }

    private async Task<UnitAvailabilityYardRecord> GetOrCreateAvailabilityRowAsync(
        int companyId, string eco, DateTime date, string coordinator, string actor, DateTime nowUtc, CancellationToken ct)
    {
        var row = await _context.UnitAvailabilityYardRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.EconomicNumber == eco && x.AvailabilityDateUtc == date, ct);
        if (row != null) return row;

        row = new UnitAvailabilityYardRecord
        {
            CompanyId = companyId,
            EconomicNumber = eco,
            AvailabilityDateUtc = date,
            CoordinatorName = coordinator,
            CreatedBy = actor,
            CreatedAtUtc = nowUtc
        };
        _context.UnitAvailabilityYardRecords.Add(row);
        return row;
    }

    private async Task<UnitAvailabilityFollowUpWindowConfig> GetOrDefaultFollowUpWindowAsync(int companyId, CancellationToken ct)
    {
        return await _context.UnitAvailabilityFollowUpWindowConfigs
            .AsNoTracking()
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId, ct)
            ?? new UnitAvailabilityFollowUpWindowConfig
            {
                CompanyId = companyId,
                StartWindowFromHm = "06:00",
                StartWindowToHm = "12:00",
                FinalWindowFromHm = "14:00",
                FinalWindowToHm = "21:00"
            };
    }

    private static TimeSpan? ParseTimeOfDay(string? hm)
    {
        if (string.IsNullOrWhiteSpace(hm)) return null;
        return TimeSpan.TryParseExact(hm.Trim(), @"hh\:mm", CultureInfo.InvariantCulture, out var ts) ? ts : null;
    }

    private static bool IsWithinHmWindow(TimeSpan current, string fromHm, string toHm)
    {
        var from = ParseTimeOfDay(fromHm) ?? TimeSpan.Zero;
        var to = ParseTimeOfDay(toHm) ?? TimeSpan.FromHours(23).Add(TimeSpan.FromMinutes(59));
        return current >= from && current <= to;
    }

    private static UnitAvailabilityYardRowLegacyDto MapUnitAvailabilityDto(UnitAvailabilityYardRecord x)
    {
        return new UnitAvailabilityYardRowLegacyDto(
            x.Id, x.CompanyId, x.EconomicNumber, x.CoordinatorName, x.AvailabilityDateUtc,
            x.ZoneName, x.CommentText, x.FollowUpStatusStart, x.FollowUpStartAtUtc,
            x.FollowUpStatusFinal, x.FollowUpFinalAtUtc);
    }
}
