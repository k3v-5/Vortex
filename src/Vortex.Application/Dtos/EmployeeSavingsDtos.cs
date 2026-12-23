using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record SavingsFundCycleDto(
    int Id,
    int CompanyId,
    string CycleCode,
    string CycleName,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    DateTime SettlementDateUtc,
    decimal MaxMonthlySavingsAmount,
    decimal AnnualLoanInterestRatePercentage,
    string Status,
    string? PresidentUserId,
    string? TreasurerUserId,
    string? CommissionerUserId,
    string? Notes,
    DateTime CreatedAtUtc
);

public record CreateSavingsFundCycleDto(
    string CycleCode,
    string CycleName,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    DateTime SettlementDateUtc,
    decimal MaxMonthlySavingsAmount,
    decimal AnnualLoanInterestRatePercentage,
    string? PresidentUserId,
    string? TreasurerUserId,
    string? CommissionerUserId,
    string? Notes
);

public record UpdateSavingsFundCycleDto(
    string CycleName,
    DateTime SettlementDateUtc,
    decimal MaxMonthlySavingsAmount,
    decimal AnnualLoanInterestRatePercentage,
    string Status,
    string? PresidentUserId,
    string? TreasurerUserId,
    string? CommissionerUserId,
    string? Notes
);

public record EmployeeSavingsAccountDto(
    int Id,
    int CompanyId,
    string AccountNumber,
    int EmployeeId,
    string EmployeeFullName,
    string EmployeeRfc,
    string EmployeePosition,
    int SavingsCycleId,
    DateTime EnrollmentDateUtc,
    string SavingsDeductionType,
    decimal ScheduledDeductionAmount,
    decimal TotalAccumulatedSavings,
    decimal TotalAccumulatedInterest,
    decimal TotalLoansBorrowed,
    decimal CurrentOutstandingLoanBalance,
    string Status,
    string? Notes,
    DateTime CreatedAtUtc
);

public record EnrollEmployeeSavingsAccountDto(
    int EmployeeId,
    string EmployeeFullName,
    string EmployeeRfc,
    string EmployeePosition,
    int SavingsCycleId,
    string SavingsDeductionType,
    decimal ScheduledDeductionAmount,
    string? Notes
);

public record UpdateEmployeeSavingsAccountDto(
    string SavingsDeductionType,
    decimal ScheduledDeductionAmount,
    string Status,
    string? Notes
);

public record SavingsBeneficiaryDto(
    int Id,
    int CompanyId,
    int SavingsAccountId,
    string FullName,
    string Relationship,
    int Age,
    decimal AllocationPercentage,
    string? ContactPhone,
    string Status,
    DateTime CreatedAtUtc
);

public record CreateSavingsBeneficiaryDto(
    int SavingsAccountId,
    string FullName,
    string Relationship,
    int Age,
    decimal AllocationPercentage,
    string? ContactPhone
);

public record SavingsContributionDto(
    int Id,
    int CompanyId,
    string ContributionFolio,
    int SavingsAccountId,
    int EmployeeId,
    string ContributionType,
    decimal ContributionAmount,
    DateTime ContributionDateUtc,
    string PaymentModule,
    string? PayrollReceiptFolio,
    string? SettlementFolio,
    string Status,
    string? Notes,
    DateTime CreatedAtUtc
);

public record CreateSavingsContributionDto(
    int SavingsAccountId,
    int EmployeeId,
    string ContributionType,
    decimal ContributionAmount,
    string PaymentModule,
    string? PayrollReceiptFolio,
    string? SettlementFolio,
    string? Notes
);

public record SavingsLoanDto(
    int Id,
    int CompanyId,
    string LoanFolio,
    int SavingsAccountId,
    int EmployeeId,
    string EmployeeFullName,
    decimal PrincipalAmount,
    decimal InterestRatePercentage,
    decimal TotalInterestAmount,
    decimal TotalAmountPayable,
    int TermInstallmentsCount,
    decimal InstallmentAmount,
    string DeductionPeriodicity,
    string LoanType,
    DateTime LoanDateUtc,
    DateTime MaturityDateUtc,
    string? PresidentApprovalUserId,
    DateTime? PresidentApprovalDateUtc,
    string? TreasurerApprovalUserId,
    DateTime? TreasurerApprovalDateUtc,
    string? CommissionerApprovalUserId,
    DateTime? CommissionerApprovalDateUtc,
    decimal TotalAmountPaid,
    decimal OutstandingBalance,
    string Status,
    string? RejectionReason,
    string? Notes,
    DateTime CreatedAtUtc
);

public record RequestSavingsLoanDto(
    int SavingsAccountId,
    int EmployeeId,
    string EmployeeFullName,
    decimal PrincipalAmount,
    int TermInstallmentsCount,
    string DeductionPeriodicity,
    string LoanType,
    string? Notes
);

public record AuthorizeSavingsLoanDto(
    string CommitteeRole, 
    string ApproverUserId,
    string Decision, 
    string? RejectionReason
);

public record DisburseSavingsLoanDto(
    string DisbursementMethod, 
    string? BankAccountOrFolio
);

public record SavingsLoanPaymentDto(
    int Id,
    int CompanyId,
    string PaymentFolio,
    int SavingsLoanId,
    decimal PrincipalAmount,
    decimal InterestAmount,
    decimal TotalPaymentAmount,
    DateTime PaymentDateUtc,
    string PaymentSource,
    string? BankDepositReference,
    string? PayrollFolio,
    string? SettlementFolio,
    decimal BalanceAfterPayment,
    string Status,
    string? Notes,
    DateTime CreatedAtUtc
);

public record RecordSavingsLoanPaymentDto(
    int SavingsLoanId,
    decimal PrincipalAmount,
    decimal InterestAmount,
    string PaymentSource,
    string? BankDepositReference,
    string? PayrollFolio,
    string? SettlementFolio,
    string? Notes
);

public record EmployeeSavingsDashboardSummaryDto(
    int TotalActiveCycles,
    int TotalEnrolledEmployees,
    decimal TotalSavingsFundBalance,
    decimal TotalYieldInterestPaid,
    int ActiveLoansCount,
    decimal TotalOutstandingLoansBalance,
    int PendingCommitteeAuthorizationsCount,
    decimal TotalDisbursedLoansThisMonth
);
