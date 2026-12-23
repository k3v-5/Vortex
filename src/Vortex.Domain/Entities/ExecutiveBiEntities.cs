using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities
{
        public class ExecutiveKpiTarget : Entity<int>, IAuditableEntity, ISoftDeletable
    {
        public new int Id
        {
            get => base.Id;
            set => base.Id = value;
        }

        public int CompanyId { get; set; }
        public string KpiCode { get; set; } = string.Empty; 
        public string KpiName { get; set; } = string.Empty;
        public string Category { get; set; } = "OPERACIONAL"; 
        public int FiscalYear { get; set; }
        public int FiscalMonth { get; set; } 
        public decimal TargetValue { get; set; }
        public decimal WarningThreshold { get; set; }
        public decimal CriticalThreshold { get; set; }
        public string UnitOfMeasure { get; set; } = "%"; 
        public int NaturalDays { get; set; }
        public int BusinessDays { get; set; }
        public int? BaseLocationId { get; set; } 
        public string Status { get; set; } = "ACTIVO"; 
        public string Notes { get; set; } = string.Empty;

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }

        public class ExecutiveKpiSnapshot : Entity<int>, IAuditableEntity, ISoftDeletable
    {
        public new int Id
        {
            get => base.Id;
            set => base.Id = value;
        }

        public int CompanyId { get; set; }
        public string KpiCode { get; set; } = string.Empty;
        public string KpiName { get; set; } = string.Empty;
        public string Category { get; set; } = "OPERACIONAL";
        public DateTime SnapshotDateUtc { get; set; }
        public int FiscalYear { get; set; }
        public int FiscalMonth { get; set; }
        public decimal TargetValue { get; set; }
        public decimal ActualValue { get; set; }
        public decimal VarianceValue { get; set; }
        public decimal AchievementPercentage { get; set; }
        public string HealthStatus { get; set; } = "EN_META"; 
        public string UnitOfMeasure { get; set; } = "%";
        public int TotalEvaluatedItems { get; set; }
        public string ContextDataJson { get; set; } = "{}";

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }

        public class ControlTowerAlert : Entity<int>, IAuditableEntity, ISoftDeletable
    {
        public new int Id
        {
            get => base.Id;
            set => base.Id = value;
        }

        public int CompanyId { get; set; }
        public string AlertCode { get; set; } = string.Empty; 
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Category { get; set; } = "SEGURIDAD"; 
        public string Severity { get; set; } = "ADVERTENCIA"; 
        public string RelatedEntity { get; set; } = string.Empty; 
        public string RelatedEntityId { get; set; } = string.Empty;
        public DateTime TriggeredAtUtc { get; set; }
        public bool IsResolved { get; set; }
        public DateTime? ResolvedAtUtc { get; set; }
        public string? ResolvedBy { get; set; }
        public string ResolutionNotes { get; set; } = string.Empty;
        public string ActionTaken { get; set; } = string.Empty;

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }

        public class ExecutiveFinancialHealthRatio : Entity<int>, IAuditableEntity, ISoftDeletable
    {
        public new int Id
        {
            get => base.Id;
            set => base.Id = value;
        }

        public int CompanyId { get; set; }
        public int FiscalYear { get; set; }
        public int FiscalMonth { get; set; }
        public decimal CurrentAssets { get; set; } 
        public decimal CurrentLiabilities { get; set; } 
        public decimal InventoryAmount { get; set; } 
        public decimal TotalAssets { get; set; } 
        public decimal TotalLiabilities { get; set; } 
        public decimal NetIncome { get; set; } 
        public decimal TotalRevenue { get; set; } 

        public decimal CurrentRatio { get; set; } 
        public decimal QuickRatio { get; set; } 
        public decimal SolvencyRatio { get; set; } 
        public decimal NetProfitMarginPercentage { get; set; } 
        public decimal WorkingCapital { get; set; } 
        public string HealthStatus { get; set; } = "SALUDABLE"; 

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }

        public class ExecutiveCockpitWidgetConfig : Entity<int>, IAuditableEntity, ISoftDeletable
    {
        public new int Id
        {
            get => base.Id;
            set => base.Id = value;
        }

        public int CompanyId { get; set; }
        public int UserId { get; set; }
        public string WidgetCode { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string ChartType { get; set; } = "BAR"; 
        public int DisplayOrder { get; set; }
        public bool IsVisible { get; set; } = true;
        public string RefreshIntervalSeconds { get; set; } = "60";
        public string ParametersJson { get; set; } = "{}";

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }
}
