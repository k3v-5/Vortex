using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public enum LoanDeductionFrequency
{
    Semanal = 1,
    Quincenal = 2,
    Mensual = 3
}

public enum PersonalLoanStatus
{
    Solicitado = 1,
    AprobadoJefe = 2,
    AutorizadoFinanzas = 3,
    ActivoEnCobro = 4,
    Liquidado = 5,
    Rechazado = 6,
    Cancelado = 7
}

public enum InstallmentStatus
{
    Pendiente = 1,
    Pagado = 2,
    Vencido = 3,
    Condonado = 4
}

public enum SalaryAdvanceStatus
{
    Solicitado = 1,
    Autorizado = 2,
    DescontadoEnNomina = 3,
    Rechazado = 4,
    Cancelado = 5
}

public class LoanAgreementType : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Code { get; set; } = string.Empty; 
    public string ConceptName { get; set; } = string.Empty; 
    public string? Description { get; set; }
    public decimal MaxAmount { get; set; } = 30000.00m;
    public int MaxInstallments { get; set; } = 24; 
    public decimal DefaultAnnualInterestRatePercentage { get; set; } = 0.0m; 
    public LoanDeductionFrequency DeductionFrequency { get; set; } = LoanDeductionFrequency.Quincenal;
    public bool RequiresGuarantor { get; set; } 
    public bool IsFiscalDeductible { get; set; } = true;
    public string? AccountingExpenseAccountId { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class EmployeePersonalLoan : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty; 
    public int EmployeeId { get; set; }
    public string EmployeeFullName { get; set; } = string.Empty;
    public string EmployeeRfc { get; set; } = string.Empty;
    public string EmployeePosition { get; set; } = "OPERADOR";
    public decimal EmployeeDailySalary { get; set; }

    public int LoanAgreementTypeId { get; set; }
    public string LoanAgreementTypeName { get; set; } = string.Empty;

    public DateTime RequestDateUtc { get; set; } = DateTime.UtcNow;
    public DateTime StartDateUtc { get; set; } = DateTime.UtcNow;
    public decimal PrincipalAmount { get; set; } 
    public decimal AnnualInterestRatePercentage { get; set; } 
    public decimal TotalInterestAmount { get; set; } 
    public decimal TotalAmountPayable { get; set; } 
    public int TotalInstallments { get; set; } 
    public decimal InstallmentAmount { get; set; } 
    public LoanDeductionFrequency DeductionFrequency { get; set; } = LoanDeductionFrequency.Quincenal;

    public decimal TotalAmountRepaid { get; set; } 
    public decimal OutstandingBalance { get; set; } 

    public PersonalLoanStatus Status { get; set; } = PersonalLoanStatus.Solicitado;
    public string? PurposeNotes { get; set; } 

    public string PromissoryNoteNumber { get; set; } = string.Empty; 
    public string? PromissoryNoteSignedHash { get; set; } 

    public string? SupervisorApprovalUserId { get; set; }
    public DateTime? SupervisorApprovalDateUtc { get; set; }
    public string? FinanceApprovalUserId { get; set; }
    public DateTime? FinanceApprovalDateUtc { get; set; }
    public string? RejectionReason { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PersonalLoanInstallment : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int EmployeePersonalLoanId { get; set; }
    public int InstallmentNumber { get; set; } 
    public DateTime DueDateUtc { get; set; } 
    public decimal PrincipalAmount { get; set; } 
    public decimal InterestAmount { get; set; } 
    public decimal TotalInstallmentAmount { get; set; } 
    public decimal AmountPaid { get; set; } 
    public decimal RemainingBalance { get; set; } 
    public DateTime? PaymentDateUtc { get; set; }
    public string? PayrollFolio { get; set; } 
    public InstallmentStatus Status { get; set; } = InstallmentStatus.Pendiente;
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class EmployeeSalaryAdvance : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty; 
    public int EmployeeId { get; set; }
    public string EmployeeFullName { get; set; } = string.Empty;
    public string EmployeePosition { get; set; } = "OPERADOR";
    public DateTime AdvanceDateUtc { get; set; } = DateTime.UtcNow;
    public decimal AdvanceAmount { get; set; }
    public string AdvanceType { get; set; } = "EmergenciaPersonal"; 
    public string Reason { get; set; } = string.Empty;
    public DateTime ScheduledDeductionPayrollDateUtc { get; set; } 
    public SalaryAdvanceStatus Status { get; set; } = SalaryAdvanceStatus.Solicitado;
    public string? AuthorizedBy { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }
    public string? PayrollDeductionFolio { get; set; }
    public string? DigitalSignatureHash { get; set; } 
    public string? RejectionReason { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PersonalLoanSettlement : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty; 
    public int EmployeePersonalLoanId { get; set; }
    public int EmployeeId { get; set; }
    public string EmployeeFullName { get; set; } = string.Empty;
    public DateTime SettlementDateUtc { get; set; } = DateTime.UtcNow;

    public decimal OriginalPrincipal { get; set; }
    public decimal TotalInterests { get; set; }
    public decimal TotalRepaidPrior { get; set; }
    public decimal RemainingBalanceAtSettlement { get; set; }
    public decimal DiscountOrForgivenAmount { get; set; } 
    public decimal FinalAmountPaid { get; set; } 
    public string PaymentMethod { get; set; } = "DescuentoFiniquito"; 
    public string? BankReference { get; set; }
    public string? SettlementNotes { get; set; }
    public string? ReceiptSignedHash { get; set; } 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
