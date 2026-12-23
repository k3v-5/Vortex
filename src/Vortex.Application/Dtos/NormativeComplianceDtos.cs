using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos
{
    public record VehicleWeightAndDimensionAuditDto(
        int Id,
        string AuditFolio,
        int UnitId,
        string EconomicNumber,
        int? Trailer1Id,
        string Trailer1EconomicNumber,
        int? Trailer2Id,
        string Trailer2EconomicNumber,
        int? DollyId,
        string DollyEconomicNumber,
        string ConfigurationCode,
        string RoadClassification,
        decimal MaximumAuthorizedWeightKg,
        decimal ActualGrossWeightKg,
        decimal TareWeightKg,
        decimal PayloadWeightKg,
        decimal OverweightKg,
        decimal OverweightPercentage,
        decimal TotalLengthMeters,
        decimal MaxAuthorizedLengthMeters,
        decimal TotalWidthMeters,
        decimal TotalHeightMeters,
        bool HasConnectivityAuthorization,
        string ConnectivityAuthorizationFolio,
        DateTime? ConnectivityAuthorizationExpiryDateUtc,
        string ScaleTicketFolio,
        string OriginLocation,
        string DestinationLocation,
        string ComplianceStatus,
        string InspectorNotes,
        DateTime CreatedAtUtc
    );

    public record CreateWeightDimensionAuditRequest(
        int UnitId,
        string EconomicNumber,
        int? Trailer1Id,
        string? Trailer1EconomicNumber,
        int? Trailer2Id,
        string? Trailer2EconomicNumber,
        int? DollyId,
        string? DollyEconomicNumber,
        string ConfigurationCode,
        string RoadClassification,
        decimal MaximumAuthorizedWeightKg,
        decimal ActualGrossWeightKg,
        decimal TareWeightKg,
        decimal PayloadWeightKg,
        decimal TotalLengthMeters,
        decimal MaxAuthorizedLengthMeters,
        decimal TotalWidthMeters,
        decimal TotalHeightMeters,
        bool HasConnectivityAuthorization,
        string? ConnectivityAuthorizationFolio,
        DateTime? ConnectivityAuthorizationExpiryDateUtc,
        string? ScaleTicketFolio,
        string? OriginLocation,
        string? DestinationLocation,
        string? InspectorNotes
    );

    public record PhysicalMechanicalInspectionItemDto(
        int Id,
        int InspectionId,
        string SystemCategory,
        string ItemConcept,
        string ConditionStatus,
        string DefectDescription,
        string CorrectiveAction
    );

    public record PhysicalMechanicalInspectionDto(
        int Id,
        string InspectionFolio,
        int UnitId,
        string EconomicNumber,
        int? OperatorId,
        string OperatorName,
        string InspectorName,
        DateTime InspectionDateUtc,
        decimal OdometerKm,
        string InspectionType,
        string OverallResult,
        bool IsOutOfService,
        string OutOfServiceReason,
        int? MaintenanceOrderId,
        string UvaDictamenFolio,
        string UvaVerificationCenter,
        string UvaHologramNumber,
        DateTime? UvaValidityExpirationDateUtc,
        string Comments,
        DateTime CreatedAtUtc,
        List<PhysicalMechanicalInspectionItemDto> Items
    );

    public record CreateInspectionItemRequest(
        string SystemCategory,
        string ItemConcept,
        string ConditionStatus,
        string? DefectDescription,
        string? CorrectiveAction
    );

    public record CreateInspectionRequest(
        int UnitId,
        string EconomicNumber,
        int? OperatorId,
        string? OperatorName,
        string InspectorName,
        DateTime InspectionDateUtc,
        decimal OdometerKm,
        string InspectionType,
        string? Comments,
        string? UvaDictamenFolio,
        string? UvaVerificationCenter,
        string? UvaHologramNumber,
        DateTime? UvaValidityExpirationDateUtc,
        List<CreateInspectionItemRequest> Items
    );

    public record DriverElectronicLogRecordDto(
        int Id,
        string LogFolio,
        int OperatorId,
        string OperatorName,
        int UnitId,
        string EconomicNumber,
        string TripAssignmentFolio,
        string DutyStatus,
        DateTime StartTimeUtc,
        DateTime? EndTimeUtc,
        int DurationMinutes,
        int ContinuousDrivingMinutes,
        int Accumulated24hDrivingMinutes,
        int RestPeriodMinutes,
        decimal WeeklyAccumulatedHours,
        string LocationName,
        decimal Latitude,
        decimal Longitude,
        string ViolationType,
        bool IsAlertActive,
        string SupervisorAcknowledgmentNotes,
        string AcknowledgedBy,
        DateTime CreatedAtUtc
    );

    public record RegisterDriverDutyStatusRequest(
        int OperatorId,
        string OperatorName,
        int UnitId,
        string EconomicNumber,
        string? TripAssignmentFolio,
        string DutyStatus,
        DateTime StartTimeUtc,
        int DurationMinutes,
        int ContinuousDrivingMinutes,
        int Accumulated24hDrivingMinutes,
        int RestPeriodMinutes,
        decimal WeeklyAccumulatedHours,
        string? LocationName,
        decimal Latitude,
        decimal Longitude,
        string? SupervisorAcknowledgmentNotes
    );

    public record AcknowledgeDriverLogAlertRequest(
        string Notes,
        string AcknowledgedBy
    );

    public record SctRegulatoryPermitDto(
        int Id,
        string PermitFolio,
        string PermitType,
        int? UnitId,
        string EconomicNumber,
        int? TrailerId,
        string IssuedByAuthority,
        DateTime IssuedDateUtc,
        DateTime ExpirationDateUtc,
        string Status,
        string DocumentUrl,
        string Notes
    );

    public record RegisterSctPermitRequest(
        string PermitFolio,
        string PermitType,
        int? UnitId,
        string? EconomicNumber,
        int? TrailerId,
        string IssuedByAuthority,
        DateTime IssuedDateUtc,
        DateTime ExpirationDateUtc,
        string? DocumentUrl,
        string? Notes
    );

    public record NormativeComplianceSummaryDto(
        int TotalInspectionsCount,
        int OutOfServiceUnitsCount,
        int ApprovedInspectionsCount,
        int OverweightAuditsCount,
        int ActiveEldAlertsCount,
        int ExpiredPermitsCount,
        int PendingMaintenanceOrdersCount
    );
}
