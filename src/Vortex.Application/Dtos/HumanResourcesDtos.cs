using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record EmployeeVacationBalanceResponseDto(
    int Id,
    int CompanyId,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeFullName,
    string JobPosition,
    string Department,
    DateTime HireDateUtc,
    int SeniorityYears,
    int EntitledVacationDays,
    int DaysEnjoyed,
    int DaysPendingEnjoyment,
    decimal DailyBaseSalary,
    decimal VacationBonusPercentage,
    decimal VacationBonusAmount,
    bool IsActive,
    string Notes,
    DateTime CreatedAtUtc
);

public record CreateEmployeeVacationBalanceDto(
    int CompanyId,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeFullName,
    string JobPosition,
    string Department,
    DateTime HireDateUtc,
    decimal DailyBaseSalary,
    string? Notes
);

public record EmployeeVacationRequestResponseDto(
    int Id,
    int CompanyId,
    int VacationBalanceId,
    int EmployeeId,
    string EmployeeFullName,
    string RequestFolio,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    DateTime ReturnToWorkDateUtc,
    int DaysRequested,
    decimal VacationSalaryAmount,
    decimal VacationBonusCalculated,
    int? SubstituteEmployeeId,
    string SubstituteEmployeeName,
    string Status,
    string? ApprovedByManager,
    DateTime? ApprovedByManagerAtUtc,
    string? AuthorizedByHR,
    DateTime? AuthorizedByHRAtUtc,
    string Notes,
    DateTime CreatedAtUtc
);

public record SubmitVacationRequestDto(
    int CompanyId,
    int VacationBalanceId,
    int EmployeeId,
    string EmployeeFullName,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    DateTime ReturnToWorkDateUtc,
    int DaysRequested,
    int? SubstituteEmployeeId,
    string? SubstituteEmployeeName,
    string? Notes
);

public record ApproveVacationRequestDto(
    int RequestId,
    string ApproverName,
    string ApproverRole, 
    string Action, 
    string? Notes
);

public record EmployeeLaborIncidentResponseDto(
    int Id,
    int CompanyId,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeFullName,
    string IncidentFolio,
    string IncidentType,
    DateTime IncidentDateUtc,
    int TotalDays,
    decimal TotalHours,
    string ReasonOrCause,
    string SatAbsenceCode,
    string ImssAbsenceCode,
    decimal DeductionOrBonusAmount,
    string Status,
    string? AuthorizedBy,
    DateTime? AuthorizedAtUtc,
    int? PayrollPeriodId,
    string Notes,
    DateTime CreatedAtUtc
);

public record RegisterLaborIncidentDto(
    int CompanyId,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeFullName,
    string IncidentType,
    DateTime IncidentDateUtc,
    int TotalDays,
    decimal TotalHours,
    string ReasonOrCause,
    string? SatAbsenceCode,
    string? ImssAbsenceCode,
    decimal DeductionOrBonusAmount,
    int? PayrollPeriodId,
    string? Notes
);

public record AuthorizeLaborIncidentDto(
    int IncidentId,
    string AuthorizedBy,
    string Action, 
    string? Notes
);

public record EmployeeMedicalDisabilityResponseDto(
    int Id,
    int CompanyId,
    int EmployeeId,
    string EmployeeFullName,
    string NssNumber,
    string ImssCertificateFolio,
    string DisabilityType,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    int DaysAuthorized,
    decimal SubsidizedPercentage,
    string MedicalDiagnostic,
    string ClinicOrHospital,
    string Status,
    bool IsExtendedCertificate,
    string? ValidatedByHR,
    DateTime? ValidatedAtUtc,
    string Notes,
    DateTime CreatedAtUtc
);

public record RegisterMedicalDisabilityDto(
    int CompanyId,
    int EmployeeId,
    string EmployeeFullName,
    string NssNumber,
    string ImssCertificateFolio,
    string DisabilityType,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    int DaysAuthorized,
    decimal SubsidizedPercentage,
    string MedicalDiagnostic,
    string ClinicOrHospital,
    bool IsExtendedCertificate,
    string? Notes
);

public record ValidateMedicalDisabilityDto(
    int DisabilityId,
    string ValidatedByHR,
    string Action, 
    string? Notes
);

public record AnnualBonusResponseDto(
    int Id,
    int CompanyId,
    int FiscalYear,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeFullName,
    DateTime HireDateUtc,
    int DaysWorkedInYear,
    decimal DailyBaseSalary,
    int EntitledBonusDays,
    decimal GrossBonusAmount,
    decimal ExemptBonusAmount,
    decimal TaxableBonusAmount,
    decimal IsrWithholdingAmount,
    decimal NetBonusAmountToPay,
    string Status,
    string? BankDisbursementReference,
    DateTime? DisbursedAtUtc,
    string Notes,
    DateTime CreatedAtUtc
);

public record CalculateAnnualBonusDto(
    int CompanyId,
    int FiscalYear,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeFullName,
    DateTime HireDateUtc,
    int DaysWorkedInYear,
    decimal DailyBaseSalary,
    decimal UmaDailyValue,
    string? Notes
);

public record DisburseAnnualBonusDto(
    int BonusId,
    string BankDisbursementReference,
    string? Notes
);

public record ProfitSharingDistributionResponseDto(
    int Id,
    int CompanyId,
    int FiscalYear,
    int EmployeeId,
    string EmployeeFullName,
    int DaysWorkedInYear,
    decimal AnnualWagesEarned,
    decimal AmountByDaysWorked,
    decimal AmountByWagesEarned,
    decimal TotalPtuGrossAmount,
    decimal PtuCappedAmount,
    decimal ExemptPtuAmount,
    decimal TaxablePtuAmount,
    decimal IsrWithholdingAmount,
    decimal NetPtuAmountToPay,
    string Status,
    string? BankDisbursementReference,
    DateTime? DisbursedAtUtc,
    string Notes,
    DateTime CreatedAtUtc
);

public record CalculateProfitSharingDto(
    int CompanyId,
    int FiscalYear,
    int EmployeeId,
    string EmployeeFullName,
    int DaysWorkedInYear,
    decimal AnnualWagesEarned,
    decimal TotalDistributablePool,
    decimal TotalCompanyDaysWorked,
    decimal TotalCompanyWagesEarned,
    decimal UmaDailyValue,
    string? Notes
);

public record DisburseProfitSharingDto(
    int PtuId,
    string BankDisbursementReference,
    string? Notes
);

public record HumanResourcesDashboardSummaryDto(
    int TotalEmployeesWithVacationBalance,
    int TotalPendingVacationRequests,
    int TotalEmployeesCurrentlyOnVacation,
    int TotalIncidentsReportedThisMonth,
    int TotalUnjustifiedAbsencesThisMonth,
    int TotalActiveMedicalDisabilities,
    decimal TotalAnnualBonusPayable,
    decimal TotalProfitSharingPayable,
    decimal StaffOperationalAvailabilityPercentage
);

public record VacationRequestFilterDto(
    int? CompanyId,
    int? EmployeeId,
    string? Status,
    string? SearchTerm,
    int? Page,
    int? PageSize
);

public record LaborIncidentFilterDto(
    int? CompanyId,
    int? EmployeeId,
    string? IncidentType,
    string? Status,
    string? SearchTerm,
    DateTime? StartDate,
    DateTime? EndDate,
    int? Page,
    int? PageSize
);
