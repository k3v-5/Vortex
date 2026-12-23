using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class EmployeeTerminationCause : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string LegalBasisLft { get; set; } = string.Empty; 
    public bool IsVoluntaryResignation { get; set; }
    public bool RequiresSeveranceIndemnity { get; set; } 
    public bool RequiresSeniorityPremium { get; set; } 
    public bool IsActive { get; set; } = true;
    public string Status { get; set; } = "Active";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class EmployeeTerminationRequest : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public int EmployeeId { get; set; }
    public string EmployeeCode { get; set; } = string.Empty;
    public string EmployeeFullName { get; set; } = string.Empty;
    public string DepartmentName { get; set; } = string.Empty;
    public string PositionTitle { get; set; } = string.Empty;
    public DateTime HireDate { get; set; }
    public DateTime TerminationDate { get; set; }
    public int TerminationCauseId { get; set; }
    public string TerminationCauseName { get; set; } = string.Empty;
    public string ResignationLetterProof { get; set; } = string.Empty; 
    public bool AssetsReturned { get; set; } 
    public string AssetsChecklistNotes { get; set; } = string.Empty;
    public string SupervisorApprovalStatus { get; set; } = "Approved"; 
    public string? SupervisorApprovedBy { get; set; }
    public DateTime? SupervisorApprovedAtUtc { get; set; }
    public string HrApprovalStatus { get; set; } = "Approved";
    public string? HrApprovedBy { get; set; }
    public DateTime? HrApprovedAtUtc { get; set; }
    public string Status { get; set; } = "PendingSettlement"; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PayrollEmployeeSeveranceSettlement : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public int EmployeeId { get; set; }
    public string EmployeeCode { get; set; } = string.Empty;
    public string EmployeeFullName { get; set; } = string.Empty;
    public string DepartmentName { get; set; } = string.Empty;
    public string PositionTitle { get; set; } = string.Empty;
    public DateTime HireDate { get; set; }
    public DateTime TerminationDate { get; set; }
    public decimal YearsOfService { get; set; }
    public decimal DailySalary { get; set; }
    public decimal IntegratedDailySalary { get; set; } 
    public decimal MonthlySalary { get; set; }
    public int TerminationCauseId { get; set; }
    public string TerminationCauseName { get; set; } = string.Empty;
    public bool IsFullSeveranceIndemnity { get; set; } 

    public decimal WorkedDaysInPeriod { get; set; }
    public decimal PendingSalaryAmount { get; set; }
    public decimal ProportionalAguinaldoDays { get; set; }
    public decimal ProportionalAguinaldoAmount { get; set; }
    public decimal ProportionalVacationDays { get; set; }
    public decimal ProportionalVacationAmount { get; set; }
    public decimal ProportionalVacationPremiumAmount { get; set; }

    public decimal ConstitutionalIndemnityAmount { get; set; } 
    public decimal TwentyDaysPerYearAmount { get; set; } 
    public decimal SeniorityPremiumAmount { get; set; } 
    public decimal OtherCompensationsAmount { get; set; }

    public decimal TotalGrossPerceptions { get; set; }
    public decimal ExemptPerceptions { get; set; } 
    public decimal TaxablePerceptions { get; set; }

    public decimal IsrOrdinaryRetained { get; set; } 
    public decimal IsrSeveranceRetained { get; set; } 
    public decimal ImssEmployeeDeduction { get; set; }
    public decimal InfonavitPendingDeduction { get; set; }
    public decimal ScheduledLoansDeduction { get; set; }
    public decimal OtherDeductionsAmount { get; set; }
    public decimal TotalDeductions { get; set; }

    public decimal NetFiscalPayable { get; set; }
    public decimal NetNonFiscalPayable { get; set; }
    public decimal TotalNetPayable { get; set; }

    public bool IsStampedCfdi { get; set; }
    public string? FiscalUuid { get; set; }
    public DateTime? StampedAtUtc { get; set; }
    public string? PacProvider { get; set; }
    public string? CfdiXmlUrl { get; set; }

    public string? HmacAuthorizationToken { get; set; }
    public string? AuthorizedBy { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }
    public string? LaborConciliationRatificationFolio { get; set; } 
    public string SettlementStatus { get; set; } = "Calculated"; 

    public ICollection<SeveranceSettlementConceptItem> ConceptItems { get; set; } = new List<SeveranceSettlementConceptItem>();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class SeveranceSettlementConceptItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int SeveranceSettlementId { get; set; }
    public string ConceptCode { get; set; } = string.Empty;
    public string ConceptName { get; set; } = string.Empty;
    public string SatConceptCode { get; set; } = string.Empty;
    public string ConceptType { get; set; } = "Perception"; 
    public decimal UnitsOrDays { get; set; }
    public decimal Amount { get; set; }
    public decimal TaxableAmount { get; set; }
    public decimal ExemptAmount { get; set; }
    public bool IsFiscal { get; set; } = true;
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class SeveranceTreasuryDisbursement : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string DisbursementFolio { get; set; } = string.Empty;
    public int SeveranceSettlementId { get; set; }
    public string SettlementFolio { get; set; } = string.Empty;
    public int EmployeeId { get; set; }
    public string EmployeeFullName { get; set; } = string.Empty;
    public decimal AmountDisbursed { get; set; }
    public string DisbursementType { get; set; } = "Fiscal"; 
    public string PaymentMethod { get; set; } = "SPEI"; 
    public string BankAccountSource { get; set; } = string.Empty;
    public string EmployeeDestinationClabe { get; set; } = string.Empty;
    public string SpeiTrackingKey { get; set; } = string.Empty;
    public DateTime DisbursementDate { get; set; } = DateTime.UtcNow;
    public string DisbursedBy { get; set; } = "Tesoreria";
    public string Status { get; set; } = "Disbursed"; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class SeveranceEmployerObligationItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int SeveranceSettlementId { get; set; }
    public string SettlementFolio { get; set; } = string.Empty;
    public int EmployeeId { get; set; }
    public string EmployeeFullName { get; set; } = string.Empty;
    public string ObligationCode { get; set; } = string.Empty;
    public string ObligationName { get; set; } = string.Empty; 
    public decimal BaseAmount { get; set; }
    public decimal ContributionPercentage { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = "Provisioned";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class SeveranceAuditLog : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Action { get; set; } = string.Empty; 
    public string Folio { get; set; } = string.Empty;
    public int? EmployeeId { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal? TotalAmount { get; set; }
    public string PerformedBy { get; set; } = string.Empty;
    public string SecurityHash { get; set; } = string.Empty; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
