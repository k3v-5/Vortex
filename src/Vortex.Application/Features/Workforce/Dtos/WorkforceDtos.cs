using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.Workforce.Dtos;

public record WorkforceDashboardKpisDto(
    int TotalActiveEmployees,
    int TotalLongHaulOperators,
    int TotalLocalOperators,
    int TotalAdministrativeAndMechanics,
    int TotalStaffRequisitionsOpen,
    int ExpiringMedicalCertificatesCount,
    int ExpiringDriverLicensesCount,
    decimal TotalMonthlyPayrollEstimate
);

public record EmployeeMasterDto(
    int Id,
    int CompanyId,
    string EmployeeNumber,
    string FirstName,
    string? MiddleName,
    string LastName,
    string? SecondLastName,
    string FullName,
    string? Nickname,
    DateTime DateOfBirth,
    string Rfc,
    string Curp,
    string Gender,
    string BloodType,
    string MaritalStatus,
    int DepartmentId,
    string DepartmentName,
    int PositionId,
    string PositionTitle,
    int? ImmediateSupervisorId,
    string? ImmediateSupervisorName,
    string WorkerType,
    string EmploymentStatus,
    bool IsExternalContractor,
    bool IsExecutive,
    bool IsUnionMember,
    string? UnionName,
    string? DigitalSignatureSha256,
    string? PhotoBlobUrl,
    DateTime CreatedAtUtc,
    string CreatedBy,
    EmployeeAddressDto? Address = null,
    EmployeeEmploymentRecordDto? EmploymentRecord = null,
    EmployeeSocialSecurityDto? SocialSecurity = null,
    List<EmployeeDriverLicenseDto>? DriverLicenses = null,
    List<EmployeeBankAccountDto>? BankAccounts = null
);

public record EmployeeAddressDto(
    int Id,
    int CompanyId,
    int EmployeeId,
    string Street,
    string ExternalNumber,
    string? InternalNumber,
    string Neighborhood,
    string? Locality,
    string Municipality,
    string State,
    string Country,
    string PostalCode,
    double? Latitude,
    double? Longitude,
    string? HomePhone,
    string? MobilePhone,
    string? PersonalEmail,
    string? WorkEmail,
    string? EmergencyContactName,
    string? EmergencyContactPhone,
    string? EmergencyContactRelationship
);

public record EmployeeEmploymentRecordDto(
    int Id,
    int CompanyId,
    int EmployeeId,
    string ContractType,
    DateTime HireDate,
    DateTime? OriginalHireDate,
    DateTime? TerminationDate,
    DateTime? LastRehireDate,
    string? TerminationReason,
    int ProbationDays,
    decimal DailyWage,
    decimal IntegratedDailyWage,
    decimal MonthlyWage,
    string PaymentFrequency,
    string WorkShift,
    string? WorkScheduleNotes,
    string? WorkLocationOrYard,
    string? JobDescription
);

public record EmployeeSocialSecurityDto(
    int Id,
    int CompanyId,
    int EmployeeId,
    string SocialSecurityNumber,
    decimal BaseContributionSalarySbc,
    string? EmployerRegistrationNumber,
    string? ImssClinicNumber,
    string? ImssDelegation,
    string? ImssSubDelegation,
    DateTime? ImssRegistrationDate,
    bool HasInfonavitCredit,
    string? InfonavitCreditNumber,
    string? InfonavitDiscountType,
    decimal InfonavitDiscountFactor,
    string SatTaxRegimeCode,
    string SatContractTypeCode,
    string SatJornadaTypeCode
);

public record EmployeeDriverLicenseDto(
    int Id,
    int CompanyId,
    int EmployeeId,
    string LicenseNumber,
    string LicenseType,
    DateTime IssueDate,
    DateTime ExpirationDate,
    string IssuingAuthority,
    bool EndorsementHazMat,
    bool EndorsementDoubleArticulated,
    string? MedicalCertificateNumber,
    DateTime? MedicalCertificateExpirationDate,
    bool IsSuspended,
    string? SuspensionNotes,
    bool IsExpired,
    bool IsMedicalExpired
);

public record EmployeeBankAccountDto(
    int Id,
    int CompanyId,
    int EmployeeId,
    int BankId,
    string BankName,
    string AccountNumber,
    string ClabeNumber,
    string? DebitCardNumber,
    string? AccountingAccountCode,
    bool IsPrimaryPayrollAccount,
    bool IsActive
);

public record StaffRequisitionDto(
    int Id,
    int CompanyId,
    string RequisitionNumber,
    int DepartmentId,
    string DepartmentName,
    string PositionTitle,
    int VacanciesRequested,
    int VacanciesFilled,
    decimal SalaryRangeMin,
    decimal SalaryRangeMax,
    string Justification,
    string RequiredWorkerType,
    string UrgencyLevel,
    string Status,
    string RequestedBy,
    DateTime RequestDate,
    string? ApprovedBy,
    DateTime? ApprovalDate,
    string? ApprovalTokenHmac,
    string? RejectionReason,
    List<StaffRequisitionCandidateDto>? Candidates = null
);

public record StaffRequisitionCandidateDto(
    int Id,
    int CompanyId,
    int StaffRequisitionId,
    string CandidateName,
    string CandidateRfc,
    string CandidatePhone,
    string? CandidateEmail,
    int YearsOfExperience,
    string Status,
    decimal EvaluationScore,
    string? EvaluationNotes,
    int? CreatedEmployeeId
);

public record ImssConfrontaReportItemDto(
    int EmployeeId,
    string EmployeeNumber,
    string FullName,
    string SocialSecurityNumber,
    decimal SystemSbc,
    decimal ImssSbc,
    decimal SbcVariance,
    string SystemStatus,
    string ImssStatus,
    bool HasDiscrepancy,
    string DiscrepancyNotes
);

public record EmployeeKardexMovementDto(
    int Id,
    int EmployeeId,
    string MovementType, 
    DateTime MovementDate,
    string PreviousValue,
    string NewValue,
    string Reason,
    string AuthorizedBy
);

public record CreateEmployeeMasterRequest(
    int CompanyId,
    string EmployeeNumber,
    string FirstName,
    string? MiddleName,
    string LastName,
    string? SecondLastName,
    string? Nickname,
    DateTime DateOfBirth,
    string Rfc,
    string Curp,
    string Gender,
    string BloodType,
    string MaritalStatus,
    int DepartmentId,
    string DepartmentName,
    int PositionId,
    string PositionTitle,
    int? ImmediateSupervisorId,
    string? ImmediateSupervisorName,
    string WorkerType,
    bool IsExternalContractor,
    bool IsExecutive,
    bool IsUnionMember,
    string? UnionName,

    decimal DailyWage,
    string PaymentFrequency,
    string ContractType,
    DateTime HireDate,
    string? SocialSecurityNumber,
    decimal? BaseContributionSalarySbc,
    string? Street,
    string? ExternalNumber,
    string? PostalCode,
    string? Municipality,
    string? State,
    string? MobilePhone
);

public record UpdateEmployeeAddressRequest(
    int CompanyId,
    int EmployeeId,
    string Street,
    string ExternalNumber,
    string? InternalNumber,
    string Neighborhood,
    string? Locality,
    string Municipality,
    string State,
    string Country,
    string PostalCode,
    double? Latitude,
    double? Longitude,
    string? HomePhone,
    string? MobilePhone,
    string? PersonalEmail,
    string? WorkEmail,
    string? EmergencyContactName,
    string? EmergencyContactPhone,
    string? EmergencyContactRelationship
);

public record UpdateEmployeeEmploymentRecordRequest(
    int CompanyId,
    int EmployeeId,
    string ContractType,
    DateTime HireDate,
    DateTime? OriginalHireDate,
    decimal DailyWage,
    decimal IntegratedDailyWage,
    string PaymentFrequency,
    string WorkShift,
    string? WorkScheduleNotes,
    string? WorkLocationOrYard,
    string? JobDescription
);

public record UpdateEmployeeSocialSecurityRequest(
    int CompanyId,
    int EmployeeId,
    string SocialSecurityNumber,
    decimal BaseContributionSalarySbc,
    string? EmployerRegistrationNumber,
    string? ImssClinicNumber,
    string? ImssDelegation,
    string? ImssSubDelegation,
    DateTime? ImssRegistrationDate,
    bool HasInfonavitCredit,
    string? InfonavitCreditNumber,
    string? InfonavitDiscountType,
    decimal InfonavitDiscountFactor,
    string SatTaxRegimeCode
);

public record RegisterDriverLicenseRequest(
    int CompanyId,
    int EmployeeId,
    string LicenseNumber,
    string LicenseType,
    DateTime IssueDate,
    DateTime ExpirationDate,
    string IssuingAuthority,
    bool EndorsementHazMat,
    bool EndorsementDoubleArticulated,
    string? MedicalCertificateNumber,
    DateTime? MedicalCertificateExpirationDate
);

public record RegisterEmployeeBankAccountRequest(
    int CompanyId,
    int EmployeeId,
    int BankId,
    string BankName,
    string AccountNumber,
    string ClabeNumber,
    string? DebitCardNumber,
    string? AccountingAccountCode,
    bool IsPrimaryPayrollAccount
);

public record CreateStaffRequisitionRequest(
    int CompanyId,
    int DepartmentId,
    string DepartmentName,
    string PositionTitle,
    int VacanciesRequested,
    decimal SalaryRangeMin,
    decimal SalaryRangeMax,
    string Justification,
    string RequiredWorkerType,
    string UrgencyLevel,
    string RequestedBy
);

public record ApproveStaffRequisitionRequest(
    int CompanyId,
    int RequisitionId,
    bool IsApproved,
    string ApproverUser,
    string? RejectionReason
);

public record RegisterCandidateRequest(
    int CompanyId,
    int StaffRequisitionId,
    string CandidateName,
    string CandidateRfc,
    string CandidatePhone,
    string? CandidateEmail,
    int YearsOfExperience,
    string? EvaluationNotes
);

public record HireCandidateRequest(
    int CompanyId,
    int StaffRequisitionId,
    int CandidateId,
    string EmployeeNumber,
    DateTime HireDate,
    decimal DailyWage,
    string HiredByUser
);

public record TerminateEmployeeRequest(
    int CompanyId,
    int EmployeeId,
    string Reason,
    DateTime TerminationDate,
    string AuthorizedBy
);
