using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class EmployeeSeveranceService
{
    public async Task<Result<decimal>> ManageSeveranceConceptWave17Async(
        int companyId, ManageSeveranceConceptWave17Request request, string user = "system", CancellationToken ct = default)
    {
        var settlement = await _context.EmploymentSeveranceSettlements
            .FirstOrDefaultAsync(x => x.Id == request.SeveranceSettlementId && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (settlement == null)
            return Result<decimal>.Failure("Finiquito no encontrado.", "SEVERANCE_NOT_FOUND");

        var action = request.ActionType.Trim().ToUpperInvariant();
        if (action == "DEDUCT")
        {
            settlement.LoansOrDamagesDeduction += request.AdjustmentAmount;
        }
        else if (action == "REMOVE_DEDUCTION")
        {
            settlement.LoansOrDamagesDeduction = Math.Max(0m, settlement.LoansOrDamagesDeduction - request.AdjustmentAmount);
        }
        else
        {
            settlement.OtherPerceptionsAmount += request.AdjustmentAmount;
        }

        settlement.TotalGrossAmount = settlement.ProportionalBonusAmount + settlement.ProportionalVacationAmount + settlement.ProportionalVacationPremiumAmount + settlement.ConstitutionalIndemnityAmount + settlement.SeniorityPremiumAmount + settlement.TwentyDaysPerYearAmount + settlement.OtherPerceptionsAmount;
        settlement.TotalDeductionsAmount = settlement.IsrSettlementWithheld + settlement.LoansOrDamagesDeduction;
        settlement.NetPayableAmount = settlement.TotalGrossAmount - settlement.TotalDeductionsAmount;
        settlement.Notes = $"{settlement.Notes} [{action}:{request.Reason.Trim()}]".Trim();
        settlement.UpdatedAtUtc = DateTime.UtcNow;
        settlement.UpdatedBy = user;
        await _context.SaveChangesAsync(ct);

        return Result<decimal>.Success(settlement.NetPayableAmount);
    }
}
