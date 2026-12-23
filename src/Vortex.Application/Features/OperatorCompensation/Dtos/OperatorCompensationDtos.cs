using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.OperatorCompensation.Dtos;

public record OperatorCompensationDashboardKpis(
    int TotalActiveWageScales,
    int TotalMatrixRulesCount,
    int PendingSuaMovementsCount,
    int OperatorsWithActiveDebtCount,
    decimal TotalOutstandingOperatorDebtAmount,
    decimal AverageRatePerKmLoaded
);

public record OperatorWageCategoryDto(
    int Id,
    int CompanyId,
    string CategoryCode,
    string Name,
    string? Description,
    int? GeneralLedgerAccountId,
    bool IsActive
);

public record OperatorWageScaleDto(
    int Id,
    int CompanyId,
    string Code,
    string Name,
    string? Description,
    string ScaleType,
    DateTime EffectiveDate,
    bool IsActive,
    int RulesCount
);

public record OperatorWageMatrixRuleDto(
    int Id,
    int CompanyId,
    int WageScaleId,
    string WageScaleName,
    int? WageCategoryId,
    string? WageCategoryName,
    string RuleName,
    decimal MinKilometers,
    decimal MaxKilometers,
    decimal LoadedRatePerKmPrimaryOperator,
    decimal EmptyRatePerKmPrimaryOperator,
    decimal LoadedRatePerKmSecondaryOperator,
    decimal EmptyRatePerKmSecondaryOperator,
    decimal HazMatLoadedSurchargePerKm,
    decimal FullDoubleTrailerSurchargePerKm,
    decimal BorderTransferFixedBonus,
    DateTime EffectiveFrom,
    DateTime? EffectiveTo,
    bool IsActive
);

public record OperatorAgreementCompensationRuleDto(
    int Id,
    int CompanyId,
    int AgreementId,
    string AgreementFolio,
    string CustomerName,
    int OrderClassificationId,
    string PrimaryPaymentMethod,
    decimal PrimaryPaymentValue,
    decimal PrimaryReferenceAmount,
    string SecondaryPaymentMethod,
    decimal SecondaryPaymentValue,
    decimal SecondaryReferenceAmount,
    bool RequiresProofOfDeliveryPod,
    string Status
);

public record OperatorBaseSalaryConfigurationDto(
    int Id,
    int CompanyId,
    string WorkerType,
    string TripType,
    decimal GuaranteedWeeklySalary,
    decimal MinimumDailyWage,
    decimal PunctualityBonusWeekly,
    decimal SafetyFuelPerformanceBonusPerKm,
    bool IsActive
);

public record OperatorSuaAffiliationMovementDto(
    int Id,
    int CompanyId,
    int EmployeeId,
    string EmployeeNumber,
    string FullName,
    string SocialSecurityNumber,
    string Curp,
    string MovementType,
    decimal PreviousContributionWageSbc,
    decimal NewContributionWageSbc,
    DateTime MovementDate,
    bool IsExportedToSua,
    DateTime? SuaExportDateUtc,
    string? SuaBatchIdentifier,
    bool IsAcknowledgedByImssIdse,
    string? ImssAcknowledgmentFolio,
    string Status,
    string? Notes
);

public record OperatorDebtBalanceDto(
    int Id,
    int CompanyId,
    int EmployeeId,
    string EmployeeNumber,
    string DebtType,
    string FolioReference,
    decimal OriginalAmount,
    decimal BalanceRemaining,
    decimal MaxDeductionPerSettlement,
    bool IsRestructured,
    string Status,
    string? SettlementHoldReason
);

public record OperatorTaxRetentionTierDto(
    int Id,
    int CompanyId,
    int FiscalYear,
    string Periodicity,
    decimal LowerLimit,
    decimal UpperLimit,
    decimal FixedQuota,
    decimal ExcedanceRatePercentage,
    decimal EmploymentSubsidyAmount,
    bool IsActive
);

public record CreateWageCategoryRequest(
    int CompanyId,
    string CategoryCode,
    string Name,
    string? Description,
    int? GeneralLedgerAccountId
);

public record CreateWageScaleRequest(
    int CompanyId,
    string Code,
    string Name,
    string? Description,
    string ScaleType,
    DateTime EffectiveDate
);

public record CreateMatrixRuleRequest(
    int CompanyId,
    int WageScaleId,
    int? WageCategoryId,
    string RuleName,
    decimal MinKilometers,
    decimal MaxKilometers,
    decimal LoadedRatePerKmPrimaryOperator,
    decimal EmptyRatePerKmPrimaryOperator,
    decimal LoadedRatePerKmSecondaryOperator,
    decimal EmptyRatePerKmSecondaryOperator,
    decimal HazMatLoadedSurchargePerKm,
    decimal FullDoubleTrailerSurchargePerKm,
    decimal BorderTransferFixedBonus,
    DateTime EffectiveFrom
);

public record CreateAgreementCompensationRuleRequest(
    int CompanyId,
    int AgreementId,
    string AgreementFolio,
    string CustomerName,
    int OrderClassificationId,
    string PrimaryPaymentMethod,
    decimal PrimaryPaymentValue,
    decimal PrimaryReferenceAmount,
    string SecondaryPaymentMethod,
    decimal SecondaryPaymentValue,
    decimal SecondaryReferenceAmount,
    bool RequiresProofOfDeliveryPod
);

public record UpdateBaseSalaryConfigRequest(
    int CompanyId,
    string WorkerType,
    string TripType,
    decimal GuaranteedWeeklySalary,
    decimal MinimumDailyWage,
    decimal PunctualityBonusWeekly,
    decimal SafetyFuelPerformanceBonusPerKm
);

public record RegisterSuaMovementRequest(
    int CompanyId,
    int EmployeeId,
    string EmployeeNumber,
    string FullName,
    string SocialSecurityNumber,
    string Curp,
    string MovementType,
    decimal PreviousContributionWageSbc,
    decimal NewContributionWageSbc,
    DateTime MovementDate,
    string? Notes
);

public record RegisterOperatorDebtRequest(
    int CompanyId,
    int EmployeeId,
    string EmployeeNumber,
    string DebtType,
    string FolioReference,
    decimal Amount,
    decimal MaxDeductionPerSettlement,
    bool IsRestructured,
    string? SettlementHoldReason
);

public record ApplyDebtPaymentRequest(
    int CompanyId,
    int DebtId,
    decimal PaymentAmount,
    string PaymentReference
);

public record MassiveSalaryUpdateRequest(
    int CompanyId,
    List<int> EmployeeIds,
    decimal PercentageIncrease,
    decimal FixedAmountIncrease,
    DateTime EffectiveDate,
    string AuthorizedBy
);

public record CalculateOperatorTripPayRequest(
    int CompanyId,
    int WageScaleId,
    decimal LoadedKilometers,
    decimal EmptyKilometers,
    bool IsHazMat,
    bool IsFullDouble,
    bool IsBorderTransfer,
    bool IsPrimaryOperator,
    int? EmployeeId
);

public record TripCompensationResultDto(
    decimal TotalPay,
    decimal RatePerKmLoaded,
    decimal RatePerKmEmpty,
    decimal HazMatBonus,
    decimal FullDoubleBonus,
    decimal BorderTransferBonus,
    bool HasDebtHold,
    string? DebtHoldMessage,
    string AuditDigest
);
