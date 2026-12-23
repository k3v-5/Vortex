using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// abcNotaCreditoCompletoProveedores.aspx (L382) - Notas de crédito recibidas de proveedores.
/// </summary>
public class VendorCreditNoteLegacyRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int SupplierId { get; set; }
    public string SupplierName { get; set; } = string.Empty;
    public int BusinessUnitId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public string InvoiceFolio { get; set; } = string.Empty;
    public string? InvoiceUuid { get; set; }
    public string Currency { get; set; } = "MXN";
    public decimal ExchangeRate { get; set; } = 1.0m;
    public decimal Subtotal { get; set; }
    public decimal VatAmount { get; set; }
    public decimal VatRetentionAmount { get; set; }
    public decimal IsrRetentionAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = "Borrador";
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
/// AbcOrdenDeCompra.aspx (L385) - Validación y vinculación de Orden de Compra con Requisición.
/// </summary>
public class PurchaseOrderRequisitionLinkLegacyRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int PurchaseOrderId { get; set; }
    public int RequisitionId { get; set; }
    public DateTime RequisitionDate { get; set; }
    public DateTime PurchaseOrderDate { get; set; }
    public bool IsAuthorized { get; set; }
    public string? AuthorizedBy { get; set; }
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
/// abcNotaCreditoCompleto.aspx (L380) / abcNotaCreditoCompleto_V2.aspx (L381) - Concepto automático por defecto.
/// </summary>
public class CreditNoteAutomaticConceptLegacyRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string SatProductServiceCode { get; set; } = "84111506";
    public string ConceptCode { get; set; } = "NC-AUTO";
    public string ConceptName { get; set; } = "DEVOLUCIÓN, DESCUENTO O BONIFICACIÓN";
    public string SatUnitCode { get; set; } = "ACT";
    public decimal DefaultVatRate { get; set; } = 0.16m;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
