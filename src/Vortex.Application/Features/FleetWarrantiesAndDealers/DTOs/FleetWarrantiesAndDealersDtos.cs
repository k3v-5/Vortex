namespace Vortex.Application.Features.FleetWarrantiesAndDealers.DTOs;

public record FleetWarrantiesAndDealersKpiDto(
    int TotalActivePolicies,
    int PendingClaimsCount,
    decimal TotalClaimedAmountMxn,
    decimal TotalApprovedAmountMxn,
    int AuthorizedDealersCount,
    int RecoveredPartsReadyCount,
    decimal TotalRecoveredPartsValueMxn
);

public record FleetOemWarrantyPolicyDto(
    int Id,
    int CompanyId,
    string PolicyFolio,
    string OemManufacturer,
    string EquipmentType,
    string CoverageName,
    DateTime StartDateUtc,
    DateTime ExpirationDateUtc,
    int MaxKilometers,
    int MaxEngineHours,
    decimal LaborCoveragePercent,
    decimal PartsCoveragePercent,
    decimal DeductibleUsd,
    decimal DeductibleMxn,
    string Status,
    string? Remarks
);

public record CreateWarrantyPolicyRequest(
    int CompanyId,
    string PolicyFolio,
    string OemManufacturer,
    string EquipmentType,
    string CoverageName,
    DateTime StartDateUtc,
    DateTime ExpirationDateUtc,
    int MaxKilometers,
    int MaxEngineHours,
    decimal LaborCoveragePercent,
    decimal PartsCoveragePercent,
    decimal DeductibleUsd,
    decimal DeductibleMxn,
    string? Remarks
);

public record FleetWarrantyClaimDto(
    int Id,
    int CompanyId,
    string ClaimFolio,
    int PolicyId,
    string VehicleVin,
    string UnitNumber,
    int OdometerKm,
    int EngineHours,
    int? DealerAgencyId,
    int? ServiceOrderId,
    DateTime FailureDateUtc,
    DateTime? ClaimSubmissionDateUtc,
    string TechnicalDiagnosis,
    decimal ClaimedPartsAmountMxn,
    decimal ClaimedLaborAmountMxn,
    decimal TotalClaimedMxn,
    decimal ApprovedAmountMxn,
    string Status,
    string? ApprovalRejectionNotes,
    string? CoreReturnTrackingNumber
);

public record CreateWarrantyClaimRequest(
    int CompanyId,
    string ClaimFolio,
    int PolicyId,
    string VehicleVin,
    string UnitNumber,
    int OdometerKm,
    int EngineHours,
    int? DealerAgencyId,
    int? ServiceOrderId,
    DateTime FailureDateUtc,
    string TechnicalDiagnosis,
    decimal ClaimedPartsAmountMxn,
    decimal ClaimedLaborAmountMxn,
    string? CoreReturnTrackingNumber
);

public record SettleWarrantyClaimRequest(
    int Id,
    int CompanyId,
    decimal ApprovedAmountMxn,
    string Status, 
    string? ApprovalRejectionNotes
);

public record AuthorizedDealerAgencyDto(
    int Id,
    int CompanyId,
    string DealerCode,
    string LegalBusinessName,
    string TradeName,
    string BrandOem,
    string StateProvince,
    string City,
    string FullAddress,
    decimal? Latitude,
    decimal? Longitude,
    string EmergencyPhone247,
    string WarrantyEmail,
    string ServiceManagerName,
    int CreditDays,
    decimal CreditLimitMxn,
    string AgreementStatus
);

public record CreateDealerAgencyRequest(
    int CompanyId,
    string DealerCode,
    string LegalBusinessName,
    string TradeName,
    string BrandOem,
    string StateProvince,
    string City,
    string FullAddress,
    decimal? Latitude,
    decimal? Longitude,
    string EmergencyPhone247,
    string WarrantyEmail,
    string ServiceManagerName,
    int CreditDays,
    decimal CreditLimitMxn
);

public record DealerServiceAgreementDto(
    int Id,
    int CompanyId,
    string AgreementFolio,
    int DealerAgencyId,
    string BrandOem,
    decimal AgreedLaborHourlyRateMxn,
    decimal OriginalPartsDiscountPercent,
    int RoadsideAssistanceSlaHours,
    decimal TowingDiscountPercent,
    int CreditDays,
    DateTime EffectiveStartDateUtc,
    DateTime EffectiveEndDateUtc,
    string Status,
    string? TermsConditionsNotes
);

public record CreateServiceAgreementRequest(
    int CompanyId,
    string AgreementFolio,
    int DealerAgencyId,
    string BrandOem,
    decimal AgreedLaborHourlyRateMxn,
    decimal OriginalPartsDiscountPercent,
    int RoadsideAssistanceSlaHours,
    decimal TowingDiscountPercent,
    int CreditDays,
    DateTime EffectiveStartDateUtc,
    DateTime EffectiveEndDateUtc,
    string? TermsConditionsNotes
);

public record RecoveredWorkshopPartDto(
    int Id,
    int CompanyId,
    string RecoveryFolio,
    int? SourceServiceOrderId,
    string SourceUnitNumber,
    string PartNumber,
    string PartDescription,
    string BrandManufacturer,
    string ComponentCategory,
    string PhysicalCondition,
    DateTime RecoveryDateUtc,
    DateTime? InspectionDateUtc,
    string? QualityInspectorNotes,
    decimal RecoveryCostMxn,
    decimal EstimatedRefurbishedValueMxn,
    string Status,
    string? WarehouseBinLocation
);

public record CreateRecoveredPartRequest(
    int CompanyId,
    string RecoveryFolio,
    int? SourceServiceOrderId,
    string SourceUnitNumber,
    string PartNumber,
    string PartDescription,
    string BrandManufacturer,
    string ComponentCategory,
    string PhysicalCondition,
    decimal RecoveryCostMxn,
    decimal EstimatedRefurbishedValueMxn,
    string? WarehouseBinLocation
);

public record InspectRecoveredPartRequest(
    int Id,
    int CompanyId,
    string PhysicalCondition, 
    string QualityInspectorNotes,
    decimal FinalRefurbishedValueMxn,
    string? WarehouseBinLocation
);

public record VehicleVinWarrantyAssignmentDto(
    int Id,
    int CompanyId,
    string VehicleVin,
    string UnitNumber,
    string UnitType,
    string BrandModel,
    DateTime DeliveryDateUtc,
    DateTime WarrantyStartDateUtc,
    DateTime WarrantyEndDateUtc,
    int InitialWarrantyKm,
    bool ExtendedWarrantyCovered,
    int ActiveClaimsCount,
    decimal TotalRecoveredAmountMxn,
    string Status
);

public record CreateVinAssignmentRequest(
    int CompanyId,
    string VehicleVin,
    string UnitNumber,
    string UnitType,
    string BrandModel,
    DateTime DeliveryDateUtc,
    DateTime WarrantyStartDateUtc,
    DateTime WarrantyEndDateUtc,
    int InitialWarrantyKm,
    bool ExtendedWarrantyCovered
);
