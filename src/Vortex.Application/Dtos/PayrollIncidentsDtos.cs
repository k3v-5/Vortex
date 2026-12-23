using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record PayrollIncidentTypeDto(
    int Id,
    int CompanyId,
    string Code,
    string Name,
    string Category,
    bool AffectsSalary,
    bool AffectsSeventhDay,
    bool AffectsAguinaldo,
    bool RequiresJustificationProof,
    bool GeneratesReturnToDepot,
    string Status,
    bool IsActive,
    string? Description
);

public record CreatePayrollIncidentTypeRequest(
    string Code,
    string Name,
    string Category,
    bool AffectsSalary,
    bool AffectsSeventhDay,
    bool AffectsAguinaldo,
    bool RequiresJustificationProof,
    bool GeneratesReturnToDepot,
    string? Description
);

public record UpdatePayrollIncidentTypeRequest(
    string Name,
    string Category,
    bool AffectsSalary,
    bool AffectsSeventhDay,
    bool AffectsAguinaldo,
    bool RequiresJustificationProof,
    bool GeneratesReturnToDepot,
    string Status,
    bool IsActive,
    string? Description
);

public record ClientOperationalIncidentTypeDto(
    int Id,
    int CompanyId,
    string Code,
    string Description,
    int? ClientId,
    string ClientName,
    string OperationType,
    bool BillingImpact,
    string Status
);

public record CreateClientOperationalIncidentTypeRequest(
    string Code,
    string Description,
    int? ClientId,
    string ClientName,
    string OperationType,
    bool BillingImpact
);

public record IncidentAuthorizationEmailRuleDto(
    int Id,
    int CompanyId,
    string PositionOrRole,
    string RecipientEmails,
    bool AutoCcInvolvedDepartment,
    string? AdditionalCcEmails,
    int ApprovalThresholdHours,
    bool RequiresDirectorApproval,
    string Status
);

public record UpsertIncidentAuthorizationEmailRuleRequest(
    string PositionOrRole,
    string RecipientEmails,
    bool AutoCcInvolvedDepartment,
    string? AdditionalCcEmails,
    int ApprovalThresholdHours,
    bool RequiresDirectorApproval
);

public record AguinaldoIncidentImpactConfigDto(
    int Id,
    int CompanyId,
    int IncidentTypeId,
    string IncidentTypeCode,
    string IncidentTypeName,
    bool DeductsFromAguinaldoDays,
    bool DeductsFromPtuDays,
    int MaxForgivableAbsencesPerYear,
    string Status
);

public record UpsertAguinaldoIncidentImpactConfigRequest(
    int IncidentTypeId,
    string IncidentTypeCode,
    string IncidentTypeName,
    bool DeductsFromAguinaldoDays,
    bool DeductsFromPtuDays,
    int MaxForgivableAbsencesPerYear
);

public record IndividualScheduledBonusDeductionDto(
    int Id,
    int CompanyId,
    int EmployeeId,
    string EmployeeCode,
    string EmployeeFullName,
    int ConceptId,
    string ConceptName,
    string ConceptType,
    decimal TotalOriginalAmount,
    decimal CurrentBalance,
    decimal InstallmentAmount,
    int InstallmentsTotal,
    int InstallmentsApplied,
    string Frequency,
    DateTime StartDate,
    DateTime? EndDate,
    string Status,
    string? Comments
);

public record CreateIndividualScheduledBonusDeductionRequest(
    int EmployeeId,
    string EmployeeCode,
    string EmployeeFullName,
    int ConceptId,
    string ConceptName,
    string ConceptType,
    decimal TotalOriginalAmount,
    decimal InstallmentAmount,
    int InstallmentsTotal,
    string Frequency,
    DateTime StartDate,
    string? Comments
);

public record IndividualBonusDeductionAdjustmentDto(
    int Id,
    int CompanyId,
    int ScheduledBonusDeductionId,
    int EmployeeId,
    string EmployeeCode,
    string EmployeeFullName,
    string AdjustmentType,
    decimal AdjustmentAmount,
    decimal PreviousBalance,
    decimal NewBalance,
    int? PayrollPeriodId,
    string PeriodCode,
    string Reason,
    string AuthorizedBy,
    DateTime AuthorizedAtUtc,
    string Status
);

public record ApplyIndividualAdjustmentRequest(
    int ScheduledBonusDeductionId,
    string AdjustmentType,
    decimal AdjustmentAmount,
    int? PayrollPeriodId,
    string PeriodCode,
    string Reason,
    string AuthorizedBy,
    string? HmacToken
);

public record PayrollConceptLayoutBatchDto(
    int Id,
    int CompanyId,
    string BatchFolio,
    int PayrollPeriodId,
    string PeriodCode,
    string FileName,
    string LayoutType,
    int TotalRows,
    int ValidRows,
    int ErrorRows,
    decimal TotalAmountPerceptions,
    decimal TotalAmountDeductions,
    string Status,
    string? ValidationNotes,
    DateTime CreatedAtUtc
);

public record PayrollConceptLayoutItemDto(
    int Id,
    int BatchId,
    int RowNumber,
    string EmployeeCode,
    string EmployeeFullName,
    string ConceptCode,
    string ConceptName,
    string ConceptType,
    decimal Amount,
    decimal HoursOrDays,
    string? Reference,
    bool IsValid,
    string? ErrorMessage
);

public record ProcessPayrollLayoutRequest(
    int PayrollPeriodId,
    string PeriodCode,
    string FileName,
    string LayoutType,
    List<ProcessPayrollLayoutRowItem> Rows
);

public record ProcessPayrollLayoutRowItem(
    int RowNumber,
    string EmployeeCode,
    string EmployeeFullName,
    string ConceptCode,
    string ConceptName,
    string ConceptType,
    decimal Amount,
    decimal HoursOrDays,
    string? Reference
);

public record NonFiscalPayrollTreasuryDisbursementDto(
    int Id,
    int CompanyId,
    string Folio,
    int PayrollPeriodId,
    string PeriodCode,
    DateTime DisbursementDate,
    decimal TotalAmount,
    int? BankAccountId,
    string BankAccountNumber,
    string PaymentMethod,
    string DisbursementStatus,
    string DisbursedBy,
    DateTime? DisbursedAtUtc,
    string? Comments
);

public record CreateNonFiscalTreasuryDisbursementRequest(
    int PayrollPeriodId,
    string PeriodCode,
    DateTime DisbursementDate,
    decimal TotalAmount,
    int? BankAccountId,
    string BankAccountNumber,
    string PaymentMethod,
    string DisbursedBy,
    string? Comments
);

public record NonFiscalPayrollAccountPayableDto(
    int Id,
    int CompanyId,
    string Folio,
    int PayrollPeriodId,
    string PeriodCode,
    string BeneficiaryName,
    int AccountingAccountId,
    string AccountingAccountCode,
    string Concept,
    decimal TotalAmount,
    DateTime DueDate,
    string Status,
    string? HmacSignature
);

public record DepartmentPayrollSummaryDto(
    string DepartmentName,
    int TotalEmployees,
    decimal TotalPerceptions,
    decimal TotalDeductions,
    decimal NetPayable,
    decimal TotalHoursOvertime,
    int TotalAbsences
);

public record CostCenterPayrollSummaryDto(
    string CostCenterCode,
    string CostCenterName,
    int TotalEmployees,
    decimal DirectLaborAmount,
    decimal IndirectLaborAmount,
    decimal TotalCost
);

public record PayrollIncidentsKpiSummaryDto(
    int ActiveIncidentTypes,
    int ScheduledDeductionsActive,
    decimal TotalScheduledBalanceOutstanding,
    int TotalLayoutBatchesProcessed,
    decimal TotalNonFiscalDisbursedMonth,
    int PendingIncidentApprovalsCount
);
