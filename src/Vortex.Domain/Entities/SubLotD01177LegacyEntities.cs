using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// Monitoreo y exportación de órdenes de compra por proveedor (brwOrdenCompraProveedor.aspx).
/// </summary>
public class VendorPurchaseOrderBrowseRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int PurchaseOrderId { get; set; }
    public string OrderFolio { get; set; } = string.Empty;
    public string SupplierName { get; set; } = string.Empty;
    public string RequesterName { get; set; } = string.Empty;
    public string AssignedUser { get; set; } = string.Empty;
    public DateTime OrderDateUtc { get; set; } = DateTime.UtcNow.Date;
    public string Status { get; set; } = "REGISTRADA";
    public int ItemCount { get; set; } = 1;
    public decimal SubtotalAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public bool EmailSent { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Orden de mantenimiento pendiente de facturación y ajuste de horas (brwOrdenesMttoPendienteFacturar[_v2].aspx).
/// </summary>
public class BillableMaintenanceOrderLegacyRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int MaintenanceOrderId { get; set; }
    public string EconomicNumber { get; set; } = string.Empty;
    public string WorkshopName { get; set; } = string.Empty;
    public int ClientId { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public bool IsExternalClient { get; set; }
    public DateTime OrderDateUtc { get; set; } = DateTime.UtcNow.Date;
    public decimal QuotedHours { get; set; }
    public decimal LaborAndPartsTotal { get; set; }
    public string BillingStatus { get; set; } = "PENDIENTE";
    public int? GeneratedInvoiceId { get; set; }
    public string? GeneratedInvoiceFolio { get; set; }
    public string? BillingMode { get; set; }
    public string? LastHoursUpdatedBy { get; set; }
    public DateTime? LastHoursUpdatedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Factura candidata y aplicación de pagos masivos MXN por cliente en contrato (brwPagosMasivos.aspx).
/// </summary>
public class MassPaymentCandidateInvoiceRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int InvoiceId { get; set; }
    public string InvoiceFolio { get; set; } = string.Empty;
    public int ClientId { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public string CurrencyCode { get; set; } = "MXN";
    public decimal TotalAmount { get; set; }
    public decimal PendingBalance { get; set; }
    public int? BankAccountId { get; set; }
    public string? SatPaymentForm { get; set; }
    public DateTime? DepositTimestampUtc { get; set; }
    public string? PaymentBatchFolio { get; set; }
    public string PaymentStatus { get; set; } = "PENDIENTE";
    public string? GeneratedByUser { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Depósito directo pendiente de generación de póliza contable (brwPagosPendientesConPoliza.aspx).
/// </summary>
public class DirectDepositPendingPolicyRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int DepositId { get; set; }
    public DateTime DepositDateUtc { get; set; } = DateTime.UtcNow.Date;
    public string Status { get; set; } = "PENDIENTE";
    public string BeneficiaryName { get; set; } = string.Empty;
    public string BeneficiaryAccount { get; set; } = string.Empty;
    public string OwnAccount { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string RequesterName { get; set; } = string.Empty;
    public string BankReference { get; set; } = string.Empty;
    public int? AccountingPolicyId { get; set; }
    public DateTime? PolicyGeneratedAtUtc { get; set; }
    public string? PolicyGeneratedBy { get; set; }
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Indicador dual de panel operativo y resumen de despacho en patio (brwPanelMonitoreo.aspx).
/// </summary>
public class MonitoringPanelIndicatorRecord : Entity<int>, IAuditableEntity, ISoftDeletable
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
    public int SortOrder { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
