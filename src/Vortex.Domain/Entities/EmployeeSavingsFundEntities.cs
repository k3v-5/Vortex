using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class SavingsFundCycle : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string CycleCode { get; set; } = string.Empty; 
    public string CycleName { get; set; } = string.Empty; 
    public DateTime StartDateUtc { get; set; }
    public DateTime EndDateUtc { get; set; }
    public DateTime SettlementDateUtc { get; set; } 
    public decimal MaxMonthlySavingsAmount { get; set; }
    public decimal AnnualLoanInterestRatePercentage { get; set; } = 12.0m;
    public string Status { get; set; } = "ACTIVO"; 
    public string? PresidentUserId { get; set; }
    public string? TreasurerUserId { get; set; }
    public string? CommissionerUserId { get; set; }
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class EmployeeSavingsAccount : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string AccountNumber { get; set; } = string.Empty; 
    public int EmployeeId { get; set; }
    public string EmployeeFullName { get; set; } = string.Empty;
    public string EmployeeRfc { get; set; } = string.Empty;
    public string EmployeePosition { get; set; } = "OPERADOR"; 
    public int SavingsCycleId { get; set; }
    public DateTime EnrollmentDateUtc { get; set; } = DateTime.UtcNow;

    public string SavingsDeductionType { get; set; } = "MONTO_FIJO"; 
    public decimal ScheduledDeductionAmount { get; set; } 
    public decimal TotalAccumulatedSavings { get; set; } 
    public decimal TotalAccumulatedInterest { get; set; } 
    public decimal TotalLoansBorrowed { get; set; } 
    public decimal CurrentOutstandingLoanBalance { get; set; } 

    public string Status { get; set; } = "ACTIVO"; 
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class SavingsBeneficiary : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int SavingsAccountId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Relationship { get; set; } = "CONYUGE"; 
    public int Age { get; set; }
    public decimal AllocationPercentage { get; set; } 
    public string? ContactPhone { get; set; }
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class SavingsContribution : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string ContributionFolio { get; set; } = string.Empty; 
    public int SavingsAccountId { get; set; }
    public int EmployeeId { get; set; }
    public string ContributionType { get; set; } = "ORDINARIA_NOMINA"; 
    public decimal ContributionAmount { get; set; }
    public DateTime ContributionDateUtc { get; set; } = DateTime.UtcNow;
    public string PaymentModule { get; set; } = "NOMINA"; 
    public string? PayrollReceiptFolio { get; set; }
    public string? SettlementFolio { get; set; }
    public string Status { get; set; } = "REGISTRADA"; 
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class SavingsLoan : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string LoanFolio { get; set; } = string.Empty; 
    public int SavingsAccountId { get; set; }
    public int EmployeeId { get; set; }
    public string EmployeeFullName { get; set; } = string.Empty;

    public decimal PrincipalAmount { get; set; } 
    public decimal InterestRatePercentage { get; set; } 
    public decimal TotalInterestAmount { get; set; } 
    public decimal TotalAmountPayable { get; set; } 
    public int TermInstallmentsCount { get; set; } 
    public decimal InstallmentAmount { get; set; } 
    public string DeductionPeriodicity { get; set; } = "QUINCENAL"; 
    public string LoanType { get; set; } = "ORDINARIO"; 
    public DateTime LoanDateUtc { get; set; } = DateTime.UtcNow;
    public DateTime MaturityDateUtc { get; set; }

    public string? PresidentApprovalUserId { get; set; }
    public DateTime? PresidentApprovalDateUtc { get; set; }
    public string? TreasurerApprovalUserId { get; set; }
    public DateTime? TreasurerApprovalDateUtc { get; set; }
    public string? CommissionerApprovalUserId { get; set; }
    public DateTime? CommissionerApprovalDateUtc { get; set; }

    public decimal TotalAmountPaid { get; set; } 
    public decimal OutstandingBalance => TotalAmountPayable - TotalAmountPaid;
    public string Status { get; set; } = "SOLICITADO"; 
    public string? RejectionReason { get; set; }
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class SavingsLoanPayment : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string PaymentFolio { get; set; } = string.Empty; 
    public int SavingsLoanId { get; set; }
    public decimal PrincipalAmount { get; set; }
    public decimal InterestAmount { get; set; }
    public decimal TotalPaymentAmount { get; set; }
    public DateTime PaymentDateUtc { get; set; } = DateTime.UtcNow;
    public string PaymentSource { get; set; } = "DESCUENTO_NOMINA"; 
    public string? BankDepositReference { get; set; }
    public string? PayrollFolio { get; set; }
    public string? SettlementFolio { get; set; }
    public decimal BalanceAfterPayment { get; set; }
    public string Status { get; set; } = "APLICADO"; 
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
