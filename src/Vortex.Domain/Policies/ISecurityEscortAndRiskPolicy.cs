using System.Collections.Generic;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public record EscortRequirementResult(
    bool RequiresEscort,
    string RecommendedEscortType, 
    string Reason,
    string SecurityLevel); 

public record EngineCutSafetyResult(
    bool IsAllowed,
    string SafetyProtocol, 
    string Message);

public record OperatorLiabilityResult(
    bool ShouldChargeOperator,
    decimal ChargeAmountMxn,
    string LegalBasisDescription);

public interface ISecurityEscortAndRiskPolicy
{
    EscortRequirementResult EvaluateEscortRequirement(
        decimal cargoValueMxn,
        bool isNightTravel,
        string corridorName);

    EngineCutSafetyResult EvaluateEngineCutSafety(
        double currentSpeedKmH,
        string triggerReason);

    OperatorLiabilityResult CalculateOperatorLiability(
        AccidentClaimRecord claim);
}
