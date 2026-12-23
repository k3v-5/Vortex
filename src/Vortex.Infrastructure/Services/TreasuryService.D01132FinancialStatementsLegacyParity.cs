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

public partial class TreasuryService
{
    public async Task<Result<GeneralBalanceSheetReportResponse>> GetGeneralBalanceSheetReportAsync(
        GeneralBalanceSheetFilterRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<GeneralBalanceSheetReportResponse>.Failure("Empresa inválida.");

        var query = _context.GeneralBalanceSheetAccountRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == request.CompanyId && x.FiscalYear == request.FiscalYear);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToLower();
            query = query.Where(x => x.AccountNumber.ToLower().Contains(search) || x.AccountName.ToLower().Contains(search));
        }

        var accounts = await query.OrderBy(x => x.Order).ThenBy(x => x.AccountNumber).ToListAsync(ct);

        var month = request.MonthNumber ?? DateTime.UtcNow.Month;
        var items = accounts.Select(a => new GeneralBalanceSheetItemDto(
            a.Id,
            a.CompanyId,
            a.AccountNumber,
            a.AccountName,
            a.PreviousMonthBalance,
            a.CurrentMonthBalance,
            a.DifferenceAmount,
            a.PreviousMonthName,
            a.CurrentMonthName,
            a.Group1,
            a.Group2,
            a.Group3,
            a.Order,
            a.Status
        )).ToList();

        var totalAssets = accounts.Where(x => x.Group1 == "ACTIVO").Sum(x => x.CurrentMonthBalance);
        var totalLiabilities = accounts.Where(x => x.Group1 == "PASIVO").Sum(x => x.CurrentMonthBalance);
        var totalEquity = accounts.Where(x => x.Group1 == "CAPITAL").Sum(x => x.CurrentMonthBalance);
        var netDiff = totalAssets - (totalLiabilities + totalEquity);

        var report = new GeneralBalanceSheetReportResponse(
            request.CompanyId,
            request.FiscalYear,
            month,
            totalAssets,
            totalLiabilities,
            totalEquity,
            netDiff,
            items
        );

        return Result<GeneralBalanceSheetReportResponse>.Success(report);
    }

    public async Task<Result<List<GeneralBalanceSheetPeriodDto>>> GetGeneralBalanceSheetPeriodsAsync(
        GeneralBalanceSheetPeriodFilterRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<List<GeneralBalanceSheetPeriodDto>>.Failure("Empresa inválida.");

        var query = _context.GeneralBalanceSheetPeriodRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == request.CompanyId);

        if (request.FiscalYear.HasValue)
            query = query.Where(x => x.FiscalYear == request.FiscalYear.Value);

        if (!string.IsNullOrWhiteSpace(request.Status))
            query = query.Where(x => x.Status == request.Status.Trim());

        var list = await query
            .OrderBy(x => x.FiscalYear)
            .ThenBy(x => x.PeriodNumber)
            .Select(x => new GeneralBalanceSheetPeriodDto(
                x.Id,
                x.CompanyId,
                x.PeriodNumber,
                x.FiscalYear,
                x.PeriodName,
                x.StartDate,
                x.EndDate,
                x.TotalAssets,
                x.TotalLiabilities,
                x.TotalEquity,
                x.CalculatedResult,
                x.Status,
                x.IsClosed,
                x.ClosedAt,
                x.ClosedBy
            ))
            .ToListAsync(ct);

        return Result<List<GeneralBalanceSheetPeriodDto>>.Success(list);
    }

    public async Task<Result<GeneralBalanceSheetPeriodDto>> CloseBalanceSheetPeriodAsync(
        CloseBalanceSheetPeriodRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || request.PeriodId <= 0)
            return Result<GeneralBalanceSheetPeriodDto>.Failure("Datos de cierre de período inválidos.");

        var period = await _context.GeneralBalanceSheetPeriodRecords
            .FirstOrDefaultAsync(x => x.Id == request.PeriodId && x.CompanyId == request.CompanyId, ct);

        if (period == null)
            return Result<GeneralBalanceSheetPeriodDto>.Failure("El período de balance no existe.");

        if (period.IsClosed)
            return Result<GeneralBalanceSheetPeriodDto>.Failure("El período contable ya se encuentra cerrado.");

        var accounts = await _context.GeneralBalanceSheetAccountRecords
            .Where(x => x.CompanyId == request.CompanyId && x.FiscalYear == period.FiscalYear)
            .ToListAsync(ct);

        period.TotalAssets = accounts.Where(x => x.Group1 == "ACTIVO").Sum(x => x.CurrentMonthBalance);
        period.TotalLiabilities = accounts.Where(x => x.Group1 == "PASIVO").Sum(x => x.CurrentMonthBalance);
        period.TotalEquity = accounts.Where(x => x.Group1 == "CAPITAL").Sum(x => x.CurrentMonthBalance);
        period.CalculatedResult = period.TotalAssets - (period.TotalLiabilities + period.TotalEquity);
        period.IsClosed = true;
        period.Status = "CERRADO";
        period.ClosedAt = DateTime.UtcNow;
        period.ClosedBy = request.ClosedBy.Trim();

        await _context.SaveChangesAsync(ct);

        var dto = new GeneralBalanceSheetPeriodDto(
            period.Id,
            period.CompanyId,
            period.PeriodNumber,
            period.FiscalYear,
            period.PeriodName,
            period.StartDate,
            period.EndDate,
            period.TotalAssets,
            period.TotalLiabilities,
            period.TotalEquity,
            period.CalculatedResult,
            period.Status,
            period.IsClosed,
            period.ClosedAt,
            period.ClosedBy
        );

        return Result<GeneralBalanceSheetPeriodDto>.Success(dto);
    }

    public async Task<Result<SatTrialBalanceReportResponse>> GetSatTrialBalanceReportAsync(
        SatTrialBalanceFilterRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<SatTrialBalanceReportResponse>.Failure("Empresa inválida.");

        var query = _context.SatTrialBalanceAccountRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == request.CompanyId && x.FiscalYear == request.FiscalYear && x.MonthNumber == request.MonthNumber);

        if (!string.IsNullOrWhiteSpace(request.SatGroupingCode))
            query = query.Where(x => x.SatGroupingCode.StartsWith(request.SatGroupingCode.Trim()));

        if (!string.IsNullOrWhiteSpace(request.AccountType))
            query = query.Where(x => x.AccountType == request.AccountType.Trim());

        var accounts = await query.OrderBy(x => x.SatGroupingCode).ToListAsync(ct);

        var items = accounts.Select(a => new SatTrialBalanceItemDto(
            a.Id,
            a.CompanyId,
            a.AccountType,
            a.AccountSubType,
            a.SatGroupingCode,
            a.AccountName,
            a.AccountLevel,
            a.InitialBalance,
            a.DebitAmount,
            a.CreditAmount,
            a.FinalBalance,
            a.Status
        )).ToList();

        var totalInitial = accounts.Sum(x => x.InitialBalance);
        var totalDebits = accounts.Sum(x => x.DebitAmount);
        var totalCredits = accounts.Sum(x => x.CreditAmount);
        var totalFinal = accounts.Sum(x => x.FinalBalance);
        var isBalanced = Math.Abs(totalDebits - totalCredits) < 0.01m;

        var report = new SatTrialBalanceReportResponse(
            request.CompanyId,
            request.FiscalYear,
            request.MonthNumber,
            totalInitial,
            totalDebits,
            totalCredits,
            totalFinal,
            isBalanced,
            items
        );

        return Result<SatTrialBalanceReportResponse>.Success(report);
    }
}
