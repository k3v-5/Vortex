using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

[Table("SettlementCommentCatalogItems", Schema = "Settlements")]
public class SettlementCommentCatalogItem : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }

    [Required]
    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("SettlementBonusBenefitRules", Schema = "Settlements")]
public class SettlementBonusBenefitRule : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int? SalaryTabulatorCatalogId { get; set; }
    public int? WorkerEmployeeId { get; set; }
    public int BenefitConceptId { get; set; }

    [Required]
    [MaxLength(150)]
    public string BenefitConceptName { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,4)")]
    public decimal PercentageOfSalary { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal FixedAmount { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("SettlementExpenseConceptLegacyExtensions", Schema = "Settlements")]
public class SettlementExpenseConceptLegacyExtension : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int SettlementExpenseConceptCatalogItemId { get; set; }

    [Required]
    [MaxLength(50)]
    public string WorkerAccountType { get; set; } = "OPERADOR";

    public bool IsFiscal { get; set; }
    public bool IsAdvance { get; set; }
    public bool IsExpense { get; set; }
    public bool IsLoan { get; set; }
    public bool IsBonus { get; set; }
    public bool IsDeduction { get; set; }
    public bool IsSystemConcept { get; set; }

    public virtual SettlementExpenseConceptCatalogItem? ConceptCatalogItem { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("SettlementConceptRules", Schema = "Settlements")]
public class SettlementConceptRule : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int SettlementExpenseConceptCatalogItemId { get; set; }

    [Required]
    [MaxLength(50)]
    public string RuleCode { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string RuleDescription { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string CalculationScope { get; set; } = "TODOS";

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("OperatorTripSettlementLegacyExtensions", Schema = "Settlements")]
public class OperatorTripSettlementLegacyExtension : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int OperatorTripSettlementId { get; set; }

    public bool IsB1 { get; set; }
    public bool IsTitular { get; set; } = true;

    [Column(TypeName = "decimal(18,4)")]
    public decimal WeeklyExchangeRate { get; set; } = 1.0000m;

    [Column(TypeName = "decimal(18,2)")]
    public decimal NetUsdAmount { get; set; }

    [MaxLength(100)]
    public string OdometerYieldRuleUsed { get; set; } = "BITACORAS";

    public bool RequiresAuthorization { get; set; }
    public bool IsReembarque { get; set; }
    public bool TwinInvoiceValidated { get; set; }
    public bool EcmValidated { get; set; }
    public bool HistoricSaved { get; set; }

    public virtual OperatorTripSettlement? OperatorTripSettlement { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
