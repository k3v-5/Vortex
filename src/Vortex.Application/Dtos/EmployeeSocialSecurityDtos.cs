using System;
using System.Collections.Generic;
using Vortex.Domain.Entities;

namespace Vortex.Application.Dtos;

public record EmployeeSocialSecurityProfileDto(
    int Id,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeName,
    string Curp,
    string Rfc,
    string Nss,
    string EmployerRegistrationNumber,
    string Department,
    string JobPosition,
    SocialSecurityWorkerType WorkerType,
    SocialSecurityWorkingDayType WorkingDayType,
    decimal DailySalary,
    decimal IntegrationFactor,
    decimal BaseContributionSalarySbc,
    DateTime AffiliationDateUtc,
    DateTime? LastSbcModificationDateUtc,
    SocialSecurityEmployeeStatus Status,
    string MedicalClinicUmf,
    string StateCodeImss,
    bool HasInfonavitCredit,
    bool HasFonacotCredit,
    string? Remarks,
    int CompanyId
);

public record CreateEmployeeSocialSecurityProfileRequest(
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeName,
    string Curp,
    string Rfc,
    string Nss,
    string EmployerRegistrationNumber,
    string Department,
    string JobPosition,
    SocialSecurityWorkerType WorkerType,
    SocialSecurityWorkingDayType WorkingDayType,
    decimal DailySalary,
    int SeniorityYears,
    DateTime AffiliationDateUtc,
    string MedicalClinicUmf,
    string StateCodeImss,
    bool HasInfonavitCredit,
    bool HasFonacotCredit,
    string? Remarks,
    int CompanyId
);

public record UpdateEmployeeSocialSecurityProfileRequest(
    int Id,
    decimal DailySalary,
    int SeniorityYears,
    SocialSecurityWorkerType WorkerType,
    SocialSecurityWorkingDayType WorkingDayType,
    string MedicalClinicUmf,
    bool HasInfonavitCredit,
    bool HasFonacotCredit,
    string? Remarks
);

public record SocialSecurityMovementDto(
    int Id,
    string MovementFolio,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeName,
    string Curp,
    string Nss,
    string EmployerRegistrationNumber,
    SocialSecurityMovementType MovementType,
    DateTime MovementDateUtc,
    decimal PreviousBaseContributionSalarySbc,
    decimal NewBaseContributionSalarySbc,
    string? SeparationCauseCode,
    string? SeparationCauseDescription,
    string? IdseBatchLotFolio,
    string? IdseAcknowledgmentReceiptHash,
    SocialSecurityMovementTransmissionStatus TransmissionStatus,
    DateTime? TransmissionDateUtc,
    DateTime? ImssApprovalDateUtc,
    string? TransmissionErrorMessage,
    string TransmittedByUserId,
    int CompanyId
);

public record CreateSocialSecurityMovementRequest(
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeName,
    string Curp,
    string Nss,
    string EmployerRegistrationNumber,
    SocialSecurityMovementType MovementType,
    DateTime MovementDateUtc,
    decimal PreviousBaseContributionSalarySbc,
    decimal NewBaseContributionSalarySbc,
    string? SeparationCauseCode,
    string? SeparationCauseDescription,
    string TransmittedByUserId,
    int CompanyId
);

public record TransmitMovementIdseRequest(
    int MovementId,
    string TransmittedByUserId
);

public record ImssMedicalDisabilityDto(
    int Id,
    string CertificateFolio,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeName,
    string Nss,
    ImssDisabilityBranchType DisabilityBranch,
    int AuthorizedDaysCount,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    decimal SubsidizedPercentageByImss,
    bool IsInitialDisability,
    bool CompanySubsidizesFirstThreeDays,
    decimal CompanyAbsorbedAmount,
    bool HasPermanentSequelaeDischarge,
    string? StFormatNumber,
    string AttendingDoctorName,
    string MedicalClinicUmf,
    string Status,
    string? DiagnosisSummary,
    int CompanyId
);

public record CreateImssMedicalDisabilityRequest(
    string CertificateFolio,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeName,
    string Nss,
    ImssDisabilityBranchType DisabilityBranch,
    int AuthorizedDaysCount,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    bool IsInitialDisability,
    string? StFormatNumber,
    string AttendingDoctorName,
    string MedicalClinicUmf,
    string? DiagnosisSummary,
    int CompanyId
);

public record InfonavitLoanRetentionDto(
    int Id,
    string LoanCreditNumber,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeName,
    string Nss,
    string NoticeRetentionFolio,
    DateTime NoticeDateUtc,
    InfonavitDiscountType DiscountType,
    decimal DiscountValue,
    decimal MonthlyHousingInsuranceDeduction,
    decimal AccumulatedBimonthlyRetainedAmount,
    LoanRetentionStatus Status,
    DateTime? SuspensionNoticeDateUtc,
    string? SuspensionNoticeFolio,
    string? Remarks,
    int CompanyId
);

public record CreateInfonavitLoanRetentionRequest(
    string LoanCreditNumber,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeName,
    string Nss,
    string NoticeRetentionFolio,
    DateTime NoticeDateUtc,
    InfonavitDiscountType DiscountType,
    decimal DiscountValue,
    decimal MonthlyHousingInsuranceDeduction,
    string? Remarks,
    int CompanyId
);

public record FonacotRetentionCreditDto(
    int Id,
    string CreditNumber,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeName,
    string Rfc,
    int TotalInstallmentsCount,
    int CurrentInstallmentNumber,
    decimal MonthlyRetentionAmount,
    decimal TotalCreditAmount,
    decimal TotalRetainedSoFar,
    decimal OutstandingBalance,
    LoanRetentionStatus Status,
    string? ConfrontaDiscrepancyNotes,
    int CompanyId
);

public record CreateFonacotRetentionCreditRequest(
    string CreditNumber,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeName,
    string Rfc,
    int TotalInstallmentsCount,
    int CurrentInstallmentNumber,
    decimal MonthlyRetentionAmount,
    decimal TotalCreditAmount,
    string? ConfrontaDiscrepancyNotes,
    int CompanyId
);

public record SocialSecurityTaxReportDto(
    int Id,
    string ReportFolio,
    int FiscalYear,
    int FiscalMonth,
    int? FiscalBimonth,
    string EmployerRegistrationNumber,
    decimal WorkRiskPremiumRate,
    int ActiveWorkersCount,
    decimal TotalBaseContributionSalarySbc,
    decimal TotalEmployerImssQuota,
    decimal TotalWorkerImssQuota,
    decimal TotalRcvQuota,
    decimal TotalInfonavitHousingContribution,
    decimal TotalInfonavitLoanAmortization,
    decimal TotalFonacotRetention,
    decimal TotalIsrWithholdingAmount,
    decimal GrandTotalSettlementAmount,
    string SettlementStatus,
    string? BankPaymentReferenceSipare,
    DateTime? PaymentDateUtc,
    int CompanyId
);

public record GenerateSocialSecurityTaxReportRequest(
    int FiscalYear,
    int FiscalMonth,
    string EmployerRegistrationNumber,
    int CompanyId
);

public record SocialSecurityMetricsSummaryDto(
    int TotalAffiliatedWorkers,
    int PendingIdseMovementsCount,
    int ActiveMedicalDisabilitiesCount,
    decimal TotalMonthlyImssEstimatedQuota,
    int ActiveInfonavitCreditsCount,
    int ActiveFonacotCreditsCount
);
