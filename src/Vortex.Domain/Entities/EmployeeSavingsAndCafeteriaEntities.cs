using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class CafeteriaMenuItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string ItemCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = "COMIDA"; 
    public decimal BasePrice { get; set; }
    public decimal EmployerSubsidyPercentage { get; set; }
    public decimal EmployeePrice { get; set; }
    public int DisplayOrder { get; set; }
    public int? PhotoId { get; set; }
    public bool IsAvailable { get; set; } = true;
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CafeteriaMealTicket : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string TicketFolio { get; set; } = string.Empty; 
    public string TicketToken { get; set; } = string.Empty; 
    public string QrSecurityToken { get; set; } = string.Empty;

    public int? EmployeeId { get; set; }
    public string? EmployeeFullName { get; set; }
    public string? EmployeePosition { get; set; }
    public bool IsExternalGuest { get; set; }
    public string? ExternalGuestName { get; set; }
    public string? ExternalAuthorizedBy { get; set; }

    public int? MenuItemId { get; set; }
    public string MenuItemName { get; set; } = string.Empty;
    public int Quantity { get; set; } = 1;
    public decimal UnitPrice { get; set; }
    public decimal TotalCost { get; set; }
    public decimal CompanySubsidyAmount { get; set; }
    public decimal EmployeePayrollDeductionAmount { get; set; }
    public bool MeetsImssExemptionRule { get; set; } 

    public string Status { get; set; } = "EMITIDO"; 
    public DateTime IssueDateUtc { get; set; } = DateTime.UtcNow;
    public DateTime? ConsumedDateUtc { get; set; }
    public string? ConsumedConfirmedBy { get; set; }
    public string? DiningHallLocation { get; set; }
    public int? PayrollDeductionSettlementId { get; set; }
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class AnnualSocialSecurityOperatorDeduction : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int FiscalYear { get; set; }
    public int EmployeeId { get; set; }
    public string EmployeeNumber { get; set; } = string.Empty;
    public string EmployeeFullName { get; set; } = string.Empty;
    public string SocialSecurityNumber { get; set; } = string.Empty; 
    public string JobPosition { get; set; } = "OPERADOR";

    public decimal DailyBaseWage { get; set; }
    public decimal DailyIntegratedWageSbc { get; set; }
    public decimal TotalDaysWorked { get; set; }
    public decimal AnnualGrossWage { get; set; }

    public decimal TotalImssWorkerDeduction { get; set; }

    public decimal TotalImssEmployerQuota { get; set; }

    public decimal TotalInfonavitRetention { get; set; }

    public decimal TotalInfonavitEmployerContribution { get; set; }

    public decimal TotalRetirementSavingsSar { get; set; }

    public decimal TotalSavingsDeductionsWorker { get; set; }
    public decimal TotalSavingsContributionsEmployer { get; set; }
    public decimal TotalCafeteriaDeductionsWorker { get; set; }
    public decimal TotalCafeteriaSubsidiesEmployer { get; set; }
    public decimal TotalNetPrevisionSocialBenefit { get; set; }

    public string ConciliationStatus { get; set; } = "CONCILIADO"; 
    public string? AuditNotes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class SavingsFinancialRunDetail : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string RunFolio { get; set; } = string.Empty;
    public int SavingsPeriodId { get; set; }
    public string CycleCode { get; set; } = string.Empty;
    public int SavingsAccountId { get; set; }
    public int EmployeeId { get; set; }
    public string EmployeeFullName { get; set; } = string.Empty;

    public decimal InitialSavingsBalance { get; set; }
    public decimal ScheduledMonthlyContribution { get; set; }
    public decimal EmployerMatchContribution { get; set; }
    public decimal AccumulatedYieldEarned { get; set; }
    public decimal LoanPrincipalBalance { get; set; }
    public decimal LoanInterestPaid { get; set; }
    public decimal ProjectedFinalEquity { get; set; }
    public decimal AnnualizedYieldPercentage { get; set; }

    public DateTime ProjectionDateUtc { get; set; } = DateTime.UtcNow;
    public string CalculationEngineVersion { get; set; } = "v1.0-ACTUARIAL";
    public string Status { get; set; } = "PROYECTADO"; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class SavingsAndCafeteriaAuditLog : Entity<int>
{
    public int CompanyId { get; set; }
    public string ModuleName { get; set; } = "EMPLOYEE_SAVINGS_AND_CAFETERIA";
    public string EntityType { get; set; } = string.Empty;
    public int EntityId { get; set; }
    public string Action { get; set; } = string.Empty;
    public string? PreviousStateJson { get; set; }
    public string? NewStateJson { get; set; }
    public string PerformedBy { get; set; } = "SYSTEM";
    public DateTime PerformedAtUtc { get; set; } = DateTime.UtcNow;
    public string HmacSignature { get; set; } = string.Empty;
    public string? IpAddress { get; set; }
}
