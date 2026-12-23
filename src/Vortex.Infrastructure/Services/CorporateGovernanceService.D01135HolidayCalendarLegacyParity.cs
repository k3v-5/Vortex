// —————————————————————————————————————————————————————————————————————————————
// <copyright file="CorporateGovernanceService.D01135HolidayCalendarLegacyParity.cs" company="Vortex">
// Copyright (c) Vortex. All rights reserved.
// </copyright>
// —————————————————————————————————————————————————————————————————————————————

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CorporateGovernanceService
{
    // =========================================================================
    // L692: brwCalendarioDiasFestivos.aspx (StatutoryHolidayCalendarRecords)
    // =========================================================================

    public async Task<Result<List<StatutoryHolidayCalendarDto>>> GetStatutoryHolidayCalendarAsync(
        HolidayCalendarFilterRequest request,
        CancellationToken ct = default)
    {
        try
        {
            var query = _dbContext.StatutoryHolidayCalendarRecords
                .AsNoTracking()
                .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.FiscalYear == request.FiscalYear);

            if (request.FiscalMonth.HasValue && request.FiscalMonth.Value > 0)
            {
                query = query.Where(x => x.FiscalMonth == request.FiscalMonth.Value);
            }

            if (request.OnlyStatutoryHolidays.HasValue && request.OnlyStatutoryHolidays.Value)
            {
                query = query.Where(x => x.IsStatutoryHoliday);
            }

            var items = await query
                .OrderBy(x => x.FiscalMonth)
                .ThenBy(x => x.DayNumber)
                .Select(x => new StatutoryHolidayCalendarDto(
                    x.Id,
                    x.CompanyId,
                    x.FiscalYear,
                    x.FiscalMonth,
                    x.DayNumber,
                    x.HolidayDate,
                    x.HolidayName,
                    x.IsStatutoryHoliday,
                    x.IsHalfDay,
                    x.IsMandatoryBankingRestDay,
                    x.OvertimePremiumMultiplier,
                    x.OperationalImpactLevel,
                    x.Notes,
                    x.CreatedAtUtc
                ))
                .ToListAsync(ct);

            return Result<List<StatutoryHolidayCalendarDto>>.Success(items);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar calendario de días festivos (Empresa: {CompanyId}, Año: {Year})", request.CompanyId, request.FiscalYear);
            return Result<List<StatutoryHolidayCalendarDto>>.Failure("Ocurrió un error al consultar el calendario de días festivos.");
        }
    }

    public async Task<Result<StatutoryHolidayCalendarDto>> SaveStatutoryHolidayCalendarDayAsync(
        SaveHolidayCalendarDayRequest request,
        CancellationToken ct = default)
    {
        try
        {
            var existing = await _dbContext.StatutoryHolidayCalendarRecords
                .FirstOrDefaultAsync(x => !x.IsDeleted &&
                    x.CompanyId == request.CompanyId &&
                    x.FiscalYear == request.FiscalYear &&
                    x.FiscalMonth == request.FiscalMonth &&
                    x.DayNumber == request.DayNumber, ct);

            if (existing == null)
            {
                existing = new StatutoryHolidayCalendarRecord
                {
                    CompanyId = request.CompanyId,
                    FiscalYear = request.FiscalYear,
                    FiscalMonth = request.FiscalMonth,
                    DayNumber = request.DayNumber,
                    HolidayDate = request.HolidayDate.Date,
                    HolidayName = request.HolidayName.Trim(),
                    IsStatutoryHoliday = request.IsStatutoryHoliday,
                    IsHalfDay = request.IsHalfDay,
                    IsMandatoryBankingRestDay = request.IsMandatoryBankingRestDay,
                    OvertimePremiumMultiplier = request.OvertimePremiumMultiplier,
                    OperationalImpactLevel = request.OperationalImpactLevel?.Trim() ?? "NORMAL",
                    Notes = request.Notes?.Trim() ?? string.Empty,
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = _tenantContext.CurrentUser ?? "SYSTEM"
                };
                _dbContext.StatutoryHolidayCalendarRecords.Add(existing);
            }
            else
            {
                existing.HolidayDate = request.HolidayDate.Date;
                existing.HolidayName = request.HolidayName.Trim();
                existing.IsStatutoryHoliday = request.IsStatutoryHoliday;
                existing.IsHalfDay = request.IsHalfDay;
                existing.IsMandatoryBankingRestDay = request.IsMandatoryBankingRestDay;
                existing.OvertimePremiumMultiplier = request.OvertimePremiumMultiplier;
                existing.OperationalImpactLevel = request.OperationalImpactLevel?.Trim() ?? existing.OperationalImpactLevel;
                existing.Notes = request.Notes?.Trim() ?? existing.Notes;
                existing.UpdatedAtUtc = DateTime.UtcNow;
                existing.UpdatedBy = _tenantContext.CurrentUser ?? "SYSTEM";
            }

            await _dbContext.SaveChangesAsync(ct);

            var dto = new StatutoryHolidayCalendarDto(
                existing.Id,
                existing.CompanyId,
                existing.FiscalYear,
                existing.FiscalMonth,
                existing.DayNumber,
                existing.HolidayDate,
                existing.HolidayName,
                existing.IsStatutoryHoliday,
                existing.IsHalfDay,
                existing.IsMandatoryBankingRestDay,
                existing.OvertimePremiumMultiplier,
                existing.OperationalImpactLevel,
                existing.Notes,
                existing.CreatedAtUtc
            );

            return Result<StatutoryHolidayCalendarDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al guardar día festivo (Empresa: {CompanyId}, Fecha: {Date})", request.CompanyId, request.HolidayDate);
            return Result<StatutoryHolidayCalendarDto>.Failure("Ocurrió un error al guardar la configuración del día festivo.");
        }
    }
}
