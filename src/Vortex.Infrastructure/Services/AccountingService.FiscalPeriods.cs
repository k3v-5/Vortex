using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class AccountingService
{
    public async Task<Result<IReadOnlyList<AccountingFiscalPeriodDto>>> GetFiscalPeriodsAsync(int fiscalYear, CancellationToken ct = default)
    {
        int companyId = GetCurrentCompanyId();
        var periods = await _context.AccountingFiscalPeriods
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId && p.FiscalYear == fiscalYear && !p.IsDeleted)
            .OrderBy(p => p.FiscalMonth)
            .ToListAsync(ct);

        if (periods.Count == 0)
        {
            var newPeriods = new List<AccountingFiscalPeriod>();
            for (int m = 1; m <= 12; m++)
            {
                newPeriods.Add(new AccountingFiscalPeriod
                {
                    CompanyId = companyId,
                    FiscalYear = fiscalYear,
                    FiscalMonth = m,
                    PeriodStatus = "ABIERTO",
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = "SYSTEM"
                });
            }
            _context.AccountingFiscalPeriods.AddRange(newPeriods);
            await _context.SaveChangesAsync(ct);
            periods = newPeriods;
        }

        return Result<IReadOnlyList<AccountingFiscalPeriodDto>>.Success(periods.Select(MapToDto).ToList());
    }

    public async Task<Result<PeriodClosureValidationResult>> CloseFiscalPeriodAsync(ClosePeriodRequest request, CancellationToken ct = default)
    {
        var validation = await _closePeriodValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
        {
            return Result<PeriodClosureValidationResult>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        int companyId = GetCurrentCompanyId();
        var period = await _context.AccountingFiscalPeriods
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.FiscalYear == request.FiscalYear && p.FiscalMonth == request.FiscalMonth && !p.IsDeleted, ct);

        if (period == null)
        {
            period = new AccountingFiscalPeriod
            {
                CompanyId = companyId,
                FiscalYear = request.FiscalYear,
                FiscalMonth = request.FiscalMonth,
                PeriodStatus = "ABIERTO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "SYSTEM"
            };
            _context.AccountingFiscalPeriods.Add(period);
            await _context.SaveChangesAsync(ct);
        }

        if (period.PeriodStatus == "CERRADO_DEFINITIVO")
        {
            return Result<PeriodClosureValidationResult>.Failure($"El periodo fiscal {request.FiscalYear}-{request.FiscalMonth:D2} ya se encuentra 'CERRADO_DEFINITIVO'.");
        }

        var vouchers = await _context.AccountingVouchers
            .Where(v => v.CompanyId == companyId && !v.IsDeleted &&
                        v.AccountingDateUtc.Year == request.FiscalYear &&
                        v.AccountingDateUtc.Month == request.FiscalMonth)
            .ToListAsync(ct);

        var policy = _policyProvider.GetPolicy<IAccountingPolicy>(companyId);
        var closureResult = policy.ValidatePeriodClosure(period, vouchers, request.IsDefinitiveClosure);

        if (!closureResult.CanClose)
        {
            return Result<PeriodClosureValidationResult>.Failure($"Bloqueo al cierre de periodo: {string.Join("; ", closureResult.BlockingReasons)}");
        }

        period.PeriodStatus = request.IsDefinitiveClosure ? "CERRADO_DEFINITIVO" : "CERRADO_PREVIO";
        period.ClosedAtUtc = DateTime.UtcNow;
        period.ClosedBy = "CONTRALOR_AUDITOR";
        await _context.SaveChangesAsync(ct);

        return Result<PeriodClosureValidationResult>.Success(closureResult);
    }

    public async Task<Result<AccountingFiscalPeriodDto>> ReopenFiscalPeriodAsync(ReopenPeriodRequest request, string userRole, CancellationToken ct = default)
    {
        var validation = await _reopenPeriodValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
        {
            return Result<AccountingFiscalPeriodDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        int companyId = GetCurrentCompanyId();
        var period = await _context.AccountingFiscalPeriods
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.FiscalYear == request.FiscalYear && p.FiscalMonth == request.FiscalMonth && !p.IsDeleted, ct);

        if (period == null)
        {
            return Result<AccountingFiscalPeriodDto>.Failure($"Periodo fiscal {request.FiscalYear}-{request.FiscalMonth:D2} no encontrado.");
        }

        if (period.PeriodStatus == "ABIERTO")
        {
            return Result<AccountingFiscalPeriodDto>.Failure("El periodo contable ya se encuentra 'ABIERTO'.");
        }

        var policy = _policyProvider.GetPolicy<IAccountingPolicy>(companyId);
        bool canReopen = policy.CanReopenPeriod(period, userRole);

        if (!canReopen)
        {
            return Result<AccountingFiscalPeriodDto>.Failure($"No cuenta con las facultades ni autorizaciones requeridas para reabrir el periodo contable en estatus '{period.PeriodStatus}'.");
        }

        period.PeriodStatus = "ABIERTO";
        period.ReopenedAtUtc = DateTime.UtcNow;
        period.ReopenedBy = userRole;
        await _context.SaveChangesAsync(ct);

        return Result<AccountingFiscalPeriodDto>.Success(MapToDto(period));
    }
}
