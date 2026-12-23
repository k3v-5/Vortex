using System;

namespace Vortex.Domain.Entities;

public class ImssAffiliationMovement
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int EmployeeId { get; set; }
    public string EmployeeCode { get; set; } = string.Empty;
    public string EmployeeFullName { get; set; } = string.Empty;
    public string Nss { get; set; } = string.Empty; 
    public string Curp { get; set; } = string.Empty; 
    public string Rfc { get; set; } = string.Empty; 
    public string MovementType { get; set; } = "ALTA"; 
    public DateTime MovementDate { get; set; }
    public decimal DailyIntegratedSalary { get; set; } 
    public decimal BaseSalary { get; set; }
    public string EmployerRegistration { get; set; } = string.Empty; 
    public string? IdseBatchFolio { get; set; }
    public string? SeparationReason { get; set; } 
    public string Status { get; set; } = "PENDIENTE"; 
    public string? AcknowledgmentNumber { get; set; } 
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ImssDisabilityCertificate
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int EmployeeId { get; set; }
    public string EmployeeCode { get; set; } = string.Empty;
    public string EmployeeFullName { get; set; } = string.Empty;
    public string CertificateFolio { get; set; } = string.Empty; 
    public string DisabilityBranch { get; set; } = "ENFERMEDAD_GENERAL"; 
    public string DisabilityType { get; set; } = "INICIAL"; 
    public decimal DisabilityPercentage { get; set; } = 100m;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int DaysSubsidized { get; set; }
    public bool IsSt7Approved { get; set; } 
    public string MedicalUnit { get; set; } = string.Empty; 
    public string? DoctorLicense { get; set; }
    public string Status { get; set; } = "REGISTRADA"; 
    public string? Observations { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class OperatorSalaryCategory
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string CategoryCode { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public string TripType { get; set; } = "SENCILLO"; 
    public decimal BaseDailySalary { get; set; }
    public decimal PerformanceBonusPercentage { get; set; }
    public int MinimumExperienceYears { get; set; }
    public int? AccountingAccountId { get; set; }
    public string? AccountingAccountName { get; set; }
    public bool IsActive { get; set; } = true;
    public string? Observations { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PayrollDeductionConcept
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string DeductionCode { get; set; } = string.Empty;
    public string ConceptName { get; set; } = string.Empty;
    public string DeductionCategory { get; set; } = "EMPRESA"; 
    public string? SatDeductionCode { get; set; } 
    public bool IsRecurring { get; set; } = true;
    public decimal? DefaultPercentage { get; set; }
    public decimal? DefaultAmount { get; set; }
    public bool ApplyToOperatorsOnly { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class GroupDeductionRule
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int DeductionConceptId { get; set; }
    public string DeductionCode { get; set; } = string.Empty;
    public string TargetGroup { get; set; } = "OPERADORES"; 
    public string RuleType { get; set; } = "PORCENTAJE"; 
    public decimal RateValue { get; set; }
    public decimal? MaxCapAmount { get; set; }
    public string Periodicity { get; set; } = "SEMANAL"; 
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class MinimumWageRate
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int EffectiveYear { get; set; }
    public string ZoneType { get; set; } = "GENERAL"; 
    public decimal DailyWage { get; set; }
    public decimal UmaDailyValue { get; set; }
    public decimal UmiDailyValue { get; set; }
    public decimal ImssUpperCapSalary { get; set; } 
    public bool IsActive { get; set; } = true;
    public string? LegalDecreeReference { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class AlimonyPensionOrder
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int EmployeeId { get; set; }
    public string EmployeeCode { get; set; } = string.Empty;
    public string EmployeeFullName { get; set; } = string.Empty;
    public string CourtFileNumber { get; set; } = string.Empty; 
    public string JudicialAuthority { get; set; } = string.Empty; 
    public string BeneficiaryName { get; set; } = string.Empty;
    public string? BeneficiaryRfc { get; set; }
    public string? BeneficiaryBank { get; set; }
    public string? BeneficiaryClabe { get; set; }
    public string PensionCalculationType { get; set; } = "PORCENTAJE_PERCEPCIONES_NETAS"; 
    public decimal PercentageOrAmount { get; set; }
    public bool AppliesToBonuses { get; set; } = true; 
    public DateTime OrderStartDate { get; set; }
    public DateTime? OrderEndDate { get; set; }
    public string Status { get; set; } = "ACTIVA"; 
    public string? Observations { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ImssLookupItem
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
