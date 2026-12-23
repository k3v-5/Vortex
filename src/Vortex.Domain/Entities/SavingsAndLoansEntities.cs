using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

[Table("OperatorEconomicSupports", Schema = "Payroll")]
public class OperatorEconomicSupport : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }

    [Required]
    [MaxLength(50)]
    public string SupportCode { get; set; } = string.Empty;

    public int WorkerId { get; set; }

    [Required]
    [MaxLength(200)]
    public string WorkerFullName { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string SupportType { get; set; } = "DEFUNCION"; 

    public decimal TotalAmountApproved { get; set; }

    public decimal MonthlyRecoveryAmount { get; set; }

    public decimal RecoveredAmount { get; set; }

    public decimal BalanceDue { get; set; }

    public bool IsNonRefundable { get; set; } = false;

    public DateTime ApprovalDate { get; set; } = DateTime.UtcNow;

    [MaxLength(100)]
    public string ApprovedBy { get; set; } = "SINDICATO";

    [Required]
    [MaxLength(30)]
    public string Status { get; set; } = "ACTIVO"; 

    [MaxLength(500)]
    public string? Justification { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    [MaxLength(100)] public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    [MaxLength(100)] public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    [MaxLength(100)] public string? DeletedBy { get; set; }
}

[Table("SupplierCommercialAgreements", Schema = "Procurement")]
public class SupplierCommercialAgreement : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }

    [Required]
    [MaxLength(50)]
    public string AgreementCode { get; set; } = string.Empty;

    public int SupplierId { get; set; }

    [Required]
    [MaxLength(200)]
    public string SupplierName { get; set; } = string.Empty;

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    [MaxLength(10)]
    public string Currency { get; set; } = "MXN";

    public decimal ExchangeRate { get; set; } = 1.0m;

    public decimal DiscountPercent { get; set; }

    public int CreditDays { get; set; }

    [Required]
    [MaxLength(50)]
    public string Category { get; set; } = "TALLER"; 

    [Required]
    [MaxLength(30)]
    public string Status { get; set; } = "ACTIVO"; 

    [MaxLength(500)]
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    [MaxLength(100)] public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    [MaxLength(100)] public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    [MaxLength(100)] public string? DeletedBy { get; set; }
}

[Table("AgreementVehicleRates", Schema = "Procurement")]
public class AgreementVehicleRate : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }

    public int AgreementId { get; set; }

    [Required]
    [MaxLength(50)]
    public string VehicleCategoryCode { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string VehicleCategoryName { get; set; } = string.Empty;

    public decimal AgreedRate { get; set; }

    public decimal OvertimeRatePerHour { get; set; }

    public decimal ManeuverCost { get; set; }

    [Required]
    [MaxLength(30)]
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    [MaxLength(100)] public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    [MaxLength(100)] public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    [MaxLength(100)] public string? DeletedBy { get; set; }
}

[Table("SavingsLookupItems", Schema = "Payroll")]
public class SavingsLookupItem : Entity<int>
{
    public int CompanyId { get; set; }

    [Required]
    [MaxLength(100)]
    public string LookupType { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;
}
