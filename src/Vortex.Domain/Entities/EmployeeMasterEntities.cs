using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

[Table("EmployeeMasters", Schema = "Workforce")]
public class EmployeeMaster : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string EmployeeNumber { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string? MiddleName { get; set; }
    public string LastName { get; set; } = string.Empty;
    public string? SecondLastName { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? Nickname { get; set; }
    public DateTime DateOfBirth { get; set; }
    public string Rfc { get; set; } = string.Empty;
    public string Curp { get; set; } = string.Empty;
    public string Gender { get; set; } = "M"; 
    public string BloodType { get; set; } = "O+";
    public string MaritalStatus { get; set; } = "SINGLE"; 

    public int DepartmentId { get; set; }
    public string DepartmentName { get; set; } = string.Empty;
    public int PositionId { get; set; }
    public string PositionTitle { get; set; } = string.Empty;
    public int? ImmediateSupervisorId { get; set; }
    public string? ImmediateSupervisorName { get; set; }

    public string WorkerType { get; set; } = "OPERATOR_LONG_HAUL"; 
    public string EmploymentStatus { get; set; } = "ACTIVE"; 
    public bool IsExternalContractor { get; set; }
    public bool IsExecutive { get; set; }
    public bool IsUnionMember { get; set; }
    public string? UnionName { get; set; }

    public string? DigitalSignatureSha256 { get; set; }
    public string? PhotoBlobUrl { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public virtual EmployeeAddress? Address { get; set; }
    public virtual EmployeeEmploymentRecord? EmploymentRecord { get; set; }
    public virtual EmployeeSocialSecurityRecord? SocialSecurity { get; set; }
    public virtual ICollection<EmployeeDriverLicense> DriverLicenses { get; set; } = new List<EmployeeDriverLicense>();
    public virtual ICollection<EmployeeBankAccount> BankAccounts { get; set; } = new List<EmployeeBankAccount>();
}

[Table("EmployeeAddresses", Schema = "Workforce")]
public class EmployeeAddress : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int EmployeeId { get; set; }
    public string Street { get; set; } = string.Empty;
    public string ExternalNumber { get; set; } = string.Empty;
    public string? InternalNumber { get; set; }
    public string Neighborhood { get; set; } = string.Empty;
    public string? Locality { get; set; }
    public string Municipality { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string Country { get; set; } = "MEXICO";
    public string PostalCode { get; set; } = string.Empty;
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }

    public string? HomePhone { get; set; }
    public string? MobilePhone { get; set; }
    public string? PersonalEmail { get; set; }
    public string? WorkEmail { get; set; }
    public string? EmergencyContactName { get; set; }
    public string? EmergencyContactPhone { get; set; }
    public string? EmergencyContactRelationship { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("EmployeeEmploymentRecords", Schema = "Workforce")]
public class EmployeeEmploymentRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int EmployeeId { get; set; }
    public string ContractType { get; set; } = "INDEFINITE"; 
    public DateTime HireDate { get; set; }
    public DateTime? OriginalHireDate { get; set; }
    public DateTime? TerminationDate { get; set; }
    public DateTime? LastRehireDate { get; set; }
    public string? TerminationReason { get; set; }
    public int ProbationDays { get; set; } = 90;

    public decimal DailyWage { get; set; }
    public decimal IntegratedDailyWage { get; set; } 
    public decimal MonthlyWage { get; set; }
    public string PaymentFrequency { get; set; } = "WEEKLY"; 

    public string WorkShift { get; set; } = "ROTATING"; 
    public string? WorkScheduleNotes { get; set; }
    public string? WorkLocationOrYard { get; set; }
    public string? JobDescription { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("EmployeeSocialSecurities", Schema = "Workforce")]
public class EmployeeSocialSecurityRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int EmployeeId { get; set; }
    public string SocialSecurityNumber { get; set; } = string.Empty; 
    public decimal BaseContributionSalarySbc { get; set; } 
    public string? EmployerRegistrationNumber { get; set; } 
    public string? ImssClinicNumber { get; set; } 
    public string? ImssDelegation { get; set; }
    public string? ImssSubDelegation { get; set; }
    public DateTime? ImssRegistrationDate { get; set; }

    public bool HasInfonavitCredit { get; set; }
    public string? InfonavitCreditNumber { get; set; }
    public string? InfonavitDiscountType { get; set; } = "PERCENTAGE"; 
    public decimal InfonavitDiscountFactor { get; set; }

    public string SatTaxRegimeCode { get; set; } = "605"; 
    public string SatContractTypeCode { get; set; } = "01"; 
    public string SatJornadaTypeCode { get; set; } = "01"; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("EmployeeDriverLicenses", Schema = "Workforce")]
public class EmployeeDriverLicense : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int EmployeeId { get; set; }
    public string LicenseNumber { get; set; } = string.Empty;
    public string LicenseType { get; set; } = "FEDERAL_B"; 
    public DateTime IssueDate { get; set; }
    public DateTime ExpirationDate { get; set; }
    public string IssuingAuthority { get; set; } = "SICT"; 

    public bool EndorsementHazMat { get; set; } 
    public bool EndorsementDoubleArticulated { get; set; } 
    public string? MedicalCertificateNumber { get; set; }
    public DateTime? MedicalCertificateExpirationDate { get; set; }
    public bool IsSuspended { get; set; }
    public string? SuspensionNotes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("EmployeeBankAccounts", Schema = "Workforce")]
public class EmployeeBankAccount : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int EmployeeId { get; set; }
    public int BankId { get; set; }
    public string BankName { get; set; } = "BBVA";
    public string AccountNumber { get; set; } = string.Empty;
    public string ClabeNumber { get; set; } = string.Empty; 
    public string? DebitCardNumber { get; set; } 
    public string? AccountingAccountCode { get; set; } = "2105-001-001";
    public bool IsPrimaryPayrollAccount { get; set; } = true;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("StaffRequisitions", Schema = "Workforce")]
public class StaffRequisition : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string RequisitionNumber { get; set; } = string.Empty; 
    public int DepartmentId { get; set; }
    public string DepartmentName { get; set; } = string.Empty;
    public string PositionTitle { get; set; } = string.Empty;
    public int VacanciesRequested { get; set; } = 1;
    public int VacanciesFilled { get; set; }
    public decimal SalaryRangeMin { get; set; }
    public decimal SalaryRangeMax { get; set; }
    public string Justification { get; set; } = string.Empty;
    public string RequiredWorkerType { get; set; } = "OPERATOR_LONG_HAUL";
    public string UrgencyLevel { get; set; } = "NORMAL"; 
    public string Status { get; set; } = "REQUESTED"; 

    public string RequestedBy { get; set; } = "SUPERVISOR";
    public DateTime RequestDate { get; set; } = DateTime.UtcNow;
    public string? ApprovedBy { get; set; }
    public DateTime? ApprovalDate { get; set; }
    public string? ApprovalTokenHmac { get; set; }
    public string? RejectionReason { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public virtual ICollection<StaffRequisitionCandidate> Candidates { get; set; } = new List<StaffRequisitionCandidate>();
}

[Table("StaffRequisitionCandidates", Schema = "Workforce")]
public class StaffRequisitionCandidate : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int StaffRequisitionId { get; set; }
    public string CandidateName { get; set; } = string.Empty;
    public string CandidateRfc { get; set; } = string.Empty;
    public string CandidatePhone { get; set; } = string.Empty;
    public string? CandidateEmail { get; set; }
    public int YearsOfExperience { get; set; }
    public string Status { get; set; } = "REGISTERED"; 
    public decimal EvaluationScore { get; set; } 
    public string? EvaluationNotes { get; set; }
    public int? CreatedEmployeeId { get; set; } 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
