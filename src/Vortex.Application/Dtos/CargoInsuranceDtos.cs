using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record VehicleCargoInsurancePolicyDto(
    int Id,
    int CompanyId,
    string PolicyFolio,
    string InsuranceCarrierName,
    string PolicyType,
    int? UnitId,
    string? UnitEconomicNumber,
    int? TrailerId,
    string? TrailerEconomicNumber,
    DateTime PolicyStartUtc,
    DateTime PolicyExpirationUtc,
    decimal InsuredSumAmount,
    decimal DeductiveMaterialDamagePercent,
    decimal DeductiveTotalTheftPercent,
    decimal DeductiveCargoPercent,
    decimal AnnualPremiumAmount,
    string Currency,
    string PolicyStatus,
    string? ContactPhoneEmergency,
    string? AgentBrokerName,
    string Notes,
    DateTime CreatedAtUtc
);

public record CreateVehicleCargoInsurancePolicyDto(
    string PolicyFolio,
    string InsuranceCarrierName,
    string PolicyType,
    int? UnitId,
    string? UnitEconomicNumber,
    int? TrailerId,
    string? TrailerEconomicNumber,
    DateTime PolicyStartUtc,
    DateTime PolicyExpirationUtc,
    decimal InsuredSumAmount,
    decimal DeductiveMaterialDamagePercent,
    decimal DeductiveTotalTheftPercent,
    decimal DeductiveCargoPercent,
    decimal AnnualPremiumAmount,
    string Currency,
    string? ContactPhoneEmergency,
    string? AgentBrokerName,
    string Notes
);

public record AccidentSiniestroRecordDto(
    int Id,
    int CompanyId,
    string SiniestroFolio,
    string InsuranceReportNumber,
    int? InsurancePolicyId,
    int? AssignmentOrderId,
    string? AssignmentOrderFolio,
    int? UnitId,
    string UnitEconomicNumber,
    string? TrailerEconomicNumber,
    int? OperatorEmployeeId,
    string OperatorName,
    DateTime IncidentDateUtc,
    string HighwayLocationDescription,
    decimal? Latitude,
    decimal? Longitude,
    string SiniestroType,
    string SiniestroSeverity,
    bool HasInjuries,
    int InjuredPersonsCount,
    bool HasFatalities,
    int FatalitiesCount,
    bool IsCompanyAtFault,
    bool RequiresCraneTowTruck,
    string TowYardLocation,
    string SiniestroStatus,
    string DriverDeclarationStatement,
    string LegalRepresentativeAssigned,
    string Notes,
    DateTime CreatedAtUtc,
    SiniestroAdjusterAssessmentDto? AdjusterAssessment,
    List<CargoDamageClaimRecordDto> CargoClaims,
    List<InsuranceIndemnificationRecoveryDto> Indemnifications
);

public record CreateAccidentSiniestroRecordDto(
    string InsuranceReportNumber,
    int? InsurancePolicyId,
    int? AssignmentOrderId,
    string? AssignmentOrderFolio,
    int? UnitId,
    string UnitEconomicNumber,
    string? TrailerEconomicNumber,
    int? OperatorEmployeeId,
    string OperatorName,
    DateTime IncidentDateUtc,
    string HighwayLocationDescription,
    decimal? Latitude,
    decimal? Longitude,
    string SiniestroType,
    string SiniestroSeverity,
    bool HasInjuries,
    int InjuredPersonsCount,
    bool HasFatalities,
    int FatalitiesCount,
    bool IsCompanyAtFault,
    bool RequiresCraneTowTruck,
    string TowYardLocation,
    string DriverDeclarationStatement,
    string LegalRepresentativeAssigned,
    string Notes
);

public record CargoDamageClaimRecordDto(
    int Id,
    int CompanyId,
    string ClaimFolio,
    int? AccidentSiniestroRecordId,
    int AssignmentOrderId,
    string AssignmentOrderFolio,
    int CustomerId,
    string CustomerBusinessName,
    string GoodsDescription,
    string? SerialOrVinNumber,
    string DamageOrigin,
    string DamageExternalPart,
    string DamageType,
    string DamageSeverity,
    decimal ClaimedDamageAmount,
    decimal AssessedDamageAmount,
    decimal DeductibleApplicableAmount,
    decimal InsuranceCoveredAmount,
    decimal OperatorLiabilityAmount,
    decimal CompanyAbsorbedAmount,
    string ResolutionType,
    string ClaimStatus,
    bool IsQualityInspectionApproved,
    string? QualityInspectorUser,
    DateTime? QualityInspectedAtUtc,
    string ResolutionNotes,
    DateTime CreatedAtUtc
);

public record CreateCargoDamageClaimRecordDto(
    int? AccidentSiniestroRecordId,
    int AssignmentOrderId,
    string AssignmentOrderFolio,
    int CustomerId,
    string CustomerBusinessName,
    string GoodsDescription,
    string? SerialOrVinNumber,
    string DamageOrigin,
    string DamageExternalPart,
    string DamageType,
    string DamageSeverity,
    decimal ClaimedDamageAmount,
    bool IsOperatorNegligent,
    decimal OperatorMonthlySalary,
    string ResolutionNotes
);

public record SiniestroAdjusterAssessmentDto(
    int Id,
    int CompanyId,
    int AccidentSiniestroRecordId,
    string AdjusterFullName,
    string InsuranceCompanyName,
    string AdjusterLicenseNumber,
    string AdjusterContactPhone,
    DateTime AssessmentDateUtc,
    string ResponsibilityVerdict,
    string TractorDamageVerdict,
    string TrailerDamageVerdict,
    string CargoDamageVerdict,
    decimal EstimatedTractorRepairCost,
    decimal EstimatedTrailerRepairCost,
    decimal EstimatedCargoLossCost,
    decimal EstimatedThirdPartyDamageCost,
    decimal TotalEstimatedLossAmount,
    decimal DeductiblePayableAmount,
    string AssignedWorkshopName,
    string SettlementAgreementNumber,
    string AssessmentNotes,
    DateTime CreatedAtUtc
);

public record RegisterAdjusterAssessmentDto(
    int AccidentSiniestroRecordId,
    string AdjusterFullName,
    string InsuranceCompanyName,
    string AdjusterLicenseNumber,
    string AdjusterContactPhone,
    string ResponsibilityVerdict,
    string TractorDamageVerdict,
    string TrailerDamageVerdict,
    string CargoDamageVerdict,
    decimal EstimatedTractorRepairCost,
    decimal EstimatedTrailerRepairCost,
    decimal EstimatedCargoLossCost,
    decimal EstimatedThirdPartyDamageCost,
    decimal DeductiblePayableAmount,
    string AssignedWorkshopName,
    string SettlementAgreementNumber,
    string AssessmentNotes
);

public record InsuranceIndemnificationRecoveryDto(
    int Id,
    int CompanyId,
    string RecoveryFolio,
    int AccidentSiniestroRecordId,
    int? CargoDamageClaimRecordId,
    string InsuranceCarrierName,
    string PaymentConcept,
    decimal IndemnifiedGrossAmount,
    decimal DeductibleSubtractedAmount,
    decimal NetSettlementPaidAmount,
    string Currency,
    DateTime SettlementDateUtc,
    string PaymentMethod,
    string BankReferenceTrackingNumber,
    int? BankAccountId,
    string RecoveryStatus,
    string Notes,
    DateTime CreatedAtUtc
);

public record RegisterIndemnificationRecoveryDto(
    int AccidentSiniestroRecordId,
    int? CargoDamageClaimRecordId,
    string InsuranceCarrierName,
    string PaymentConcept,
    decimal IndemnifiedGrossAmount,
    decimal DeductibleSubtractedAmount,
    string Currency,
    string PaymentMethod,
    string BankReferenceTrackingNumber,
    int? BankAccountId,
    string Notes
);

public record CargoInsuranceDashboardSummaryDto(
    int ActivePoliciesCount,
    int ActiveSiniestrosCount,
    int PendingClaimsCount,
    decimal TotalClaimedAmount,
    decimal TotalIndemnifiedRecoveredAmount,
    decimal TotalOperatorDeductionsAmount,
    decimal TotalCompanyAbsorbedAmount,
    decimal FleetLossRatioPercent
);

public record ResolveCargoDamageClaimRequestDto(
    string ResolutionType,
    string Notes
);
