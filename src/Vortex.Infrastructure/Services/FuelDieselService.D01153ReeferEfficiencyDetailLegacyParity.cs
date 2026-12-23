using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class FuelDieselService
{
    public async Task<Result<ReeferEfficiencyDetailSummaryLegacyDto>> QueryReeferEfficiencyDetailReportLegacyAsync(
        int companyId,
        string? reeferEquipmentCode = null,
        string? trailerEconomicNumber = null,
        string? operatorName = null,
        string? efficiencyStatus = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<ReeferEfficiencyDetailSummaryLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _context.ReeferFuelVouchersAndEfficiencies
            .AsNoTracking()
            .Where(v => !v.IsDeleted && v.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(reeferEquipmentCode))
        {
            var code = reeferEquipmentCode.Trim();
            query = query.Where(v => v.ReeferEquipmentCode.Contains(code));
        }

        if (!string.IsNullOrWhiteSpace(trailerEconomicNumber))
        {
            var trailer = trailerEconomicNumber.Trim();
            query = query.Where(v => v.TrailerEconomicNumber.Contains(trailer));
        }

        if (!string.IsNullOrWhiteSpace(operatorName))
        {
            var op = operatorName.Trim();
            query = query.Where(v => v.OperatorName.Contains(op));
        }

        if (!string.IsNullOrWhiteSpace(efficiencyStatus))
        {
            var st = efficiencyStatus.Trim().ToUpperInvariant();
            query = query.Where(v => v.EfficiencyStatus == st);
        }

        if (startDateUtc.HasValue)
            query = query.Where(v => v.CreatedAtUtc >= startDateUtc.Value);

        if (endDateUtc.HasValue)
            query = query.Where(v => v.CreatedAtUtc <= endDateUtc.Value);

        var items = await query.OrderByDescending(v => v.CreatedAtUtc).ThenByDescending(v => v.Id).ToListAsync(ct);

        var rows = items.Select(v => new ReeferEfficiencyDetailRowLegacyDto(
            v.Id,
            v.VoucherFolio,
            v.ReeferEquipmentCode,
            v.TrailerEconomicNumber,
            v.OperatorName,
            v.InitialEngineHours,
            v.FinalEngineHours,
            v.TotalOperatingHours,
            v.LoadedLiters,
            v.ExpectedConsumptionLiters,
            v.ActualRateLitersPerHour,
            v.DifferenceLiters,
            v.FuelUnitPrice,
            v.TotalCostAmount,
            v.ExcessiveConsumptionPenaltyAmount,
            v.EfficiencyStatus,
            v.CreatedAtUtc)).ToList();

        var totalHours = rows.Sum(r => r.TotalOperatingHours);
        var totalLiters = rows.Sum(r => r.LoadedLiters);
        var totalExpected = rows.Sum(r => r.ExpectedConsumptionLiters);
        var weightedRate = totalHours > 0m ? Math.Round(totalLiters / totalHours, 4) : 0m;

        return Result<ReeferEfficiencyDetailSummaryLegacyDto>.Success(new ReeferEfficiencyDetailSummaryLegacyDto(
            rows.Count,
            totalHours,
            totalLiters,
            totalExpected,
            weightedRate,
            rows.Sum(r => r.TotalCostAmount),
            rows.Sum(r => r.ExcessiveConsumptionPenaltyAmount),
            rows));
    }
}
