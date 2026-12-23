using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.SavingsAndLoans.DTOs;

public record SavingsPeriodDto(
    int Id,
    int CompanyId,
    string PeriodCode,
    string Description,
    DateTime StartDate,
    DateTime EndDate,
    DateTime SettlementDate,
    decimal MaxMonthlySavingsAmount,
    decimal AnnualInterestRate,
    string Status
);

public record CreateOrUpdateSavingsPeriodRequest(
    int? Id,
    string PeriodCode,
    string Description,
    DateTime StartDate,
    DateTime EndDate,
    DateTime SettlementDate,
    decimal MaxMonthlySavingsAmount,
    decimal AnnualInterestRate,
    string Status
);

public record SavingsWorkerAccountDto(
    int Id,
    int CompanyId,
    int SavingsPeriodId,
    int WorkerId,
    string WorkerNumber,
    string WorkerFullName,
    DateTime EnrollmentDate,
    decimal BiweeklyContributionAmount,
    decimal TotalContributed,
    decimal TotalWithdrawn,
    decimal TotalYieldEarned,
    decimal CurrentBalance,
    string Status,
    string? BeneficiaryName,
    string? BeneficiaryRelationship
);

public record EnrollWorkerSavingsRequest(
    int? Id,
    int SavingsPeriodId,
    int WorkerId,
    string WorkerNumber,
    string WorkerFullName,
    decimal BiweeklyContributionAmount,
    decimal WorkerSalary,
    string? BeneficiaryName,
    string? BeneficiaryRelationship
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
    string Status
);

public record SaveSavingsBeneficiaryRequest(
    int? Id,
    int SavingsAccountId,
    string FullName,
    string Relationship,
    int Age,
    decimal AllocationPercentage,
    string? ContactPhone
);

public record AuthorizeWorkerAccountRequest(
    int AccountId,
    string? Notes
);

public record SavingsContributionDto(
    int Id,
    int CompanyId,
    int AccountId,
    int WorkerId,
    string ContributionType,
    decimal Amount,
    DateTime ContributionDate,
    string? PayrollPeriodCode,
    string Status,
    string? Notes
);

public record RegisterSavingsContributionRequest(
    int AccountId,
    int WorkerId,
    string ContributionType,
    decimal Amount,
    DateTime ContributionDate,
    string? PayrollPeriodCode,
    string? Notes
);

public record SavingsLoanDto(
    int Id,
    int CompanyId,
    int AccountId,
    int WorkerId,
    string WorkerFullName,
    int SavingsPeriodId,
    string LoanFolio,
    decimal PrincipalAmount,
    decimal InterestRatePercent,
    decimal TotalInterest,
    decimal TotalAmountToPay,
    decimal BiweeklyDeductionAmount,
    int NumberOfInstallments,
    int RemainingInstallments,
    decimal CurrentBalance,
    DateTime RequestDate,
    DateTime? ApprovalDate,
    string? AuthorizedBy,
    string LoanType,
    string Status,
    string? Notes
);

public record ApplySavingsLoanRequest(
    int AccountId,
    int WorkerId,
    string WorkerFullName,
    int SavingsPeriodId,
    decimal PrincipalAmount,
    int NumberOfInstallments,
    string LoanType,
    string? Notes
);

public record AuthorizeSavingsLoanRequest(
    int LoanId,
    bool Approve,
    string AuthorizedBy,
    string? Notes
);

public record SavingsLoanPaymentDto(
    int Id,
    int CompanyId,
    int LoanId,
    int WorkerId,
    DateTime PaymentDate,
    decimal PrincipalAmountPaid,
    decimal InterestAmountPaid,
    decimal TotalAmountPaid,
    string PaymentMethod,
    string? PayrollPeriodCode,
    string Status,
    string? Notes
);

public record RegisterLoanPaymentRequest(
    int LoanId,
    int WorkerId,
    decimal AmountPaid,
    string PaymentMethod,
    string? PayrollPeriodCode,
    string? Notes
);

public record OperatorEconomicSupportDto(
    int Id,
    int CompanyId,
    string SupportCode,
    int WorkerId,
    string WorkerFullName,
    string SupportType,
    decimal TotalAmountApproved,
    decimal MonthlyRecoveryAmount,
    decimal RecoveredAmount,
    decimal BalanceDue,
    bool IsNonRefundable,
    DateTime ApprovalDate,
    string ApprovedBy,
    string Status,
    string? Justification
);

public record CreateEconomicSupportRequest(
    int? Id,
    string SupportCode,
    int WorkerId,
    string WorkerFullName,
    string SupportType,
    decimal TotalAmountApproved,
    decimal MonthlyRecoveryAmount,
    bool IsNonRefundable,
    string ApprovedBy,
    string? Justification
);

public record SupplierCommercialAgreementDto(
    int Id,
    int CompanyId,
    string AgreementCode,
    int SupplierId,
    string SupplierName,
    DateTime StartDate,
    DateTime EndDate,
    string Currency,
    decimal ExchangeRate,
    decimal DiscountPercent,
    int CreditDays,
    string Category,
    string Status,
    string? Notes
);

public record CreateOrUpdateSupplierAgreementRequest(
    int? Id,
    string AgreementCode,
    int SupplierId,
    string SupplierName,
    DateTime StartDate,
    DateTime EndDate,
    string Currency,
    decimal ExchangeRate,
    decimal DiscountPercent,
    int CreditDays,
    string Category,
    string Status,
    string? Notes
);

public record AgreementVehicleRateDto(
    int Id,
    int CompanyId,
    int AgreementId,
    string VehicleCategoryCode,
    string VehicleCategoryName,
    decimal AgreedRate,
    decimal OvertimeRatePerHour,
    decimal ManeuverCost,
    string Status
);

public record CreateOrUpdateVehicleRateRequest(
    int? Id,
    int AgreementId,
    string VehicleCategoryCode,
    string VehicleCategoryName,
    decimal AgreedRate,
    decimal OvertimeRatePerHour,
    decimal ManeuverCost,
    string Status
);

public record SavingsAndLoansSummaryDto(
    int ActivePeriodsCount,
    int EnrolledWorkersCount,
    decimal TotalSavingsFundBalance,
    int ActiveLoansCount,
    decimal TotalActiveLoansBalance,
    int ActiveSupportsCount,
    decimal TotalSupportsDisbursed,
    int ActiveSupplierAgreementsCount
);
