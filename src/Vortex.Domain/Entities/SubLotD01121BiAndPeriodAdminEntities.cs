using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// Catálogo maestro de gráficas KPI disponibles para asignar a grupos ejecutivos.
/// </summary>
public class KpiChartCatalogRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string ChartCode { get; set; } = string.Empty;
    public string ChartName { get; set; } = string.Empty;
    public string ChartType { get; set; } = "BAR";
    public string Description { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Relación muchos-a-muchos entre GraphicDashboardGroup y KpiChartCatalogRecord por empresa.
/// </summary>
public class GraphicGroupChartAssignment : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int GroupId { get; set; }
    public int ChartId { get; set; }
    public int SortOrder { get; set; } = 1;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public GraphicDashboardGroup? Group { get; set; }
    public KpiChartCatalogRecord? Chart { get; set; }
}

/// <summary>
/// Control de cierre/apertura de módulos operativos vinculados a un período contable.
/// </summary>
public class AccountingPeriodModuleStatusRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int? AccountingPeriodControlId { get; set; }
    public int FiscalYear { get; set; }
    public int PeriodNumber { get; set; }
    public string ModuleName { get; set; } = string.Empty;
    public string Status { get; set; } = "Abierto";
    public string? LastJustification { get; set; }
    public string? ModifiedByUser { get; set; }
    public DateTime? ModifiedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public AccountingPeriodLegacyControl? AccountingPeriodControl { get; set; }
}

/// <summary>
/// Historial auditable de cierres, aperturas y recálculos sobre períodos contables y sus módulos.
/// </summary>
public class AccountingPeriodModuleAuditRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int? ModuleStatusId { get; set; }
    public int FiscalYear { get; set; }
    public int PeriodNumber { get; set; }
    public string ActionType { get; set; } = string.Empty;
    public string ModuleName { get; set; } = string.Empty;
    public string Justification { get; set; } = string.Empty;
    public string ActorUser { get; set; } = "SYSTEM";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Saldo contable recalculado por cuenta, período y ejercicio con precisión financiera decimal.
/// </summary>
public class AccountingPeriodRecalculatedBalanceRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int FiscalYear { get; set; }
    public int PeriodNumber { get; set; }
    public int AccountId { get; set; }
    public string AccountCode { get; set; } = string.Empty;
    public decimal OpeningBalance { get; set; }
    public decimal Debits { get; set; }
    public decimal Credits { get; set; }
    public decimal ClosingBalance { get; set; }
    public DateTime RecalculatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
