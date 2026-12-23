using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.BankReconciliation.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class BankReconciliationService
{
    public async Task<Result<CashFlowForecastProjectionDto>> GetCashFlowProjectionAsync(
        int companyId,
        CancellationToken ct = default)
    {
        var accounts = await _dbContext.BankAccounts
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && x.IsActive)
            .ToListAsync(ct);

        var currentBalance = accounts.Sum(x => x.CurrentBalance);

        var forecastItems = await _dbContext.CashFlowForecastItems
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && x.Status != "CANCELADO")
            .OrderBy(x => x.ForecastDateUtc)
            .ToListAsync(ct);

        var policy = _policyProvider.GetPolicy<IBankReconciliationAndCashFlowPolicy>(companyId);

        var now = DateTime.UtcNow;
        var weeklySummaries = new List<WeeklyCashFlowSummaryDto>();

        decimal runningProjectedBalance = currentBalance;

        for (int i = 0; i < 4; i++)
        {
            var weekStart = now.Date.AddDays(i * 7);
            var weekEnd = weekStart.AddDays(6);
            var cal = CultureInfo.InvariantCulture.Calendar;
            var weekNum = cal.GetWeekOfYear(weekStart, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);

            var itemsInWeek = forecastItems.Where(x => x.ForecastDateUtc.Date >= weekStart && x.ForecastDateUtc.Date <= weekEnd).ToList();
            var inflows = itemsInWeek.Where(x => x.FlowType == "INGRESO").Sum(x => x.ProjectedAmountMxn);
            var outflows = itemsInWeek.Where(x => x.FlowType == "EGRESO").Sum(x => x.ProjectedAmountMxn);
            var netFlow = inflows - outflows;

            runningProjectedBalance += netFlow;

            var liquidityEval = policy.EvaluateCashFlowLiquidityStatus(runningProjectedBalance, 0, 0);

            weeklySummaries.Add(new WeeklyCashFlowSummaryDto(
                WeekNumber: weekNum,
                WeekStartDateUtc: weekStart,
                WeekEndDateUtc: weekEnd,
                ProjectedInflowsMxn: inflows,
                ProjectedOutflowsMxn: outflows,
                NetOperatingFlowMxn: netFlow,
                ProjectedEndingBalanceMxn: runningProjectedBalance,
                LiquidityStatus: liquidityEval.LiquidityStatus,
                AlertMessage: liquidityEval.AlertMessage
            ));
        }

        var totalInflows = forecastItems.Where(x => x.FlowType == "INGRESO").Sum(x => x.ProjectedAmountMxn);
        var totalOutflows = forecastItems.Where(x => x.FlowType == "EGRESO").Sum(x => x.ProjectedAmountMxn);
        var globalLiquidity = policy.EvaluateCashFlowLiquidityStatus(currentBalance, totalInflows, totalOutflows);

        var projection = new CashFlowForecastProjectionDto(
            CurrentOperatingBalanceMxn: currentBalance,
            MinimumRequiredReserveMxn: globalLiquidity.MinimumRequiredReserve,
            TotalProjectedInflowsMxn: totalInflows,
            TotalProjectedOutflowsMxn: totalOutflows,
            FinalProjectedBalanceMxn: currentBalance + totalInflows - totalOutflows,
            GlobalLiquidityStatus: globalLiquidity.LiquidityStatus,
            LiquidityAlertMessage: globalLiquidity.AlertMessage,
            WeeklyBreakdown: weeklySummaries,
            ForecastItems: forecastItems.Select(MapForecastItemToDto).ToList()
        );

        return Result<CashFlowForecastProjectionDto>.Success(projection);
    }

    public async Task<Result<CashFlowForecastItemDto>> CreateCashFlowForecastItemAsync(
        int companyId,
        CreateCashFlowForecastItemRequest request,
        CancellationToken ct = default)
    {
        var cal = CultureInfo.InvariantCulture.Calendar;
        var weekNum = cal.GetWeekOfYear(request.ForecastDateUtc, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);

        var entity = new CashFlowForecastItem
        {
            CompanyId = companyId,
            BankAccountId = request.BankAccountId,
            BankAccountAlias = request.BankAccountAlias,
            ForecastDateUtc = request.ForecastDateUtc,
            ForecastWeekNumber = weekNum,
            ForecastYear = request.ForecastDateUtc.Year,
            FlowType = request.FlowType,
            Category = request.Category,
            Concept = request.Concept,
            ProjectedAmountMxn = request.ProjectedAmountMxn,
            ActualExecutedAmountMxn = 0m,
            CertaintyLevel = request.CertaintyLevel,
            Status = "PROYECTADO",
            Notes = request.Notes
        };

        _dbContext.CashFlowForecastItems.Add(entity);
        await _dbContext.SaveChangesAsync(ct);

        return Result<CashFlowForecastItemDto>.Success(MapForecastItemToDto(entity));
    }

    public async Task<Result<BankReconciliationDashboardSummaryDto>> GetDashboardSummaryAsync(
        int companyId,
        CancellationToken ct = default)
    {
        var statementItems = await _dbContext.BankStatementItems
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId)
            .ToListAsync(ct);

        var reconciliations = await _dbContext.BankReconciliationRecords
            .Include(x => x.Matches)
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId)
            .ToListAsync(ct);

        var accounts = await _dbContext.BankAccounts
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && x.IsActive)
            .ToListAsync(ct);

        var forecastItems = await _dbContext.CashFlowForecastItems
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && x.Status == "PROYECTADO")
            .OrderBy(x => x.ForecastDateUtc)
            .Take(10)
            .ToListAsync(ct);

        var policy = _policyProvider.GetPolicy<IBankReconciliationAndCashFlowPolicy>(companyId);

        var pendingStatementItems = statementItems.Where(x => x.Status == "PENDIENTE").ToList();
        var currentBookBalance = accounts.Sum(x => x.CurrentBalance);
        var latestStatementBalance = statementItems.OrderByDescending(x => x.OperationDateUtc).FirstOrDefault()?.RunningBalance ?? currentBookBalance;

        var totalDifference = reconciliations.Where(x => x.Status != "CERRADO_AUDITADO").Sum(x => x.DifferenceAmount);
        var liquidityEval = policy.EvaluateCashFlowLiquidityStatus(currentBookBalance, 0, 0);

        var summary = new BankReconciliationDashboardSummaryDto(
            TotalPendingStatementItemsCount: pendingStatementItems.Count,
            TotalPendingStatementAmountMxn: pendingStatementItems.Sum(x => x.Amount),
            ActiveReconciliationRecordsCount: reconciliations.Count(x => x.Status != "CERRADO_AUDITADO"),
            CurrentConsolidatedBankBalanceMxn: latestStatementBalance,
            CurrentConsolidatedBookBalanceMxn: currentBookBalance,
            TotalReconciliationDifferenceMxn: totalDifference,
            CurrentCashReserveMxn: liquidityEval.MinimumRequiredReserve,
            CashFlowLiquidityStatus: liquidityEval.LiquidityStatus,
            RecentReconciliations: reconciliations.OrderByDescending(x => x.Id).Take(5).Select(MapReconciliationToDto).ToList(),
            RecentStatementItems: statementItems.OrderByDescending(x => x.OperationDateUtc).Take(10).Select(MapStatementItemToDto).ToList(),
            UpcomingForecastItems: forecastItems.Select(MapForecastItemToDto).ToList()
        );

        return Result<BankReconciliationDashboardSummaryDto>.Success(summary);
    }
}
