using System;
using System.Collections.Generic;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public record FuelEfficiencyAuditResult(
    bool IsConforming,
    decimal ActualEfficiencyKmPerLiter,
    decimal TargetEfficiencyKmPerLiter,
    decimal EfficiencyVariancePercent,
    decimal ExpectedLiters,
    decimal LitersVariance,
    decimal FuelDeductionAmount,
    decimal FuelBonusAmount,
    string Status,
    decimal ActualLiters = 0m,
    string Message = ""
);

public record AdvanceValidationResult(
    bool IsAllowed,
    string Message,
    IReadOnlyList<string> Issues
);

public record ExpenseComplianceResult(
    bool IsFullyCompliant,
    decimal CompliantAmount,
    decimal NonCompliantAmount,
    IReadOnlyList<string> Issues
);

public interface ITripSettlementPolicy
{
    FuelEfficiencyAuditResult AuditFuelEfficiency(decimal totalKm, decimal totalLiters, decimal pricePerLiter);
    AdvanceValidationResult ValidateAdvanceRequest(decimal requestedAmount, decimal currentAccumulatedAdvances);
    ExpenseComplianceResult ValidateExpensesCompliance(IEnumerable<TripSettlementExpense> expenses);
}
