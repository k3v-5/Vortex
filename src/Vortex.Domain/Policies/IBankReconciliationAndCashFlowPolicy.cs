using System;

namespace Vortex.Domain.Policies;

public record ReconciliationMatchEvaluationResult(
    bool IsMatch,
    string MatchType, 
    decimal VarianceAmount,
    double ConfidenceScore, 
    string Reason
);

public record ReconciliationCloseEvaluationResult(
    bool CanClose,
    bool NeedsAdjustmentEntry,
    decimal AllowedVarianceLimit,
    string Status, 
    string Message
);

public record CashFlowLiquidityEvaluationResult(
    bool IsSufficient,
    decimal MinimumRequiredReserve,
    decimal ProjectedNetBalance,
    decimal DeficitOrSurplusAmount,
    string LiquidityStatus, 
    string AlertMessage
);

public interface IBankReconciliationAndCashFlowPolicy
{
    string PolicyName { get; }

        ReconciliationMatchEvaluationResult EvaluateMovementMatch(
        decimal statementAmount,
        decimal bookAmount,
        DateTime statementValueDate,
        DateTime bookDate,
        string statementReference,
        string bookReference,
        string speiTrackingKey);

        ReconciliationCloseEvaluationResult EvaluateReconciliationCloseReadiness(
        decimal differenceAmount,
        int pendingItemsCount);

        CashFlowLiquidityEvaluationResult EvaluateCashFlowLiquidityStatus(
        decimal currentAvailableBalance,
        decimal projectedInflows,
        decimal projectedOutflows);
}
