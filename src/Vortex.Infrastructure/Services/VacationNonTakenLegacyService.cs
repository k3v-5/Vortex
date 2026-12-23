using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public sealed class VacationNonTakenLegacyService : IVacationNonTakenLegacyService
{
    private readonly VortexDbContext _db;
    private readonly IValidator<SaveVacationNonTakenPayrollRequest> _validator;

    public VacationNonTakenLegacyService(
        VortexDbContext db,
        IValidator<SaveVacationNonTakenPayrollRequest> validator)
    {
        _db = db;
        _validator = validator;
    }

    public async Task<Result<VacationNonTakenWorkerSummaryDto>> GetWorkerSummaryAsync(
        int companyId,
        int employeeId,
        int? vacationPeriodId,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || employeeId <= 0)
            return Result<VacationNonTakenWorkerSummaryDto>.Failure("Empresa y trabajador son requeridos.", "VALIDATION");

        var emp = await _db.Employees
            .Include(e => e.Employment)
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.CompanyId == companyId && e.Id == employeeId && !e.IsDeleted, ct);

        if (emp == null)
            return Result<VacationNonTakenWorkerSummaryDto>.Failure("Trabajador no encontrado.", "NOT_FOUND");

        var periodBalances = await _db.EmployeeVacationPeriodBalances
            .Include(b => b.VacationPeriod)
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(b => b.CompanyId == companyId && b.EmployeeId == employeeId && !b.IsDeleted)
            .OrderByDescending(b => b.VacationPeriod != null ? b.VacationPeriod.StartYear : 0)
            .ThenByDescending(b => b.Id)
            .ToListAsync(ct);

        var activePeriodBalance = vacationPeriodId is > 0
            ? periodBalances.FirstOrDefault(b => b.VacationPeriodId == vacationPeriodId.Value)
            : periodBalances.FirstOrDefault();

        var legacyBalance = await _db.VacationLeaveBalances
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.CompanyId == companyId && b.EmployeeId == employeeId && !b.IsDeleted, ct);

        var settlements = await _db.VacationNonTakenPayrollSettlements
            .Include(s => s.VacationPeriod)
            .Include(s => s.PayrollCompanyPeriod)
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(s => s.CompanyId == companyId && s.EmployeeId == employeeId && !s.IsDeleted)
            .OrderByDescending(s => s.PaymentDateUtc)
            .ThenByDescending(s => s.Id)
            .ToListAsync(ct);

        int entitledDays = activePeriodBalance?.EntitledDays ?? legacyBalance?.TotalEarnedDays ?? 0;
        decimal remainingDays = activePeriodBalance?.RemainingBalanceDays
            ?? (decimal)(legacyBalance?.RemainingDaysBalance ?? 0);
        int nonTakenPaidDays = settlements
            .Where(s => !vacationPeriodId.HasValue || s.VacationPeriodId == vacationPeriodId.Value)
            .Sum(s => s.DaysPaid);
        decimal takenDays = Math.Max(0m, entitledDays - remainingDays);
        decimal dailySalary = emp.Employment?.DailySalary ?? legacyBalance?.DailySalary ?? 0m;
        var payPeriodicity = string.IsNullOrWhiteSpace(emp.Employment?.PaymentFrequency)
            ? "SEMANAL"
            : emp.Employment.PaymentFrequency.Trim().ToUpperInvariant();

        var dto = new VacationNonTakenWorkerSummaryDto(
            emp.Id,
            emp.EmployeeNumber,
            emp.FullName,
            payPeriodicity,
            dailySalary,
            activePeriodBalance?.VacationPeriodId,
            activePeriodBalance?.VacationPeriod?.PeriodLabel,
            entitledDays,
            takenDays,
            nonTakenPaidDays,
            remainingDays,
            settlements.Select(s => MapSettlementDto(s, emp)).ToList());

        return Result<VacationNonTakenWorkerSummaryDto>.Success(dto);
    }

    public async Task<Result<VacationNonTakenPayrollSettlementDto>> SaveAsync(
        SaveVacationNonTakenPayrollRequest request,
        CancellationToken ct = default)
    {
        var vr = await _validator.ValidateAsync(request, ct);
        if (!vr.IsValid)
            return Result<VacationNonTakenPayrollSettlementDto>.Failure(
                string.Join(" ", vr.Errors.Select(e => e.ErrorMessage)), "VALIDATION");

        var emp = await _db.Employees
            .Include(e => e.Employment)
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.CompanyId == request.CompanyId && e.Id == request.EmployeeId && !e.IsDeleted, ct);
        if (emp == null)
            return Result<VacationNonTakenPayrollSettlementDto>.Failure("Trabajador no encontrado.", "NOT_FOUND");

        var periodBalance = await _db.EmployeeVacationPeriodBalances
            .Include(b => b.VacationPeriod)
            .IgnoreQueryFilters()
            .Where(b => b.CompanyId == request.CompanyId && b.EmployeeId == request.EmployeeId && !b.IsDeleted)
            .OrderByDescending(b => request.VacationPeriodId.HasValue && b.VacationPeriodId == request.VacationPeriodId.Value ? 1 : 0)
            .ThenByDescending(b => b.Id)
            .FirstOrDefaultAsync(ct);

        var legacyBalance = await _db.VacationLeaveBalances
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(b => b.CompanyId == request.CompanyId && b.EmployeeId == request.EmployeeId && !b.IsDeleted, ct);

        decimal availableDays = periodBalance?.RemainingBalanceDays ?? (decimal)(legacyBalance?.RemainingDaysBalance ?? 0);
        if (request.DaysPaid > availableDays)
            return Result<VacationNonTakenPayrollSettlementDto>.Failure(
                "Los días que se toman no deben ser mayores a los días restantes.",
                "DAYS_EXCEED_REMAINING");

        var workerPeriodicity = string.IsNullOrWhiteSpace(emp.Employment?.PaymentFrequency)
            ? "SEMANAL"
            : emp.Employment.PaymentFrequency.Trim().ToUpperInvariant();

        var periodValidation = await ResolvePayrollPeriodAsync(
            request.CompanyId, request.PaymentDateUtc.Date, workerPeriodicity, ct);
        if (!periodValidation.IsSuccess)
            return Result<VacationNonTakenPayrollSettlementDto>.Failure(periodValidation.Error, periodValidation.ErrorCode);

        var actor = string.IsNullOrWhiteSpace(request.ActorUser) ? "SYSTEM" : request.ActorUser.Trim();
        var dailySalary = request.DailySalaryOverride > 0m
            ? request.DailySalaryOverride
            : (emp.Employment?.DailySalary ?? legacyBalance?.DailySalary ?? 0m);
        var basePay = Math.Round(request.DaysPaid * dailySalary, 2);
        var bonus = Math.Round(basePay * 0.25m, 2);
        var totalPaid = basePay + bonus;

        var seq = await _db.VacationNonTakenPayrollSettlements.IgnoreQueryFilters()
            .CountAsync(x => x.CompanyId == request.CompanyId, ct) + 1;
        var folio = $"VNT-{DateTime.UtcNow:yyyyMM}-{seq:D5}";

        var resolvedVacPeriodId = request.VacationPeriodId ?? periodBalance?.VacationPeriodId;
        var entity = new VacationNonTakenPayrollSettlementRecord
        {
            CompanyId = request.CompanyId,
            EmployeeId = emp.Id,
            VacationPeriodId = resolvedVacPeriodId,
            PayrollCompanyPeriodId = periodValidation.Value.LegacyPeriodId,
            SettlementFolio = folio,
            PaymentDateUtc = request.PaymentDateUtc.Date,
            DaysPaid = request.DaysPaid,
            DailySalarySnapshot = dailySalary,
            BasePayAmount = basePay,
            VacationBonusAmount = bonus,
            TotalPaidAmount = totalPaid,
            PayPeriodicity = workerPeriodicity,
            Notes = request.Notes?.Trim(),
            Status = "PAGADO",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = actor
        };

        if (periodBalance != null)
        {
            periodBalance.RemainingBalanceDays = Math.Max(0m, periodBalance.RemainingBalanceDays - request.DaysPaid);
            periodBalance.UpdatedAtUtc = DateTime.UtcNow;
            periodBalance.UpdatedBy = actor;
        }
        if (legacyBalance != null)
        {
            legacyBalance.DaysTaken += request.DaysPaid;
            legacyBalance.RemainingDaysBalance = Math.Max(0, legacyBalance.RemainingDaysBalance - request.DaysPaid);
            legacyBalance.UpdatedAtUtc = DateTime.UtcNow;
            legacyBalance.UpdatedBy = actor;
        }

        _db.VacationNonTakenPayrollSettlements.Add(entity);
        await _db.SaveChangesAsync(ct);

        entity.VacationPeriod = periodBalance?.VacationPeriod;
        return Result<VacationNonTakenPayrollSettlementDto>.Success(
            MapSettlementDto(entity, emp, periodValidation.Value.PeriodCode));
    }

    public async Task<Result<bool>> DeleteAsync(DeleteVacationNonTakenPayrollRequest request, CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || request.Id <= 0)
            return Result<bool>.Failure("Empresa y registro requeridos.", "VALIDATION");

        var entity = await _db.VacationNonTakenPayrollSettlements
            .Include(s => s.PayrollCompanyPeriod)
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(s => s.CompanyId == request.CompanyId && s.Id == request.Id && !s.IsDeleted, ct);
        if (entity == null)
            return Result<bool>.Failure("Registro de vacaciones pagadas no encontrado.", "NOT_FOUND");

        if (entity.PayrollCompanyPeriod != null && entity.PayrollCompanyPeriod.HasAuthorizedOrPaidReceipts)
            return Result<bool>.Failure("El periodo de nómina se encuentra autorizado/pagado.", "PAYROLL_PERIOD_LOCKED");

        var actor = string.IsNullOrWhiteSpace(request.ActorUser) ? "SYSTEM" : request.ActorUser.Trim();

        if (entity.VacationPeriodId.HasValue)
        {
            var periodBalance = await _db.EmployeeVacationPeriodBalances
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(b => b.CompanyId == request.CompanyId && b.EmployeeId == entity.EmployeeId && b.VacationPeriodId == entity.VacationPeriodId.Value && !b.IsDeleted, ct);
            if (periodBalance != null)
            {
                periodBalance.RemainingBalanceDays += entity.DaysPaid;
                periodBalance.UpdatedAtUtc = DateTime.UtcNow;
                periodBalance.UpdatedBy = actor;
            }
        }

        var legacyBalance = await _db.VacationLeaveBalances
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(b => b.CompanyId == request.CompanyId && b.EmployeeId == entity.EmployeeId && !b.IsDeleted, ct);
        if (legacyBalance != null)
        {
            legacyBalance.DaysTaken = Math.Max(0, legacyBalance.DaysTaken - entity.DaysPaid);
            legacyBalance.RemainingDaysBalance += entity.DaysPaid;
            legacyBalance.UpdatedAtUtc = DateTime.UtcNow;
            legacyBalance.UpdatedBy = actor;
        }

        entity.Status = "ELIMINADO";
        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = actor;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = actor;

        await _db.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }

    private async Task<Result<(int? LegacyPeriodId, string PeriodCode)>> ResolvePayrollPeriodAsync(
        int companyId,
        DateTime payDate,
        string workerPeriodicity,
        CancellationToken ct)
    {
        var legacyMatches = await _db.PayrollCompanyPeriodLegacyRecords
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId && !p.IsDeleted &&
                ((p.FechaInicio.Date <= payDate && p.FechaFin.Date >= payDate) || p.FechaPago.Date == payDate))
            .ToListAsync(ct);

        if (legacyMatches.Count > 0)
        {
            var ids = legacyMatches.Select(p => p.Id).ToList();
            var configs = await _db.PayrollCompanyPeriodConfigRecords
                .IgnoreQueryFilters()
                .AsNoTracking()
                .Where(c => c.CompanyId == companyId && ids.Contains(c.CompanyPeriodId) && !c.IsDeleted)
                .ToListAsync(ct);

            var periodicityMatches = legacyMatches.Where(p =>
            {
                var cfg = configs.FirstOrDefault(c => c.CompanyPeriodId == p.Id);
                var periodFreq = !string.IsNullOrWhiteSpace(cfg?.PeriodicidadPago)
                    ? cfg.PeriodicidadPago.Trim().ToUpperInvariant()
                    : p.TipoPeriodoNombre.Trim().ToUpperInvariant();
                return string.Equals(periodFreq, workerPeriodicity, StringComparison.OrdinalIgnoreCase);
            }).ToList();

            if (periodicityMatches.Count == 0)
                return Result<(int?, string)>.Failure(
                    "La fecha de pago no está dentro de un periodo de nómina pendiente acorde a la periodicidad de pago del trabajador.",
                    "PAYROLL_PERIOD_PERIODICITY_MISMATCH");

            var openPeriod = periodicityMatches.FirstOrDefault(p => !p.HasAuthorizedOrPaidReceipts);
            if (openPeriod == null)
                return Result<(int?, string)>.Failure(
                    "El periodo de nómina se encuentra autorizado/pagado.",
                    "PAYROLL_PERIOD_LOCKED");

            return Result<(int?, string)>.Success((openPeriod.Id, openPeriod.Periodo));
        }

        var modernMatches = await _db.PayrollPeriods
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId && !p.IsDeleted &&
                ((p.StartDate.Date <= payDate && p.EndDate.Date >= payDate) || p.PaymentDate.Date == payDate))
            .ToListAsync(ct);

        if (modernMatches.Count == 0)
            return Result<(int?, string)>.Failure(
                "No existe un periodo de nómina con esa fecha de pago.",
                "PAYROLL_PERIOD_NOT_FOUND");

        var modernPeriodicityMatches = modernMatches
            .Where(p => string.Equals(p.PeriodType.Trim(), workerPeriodicity, StringComparison.OrdinalIgnoreCase))
            .ToList();
        if (modernPeriodicityMatches.Count == 0)
            return Result<(int?, string)>.Failure(
                "La fecha de pago no está dentro de un periodo de nómina pendiente acorde a la periodicidad de pago del trabajador.",
                "PAYROLL_PERIOD_PERIODICITY_MISMATCH");

        var openModern = modernPeriodicityMatches.FirstOrDefault(p =>
            !string.Equals(p.Status, "AUTORIZADO", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(p.Status, "PAGADO", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(p.Status, "CERRADO", StringComparison.OrdinalIgnoreCase));
        if (openModern == null)
            return Result<(int?, string)>.Failure(
                "El periodo de nómina se encuentra autorizado/pagado.",
                "PAYROLL_PERIOD_LOCKED");

        return Result<(int?, string)>.Success((null, openModern.Code));
    }

    private static VacationNonTakenPayrollSettlementDto MapSettlementDto(
        VacationNonTakenPayrollSettlementRecord entity,
        Employee emp,
        string? periodCodeOverride = null) =>
        new(
            entity.Id,
            entity.CompanyId,
            entity.EmployeeId,
            emp.EmployeeNumber,
            emp.FullName,
            entity.VacationPeriodId,
            entity.VacationPeriod?.PeriodLabel,
            entity.PayrollCompanyPeriodId,
            periodCodeOverride ?? entity.PayrollCompanyPeriod?.Periodo,
            entity.SettlementFolio,
            entity.PaymentDateUtc,
            entity.DaysPaid,
            entity.DailySalarySnapshot,
            entity.BasePayAmount,
            entity.VacationBonusAmount,
            entity.TotalPaidAmount,
            entity.PayPeriodicity,
            entity.Notes,
            entity.Status);
}
