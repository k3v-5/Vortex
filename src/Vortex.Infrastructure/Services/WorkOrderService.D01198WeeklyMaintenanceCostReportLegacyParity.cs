using System;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class WorkOrderService
{
    public async Task<Result<WeeklyMaintenanceCostReportResultLegacyDto>> QueryWeeklyMaintenanceCostReportLegacyAsync(
        int companyId,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<WeeklyMaintenanceCostReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var today = DateTime.UtcNow.Date;
        var start = DateTime.SpecifyKind((startDateUtc ?? new DateTime(today.Year, today.Month, 1)).Date, DateTimeKind.Utc);
        var rawEnd = endDateUtc ?? today.AddDays(1);
        var end = DateTime.SpecifyKind(rawEnd.TimeOfDay == TimeSpan.Zero ? rawEnd.Date.AddDays(1).AddTicks(-1) : rawEnd, DateTimeKind.Utc);

        var workOrders = await _context.WorkOrders
            .AsNoTracking()
            .Include(w => w.Costs)
            .Include(w => w.Schedule)
            .Where(w => !w.IsDeleted
                && w.CompanyId == companyId
                && w.Status != "CANCELADA"
                && w.CreatedAtUtc >= start
                && w.CreatedAtUtc <= end)
            .ToListAsync(ct);

        var weeks = workOrders
            .GroupBy(w =>
            {
                var dt = w.Schedule != null ? w.Schedule.ScheduledDate : w.CreatedAtUtc;
                return $"{ISOWeek.GetYear(dt)}-W{ISOWeek.GetWeekOfYear(dt):D2}";
            })
            .OrderBy(g => g.Key)
            .Select(g =>
            {
                var labor = g.Sum(x => x.Costs?.LaborCost ?? 0m);
                var parts = g.Sum(x => x.Costs?.PartsCost ?? 0m);
                var budget = g.Sum(x => x.Costs?.EstimatedCost ?? 0m);
                var actual = labor + parts;
                var variance = budget - actual;
                var usagePct = budget > 0m ? decimal.Round((actual / budget) * 100m, 2, MidpointRounding.AwayFromZero) : 0m;

                return new WeeklyMaintenanceCostRowLegacyDto(
                    g.Key,
                    g.Count(),
                    labor,
                    parts,
                    budget,
                    actual,
                    variance,
                    usagePct);
            })
            .ToList();

        var grandBudget = weeks.Sum(w => w.EstimatedBudgetCost);
        var grandActual = weeks.Sum(w => w.ActualTotalCost);
        var grandVariance = grandBudget - grandActual;
        var overallPct = grandBudget > 0m ? decimal.Round((grandActual / grandBudget) * 100m, 2, MidpointRounding.AwayFromZero) : 0m;

        return Result<WeeklyMaintenanceCostReportResultLegacyDto>.Success(
            new WeeklyMaintenanceCostReportResultLegacyDto(
                companyId,
                start,
                end,
                weeks.Count,
                workOrders.Count,
                grandBudget,
                grandActual,
                grandVariance,
                overallPct,
                weeks));
    }
}
