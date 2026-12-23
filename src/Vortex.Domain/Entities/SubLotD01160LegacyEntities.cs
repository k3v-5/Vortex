using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// Autorización de gastos extraordinarios de operadores originados en GC (L842: brwGastosExtraordinariosAutorizar.aspx).
/// </summary>
public class GcExtraordinaryExpenseApprovalRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int ExpenseConceptId { get; set; }
    public string ExpenseConceptName { get; set; } = string.Empty;
    public string OriginCode { get; set; } = "GC";
    public string OperatorName { get; set; } = string.Empty;
    public string TripFolio { get; set; } = string.Empty;
    public string UnitNumber { get; set; } = string.Empty;
    public DateTime ExpenseDateUtc { get; set; }
    public decimal RequestedAmount { get; set; }
    public string Status { get; set; } = "PENDIENTE";
    public string? AuthorizedBy { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Histórico general de recuperación y autorización de entradas de almacén por precio (L843: brwGeneralHistoricoEntradasAlmacen.aspx).
/// </summary>
public class WarehouseRecoveryEntryHistoryRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int WarehouseId { get; set; }
    public string WarehouseName { get; set; } = string.Empty;
    public string ProductCode { get; set; } = string.Empty;
    public string ArticleDescription { get; set; } = string.Empty;
    public DateTime EntryDateUtc { get; set; }
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalCost { get; set; }
    public string AuthorizationStatus { get; set; } = "PENDIENTE";
    public string? AuthorizedBy { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Generación de recibos consolidados de gastos extraordinarios (L844: brwGenerarReciboGatosExtraordinarios.aspx).
/// </summary>
public class ExtraordinaryExpenseReceiptMasterRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int ExpenseTypeId { get; set; }
    public string ExpenseTypeName { get; set; } = string.Empty;
    public string WorkerName { get; set; } = string.Empty;
    public string LoadTag { get; set; } = string.Empty;
    public DateTime ExpenseDateUtc { get; set; }
    public decimal Amount { get; set; }
    public string? ReceiptFolio { get; set; }
    public string? GeneratedBy { get; set; }
    public DateTime? GeneratedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Configuración persistida de gráficas dinámicas sobre reportes genéricos (L845: brwGraficasDinamicas.aspx).
/// </summary>
public class DynamicReportChartConfigRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int ReportGeneratorId { get; set; }
    public string ChartTitle { get; set; } = string.Empty;
    public string ChartType { get; set; } = "BAR";
    public string Dimension { get; set; } = "2D";
    public string XAxisColumns { get; set; } = string.Empty;
    public string YAxisColumns { get; set; } = string.Empty;
    public string JsonData { get; set; } = "[]";
    public int OwnerUserId { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Series de métricas ejecutivas KPI (rentabilidad y antigüedad de saldos/anticipos/pedidos) (L846: brwGraficasKPI.aspx).
/// </summary>
public class ExecutiveKpiChartSeriesRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string StoredProcedureKey { get; set; } = string.Empty;
    public string ChartTitle { get; set; } = string.Empty;
    public string CategoryLabel { get; set; } = string.Empty;
    public string SeriesName { get; set; } = string.Empty;
    public decimal MetricValue { get; set; }
    public string CurrencyCode { get; set; } = "MXN";
    public string PeriodLabel { get; set; } = string.Empty;
    public int DisplayOrder { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Matriz de asignación de gráficas KPI por usuario/perfil (L847: brwGraficasKPIUsuarios.aspx).
/// </summary>
public class UserKpiChartAssignmentRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int TargetUserId { get; set; }
    public string TargetUserName { get; set; } = string.Empty;
    public string ProfileName { get; set; } = string.Empty;
    public int KpiChartId { get; set; }
    public string KpiChartCode { get; set; } = string.Empty;
    public string KpiChartName { get; set; } = string.Empty;
    public string AssignedBy { get; set; } = "SYSTEM";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
