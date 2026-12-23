using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.IsoQualityAndCompliance.DTOs;

public record IsoDocumentArchiveLocationDto(
    int Id,
    int CompanyId,
    string LocationCode,
    string LocationName,
    string Description,
    string PhysicalBuilding,
    string RackOrVaultShelf,
    bool IsCloudStorage,
    string StorageBucketUrl,
    string Status
);

public record CreateArchiveLocationRequest(
    int CompanyId,
    string LocationCode,
    string LocationName,
    string Description,
    string PhysicalBuilding,
    string RackOrVaultShelf,
    bool IsCloudStorage,
    string StorageBucketUrl
);

public record IsoDocumentUserPermissionDto(
    int Id,
    int CompanyId,
    int? DocumentId,
    string? DocumentCode,
    int? DepartmentId,
    string? DepartmentName,
    int UserId,
    string UserLogin,
    string UserFullName,
    bool CanRead,
    bool CanDownloadPdf,
    bool CanRequestPrintedCopy,
    bool CanApproveOrReview,
    bool HasPricingAccess,
    string Status
);

public record GrantDocumentPermissionRequest(
    int CompanyId,
    int? DocumentId,
    string? DocumentCode,
    int? DepartmentId,
    string? DepartmentName,
    int UserId,
    string UserLogin,
    string UserFullName,
    bool CanRead,
    bool CanDownloadPdf,
    bool CanRequestPrintedCopy,
    bool CanApproveOrReview,
    bool HasPricingAccess
);

public record QualityDeliveryDateEstimateDto(
    int Id,
    int CompanyId,
    int OrderId,
    string OrderFolio,
    string ClientName,
    DateTime ContractualScheduledDate,
    DateTime EstimatedDeliveryDateUtc,
    string CalculationMethod,
    decimal ConfidencePercentage,
    bool IsSlaCompliant,
    string RiskLevel,
    string QualityAssuranceNotes,
    string Status
);

public record EstimateDeliveryDateRequest(
    int CompanyId,
    int OrderId,
    string OrderFolio,
    string ClientName,
    DateTime ContractualScheduledDate,
    DateTime EstimatedDeliveryDateUtc,
    string CalculationMethod,
    decimal ConfidencePercentage,
    string QualityAssuranceNotes
);

public record VolumetricControlParameterDto(
    int Id,
    int CompanyId,
    string ParameterCode,
    string TankEquipmentType,
    string FluidType,
    decimal MaxGrossCapacityLiters,
    decimal ExpansionTolerancePercentage,
    bool VaporRecoverySystemRequired,
    int CalibrationFrequencyMonths,
    DateTime? LastCalibrationDate,
    DateTime? NextCalibrationDueDate,
    string CalibrationCertificateFolio,
    string AccreditedLabName,
    string Status
);

public record CreateVolumetricParameterRequest(
    int CompanyId,
    string ParameterCode,
    string TankEquipmentType,
    string FluidType,
    decimal MaxGrossCapacityLiters,
    decimal ExpansionTolerancePercentage,
    bool VaporRecoverySystemRequired,
    int CalibrationFrequencyMonths,
    DateTime? LastCalibrationDate,
    string CalibrationCertificateFolio,
    string AccreditedLabName
);

public record UserDynamicControlConfigurationDto(
    int Id,
    int CompanyId,
    int UserId,
    string UserLogin,
    string ScreenKey,
    string ControlOrColumnId,
    string CustomDisplayName,
    bool IsVisible,
    bool IsReadOnly,
    bool IsMandatory,
    int DisplayOrder,
    string CustomSettingsJson,
    string Status
);

public record SaveDynamicControlConfigRequest(
    int CompanyId,
    int UserId,
    string UserLogin,
    string ScreenKey,
    string ControlOrColumnId,
    string CustomDisplayName,
    bool IsVisible,
    bool IsReadOnly,
    bool IsMandatory,
    int DisplayOrder,
    string CustomSettingsJson
);

public record OrderDeliveryLocationQualityDto(
    int Id,
    int CompanyId,
    string LocationCode,
    string LocationName,
    string FullAddress,
    decimal Latitude,
    decimal Longitude,
    int GeofenceRadiusMeters,
    int StandardUnloadingTimeMinutesSla,
    bool RequiresSafetyPpeGear,
    string SpecialEntryProtocols,
    string Status
);

public record CreateDeliveryLocationQualityRequest(
    int CompanyId,
    string LocationCode,
    string LocationName,
    string FullAddress,
    decimal Latitude,
    decimal Longitude,
    int GeofenceRadiusMeters,
    int StandardUnloadingTimeMinutesSla,
    bool RequiresSafetyPpeGear,
    string SpecialEntryProtocols
);

public record IssueUncontrolledPrintedCopyRequest(
    int CompanyId,
    int IsoDocumentId,
    string DocumentCode,
    string DocumentTitle,
    string RequesterName,
    string DepartmentName,
    string PurposeReason,
    int CopiesIssued
);

public record IsoUncontrolledCopyLogDto(
    int Id,
    int CompanyId,
    int IsoDocumentId,
    string DocumentCode,
    string DocumentTitle,
    string RequesterName,
    string DepartmentName,
    string PurposeReason,
    DateTime IssueDate,
    string WatermarkText,
    int CopiesIssued,
    string AuthorizedBy,
    string DigitalSignatureHash,
    string Status
);

public record IsoQualitySummaryKpiDto(
    int TotalControlledDocumentsCount,
    int ActiveArchiveLocationsCount,
    int UncontrolledCopiesIssuedCount,
    int SlaCompliantDeliveriesCount,
    decimal SlaComplianceRatePercentage,
    int CalibratedVolumetricTanksCount
);
