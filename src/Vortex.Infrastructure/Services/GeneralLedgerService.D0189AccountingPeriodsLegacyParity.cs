using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class GeneralLedgerService
{
    public async Task<Result<IReadOnlyList<AccountingPeriodControlLegacyDto>>> GetElectronicAccountingPeriodsLegacyAsync(
        int companyId,
        int? fiscalYear,
        int? periodNumber,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<AccountingPeriodControlLegacyDto>>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var currentYear = DateTime.UtcNow.Year;
        var query = _dbContext.AccountingPeriods
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId && p.Status != "CANCELADO" && p.FiscalYear <= currentYear);

        if (fiscalYear.HasValue && fiscalYear.Value > 0)
            query = query.Where(p => p.FiscalYear == fiscalYear.Value);

        if (periodNumber.HasValue && periodNumber.Value > 0)
            query = query.Where(p => p.PeriodNumber == periodNumber.Value);

        var periods = await query
            .OrderByDescending(p => p.FiscalYear)
            .ThenByDescending(p => p.PeriodNumber)
            .Take(13)
            .ToListAsync(ct);

        var periodIds = periods.Select(p => p.Id).ToList();
        var controls = await _dbContext.AccountingPeriodLegacyControls
            .AsNoTracking()
            .Where(c => c.CompanyId == companyId && periodIds.Contains(c.AccountingPeriodId) && !c.IsDeleted)
            .ToDictionaryAsync(c => c.AccountingPeriodId, ct);

        var dtos = periods.Select(p =>
        {
            controls.TryGetValue(p.Id, out var ctrl);
            return MapLegacyAccountingPeriodDto(p, ctrl, null);
        }).ToList();

        return Result<IReadOnlyList<AccountingPeriodControlLegacyDto>>.Success(dtos);
    }

    public async Task<Result<IReadOnlyList<AccountingPeriodControlLegacyDto>>> GetAccountingPeriodsControlLegacyAsync(
        int companyId,
        int? fiscalYear,
        int? periodNumber,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<AccountingPeriodControlLegacyDto>>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var query = _dbContext.AccountingPeriods
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId && p.Status != "CANCELADO");

        if (fiscalYear.HasValue && fiscalYear.Value > 0)
            query = query.Where(p => p.FiscalYear == fiscalYear.Value);

        if (periodNumber.HasValue && periodNumber.Value > 0)
            query = query.Where(p => p.PeriodNumber == periodNumber.Value);

        var periods = await query
            .OrderByDescending(p => p.FiscalYear)
            .ThenBy(p => p.PeriodNumber)
            .ToListAsync(ct);

        var periodIds = periods.Select(p => p.Id).ToList();
        var controls = await _dbContext.AccountingPeriodLegacyControls
            .AsNoTracking()
            .Where(c => c.CompanyId == companyId && periodIds.Contains(c.AccountingPeriodId) && !c.IsDeleted)
            .ToDictionaryAsync(c => c.AccountingPeriodId, ct);

        var dtos = periods.Select(p =>
        {
            controls.TryGetValue(p.Id, out var ctrl);
            return MapLegacyAccountingPeriodDto(p, ctrl, null);
        }).ToList();

        return Result<IReadOnlyList<AccountingPeriodControlLegacyDto>>.Success(dtos);
    }

    public async Task<Result<AccountingPeriodControlLegacyDto>> GetAccountingPeriodControlLegacyByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<AccountingPeriodControlLegacyDto>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var period = await _dbContext.AccountingPeriods
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id && p.CompanyId == companyId && p.Status != "CANCELADO", ct);

        if (period is null)
            return Result<AccountingPeriodControlLegacyDto>.Failure("Periodo contable no encontrado.", "NOT_FOUND");

        var ctrl = await _dbContext.AccountingPeriodLegacyControls
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.CompanyId == companyId && c.AccountingPeriodId == period.Id && !c.IsDeleted, ct);

        return Result<AccountingPeriodControlLegacyDto>.Success(MapLegacyAccountingPeriodDto(period, ctrl, null));
    }

    public async Task<Result<AccountingPeriodControlLegacyDto>> SaveAccountingPeriodControlLegacyAsync(
        SaveAccountingPeriodControlLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<AccountingPeriodControlLegacyDto>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var effectivePeriod = request.IsExtraordinaryPeriod ? 13 : request.PeriodNumber;
        var validationError = ValidateAccountingPeriodRequest(request, effectivePeriod);
        if (validationError is not null)
            return Result<AccountingPeriodControlLegacyDto>.Failure(validationError, "VALIDATION_ERROR");

        var duplicate = await _dbContext.AccountingPeriods
            .AnyAsync(p => p.CompanyId == request.CompanyId &&
                           p.Id != request.Id &&
                           p.FiscalYear == request.FiscalYear &&
                           p.PeriodNumber == effectivePeriod &&
                           p.Status != "CANCELADO", ct);

        if (duplicate)
            return Result<AccountingPeriodControlLegacyDto>.Failure(
                $"Ya existe el periodo {effectivePeriod}/{request.FiscalYear} en esta empresa.", "DUPLICATE_PERIOD");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var startUtc = ResolvePeriodStart(request.FiscalYear, effectivePeriod, request.StartDateUtc);
        var endUtc = ResolvePeriodEnd(request.FiscalYear, effectivePeriod, request.EndDateUtc);

        AccountingPeriod? period;
        var isNew = request.Id <= 0;
        if (isNew)
        {
            period = new AccountingPeriod
            {
                CompanyId = request.CompanyId,
                FiscalYear = request.FiscalYear,
                PeriodNumber = effectivePeriod,
                StartDateUtc = startUtc,
                EndDateUtc = endUtc,
                Status = "ABIERTO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _dbContext.AccountingPeriods.Add(period);
            await _dbContext.SaveChangesAsync(ct);
        }
        else
        {
            period = await _dbContext.AccountingPeriods
                .FirstOrDefaultAsync(p => p.Id == request.Id && p.CompanyId == request.CompanyId && p.Status != "CANCELADO", ct);

            if (period is null)
                return Result<AccountingPeriodControlLegacyDto>.Failure("Periodo contable no encontrado.", "NOT_FOUND");

            period.FiscalYear = request.FiscalYear;
            period.PeriodNumber = effectivePeriod;
            period.StartDateUtc = startUtc;
            period.EndDateUtc = endUtc;
        }

        var control = await _dbContext.AccountingPeriodLegacyControls
            .FirstOrDefaultAsync(c => c.CompanyId == request.CompanyId && c.AccountingPeriodId == period.Id && !c.IsDeleted, ct);

        if (control is null)
        {
            control = new AccountingPeriodLegacyControl
            {
                CompanyId = request.CompanyId,
                AccountingPeriodId = period.Id,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _dbContext.AccountingPeriodLegacyControls.Add(control);
        }
        else
        {
            control.UpdatedAtUtc = DateTime.UtcNow;
            control.UpdatedBy = actor;
        }

        ApplyStatusTransition(period, control, request, actor);
        control.ReleaseForAccounting = request.ReleaseForAccounting;
        control.RecalculateRequested = request.RecalculateRequested;
        control.RecalculatedAtUtc = request.RecalculateRequested ? DateTime.UtcNow : null;
        control.RecalculatedBy = request.RecalculateRequested ? actor : null;
        control.AllowJournalVouchers = request.AllowJournalVouchers;
        control.AllowExpenseVouchers = request.AllowExpenseVouchers;
        control.AllowIncomeVouchers = request.AllowIncomeVouchers;
        control.AllowClosingVouchers = request.AllowClosingVouchers;
        control.IsExtraordinaryPeriod = request.IsExtraordinaryPeriod;

        await _dbContext.SaveChangesAsync(ct);

        var msg = isNew
            ? $"Periodo {effectivePeriod}/{request.FiscalYear} registrado correctamente."
            : $"Periodo {effectivePeriod}/{request.FiscalYear} actualizado correctamente.";

        return Result<AccountingPeriodControlLegacyDto>.Success(MapLegacyAccountingPeriodDto(period, control, msg));
    }

    public async Task<Result<string>> DeleteAccountingPeriodControlLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var period = await _dbContext.AccountingPeriods
            .FirstOrDefaultAsync(p => p.Id == id && p.CompanyId == companyId && p.Status != "CANCELADO", ct);

        if (period is null)
            return Result<string>.Failure("Periodo contable no encontrado.", "NOT_FOUND");

        var hasEntries = await _dbContext.AccountingJournalEntries
            .AnyAsync(e => e.CompanyId == companyId && e.FiscalYear == period.FiscalYear &&
                           e.FiscalMonth == period.PeriodNumber && !e.IsDeleted, ct);

        if (hasEntries)
            return Result<string>.Failure("No se puede eliminar el periodo porque ya existen pólizas registradas.", "PERIOD_IN_USE");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        period.Status = "CANCELADO";

        var control = await _dbContext.AccountingPeriodLegacyControls
            .FirstOrDefaultAsync(c => c.CompanyId == companyId && c.AccountingPeriodId == period.Id && !c.IsDeleted, ct);

        if (control is not null)
        {
            control.IsDeleted = true;
            control.DeletedAtUtc = DateTime.UtcNow;
            control.DeletedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Registro Eliminado");
    }

    private static string? ValidateAccountingPeriodRequest(SaveAccountingPeriodControlLegacyRequest request, int effectivePeriod)
    {
        if (request.FiscalYear < 1990 || request.FiscalYear > 2100)
            return "El ejercicio fiscal es inválido.";

        if (!request.IsExtraordinaryPeriod && (effectivePeriod < 1 || effectivePeriod > 12))
            return "El periodo debe encontrarse entre 1 y 12 (o marcar Periodo Extraordinario para el periodo 13).";

        if (!request.IsExtraordinaryPeriod)
        {
            if (!request.StartDateUtc.HasValue || !request.EndDateUtc.HasValue)
                return "La fecha de inicio y fin del periodo son obligatorias.";
            if (request.EndDateUtc.Value.Date < request.StartDateUtc.Value.Date)
                return "La Fecha Fin debe ser mayor a la Fecha Inicio del periodo";
        }

        var normalizedStatus = NormalizeAccountingTargetStatus(request.TargetStatus);
        if (normalizedStatus == "ABIERTO" && !request.OpenedAtUtc.HasValue)
            return "Debe seleccionar la fecha Abierto del periodo";
        if (normalizedStatus == "CERRADO" && !request.ClosedAtUtc.HasValue)
            return "Debe seleccionar la fecha Cerrado del periodo";

        return null;
    }

    private static string NormalizeAccountingTargetStatus(string? targetStatus)
    {
        var value = (targetStatus ?? string.Empty).Trim().ToUpperInvariant();
        if (value is "CERRAR" or "CERRADO" or "CLOSED")
            return "CERRADO";
        if (value is "ABRIR" or "ABIERTO" or "OPEN")
            return "ABIERTO";
        return "ACTIVO";
    }

    private static void ApplyStatusTransition(
        AccountingPeriod period,
        AccountingPeriodLegacyControl control,
        SaveAccountingPeriodControlLegacyRequest request,
        string actor)
    {
        var targetStatus = NormalizeAccountingTargetStatus(request.TargetStatus);
        if (targetStatus == "ABIERTO")
        {
            var wasClosed = string.Equals(period.Status, "CERRADO", StringComparison.OrdinalIgnoreCase);
            period.Status = "ABIERTO";
            period.ClosedAtUtc = null;
            control.OpenedAtUtc = request.OpenedAtUtc;
            control.OpenedBy = actor;
            if (wasClosed)
            {
                period.ReopenedAtUtc = DateTime.UtcNow;
                period.ReopenedBy = actor;
            }
        }
        else if (targetStatus == "CERRADO")
        {
            period.Status = "CERRADO";
            period.ClosedAtUtc = request.ClosedAtUtc;
            period.ClosedBy = actor;
        }
        else
        {
            period.Status = control.OpenedAtUtc.HasValue ? "ABIERTO" : "ACTIVO";
            period.ClosedAtUtc = null;
        }
    }

    private static DateTime ResolvePeriodStart(int fiscalYear, int periodNumber, DateTime? startDate) =>
        startDate ?? new DateTime(fiscalYear, Math.Clamp(periodNumber, 1, 12), 1, 0, 0, 0, DateTimeKind.Utc);

    private static DateTime ResolvePeriodEnd(int fiscalYear, int periodNumber, DateTime? endDate)
    {
        if (endDate.HasValue) return endDate.Value;
        var month = Math.Clamp(periodNumber, 1, 12);
        return new DateTime(fiscalYear, month, DateTime.DaysInMonth(fiscalYear, month), 23, 59, 59, DateTimeKind.Utc);
    }

    private static AccountingPeriodControlLegacyDto MapLegacyAccountingPeriodDto(
        AccountingPeriod p,
        AccountingPeriodLegacyControl? ctrl,
        string? legacyMessage) =>
        new(
            p.Id,
            p.CompanyId,
            p.PeriodNumber,
            p.FiscalYear,
            p.StartDateUtc,
            p.EndDateUtc,
            p.Status,
            ctrl?.ReleaseForAccounting ?? false,
            ctrl?.RecalculateRequested ?? false,
            ctrl?.RecalculatedAtUtc,
            ctrl?.RecalculatedBy,
            ctrl?.OpenedAtUtc,
            ctrl?.OpenedBy,
            p.ClosedAtUtc,
            p.ClosedBy,
            ctrl?.AllowJournalVouchers ?? true,
            ctrl?.AllowExpenseVouchers ?? true,
            ctrl?.AllowIncomeVouchers ?? true,
            ctrl?.AllowClosingVouchers ?? true,
            ctrl?.IsExtraordinaryPeriod ?? (p.PeriodNumber == 13),
            legacyMessage);
}
