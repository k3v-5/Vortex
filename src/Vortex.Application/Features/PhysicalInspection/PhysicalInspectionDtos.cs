using System;
using System.Collections.Generic;
using Vortex.Domain.Entities;

namespace Vortex.Application.Features.PhysicalInspection;

public record PhysicalInspectionFormatDto(
    int Id,
    int CompanyId,
    string FormatCode,
    string FormatName,
    string TargetVehicleType,
    int TotalChecklistPoints,
    bool IsSctOfficialNom068,
    bool IsActive,
    string Description,
    DateTime CreatedAtUtc
);

public record CreatePhysicalInspectionFormatCommand(
    string FormatCode,
    string FormatName,
    string TargetVehicleType,
    int TotalChecklistPoints,
    bool IsSctOfficialNom068,
    string Description
);

public record PhysicalMechanicalInspectionDto(
    int Id,
    int CompanyId,
    int InspectionFormatId,
    string InspectionFolio,
    int UnitId,
    string UnitEconomicNumber,
    string LicensePlate,
    int? Trailer1Id,
    string? Trailer1Number,
    int? Trailer2Id,
    string? Trailer2Number,
    int? DollyId,
    string? DollyNumber,
    int InspectorUserId,
    string InspectorName,
    string SctVerificationCenterNumber,
    string CertificateNumber,
    DateTime InspectionDateUtc,
    double OdometerKm,
    InspectionOverallResult OverallResult,
    string OverallResultLabel,
    int CriticalDefectsCount,
    int MinorDefectsCount,
    bool CanCirculate,
    DateTime ExpirationDateUtc,
    string SctStickerNumber,
    string InspectionSignatureSha256,
    string Observations,
    List<PhysicalInspectionChecklistItemDto> ChecklistItems,
    List<InspectionDamageEvidenceDto> DamageEvidences
);

public record CreatePhysicalMechanicalInspectionCommand(
    int InspectionFormatId,
    int UnitId,
    string UnitEconomicNumber,
    string LicensePlate,
    int? Trailer1Id,
    string? Trailer1Number,
    int? Trailer2Id,
    string? Trailer2Number,
    int? DollyId,
    string? DollyNumber,
    int InspectorUserId,
    string InspectorName,
    string SctVerificationCenterNumber,
    string CertificateNumber,
    DateTime InspectionDateUtc,
    double OdometerKm,
    string SctStickerNumber,
    string Observations,
    List<CreatePhysicalInspectionChecklistItemCommand>? Items,
    List<CreateInspectionDamageEvidenceCommand>? Evidences
);

public record PhysicalInspectionChecklistItemDto(
    int Id,
    int CompanyId,
    int PhysicalMechanicalInspectionId,
    InspectionComponentCategory Category,
    string CategoryLabel,
    int ItemNumber,
    string ItemName,
    string StandardSpecification,
    bool IsCompliant,
    InspectionDefectSeverity DefectSeverity,
    string DefectSeverityLabel,
    string DefectDescription,
    string CorrectiveActionTaken,
    int? GeneratedWorkOrderId
);

public record CreatePhysicalInspectionChecklistItemCommand(
    InspectionComponentCategory Category,
    int ItemNumber,
    string ItemName,
    string StandardSpecification,
    bool IsCompliant,
    InspectionDefectSeverity DefectSeverity,
    string DefectDescription,
    string CorrectiveActionTaken
);

public record PreTripInspectionRecordDto(
    int Id,
    int CompanyId,
    string PreTripFolio,
    int UnitId,
    string UnitEconomicNumber,
    int OperatorId,
    string OperatorName,
    int? SupervisorId,
    string SupervisorName,
    int? AssignmentOrderId,
    DateTime InspectionDateTimeUtc,
    double OdometerKm,
    string TrafficLightStatus,
    bool IsApprovedForDispatch,
    bool RequiresImmediateShopWorkOrder,
    string PreTripSignatureSha256,
    string Comments,
    List<PreTripChecklistItemDto> Items
);

public record CreatePreTripInspectionRecordCommand(
    int UnitId,
    string UnitEconomicNumber,
    int OperatorId,
    string OperatorName,
    int? SupervisorId,
    string SupervisorName,
    int? AssignmentOrderId,
    double OdometerKm,
    string Comments,
    List<CreatePreTripInspectionItemCommand>? Items
);

public record PreTripChecklistItemDto(
    int Id,
    int CompanyId,
    int PreTripInspectionRecordId,
    int ActivitySequence,
    string ActivityName,
    bool IsOk,
    bool IsNotGoodNg,
    int? AssociatedWorkOrderId,
    string Comments
);

public record CreatePreTripInspectionItemCommand(
    int ActivitySequence,
    string ActivityName,
    bool IsOk,
    bool IsNotGoodNg,
    string Comments
);

public record InspectionDamageEvidenceDto(
    int Id,
    int CompanyId,
    int PhysicalMechanicalInspectionId,
    string ComponentReference,
    int PositionNumber,
    string DamageType,
    string PhotoEvidenceUrl,
    string Observations,
    bool IsCriticalEvidence,
    DateTime CreatedAtUtc
);

public record CreateInspectionDamageEvidenceCommand(
    string ComponentReference,
    int PositionNumber,
    string DamageType,
    string PhotoEvidenceUrl,
    string Observations,
    bool IsCriticalEvidence
);

public record VerifyTirePressureCommand(
    int UnitId,
    string UnitEconomicNumber,
    int TirePosition,
    double MeasuredPsi,
    double StandardPsi
);

public record VerifyTirePressureResult(
    bool IsCompliant,
    double MeasuredPsi,
    double StandardPsi,
    double DifferencePsi,
    double MaxAllowedTolerancePsi,
    string StatusDescription
);

public record PhysicalInspectionDashboardSummaryDto(
    int TotalInspectionsCount,
    int PassedCount,
    int PassedWithObservationsCount,
    int OutOfServiceCount,
    int ActivePreTripsToday,
    int ApprovedPreTripsCount,
    int BlockedPreTripsCount,
    int CriticalDefectsDetected,
    decimal SctCompliancePercentage
);
