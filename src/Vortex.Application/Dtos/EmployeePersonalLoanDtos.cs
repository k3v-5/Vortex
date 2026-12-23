using System;
using System.Collections.Generic;
using Vortex.Domain.Entities;

namespace Vortex.Application.Dtos;

public record LoanAgreementTypeDto(
    int Id,
    int CompanyId,
    string Code,
    string ConceptName,
    string? Description,
    decimal MaxAmount,
    int MaxInstallments,
    decimal DefaultAnnualInterestRatePercentage,
    LoanDeductionFrequency DeductionFrequency,
    bool RequiresGuarantor,
    bool IsFiscalDeductible,
    string? AccountingExpenseAccountId,
    bool IsActive
);

public record CreateLoanAgreementTypeDto(
    int CompanyId,
    string Code,
    string ConceptName,
    string? Description,
    decimal MaxAmount,
    int MaxInstallments,
    decimal DefaultAnnualInterestRatePercentage,
    LoanDeductionFrequency DeductionFrequency,
    bool RequiresGuarantor,
    bool IsFiscalDeductible,
    string? AccountingExpenseAccountId
);

public record UpdateLoanAgreementTypeDto(
    string ConceptName,
    string? Description,
    decimal MaxAmount,
    int MaxInstallments,
    decimal DefaultAnnualInterestRatePercentage,
    LoanDeductionFrequency DeductionFrequency,
    bool RequiresGuarantor,
    bool IsFiscalDeductible,
    string? AccountingExpenseAccountId,
    bool IsActive
);

public record EmployeePersonalLoanDto(
    int Id,
    int CompanyId,
    string Folio,
    int EmployeeId,
    string EmployeeFullName,
    string EmployeeRfc,
    string EmployeePosition,
    decimal EmployeeDailySalary,
    int LoanAgreementTypeId,
    string LoanAgreementTypeName,
    DateTime RequestDateUtc,
    DateTime StartDateUtc,
    decimal PrincipalAmount,
    decimal AnnualInterestRatePercentage,
    decimal TotalInterestAmount,
    decimal TotalAmountPayable,
    int TotalInstallments,
    decimal InstallmentAmount,
    LoanDeductionFrequency DeductionFrequency,
    decimal TotalAmountRepaid,
    decimal OutstandingBalance,
    PersonalLoanStatus Status,
    string? PurposeNotes,
    string PromissoryNoteNumber,
    string? PromissoryNoteSignedHash,
    string? SupervisorApprovalUserId,
    DateTime? SupervisorApprovalDateUtc,
    string? FinanceApprovalUserId,
    DateTime? FinanceApprovalDateUtc,
    string? RejectionReason,
    List<PersonalLoanInstallmentDto>? Installments
);

public record CreatePersonalLoanRequestDto(
    int CompanyId,
    int EmployeeId,
    string EmployeeFullName,
    string EmployeeRfc,
    string EmployeePosition,
    decimal EmployeeDailySalary,
    int LoanAgreementTypeId,
    decimal PrincipalAmount,
    int TotalInstallments,
    LoanDeductionFrequency DeductionFrequency,
    DateTime StartDateUtc,
    string? PurposeNotes,
    string CreatedBy
);

public record SimulateLoanScheduleDto(
    int CompanyId,
    int EmployeeId,
    decimal PrincipalAmount,
    int TotalInstallments,
    LoanDeductionFrequency DeductionFrequency,
    int? LoanAgreementTypeId,
    DateTime? StartDateUtc
);

public record SimulatedInstallmentDto(
    int InstallmentNumber,
    DateTime DueDateUtc,
    decimal PrincipalAmount,
    decimal InterestAmount,
    decimal TotalInstallmentAmount,
    decimal RemainingBalance
);

public record SimulatedLoanScheduleResultDto(
    decimal PrincipalAmount,
    decimal AnnualInterestRatePercentage,
    decimal TotalInterestAmount,
    decimal TotalAmountPayable,
    int TotalInstallments,
    decimal InstallmentAmount,
    LoanDeductionFrequency DeductionFrequency,
    decimal EmployeeDebtCapacityPercentage,
    decimal MaxAllowedPeriodicDeduction,
    bool IsWithinDebtCapacity,
    List<SimulatedInstallmentDto> Installments
);

public record ApprovePersonalLoanDto(
    int LoanId,
    string ApprovalStage, 
    string ApproverUserId,
    string ApproverRole,
    string? Notes
);

public record RejectPersonalLoanDto(
    int LoanId,
    string RejectorUserId,
    string RejectionReason
);

public record PersonalLoanInstallmentDto(
    int Id,
    int CompanyId,
    int EmployeePersonalLoanId,
    int InstallmentNumber,
    DateTime DueDateUtc,
    decimal PrincipalAmount,
    decimal InterestAmount,
    decimal TotalInstallmentAmount,
    decimal AmountPaid,
    decimal RemainingBalance,
    DateTime? PaymentDateUtc,
    string? PayrollFolio,
    InstallmentStatus Status,
    string? Notes
);

public record RecordInstallmentPaymentDto(
    int InstallmentId,
    decimal PaymentAmount,
    string? PayrollFolio,
    string? Notes,
    string RecordedBy
);

public record EmployeeSalaryAdvanceDto(
    int Id,
    int CompanyId,
    string Folio,
    int EmployeeId,
    string EmployeeFullName,
    string EmployeePosition,
    DateTime AdvanceDateUtc,
    decimal AdvanceAmount,
    string AdvanceType,
    string Reason,
    DateTime ScheduledDeductionPayrollDateUtc,
    SalaryAdvanceStatus Status,
    string? AuthorizedBy,
    DateTime? AuthorizedAtUtc,
    string? PayrollDeductionFolio,
    string? DigitalSignatureHash,
    string? RejectionReason
);

public record CreateSalaryAdvanceDto(
    int CompanyId,
    int EmployeeId,
    string EmployeeFullName,
    string EmployeePosition,
    decimal EmployeeDailySalary,
    decimal AdvanceAmount,
    string AdvanceType,
    string Reason,
    DateTime ScheduledDeductionPayrollDateUtc,
    string CreatedBy
);

public record ApproveSalaryAdvanceDto(
    int AdvanceId,
    string ApproverUserId,
    string ApproverRole
);

public record RejectSalaryAdvanceDto(
    int AdvanceId,
    string RejectorUserId,
    string RejectionReason
);

public record PersonalLoanSettlementDto(
    int Id,
    int CompanyId,
    string Folio,
    int EmployeePersonalLoanId,
    int EmployeeId,
    string EmployeeFullName,
    DateTime SettlementDateUtc,
    decimal OriginalPrincipal,
    decimal TotalInterests,
    decimal TotalRepaidPrior,
    decimal RemainingBalanceAtSettlement,
    decimal DiscountOrForgivenAmount,
    decimal FinalAmountPaid,
    string PaymentMethod,
    string? BankReference,
    string? SettlementNotes,
    string? ReceiptSignedHash
);

public record ExecuteLoanSettlementDto(
    int LoanId,
    decimal DiscountOrForgivenAmount,
    string PaymentMethod,
    string? BankReference,
    string? SettlementNotes,
    string ExecutedBy
);
