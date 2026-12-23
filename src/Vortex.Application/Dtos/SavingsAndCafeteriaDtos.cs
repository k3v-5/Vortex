using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record SavingsContributionRecordDto(
    int Id,
    int CompanyId,
    string ContributionFolio,
    int SavingsAccountId,
    int EmployeeId,
    string EmployeeFullName,
    string ContributionType,
    decimal RequestedAmount,
    decimal AuthorizedAmount,
    decimal EmployerMatchAmount,
    decimal TotalContributionAmount,
    DateTime ContributionDateUtc,
    string Status,
    string? Notes,
    string? AuthorizedBy,
    DateTime? AuthorizedDateUtc
);

public record CreateSavingsContributionRequest(
    int SavingsAccountId,
    int EmployeeId,
    string ContributionType,
    decimal RequestedAmount,
    decimal MonthlySalary,
    decimal UmaDailyValue,
    string? Notes
);

public record AuthorizeSavingsContributionRequest(
    int ContributionId,
    decimal AuthorizedAmount,
    string ApprovedBy,
    string? ApprovalNotes
);

public record BatchAuthorizeContributionsRequest(
    List<int> ContributionIds,
    string ApprovedBy
);

public record SavingsPeriodCycleDto(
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
    int EnrolledEmployeesCount,
    decimal TotalAccumulatedFund,
    string? Notes
);

public record CreateSavingsPeriodCycleRequest(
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

public record EnrollAllEmployeesToSavingsCycleRequest(
    int SavingsCycleId,
    decimal DefaultSavingsPercentage,
    decimal DefaultFixedAmount,
    string SavingsDeductionType
);

public record SavingsLoanApplicationDto(
    int Id,
    int CompanyId,
    string LoanFolio,
    int SavingsAccountId,
    int EmployeeId,
    string EmployeeFullName,
    string JobPosition,
    decimal RequestedPrincipalAmount,
    decimal AnnualInterestRatePercentage,
    decimal TotalInterestAmount,
    decimal TotalAmountPayable,
    int TermInstallmentsCount,
    decimal InstallmentAmount,
    string DeductionPeriodicity,
    string LoanType,
    DateTime ApplicationDateUtc,
    DateTime MaturityDateUtc,
    decimal TotalAmountPaid,
    decimal OutstandingBalance,
    string Status,
    bool RequiresTripartiteApproval,
    bool PresidentApproved,
    bool TreasurerApproved,
    bool CommissionerApproved,
    string? RejectionReason
);

public record RequestSavingsLoanApplication(
    int SavingsAccountId,
    int EmployeeId,
    decimal PrincipalAmount,
    int TermInstallmentsCount,
    string DeductionPeriodicity,
    string LoanType,
    string? Notes
);

public record TripartiteApproveLoanRequest(
    int LoanId,
    string ApproverRole, 
    string ApproverUserId,
    string SecretKey,
    string? Comments
);

public record RecordLoanPaymentRequest(
    int LoanId,
    decimal PaymentAmount,
    string PaymentSource, 
    string? BankDepositReference,
    string? Notes
);

public record FinancialRunProjectionDto(
    int Id,
    int CompanyId,
    string RunFolio,
    int SavingsPeriodId,
    string CycleCode,
    int SavingsAccountId,
    int EmployeeId,
    string EmployeeFullName,
    decimal InitialSavingsBalance,
    decimal ScheduledMonthlyContribution,
    decimal EmployerMatchContribution,
    decimal AccumulatedYieldEarned,
    decimal LoanPrincipalBalance,
    decimal LoanInterestPaid,
    decimal ProjectedFinalEquity,
    decimal AnnualizedYieldPercentage,
    DateTime ProjectionDateUtc,
    string Status
);

public record CafeteriaMenuItemDto(
    int Id,
    int CompanyId,
    string ItemCode,
    string Name,
    string Description,
    string Category,
    decimal BasePrice,
    decimal EmployerSubsidyPercentage,
    decimal EmployeePrice,
    int DisplayOrder,
    bool IsAvailable,
    string Status
);

public record CreateCafeteriaMenuItemRequest(
    string ItemCode,
    string Name,
    string Description,
    string Category,
    decimal BasePrice,
    decimal EmployerSubsidyPercentage,
    int DisplayOrder
);

public record UpdateCafeteriaMenuItemRequest(
    string Name,
    string Description,
    string Category,
    decimal BasePrice,
    decimal EmployerSubsidyPercentage,
    int DisplayOrder,
    bool IsAvailable,
    string Status
);

public record CafeteriaMealTicketDto(
    int Id,
    int CompanyId,
    string TicketFolio,
    string TicketToken,
    string QrSecurityToken,
    int? EmployeeId,
    string? EmployeeFullName,
    string? EmployeePosition,
    bool IsExternalGuest,
    string? ExternalGuestName,
    int? MenuItemId,
    string MenuItemName,
    int Quantity,
    decimal UnitPrice,
    decimal TotalCost,
    decimal CompanySubsidyAmount,
    decimal EmployeePayrollDeductionAmount,
    bool MeetsImssExemptionRule,
    string Status,
    DateTime IssueDateUtc,
    DateTime? ConsumedDateUtc,
    string? ConsumedConfirmedBy,
    string? DiningHallLocation
);

public record IssueMealTicketRequest(
    int? EmployeeId,
    bool IsExternalGuest,
    string? ExternalGuestName,
    string? ExternalAuthorizedBy,
    int MenuItemId,
    int Quantity,
    decimal CurrentUmaDaily,
    string? DiningHallLocation
);

public record ConfirmMealTicketConsumptionRequest(
    string TicketTokenOrQr,
    string ConfirmedBy,
    string DiningHallLocation
);

public record OperatorAnnualSocialSecurityDeductionDto(
    int Id,
    int CompanyId,
    int FiscalYear,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeFullName,
    string SocialSecurityNumber,
    string JobPosition,
    decimal DailyBaseWage,
    decimal DailyIntegratedWageSbc,
    decimal TotalDaysWorked,
    decimal AnnualGrossWage,
    decimal TotalImssWorkerDeduction,
    decimal TotalImssEmployerQuota,
    decimal TotalInfonavitRetention,
    decimal TotalInfonavitEmployerContribution,
    decimal TotalRetirementSavingsSar,
    decimal TotalSavingsDeductionsWorker,
    decimal TotalSavingsContributionsEmployer,
    decimal TotalCafeteriaDeductionsWorker,
    decimal TotalCafeteriaSubsidiesEmployer,
    decimal TotalNetPrevisionSocialBenefit,
    string ConciliationStatus,
    string? AuditNotes
);

public record CalculateOperatorAnnualDeductionRequest(
    int FiscalYear,
    int EmployeeId,
    decimal TotalDaysWorked,
    decimal DailyBaseWage,
    decimal DailyIntegratedWageSbc,
    decimal AccumulatedSavingsWorker,
    decimal AccumulatedCafeteriaWorker,
    decimal UmaDaily
);

public record CafeteriaMealTicketLegacyDto(
    int Id,
    int CompanyId,
    string? Trabajador,
    int? IdTrabajador,
    bool EsExterno,
    string? TrabajadorExterno,
    string Token,
    string QrCodeBase64,
    string Status,
    string Message
);

public record IssueCafeteriaMealTicketLegacyRequest(
    bool EsExterno,
    string? TrabajadorExterno,
    string? Trabajador,
    int IdTrabajador,
    string? User
);
