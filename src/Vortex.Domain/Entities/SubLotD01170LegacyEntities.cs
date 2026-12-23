using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

// =================================================================================================
// Sub-lot D-01.170 Entities (PARITY_MATRIX L902-L907)
// =================================================================================================

/// <summary>L902: Monitor de documentos de soporte de entrega pendientes por bitácora (brwMonitoreoDoctosPendientes.aspx).</summary>
public class PendingDeliverySupportDocMonitorRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int SupportDocumentId { get; set; }
    public string BaseName { get; set; } = string.Empty;
    public string BitacoraFolio { get; set; } = string.Empty;
    public string UnitEconomicNumber { get; set; } = string.Empty;
    public string OperatorName { get; set; } = string.Empty;
    public string DocumentTypeName { get; set; } = string.Empty;
    public DateTime DepartureDateUtc { get; set; } = DateTime.UtcNow.Date;
    public bool HasMissingDocuments { get; set; }
    public int PendingDocumentCount { get; set; }
    public bool IsAuthorized { get; set; }
    public string AuthorizedBy { get; set; } = string.Empty;
    public DateTime? AuthorizedAtUtc { get; set; }
    public string Observations { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>L903: Monitor de garantías OEM, vencimientos por fecha/km y notas de crédito (brwMonitoreoGarantia.aspx).</summary>
public class FleetWarrantyClaimMonitorRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string ClaimFolio { get; set; } = string.Empty;
    public string CarrierRigCode { get; set; } = string.Empty;
    public string ModelCode { get; set; } = string.Empty;
    public string EngineSerial { get; set; } = string.Empty;
    public string VehicleVin { get; set; } = string.Empty;
    public int ModelYear { get; set; }
    public string OemManufacturer { get; set; } = string.Empty;
    public DateTime WarrantyExpirationDateUtc { get; set; } = DateTime.UtcNow.Date.AddYears(1);
    public decimal CurrentKm { get; set; }
    public decimal MileageLimitKm { get; set; }
    public decimal ClaimedAmount { get; set; }
    public decimal ApprovedAmount { get; set; }
    public string CreditNoteFolio { get; set; } = string.Empty;
    public bool IsWarrantyActive { get; set; } = true;
    public bool IsAlertHighlighted { get; set; }
    public string AlertReason { get; set; } = "VIGENTE";
    public bool IsAuthorized { get; set; }
    public string AuthorizedBy { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>L904: Monitoreo de partidas en órdenes de compra de refacciones e insumos (brwMonitoreoOrdenCompra.aspx).</summary>
public class PurchaseOrderProductMonitorRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string PurchaseOrderFolio { get; set; } = string.Empty;
    public string ProductCode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string SupplierName { get; set; } = string.Empty;
    public string RequesterName { get; set; } = string.Empty;
    public decimal OrderedQuantity { get; set; }
    public decimal ReceivedQuantity { get; set; }
    public decimal UnitCostAmount { get; set; }
    public decimal TotalCostAmount { get; set; }
    public string OrderItemStatus { get; set; } = "PENDIENTE";
    public bool IsAuthorized { get; set; }
    public string AuthorizedBy { get; set; } = string.Empty;
    public DateTime? AuthorizedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>L905: Monitoreo de servicios preventivos y movimientos en patio con semáforo (brwMonitoreoServiciosPatio.aspx).</summary>
public class YardServiceMonitorLegacyRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string YardName { get; set; } = string.Empty;
    public string VehicleVin { get; set; } = string.Empty;
    public string UnitEconomicNumber { get; set; } = string.Empty;
    public string ServiceCode { get; set; } = string.Empty;
    public string ServiceTypeName { get; set; } = string.Empty;
    public string OperatorName { get; set; } = string.Empty;
    public decimal FrequencyKm { get; set; }
    public decimal CurrentKm { get; set; }
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalCost { get; set; }
    public string AlertLevel { get; set; } = "VERDE";
    public string RowColorHex { get; set; } = "#2E7D32";
    public DateTime ExecutionDateUtc { get; set; } = DateTime.UtcNow.Date;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>L906-L907: Monitor de estatus y auditoría completa de facturas de proveedor (brwMonitorEstatusFacturaProveedor[Completo].aspx).</summary>
public class VendorInvoiceStatusMonitorRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string InternalFolio { get; set; } = string.Empty;
    public string InvoiceFolio { get; set; } = string.Empty;
    public string FiscalUuid { get; set; } = string.Empty;
    public int VendorId { get; set; }
    public string VendorRfc { get; set; } = string.Empty;
    public string VendorLegalName { get; set; } = string.Empty;
    public DateTime InvoiceDateUtc { get; set; } = DateTime.UtcNow.Date;
    public string ExpenseCategory { get; set; } = "FLETE";
    public decimal TotalAmount { get; set; }
    public decimal OutstandingBalance { get; set; }
    public string ApprovalStatus { get; set; } = "PENDIENTE";
    public string SatStatus { get; set; } = "VIGENTE";
    public string Blacklist69BStatus { get; set; } = "LIMPIO";
    public string RawOrdersCsv { get; set; } = string.Empty;
    public string RawCartasMatrix { get; set; } = string.Empty;
    public string RawFacturasMatrix { get; set; } = string.Empty;
    public bool IsFullAuditEligible { get; set; } = true;
    public DateTime? PaymentDateUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
