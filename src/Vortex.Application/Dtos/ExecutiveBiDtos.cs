using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos
{
    public record ExecutiveKpiTargetDto(
        int Id,
        int CompanyId,
        string KpiCode,
        string KpiName,
        string Category,
        int FiscalYear,
        int FiscalMonth,
        decimal TargetValue,
        decimal WarningThreshold,
        decimal CriticalThreshold,
        string UnitOfMeasure,
        int NaturalDays,
        int BusinessDays,
        int? BaseLocationId,
        string Status,
        string Notes
    );

    public record CreateKpiTargetRequest(
        string KpiCode,
        string KpiName,
        string Category,
        int FiscalYear,
        int FiscalMonth,
        decimal TargetValue,
        decimal WarningThreshold,
        decimal CriticalThreshold,
        string UnitOfMeasure,
        int NaturalDays,
        int BusinessDays,
        int? BaseLocationId,
        string Notes
    );

    public record ExecutiveKpiSnapshotDto(
        int Id,
        int CompanyId,
        string KpiCode,
        string KpiName,
        string Category,
        DateTime SnapshotDateUtc,
        int FiscalYear,
        int FiscalMonth,
        decimal TargetValue,
        decimal ActualValue,
        decimal VarianceValue,
        decimal AchievementPercentage,
        string HealthStatus,
        string UnitOfMeasure,
        int TotalEvaluatedItems
    );

    public record ControlTowerAlertDto(
        int Id,
        int CompanyId,
        string AlertCode,
        string Title,
        string Description,
        string Category,
        string Severity,
        string RelatedEntity,
        string RelatedEntityId,
        DateTime TriggeredAtUtc,
        bool IsResolved,
        DateTime? ResolvedAtUtc,
        string? ResolvedBy,
        string ResolutionNotes,
        string ActionTaken
    );

    public record ResolveControlTowerAlertRequest(
        int AlertId,
        string ActionTaken,
        string ResolutionNotes
    );

    public record ExecutiveFinancialHealthDto(
        int Id,
        int CompanyId,
        int FiscalYear,
        int FiscalMonth,
        decimal CurrentAssets,
        decimal CurrentLiabilities,
        decimal InventoryAmount,
        decimal TotalAssets,
        decimal TotalLiabilities,
        decimal NetIncome,
        decimal TotalRevenue,
        decimal CurrentRatio,
        decimal QuickRatio,
        decimal SolvencyRatio,
        decimal NetProfitMarginPercentage,
        decimal WorkingCapital,
        string HealthStatus
    );

    public record FleetUtilizationSummaryDto(
        int TotalUnits,
        int InTrip,
        int InYard,
        int InMaintenance,
        int Available,
        decimal UtilizationPercentage
    );

    public record ExecutiveBiSummaryDto(
        int CompanyId,
        string CompanyName,
        string PolicyName,
        decimal TargetOtd,
        decimal ActualOtd,
        decimal TargetDieselKmPerLiter,
        decimal ActualDieselKmPerLiter,
        decimal MaxEmptyKmPercentage,
        decimal ActualEmptyKmPercentage,
        decimal TargetGrossMarginPercentage,
        decimal ActualGrossMarginPercentage,
        FleetUtilizationSummaryDto FleetUtilization,
        ExecutiveFinancialHealthDto FinancialHealth,
        List<ExecutiveKpiSnapshotDto> KpiSnapshots,
        List<ControlTowerAlertDto> ActiveAlerts
    );

    public record GoalConceptLegacyDto(
        int Id,
        int CompanyId,
        string Nombre,
        string Message
    );

    public record SaveGoalConceptLegacyRequest(
        int Id,
        string Nombre,
        string? User
    );
}
