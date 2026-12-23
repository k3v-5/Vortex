using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos
{
    public record MaintenanceWorkshopDto(
        int Id,
        int CompanyId,
        string WorkshopCode,
        string WorkshopName,
        string WorkshopType,
        string YardLocation,
        string Address,
        string ContactPhone,
        string ManagerName,
        int CapacityBays,
        decimal HourlyLaborRate,
        bool IsActive,
        string Status);

    public record CreateMaintenanceWorkshopRequest(
        string WorkshopCode,
        string WorkshopName,
        string WorkshopType,
        string YardLocation,
        string Address,
        string ContactPhone,
        string ManagerName,
        int CapacityBays,
        decimal HourlyLaborRate);

    public record DiagnosticTroubleCodeDto(
        int Id,
        int CompanyId,
        int SpnCode,
        int FmiCode,
        string DtcFormattedCode,
        string SystemCategory,
        string Description,
        string DashLamp,
        string RecommendedAction,
        bool DerateRisk,
        int MaxOperatingHoursBeforeLockout,
        string Status);

    public record CreateDiagnosticTroubleCodeRequest(
        int SpnCode,
        int FmiCode,
        string SystemCategory,
        string Description,
        string DashLamp,
        string RecommendedAction,
        bool DerateRisk,
        int MaxOperatingHoursBeforeLockout);

    public record EcmTelematicsIngestionDto(
        int Id,
        int CompanyId,
        int UnitId,
        string UnitEconomicNumber,
        DateTime IngestionTimestampUtc,
        decimal OdometerKm,
        decimal EngineHours,
        decimal FuelConsumedTotalLiters,
        decimal InstantFuelEconomyKmPerLiter,
        decimal DefLevelPercentage,
        decimal DefConsumedTotalLiters,
        decimal EngineCoolantTempCelsius,
        decimal EngineOilPressurePsi,
        int ActiveDtcCount,
        string TelematicsProvider,
        decimal Latitude,
        decimal Longitude,
        bool IsIgnitionOn,
        string Status);

    public record RecordEcmTelematicsRequest(
        int UnitId,
        string UnitEconomicNumber,
        decimal OdometerKm,
        decimal EngineHours,
        decimal FuelConsumedTotalLiters,
        decimal InstantFuelEconomyKmPerLiter,
        decimal DefLevelPercentage,
        decimal DefConsumedTotalLiters,
        decimal EngineCoolantTempCelsius,
        decimal EngineOilPressurePsi,
        int ActiveDtcCount,
        string TelematicsProvider,
        decimal Latitude,
        decimal Longitude,
        bool IsIgnitionOn);

    public record WorkshopMaintenanceIncidentDto(
        int Id,
        int CompanyId,
        string IncidentFolio,
        int UnitId,
        string UnitEconomicNumber,
        int? OperatorId,
        string OperatorName,
        DateTime IncidentDateUtc,
        int? DtcId,
        string SpnFmiCode,
        string SystemCategory,
        string SeverityLevel,
        string DashLamp,
        string IncidentDescription,
        decimal Latitude,
        decimal Longitude,
        bool BlockDispatch,
        bool BlockOrderCreation,
        int? WorkshopId,
        string WorkshopName,
        string AssignedWorkOrderFolio,
        decimal EstimatedLaborCost,
        decimal EstimatedPartsCost,
        decimal EstimatedTowingCost,
        decimal EstimatedTotalCost,
        bool IsDriverChargeable,
        decimal DriverChargeAmount,
        string Status,
        string ResolutionNotes,
        DateTime? ResolvedAtUtc,
        string? ResolvedBy);

    public record ReportWorkshopIncidentRequest(
        int UnitId,
        string UnitEconomicNumber,
        int? OperatorId,
        string OperatorName,
        int? DtcId,
        string SpnFmiCode,
        string SystemCategory,
        string SeverityLevel,
        string DashLamp,
        string IncidentDescription,
        decimal Latitude,
        decimal Longitude,
        int? WorkshopId,
        decimal EstimatedLaborCost,
        decimal EstimatedPartsCost,
        decimal EstimatedTowingCost,
        bool IsDriverChargeable,
        decimal DriverChargeAmount);

    public record ResolveWorkshopIncidentRequest(
        string AssignedWorkOrderFolio,
        string ResolutionNotes,
        decimal ActualLaborCost,
        decimal ActualPartsCost);

    public record PredictiveMaintenancePlanDto(
        int Id,
        int CompanyId,
        string PlanCode,
        string PlanName,
        string VehicleModelFamily,
        string ServiceType,
        decimal IntervalKm,
        decimal IntervalHours,
        decimal AdvanceWarningKm,
        decimal AdvanceWarningHours,
        decimal GraceExcessKmAllowed,
        decimal EstimatedDurationHours,
        string ChecklistSummary,
        string Status);

    public record CreatePredictiveMaintenancePlanRequest(
        string PlanCode,
        string PlanName,
        string VehicleModelFamily,
        string ServiceType,
        decimal IntervalKm,
        decimal IntervalHours,
        decimal AdvanceWarningKm,
        decimal AdvanceWarningHours,
        decimal GraceExcessKmAllowed,
        decimal EstimatedDurationHours,
        string ChecklistSummary);

    public record PredictiveUnitServiceProjectionDto(
        int UnitId,
        string UnitEconomicNumber,
        decimal CurrentOdometerKm,
        decimal LastServiceOdometerKm,
        decimal NextServiceKm,
        decimal KmRemaining,
        string Status,
        bool RequiresAppointment,
        bool IsOverdue,
        string PlanCode,
        string ServiceType);

    public record PredictiveMaintenanceSummaryDto(
        int TotalWorkshops,
        int ActiveIncidentsCount,
        int BlockedUnitsCount,
        int CriticalDtcAlertsCount,
        int UnitsOverdueServiceCount,
        int UnitsUpcomingServiceCount,
        decimal AverageFleetOdometerKm,
        int FleetLowDefUnitsCount);
}
