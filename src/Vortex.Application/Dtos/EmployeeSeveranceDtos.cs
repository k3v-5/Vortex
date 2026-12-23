using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record EmployeeSeveranceSettlementResponseDto(
    int Id,
    int CompanyId,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeFullName,
    string Department,
    string JobPosition,
    string SettlementFolio,
    DateTime HireDateUtc,
    DateTime TerminationDateUtc,
    int SeniorityYears,
    int SeniorityDaysInLastYear,
    string TerminationType,
    string Status,
    decimal DailyBaseSalary,
    decimal IntegratedDailySalarySdi,
    decimal ProportionalVacationDays,
    decimal ProportionalVacationAmount,
    decimal ProportionalVacationBonusAmount,
    decimal ProportionalAnnualBonusDays,
    decimal ProportionalAnnualBonusAmount,
    decimal WorkedDaysPendingAmount,
    int ConstitutionalIndemnityDays,
    decimal ConstitutionalIndemnityAmount,
    decimal SeniorityIndemnityDaysPerYear,
    decimal SeniorityIndemnityAmount,
    decimal SeniorityPremiumDays,
    decimal SeniorityPremiumAmount,
    decimal AdditionalGratificationAmount,
    decimal GrossSeveranceAmount,
    decimal ExemptSeveranceAmount,
    decimal TaxableSeveranceAmount,
    decimal IsrWithholdingAmount,
    decimal TotalDeductionsAmount,
    decimal NetSeveranceAmountToPay,
    string? ApprovedByHR,
    DateTime? ApprovedByHRAtUtc,
    string? AuthorizedByLegal,
    DateTime? AuthorizedByLegalAtUtc,
    string? DisbursedByTreasury,
    DateTime? DisbursedAtUtc,
    string? BankDisbursementReference,
    string? CfcrlRatificationFolio,
    DateTime? CfcrlRatificationDateUtc,
    string Notes,
    DateTime CreatedAtUtc,
    List<EmployeeSeverancePerceptionItemDto> Perceptions,
    List<EmployeeSeveranceDeductionItemDto> Deductions,
    List<SeveranceConciliationAgreementDto> Agreements
);

public record CalculateSeveranceSettlementDto(
    int CompanyId,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeFullName,
    string Department,
    string JobPosition,
    DateTime HireDateUtc,
    DateTime TerminationDateUtc,
    int TerminationType, 
    decimal DailyBaseSalary,
    decimal IntegratedDailySalarySdi,
    decimal WorkedDaysPendingAmount,
    string? Notes
);

public record ApproveSeveranceSettlementDto(
    int SettlementId,
    string ApproverUser,
    bool IsLegalApproval,
    string? Notes
);

public record DisburseSeveranceSettlementDto(
    int SettlementId,
    string DisbursedBy,
    string BankDisbursementReference,
    string? Notes
);

public record EmployeeSeverancePerceptionItemDto(
    int Id,
    int SeveranceSettlementId,
    string PerceptionConceptCode,
    string ConceptDescription,
    string SatPerceptionCode,
    decimal FactorDays,
    decimal GrossAmount,
    decimal ExemptAmount,
    decimal TaxableAmount,
    string Notes
);

public record EmployeeSeveranceDeductionItemDto(
    int Id,
    int SeveranceSettlementId,
    string DeductionConceptCode,
    string ConceptDescription,
    string SatDeductionCode,
    decimal Amount,
    string? ReferenceDocumentNumber,
    bool IsInfonavitOrLoan,
    string Notes
);

public record AddSeveranceDeductionDto(
    int SettlementId,
    string DeductionConceptCode,
    string ConceptDescription,
    string SatDeductionCode,
    decimal Amount,
    string? ReferenceDocumentNumber,
    bool IsInfonavitOrLoan,
    string? Notes
);

public record SeveranceConciliationAgreementDto(
    int Id,
    int SeveranceSettlementId,
    string AgreementFolio,
    string CfcrlBranchOffice,
    string ConciliatorOfficialName,
    DateTime ScheduledAudienciaUtc,
    string RatificationStatus,
    string? DigitalSignatureToken,
    string? SignedSettlementLetterPdfToken,
    string Notes,
    DateTime CreatedAtUtc
);

public record ScheduleCfcrlAgreementDto(
    int SettlementId,
    string CfcrlBranchOffice,
    string ConciliatorOfficialName,
    DateTime ScheduledAudienciaUtc,
    string? Notes
);

public record UpdateCfcrlAgreementStatusDto(
    int AgreementId,
    int RatificationStatus, 
    string? DigitalSignatureToken,
    string? SignedSettlementLetterPdfToken,
    string? Notes
);

public record SeveranceSeparationCauseCatalogDto(
    int Id,
    string CauseCode,
    string CauseName,
    string LegalArticleReference,
    bool RequiresConstitutionalIndemnity,
    bool Requires20DaysPerYear,
    bool RequiresSeniorityPremium,
    bool IsActive,
    string Description
);

public record SeveranceDashboardSummaryDto(
    int TotalSettlements,
    int PendingApprovalCount,
    int PendingLegalCount,
    int PendingDisbursementCount,
    int RatifiedCfcrlCount,
    decimal TotalNetDisbursedAmount,
    decimal TotalTaxableSeveranceAmount,
    decimal TotalIsrWithheldAmount
);

public record SeveranceSettlementFilterDto(
    int? CompanyId,
    int? EmployeeId,
    string? Department,
    int? TerminationType,
    int? Status,
    DateTime? StartDateUtc,
    DateTime? EndDateUtc,
    int Page = 1,
    int PageSize = 20
);
