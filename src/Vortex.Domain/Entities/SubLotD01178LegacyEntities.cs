using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// Indicador dual de panel operativo v3 y temporizador de refresco (brwPanelMonitoreo3.aspx).
/// </summary>
public class MonitoringPanelV3IndicatorRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string SectionType { get; set; } = "PANEL_CARD";
    public string SlotTitle1 { get; set; } = string.Empty;
    public string SlotValue1 { get; set; } = string.Empty;
    public string SlotTitle2 { get; set; } = string.Empty;
    public string SlotValue2 { get; set; } = string.Empty;
    public string SlotTitle3 { get; set; } = string.Empty;
    public string SlotValue3 { get; set; } = string.Empty;
    public string SlotTitle4 { get; set; } = string.Empty;
    public string SlotValue4 { get; set; } = string.Empty;
    public string SummaryCategory { get; set; } = string.Empty;
    public int SummaryCount { get; set; }
    public int TimerRefreshIntervalMs { get; set; } = 30000;
    public int SortOrder { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Configuración de parámetro contable y cuenta afectable por empresa (brwParametrizacionCompatibilidad.aspx).
/// </summary>
public class AccountingParameterConfigLegacyRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string GroupName { get; set; } = string.Empty;
    public string ParameterKey { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool CaptureParameterValue { get; set; }
    public string PossibleValuesCsv { get; set; } = string.Empty;
    public string SelectedValue { get; set; } = string.Empty;
    public bool AccountRequired { get; set; }
    public int? AccountId { get; set; }
    public string AccountCode { get; set; } = string.Empty;
    public string AccountName { get; set; } = string.Empty;
    public string AccountStatus { get; set; } = "ACTIVA";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Parámetro maestro de controles volumétricos por empresa (brwParametrosControlesVolumetricos.aspx).
/// </summary>
public class VolumetricControlParameterRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public decimal AverageUnitFreightCostPerKm { get; set; }
    public string ContemplatedDestinationValue { get; set; } = string.Empty;
    public string UpdatedByUser { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Catálogo de productos SAT asociados a parámetros volumétricos (brwParametrosControlesVolumetricos.aspx).
/// </summary>
public class VolumetricControlSatProductRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int ParameterId { get; set; }
    public string SatProductCode { get; set; } = string.Empty;
    public string ProductDescription { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Parcialidades y diferimiento contable de factura de proveedor CxP (brwParcialidadCxP.aspx).
/// </summary>
public class CxpInvoiceInstallmentLegacyRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int CxpInvoiceId { get; set; }
    public int InstallmentNumber { get; set; } = 1;
    public decimal DeferredAmount { get; set; }
    public DateTime PolicyDateUtc { get; set; } = DateTime.UtcNow.Date;
    public int DebitAccountId { get; set; }
    public string DebitAccountCode { get; set; } = string.Empty;
    public int CreditAccountId { get; set; }
    public string CreditAccountCode { get; set; } = string.Empty;
    public bool IsAutomaticInstallments { get; set; }
    public int NumberOfInstallments { get; set; } = 1;
    public int? AccountingPolicyId { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Partida de reporte analítico de órdenes de compra y facturas vinculadas (brwPartidasOrdenesdeCompra.aspx).
/// </summary>
public class PurchaseOrderLineReportLegacyRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int OrderNumber { get; set; }
    public DateTime OrderDateUtc { get; set; } = DateTime.UtcNow.Date;
    public string SupplierName { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string ProductCode { get; set; } = string.Empty;
    public string UnitOfMeasure { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineAmount { get; set; }
    public string OrderInvoiceFolio { get; set; } = string.Empty;
    public string EntryInvoiceFolio { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
