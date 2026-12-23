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

public partial class ReeferColdChainService
{
    public async Task<Result<IReadOnlyList<ReeferDieselLogLegacyDto>>> QueryThermoTripMonitoringLegacyAsync(
        QueryThermoTripMonitoringLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
        {
            return Result<IReadOnlyList<ReeferDieselLogLegacyDto>>.Failure("Empresa requerida.");
        }

        var query = _dbContext.ReeferDieselLogs
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId);

        if (request.AssignmentOrderId.HasValue && request.AssignmentOrderId.Value > 0)
        {
            query = query.Where(x => x.AssignmentOrderId == request.AssignmentOrderId.Value);
        }

        if (!string.IsNullOrWhiteSpace(request.TrailerEconomicNumber))
        {
            var term = request.TrailerEconomicNumber.Trim().ToLowerInvariant();
            query = query.Where(x => x.TrailerEconomicNumber.ToLower().Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            var normalizedStatus = request.Status.Trim().ToUpperInvariant();
            query = query.Where(x => x.TripStatus == normalizedStatus);
        }

        if (request.OnlyUnsettled == true)
        {
            query = query.Where(x => !x.IsSettled);
        }

        if (request.FromDateUtc.HasValue)
        {
            query = query.Where(x => x.CreatedAtUtc >= request.FromDateUtc.Value);
        }

        if (request.ToDateUtc.HasValue)
        {
            query = query.Where(x => x.CreatedAtUtc <= request.ToDateUtc.Value);
        }

        var rows = await query
            .OrderByDescending(x => x.CreatedAtUtc)
            .ThenByDescending(x => x.Id)
            .Select(x => MapDieselLogDto(x))
            .ToListAsync(ct);

        return Result<IReadOnlyList<ReeferDieselLogLegacyDto>>.Success(rows);
    }

    public async Task<Result<ReeferDieselLogLegacyDto>> GetDieselThermoHoursLegacyAsync(
        int companyId,
        int assignmentOrderId,
        int? trailerId,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || assignmentOrderId <= 0)
        {
            return Result<ReeferDieselLogLegacyDto>.Failure("Empresa y orden de asignación son requeridas.");
        }

        var query = _dbContext.ReeferDieselLogs
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.AssignmentOrderId == assignmentOrderId);

        if (trailerId.HasValue)
        {
            query = query.Where(x => x.TrailerId == trailerId.Value);
        }

        var record = await query
            .OrderByDescending(x => x.Id)
            .FirstOrDefaultAsync(ct);

        if (record is null)
        {
            return Result<ReeferDieselLogLegacyDto>.Failure("No existe registro de horas para la asignación de termo indicada.");
        }

        return Result<ReeferDieselLogLegacyDto>.Success(MapDieselLogDto(record));
    }

    public async Task<Result<ReeferDieselLogLegacyDto>> SaveDieselThermoHoursLegacyAsync(
        SaveDieselThermoHoursLegacyRequest request,
        CancellationToken ct = default)
    {
        var validator = new SaveDieselThermoHoursLegacyRequestValidator();
        var validation = await validator.ValidateAsync(request, ct);
        if (!validation.IsValid)
        {
            return Result<ReeferDieselLogLegacyDto>.Failure(validation.Errors[0].ErrorMessage);
        }

        var orderExists = await _dbContext.AssignmentOrders
            .IgnoreQueryFilters()
            .AnyAsync(o => !o.IsDeleted && o.CompanyId == request.CompanyId && o.Id == request.AssignmentOrderId, ct);

        if (!orderExists)
        {
            return Result<ReeferDieselLogLegacyDto>.Failure("La orden de asignación especificada no existe para esta empresa.");
        }

        if (request.LastSettlementEngineHours > 0m && request.InitialEngineHours < request.LastSettlementEngineHours)
        {
            return Result<ReeferDieselLogLegacyDto>.Failure(
                "Las horas iniciales del termógrafo no pueden ser menores al cierre de última liquidación.");
        }

        var actor = NormalizeActor(request.ActorUser);
        var normalizedTrailerCode = request.TrailerEconomicNumber.Trim().ToUpperInvariant();
        var existingSettledTrailerFloor = await _dbContext.ReeferDieselLogs
            .IgnoreQueryFilters()
            .Where(x => !x.IsDeleted
                && x.CompanyId == request.CompanyId
                && x.TrailerEconomicNumber == normalizedTrailerCode
                && x.IsSettled)
            .OrderByDescending(x => x.FinalEngineHours)
            .Select(x => (decimal?)x.FinalEngineHours)
            .FirstOrDefaultAsync(ct);

        if (existingSettledTrailerFloor.HasValue && request.InitialEngineHours < existingSettledTrailerFloor.Value)
        {
            return Result<ReeferDieselLogLegacyDto>.Failure(
                $"Las horas iniciales ({request.InitialEngineHours:N2}) no pueden retroceder respecto a la última lectura liquidada ({existingSettledTrailerFloor.Value:N2}).");
        }

        var existing = await _dbContext.ReeferDieselLogs
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => !x.IsDeleted
                && x.CompanyId == request.CompanyId
                && x.AssignmentOrderId == request.AssignmentOrderId
                && x.TrailerId == request.TrailerId, ct);

        if (existing is not null && existing.IsSettled)
        {
            return Result<ReeferDieselLogLegacyDto>.Failure(
                "El vale de diésel thermo ya fue integrado a liquidación y no admite modificaciones.");
        }

        var hoursDelta = decimal.Round(request.FinalEngineHours - request.InitialEngineHours, 2, MidpointRounding.AwayFromZero);
        var litersPerHourRate = hoursDelta > 0m
            ? decimal.Round(request.LoadedLiters / hoursDelta, 4, MidpointRounding.AwayFromZero)
            : 0m;
        var totalFuelAmount = decimal.Round(request.LoadedLiters * request.FuelUnitPrice, 2, MidpointRounding.AwayFromZero);
        var utcNow = DateTime.UtcNow;

        if (existing is null)
        {
            existing = new ReeferDieselLogRecord
            {
                CompanyId = request.CompanyId,
                AssignmentOrderId = request.AssignmentOrderId,
                TrailerId = request.TrailerId,
                TrailerEconomicNumber = normalizedTrailerCode,
                ReeferUnitAssetId = request.ReeferUnitAssetId,
                TripStatus = "EN_RUTA",
                InitialEngineHours = request.InitialEngineHours,
                FinalEngineHours = request.FinalEngineHours,
                LastSettlementEngineHours = request.LastSettlementEngineHours,
                LoadedLiters = request.LoadedLiters,
                HoursDelta = hoursDelta,
                LitersPerHourRate = litersPerHourRate,
                FuelUnitPrice = request.FuelUnitPrice,
                TotalFuelAmount = totalFuelAmount,
                ActualTemperatureCelsius = request.ActualTemperatureCelsius,
                Notes = request.Notes?.Trim() ?? string.Empty,
                CreatedBy = actor,
                CreatedAtUtc = utcNow
            };
            _dbContext.ReeferDieselLogs.Add(existing);
        }
        else
        {
            existing.TrailerEconomicNumber = normalizedTrailerCode;
            existing.ReeferUnitAssetId = request.ReeferUnitAssetId;
            existing.InitialEngineHours = request.InitialEngineHours;
            existing.FinalEngineHours = request.FinalEngineHours;
            existing.LastSettlementEngineHours = request.LastSettlementEngineHours;
            existing.LoadedLiters = request.LoadedLiters;
            existing.HoursDelta = hoursDelta;
            existing.LitersPerHourRate = litersPerHourRate;
            existing.FuelUnitPrice = request.FuelUnitPrice;
            existing.TotalFuelAmount = totalFuelAmount;
            existing.ActualTemperatureCelsius = request.ActualTemperatureCelsius ?? existing.ActualTemperatureCelsius;
            existing.Notes = request.Notes?.Trim() ?? existing.Notes;
            existing.UpdatedAtUtc = utcNow;
            existing.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<ReeferDieselLogLegacyDto>.Success(MapDieselLogDto(existing));
    }

    public async Task<Result<ReeferDieselLogLegacyDto>> UpdateThermoTripMilestoneLegacyAsync(
        UpdateThermoTripMilestoneLegacyRequest request,
        CancellationToken ct = default)
    {
        var validator = new UpdateThermoTripMilestoneLegacyRequestValidator();
        var validation = await validator.ValidateAsync(request, ct);
        if (!validation.IsValid)
        {
            return Result<ReeferDieselLogLegacyDto>.Failure(validation.Errors[0].ErrorMessage);
        }

        var query = _dbContext.ReeferDieselLogs
            .IgnoreQueryFilters()
            .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.AssignmentOrderId == request.AssignmentOrderId);

        if (request.TrailerId.HasValue)
        {
            query = query.Where(x => x.TrailerId == request.TrailerId.Value);
        }

        var record = await query.OrderByDescending(x => x.Id).FirstOrDefaultAsync(ct);
        if (record is null)
        {
            return Result<ReeferDieselLogLegacyDto>.Failure("No existe bitácora de termógrafo para la orden especificada.");
        }

        var action = request.Action.Trim().ToUpperInvariant();
        if (action is "CARGANDO" or "DESCARGANDO"
            && request.MaxExpectedTemperatureCelsius.HasValue
            && request.ActualTemperatureCelsius.HasValue
            && request.ActualTemperatureCelsius.Value > request.MaxExpectedTemperatureCelsius.Value)
        {
            return Result<ReeferDieselLogLegacyDto>.Failure(
                $"La temperatura actual ({request.ActualTemperatureCelsius.Value:N2} °C) excede el máximo esperado ({request.MaxExpectedTemperatureCelsius.Value:N2} °C).");
        }

        var utcNow = DateTime.UtcNow;
        var actor = NormalizeActor(request.ActorUser);

        if (action == "CARGANDO"
            && record.LoadingStartedAtUtc.HasValue
            && request.MaxStartEditHoursWindow.HasValue
            && (utcNow - record.LoadingStartedAtUtc.Value).TotalHours > request.MaxStartEditHoursWindow.Value)
        {
            return Result<ReeferDieselLogLegacyDto>.Failure(
                "La ventana permitida para modificar el inicio de carga ha expirado.");
        }

        switch (action)
        {
            case "CARGANDO":
                record.LoadingStartedAtUtc ??= utcNow;
                record.TripStatus = "CARGANDO";
                break;

            case "DESCARGANDO":
                if (!record.LoadingStartedAtUtc.HasValue)
                {
                    return Result<ReeferDieselLogLegacyDto>.Failure(
                        "No se puede iniciar descarga sin haber registrado inicio de carga.");
                }

                record.UnloadingStartedAtUtc ??= utcNow;
                record.TripStatus = "DESCARGANDO";
                break;

            case "FIN_RUTA":
                record.RouteEndedAtUtc = utcNow;
                record.TripStatus = "FIN_RUTA";
                break;
        }

        if (request.ActualTemperatureCelsius.HasValue)
        {
            record.ActualTemperatureCelsius = request.ActualTemperatureCelsius.Value;
        }

        record.UpdatedAtUtc = utcNow;
        record.UpdatedBy = actor;
        await _dbContext.SaveChangesAsync(ct);

        return Result<ReeferDieselLogLegacyDto>.Success(MapDieselLogDto(record));
    }

    public async Task<Result<SettleDieselThermoResultLegacyDto>> SettleDieselThermoLogsLegacyAsync(
        SettleDieselThermoLogsLegacyRequest request,
        CancellationToken ct = default)
    {
        var validator = new SettleDieselThermoLogsLegacyRequestValidator();
        var validation = await validator.ValidateAsync(request, ct);
        if (!validation.IsValid)
        {
            return Result<SettleDieselThermoResultLegacyDto>.Failure(validation.Errors[0].ErrorMessage);
        }

        var distinctIds = request.LogIds.Distinct().ToList();
        var records = await _dbContext.ReeferDieselLogs
            .IgnoreQueryFilters()
            .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && distinctIds.Contains(x.Id))
            .ToListAsync(ct);

        if (records.Count != distinctIds.Count)
        {
            return Result<SettleDieselThermoResultLegacyDto>.Failure(
                "Uno o más registros de bitácora de termógrafo no existen para la empresa.");
        }

        if (records.Any(r => r.IsSettled))
        {
            return Result<SettleDieselThermoResultLegacyDto>.Failure(
                "Uno o más vales seleccionados ya fueron aplicados en liquidación.");
        }

        var actor = NormalizeActor(request.ActorUser);
        var utcNow = DateTime.UtcNow;

        decimal totalHoursDelta = 0m;
        decimal totalLoadedLiters = 0m;

        foreach (var log in records)
        {
            log.IsSettled = true;
            log.SettlementId = request.SettlementId;
            log.LastSettlementEngineHours = log.FinalEngineHours;
            log.UpdatedAtUtc = utcNow;
            log.UpdatedBy = actor;

            totalHoursDelta += log.HoursDelta;
            totalLoadedLiters += log.LoadedLiters;
        }

        await _dbContext.SaveChangesAsync(ct);

        var expectedLiters = decimal.Round(totalHoursDelta * request.StandardExpectedLitersPerHour, 4, MidpointRounding.AwayFromZero);
        var varianceLiters = decimal.Round(totalLoadedLiters - expectedLiters, 4, MidpointRounding.AwayFromZero);
        var excessDeduction = varianceLiters > 0m
            ? decimal.Round(varianceLiters * request.FuelUnitPrice, 2, MidpointRounding.AwayFromZero)
            : 0m;

        return Result<SettleDieselThermoResultLegacyDto>.Success(new SettleDieselThermoResultLegacyDto(
            request.SettlementId,
            records.Count,
            totalHoursDelta,
            totalLoadedLiters,
            expectedLiters,
            varianceLiters,
            excessDeduction));
    }

    private static string NormalizeActor(string? actorUser)
        => string.IsNullOrWhiteSpace(actorUser) ? "SYSTEM" : actorUser.Trim();

    private static ReeferDieselLogLegacyDto MapDieselLogDto(ReeferDieselLogRecord x) => new(
        x.Id,
        x.CompanyId,
        x.AssignmentOrderId,
        x.TrailerId,
        x.TrailerEconomicNumber,
        x.ReeferUnitAssetId,
        x.TripStatus,
        x.InitialEngineHours,
        x.FinalEngineHours,
        x.LastSettlementEngineHours,
        x.LoadedLiters,
        x.HoursDelta,
        x.LitersPerHourRate,
        x.FuelUnitPrice,
        x.TotalFuelAmount,
        x.SettlementId,
        x.IsSettled,
        x.LoadingStartedAtUtc,
        x.UnloadingStartedAtUtc,
        x.RouteEndedAtUtc,
        x.ActualTemperatureCelsius,
        x.Notes,
        x.CreatedAtUtc);
}
