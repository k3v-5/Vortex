using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

[Table("CostCenters", Schema = "CostAccountingAndBudget")]
public class CostCenter : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }

    [Required]
    [MaxLength(50)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(250)]
    public string Description { get; set; } = string.Empty;

    public int? BusinessUnitId { get; set; }

    [MaxLength(100)]
    public string BusinessUnitName { get; set; } = string.Empty;

    [MaxLength(200)]
    public string Address { get; set; } = string.Empty;

    [MaxLength(50)]
    public string CostType { get; set; } = "Operativo"; 

    [Required]
    [MaxLength(30)]
    public string Status { get; set; } = "Activo"; 

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    [MaxLength(100)]
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    [MaxLength(100)]
    public string? DeletedBy { get; set; }
}

[Table("AnnualBudgets", Schema = "CostAccountingAndBudget")]
public class AnnualBudget : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }

    public int FiscalYear { get; set; }

    public int AccountId { get; set; }

    [Required]
    [MaxLength(50)]
    public string AccountCode { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    public string AccountDescription { get; set; } = string.Empty;

    public int? CostCenterId { get; set; }

    [MaxLength(100)]
    public string CostCenterCode { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    public decimal January { get; set; } = 0.00m;

    [Column(TypeName = "decimal(18,2)")]
    public decimal February { get; set; } = 0.00m;

    [Column(TypeName = "decimal(18,2)")]
    public decimal March { get; set; } = 0.00m;

    [Column(TypeName = "decimal(18,2)")]
    public decimal April { get; set; } = 0.00m;

    [Column(TypeName = "decimal(18,2)")]
    public decimal May { get; set; } = 0.00m;

    [Column(TypeName = "decimal(18,2)")]
    public decimal June { get; set; } = 0.00m;

    [Column(TypeName = "decimal(18,2)")]
    public decimal July { get; set; } = 0.00m;

    [Column(TypeName = "decimal(18,2)")]
    public decimal August { get; set; } = 0.00m;

    [Column(TypeName = "decimal(18,2)")]
    public decimal September { get; set; } = 0.00m;

    [Column(TypeName = "decimal(18,2)")]
    public decimal October { get; set; } = 0.00m;

    [Column(TypeName = "decimal(18,2)")]
    public decimal November { get; set; } = 0.00m;

    [Column(TypeName = "decimal(18,2)")]
    public decimal December { get; set; } = 0.00m;

    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalAnnualBudget { get; set; } = 0.00m;

    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalExecutedAmount { get; set; } = 0.00m;

    [Required]
    [MaxLength(30)]
    public string Status { get; set; } = "Borrador"; 

    [MaxLength(300)]
    public string Observations { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    [MaxLength(100)]
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    [MaxLength(100)]
    public string? DeletedBy { get; set; }
}

[Table("BudgetOperationalGoals", Schema = "CostAccountingAndBudget")]
public class BudgetOperationalGoal : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }

    public int FiscalYear { get; set; }

    public int ConceptId { get; set; }

    [Required]
    [MaxLength(50)]
    public string ConceptCode { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    public string ConceptName { get; set; } = string.Empty;

    [MaxLength(50)]
    public string UnitOfMeasure { get; set; } = "MXN"; 

    [MaxLength(50)]
    public string TargetCategory { get; set; } = "Financiero"; 

    [Column(TypeName = "decimal(18,2)")]
    public decimal JanuaryTarget { get; set; } = 0.00m;

    [Column(TypeName = "decimal(18,2)")]
    public decimal FebruaryTarget { get; set; } = 0.00m;

    [Column(TypeName = "decimal(18,2)")]
    public decimal MarchTarget { get; set; } = 0.00m;

    [Column(TypeName = "decimal(18,2)")]
    public decimal AprilTarget { get; set; } = 0.00m;

    [Column(TypeName = "decimal(18,2)")]
    public decimal MayTarget { get; set; } = 0.00m;

    [Column(TypeName = "decimal(18,2)")]
    public decimal JuneTarget { get; set; } = 0.00m;

    [Column(TypeName = "decimal(18,2)")]
    public decimal JulyTarget { get; set; } = 0.00m;

    [Column(TypeName = "decimal(18,2)")]
    public decimal AugustTarget { get; set; } = 0.00m;

    [Column(TypeName = "decimal(18,2)")]
    public decimal SeptemberTarget { get; set; } = 0.00m;

    [Column(TypeName = "decimal(18,2)")]
    public decimal OctoberTarget { get; set; } = 0.00m;

    [Column(TypeName = "decimal(18,2)")]
    public decimal NovemberTarget { get; set; } = 0.00m;

    [Column(TypeName = "decimal(18,2)")]
    public decimal DecemberTarget { get; set; } = 0.00m;

    [Column(TypeName = "decimal(18,2)")]
    public decimal AnnualTargetTotal { get; set; } = 0.00m;

    [Column(TypeName = "decimal(18,2)")]
    public decimal AchievedActualTotal { get; set; } = 0.00m;

    [Required]
    [MaxLength(30)]
    public string Status { get; set; } = "Activa"; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    [MaxLength(100)]
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    [MaxLength(100)]
    public string? DeletedBy { get; set; }
}

[Table("FinancialRatioAnalyses", Schema = "CostAccountingAndBudget")]
public class FinancialRatioAnalysis : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }

    [Required]
    [MaxLength(30)]
    public string FiscalPeriod { get; set; } = string.Empty; 

    [Column(TypeName = "decimal(18,4)")]
    public decimal LiquidityRatio { get; set; } = 0.0000m; 

    [Column(TypeName = "decimal(18,4)")]
    public decimal AcidTestRatio { get; set; } = 0.0000m; 

    [Column(TypeName = "decimal(18,2)")]
    public decimal WorkingCapital { get; set; } = 0.00m; 

    [Column(TypeName = "decimal(18,4)")]
    public decimal DebtToEquityRatio { get; set; } = 0.0000m; 

    [Column(TypeName = "decimal(18,2)")]
    public decimal OperatingMarginPercentage { get; set; } = 0.00m; 

    [Column(TypeName = "decimal(18,2)")]
    public decimal NetMarginPercentage { get; set; } = 0.00m; 

    [Column(TypeName = "decimal(18,2)")]
    public decimal ReturnOnAssetsRoa { get; set; } = 0.00m; 

    [Column(TypeName = "decimal(18,2)")]
    public decimal ReturnOnEquityRoe { get; set; } = 0.00m; 

    public DateTime CalculatedAtUtc { get; set; } = DateTime.UtcNow;

    [MaxLength(100)]
    public string EvaluatorUser { get; set; } = string.Empty;

    [MaxLength(10)]
    public string FinancialHealthGrade { get; set; } = "A"; 

    [MaxLength(500)]
    public string ExecutiveSummaryNotes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    [MaxLength(100)]
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    [MaxLength(100)]
    public string? DeletedBy { get; set; }
}

[Table("CashFlowForecastSchedules", Schema = "CostAccountingAndBudget")]
public class CashFlowForecastSchedule : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }

    [Required]
    [MaxLength(50)]
    public string ForecastFolio { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string ForecastType { get; set; } = "Cobranza"; 

    public int PartnerId { get; set; } 

    [Required]
    [MaxLength(150)]
    public string PartnerName { get; set; } = string.Empty;

    [MaxLength(50)]
    public string InvoiceNumber { get; set; } = string.Empty;

    [MaxLength(64)]
    public string InvoiceFiscalUuid { get; set; } = string.Empty;

    public DateTime DueDateUtc { get; set; }

    public DateTime ForecastedPaymentDateUtc { get; set; }

    public DateTime? ActualPaymentDateUtc { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal ExpectedAmount { get; set; } = 0.00m;

    [Column(TypeName = "decimal(18,2)")]
    public decimal ActualReceivedAmount { get; set; } = 0.00m;

    [MaxLength(10)]
    public string Currency { get; set; } = "MXN";

    [Column(TypeName = "decimal(18,2)")]
    public decimal VarianceAmount { get; set; } = 0.00m;

    public int ProbabilityPercentage { get; set; } = 90; 

    [Required]
    [MaxLength(30)]
    public string Status { get; set; } = "Programado"; 

    [MaxLength(300)]
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    [MaxLength(100)]
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    [MaxLength(100)]
    public string? DeletedBy { get; set; }
}

[Table("TaxFuelIepsCostParameters", Schema = "CostAccountingAndBudget")]
public class TaxFuelIepsCostParameter : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }

    public int FuelTypeId { get; set; }

    [Required]
    [MaxLength(80)]
    public string FuelTypeDescription { get; set; } = "Diesel";

    public DateTime DecreeDateUtc { get; set; }

    public DateTime EffectiveStartDateUtc { get; set; }

    public DateTime EffectiveEndDateUtc { get; set; }

    [Column(TypeName = "decimal(18,4)")]
    public decimal IncentiveAmountPerLiter { get; set; } = 0.0000m;

    [Column(TypeName = "decimal(18,4)")]
    public decimal QuotaAmountPerLiter { get; set; } = 0.0000m;

    [MaxLength(100)]
    public string LegalDecreeReference { get; set; } = string.Empty;

    [MaxLength(300)]
    public string Observations { get; set; } = string.Empty;

    [Required]
    [MaxLength(30)]
    public string Status { get; set; } = "Vigente"; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    [MaxLength(100)]
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    [MaxLength(100)]
    public string? DeletedBy { get; set; }
}
