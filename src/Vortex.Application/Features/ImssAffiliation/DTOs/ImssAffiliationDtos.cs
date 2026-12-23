using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.ImssAffiliation.DTOs;

public record ImssAffiliationMovementDto(
    int Id,
    int CompanyId,
    int EmployeeId,
    string EmployeeCode,
    string EmployeeFullName,
    string Nss,
    string Curp,
    string Rfc,
    string MovementType,
    DateTime MovementDate,
    decimal DailyIntegratedSalary,
    decimal BaseSalary,
    string EmployerRegistration,
    string? IdseBatchFolio,
    string? SeparationReason,
    string Status,
    string? AcknowledgmentNumber,
    string? Notes,
    DateTime CreatedAtUtc
);

public record CreateImssAffiliationMovementRequest(
    int EmployeeId,
    string EmployeeCode,
    string EmployeeFullName,
    string Nss,
    string Curp,
    string Rfc,
    string MovementType,
    DateTime MovementDate,
    decimal DailyIntegratedSalary,
    decimal BaseSalary,
    string EmployerRegistration,
    string? IdseBatchFolio,
    string? SeparationReason,
    string? Notes
);

public record UpdateImssMovementStatusRequest(
    string NewStatus,
    string? AcknowledgmentNumber,
    string? Notes
);

public record EmployeeMedicalDisabilityDto(
    int Id,
    int CompanyId,
    int EmployeeId,
    string EmployeeCode,
    string EmployeeFullName,
    string CertificateFolio,
    string DisabilityBranch,
    string DisabilityType,
    decimal DisabilityPercentage,
    DateTime StartDate,
    DateTime EndDate,
    int DaysSubsidized,
    bool IsSt7Approved,
    string MedicalUnit,
    string? DoctorLicense,
    string Status,
    string? Observations,
    DateTime CreatedAtUtc
);

public record CreateMedicalDisabilityRequest(
    int EmployeeId,
    string EmployeeCode,
    string EmployeeFullName,
    string CertificateFolio,
    string DisabilityBranch,
    string DisabilityType,
    decimal DisabilityPercentage,
    DateTime StartDate,
    DateTime EndDate,
    int DaysSubsidized,
    bool IsSt7Approved,
    string MedicalUnit,
    string? DoctorLicense,
    string? Observations
);

public record AuditMedicalDisabilityRequest(
    bool IsApproved,
    bool HasSt7,
    string? Observations
);

public record OperatorSalaryCategoryDto(
    int Id,
    int CompanyId,
    string CategoryCode,
    string CategoryName,
    string TripType,
    decimal BaseDailySalary,
    decimal PerformanceBonusPercentage,
    int MinimumExperienceYears,
    bool IsActive,
    string? Observations,
    DateTime CreatedAtUtc
);

public record CreateOperatorSalaryCategoryRequest(
    string CategoryCode,
    string CategoryName,
    string TripType,
    decimal BaseDailySalary,
    decimal PerformanceBonusPercentage,
    int MinimumExperienceYears,
    string? Observations
);

public record PayrollDeductionConceptDto(
    int Id,
    int CompanyId,
    string DeductionCode,
    string ConceptName,
    string DeductionCategory,
    string? SatDeductionCode,
    bool IsRecurring,
    decimal? DefaultPercentage,
    decimal? DefaultAmount,
    bool ApplyToOperatorsOnly,
    bool IsActive,
    DateTime CreatedAtUtc
);

public record CreatePayrollDeductionConceptRequest(
    string DeductionCode,
    string ConceptName,
    string DeductionCategory,
    string? SatDeductionCode,
    bool IsRecurring,
    decimal? DefaultPercentage,
    decimal? DefaultAmount,
    bool ApplyToOperatorsOnly
);

public record GroupDeductionRuleDto(
    int Id,
    int CompanyId,
    int DeductionConceptId,
    string DeductionCode,
    string TargetGroup,
    string RuleType,
    decimal RateValue,
    decimal? MaxCapAmount,
    string Periodicity,
    bool IsActive,
    DateTime CreatedAtUtc
);

public record CreateGroupDeductionRuleRequest(
    int DeductionConceptId,
    string DeductionCode,
    string TargetGroup,
    string RuleType,
    decimal RateValue,
    decimal? MaxCapAmount,
    string Periodicity
);

public record MinimumWageRateDto(
    int Id,
    int CompanyId,
    int EffectiveYear,
    string ZoneType,
    decimal DailyWage,
    decimal UmaDailyValue,
    decimal UmiDailyValue,
    decimal ImssUpperCapSalary,
    bool IsActive,
    string? LegalDecreeReference,
    DateTime CreatedAtUtc
);

public record CreateMinimumWageRateRequest(
    int EffectiveYear,
    string ZoneType,
    decimal DailyWage,
    decimal UmaDailyValue,
    decimal UmiDailyValue,
    string? LegalDecreeReference
);

public record AlimonyPensionOrderDto(
    int Id,
    int CompanyId,
    int EmployeeId,
    string EmployeeCode,
    string EmployeeFullName,
    string CourtFileNumber,
    string JudicialAuthority,
    string BeneficiaryName,
    string? BeneficiaryRfc,
    string? BeneficiaryBank,
    string? BeneficiaryClabe,
    string PensionCalculationType,
    decimal PercentageOrAmount,
    bool AppliesToBonuses,
    DateTime OrderStartDate,
    DateTime? OrderEndDate,
    string Status,
    string? Observations,
    DateTime CreatedAtUtc
);

public record CreateAlimonyPensionOrderRequest(
    int EmployeeId,
    string EmployeeCode,
    string EmployeeFullName,
    string CourtFileNumber,
    string JudicialAuthority,
    string BeneficiaryName,
    string? BeneficiaryRfc,
    string? BeneficiaryBank,
    string? BeneficiaryClabe,
    string PensionCalculationType,
    decimal PercentageOrAmount,
    bool AppliesToBonuses,
    DateTime OrderStartDate,
    DateTime? OrderEndDate,
    string? Observations
);

public record UpdateAlimonyPensionStatusRequest(
    string Status,
    string? Observations
);

public record ImssAffiliationSummaryDto(
    int TotalMovements,
    int PendingMovements,
    int ActiveDisabilities,
    int TotalSalaryCategories,
    int ActiveAlimonyOrders,
    int TotalDeductionRules,
    decimal CurrentGeneralMinimumWage,
    decimal CurrentBorderMinimumWage
);


public record SaveLegacyOperatorSalaryAccountCategoryRequest(
    int Id,
    string CategoryName,
    int? AccountingAccountId,
    string? AccountingAccountName,
    string? TripType,
    decimal? BaseDailySalary,
    string? User
);

public record LegacyOperatorSalaryAccountCategoryDto(
    int Id,
    int CompanyId,
    string CategoryCode,
    string CategoryName,
    int? AccountingAccountId,
    string? AccountingAccountName,
    bool IsActive,
    string Message
);

public record SaveLegacyOperatorClassificationRequest(
    int Id,
    string Nombre,
    string? Descripcion,
    string? User
);

public record LegacyOperatorClassificationDto(
    int Id,
    int CompanyId,
    string Nombre,
    string Descripcion,
    string Message
);
