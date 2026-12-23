using System;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public record PhysicalInspectionEvaluation(
    InspectionOverallResult OverallResult,
    bool CanCirculate,
    string StatusDescription,
    bool RequiresImmediateWorkOrder,
    string? BlockReason
);

public record PreTripEvaluation(
    string TrafficLightStatus, 
    bool IsApprovedForDispatch,
    bool RequiresImmediateShopWorkOrder,
    string StatusDescription,
    string? BlockReason
);

public interface IPhysicalInspectionPolicy
{
    string PolicyName { get; }
    int SctNom068ValidityMonths { get; }
    int PreTripValidityHours { get; }
    int MinimumNom068ChecklistPoints { get; }
    bool StrictNom068ZeroCriticalTolerance { get; }
    int MaxMinorDefectsAllowedBeforeOutOfService { get; }
    bool RequireImmediateWorkOrderOnDefect { get; }
    bool RequireDualSignatureSha256 { get; }
    double TirePressureTolerancePsi { get; }

    PhysicalInspectionEvaluation EvaluateNom068Inspection(int criticalDefects, int minorDefects);
    PreTripEvaluation EvaluatePreTripInspection(int notGoodItemsCount, bool hasCriticalNg);
    bool IsTirePressureCompliant(double measuredPsi, double standardPsi);
}
