using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// Expediente documental y cumplimiento fiscal/seguridad de proveedores (L836: brwexpedientedocumentalproveedores.aspx).
/// </summary>
public class VendorComplianceDocumentRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int VendorId { get; set; }
    public string VendorName { get; set; } = string.Empty;
    public string VendorRfc { get; set; } = string.Empty;
    public string DocumentType { get; set; } = string.Empty;
    public string DocumentFolio { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public string Sha256Hash { get; set; } = string.Empty;
    public DateTime IssueDateUtc { get; set; }
    public DateTime ExpiryDateUtc { get; set; }
    public string VerificationStatus { get; set; } = "PENDIENTE";
    public string? VerifiedBy { get; set; }
    public string? ComplianceNotes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Cola maestra de VINs y bitácoras pendientes de prefacturación/proforma (L837: brwFacturacionPendientes_R2.aspx).
/// </summary>
public class PendingVinBillingQueueRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int ClienteId { get; set; }
    public string ClienteFactura { get; set; } = string.Empty;
    public string CorridorType { get; set; } = string.Empty;
    public string DistributorName { get; set; } = string.Empty;
    public string FolioBitacora { get; set; } = string.Empty;
    public int IdOrdenOperativa { get; set; }
    public DateTime FechaOrdenUtc { get; set; }
    public string LocalidadOrigen { get; set; } = string.Empty;
    public string LocalidadDestino { get; set; } = string.Empty;
    public string UltimoDestino { get; set; } = string.Empty;
    public string Referencia { get; set; } = string.Empty;
    public int IdVin { get; set; }
    public string Vin { get; set; } = string.Empty;
    public decimal Importe { get; set; }
    public string Moneda { get; set; } = "MXN";
    public decimal KmCliente { get; set; }
    public string TarifaRutaMostrar { get; set; } = string.Empty;
    public string CartaPorteFolio { get; set; } = string.Empty;
    public int? PreInvoiceFolio { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Prefacturas pendientes de soporte documental y timbrado CFDI 4.0 general y automotriz Nissan (L838–L839).
/// </summary>
public class PendingStampPreInvoiceRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int CustomerId { get; set; }
    public string ClientChannel { get; set; } = "GENERAL";
    public string Serie { get; set; } = string.Empty;
    public string Folio { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerRfc { get; set; } = string.Empty;
    public string OriginCity { get; set; } = string.Empty;
    public string DestinationCity { get; set; } = string.Empty;
    public string OriginDistributor { get; set; } = string.Empty;
    public string DestinationDistributor { get; set; } = string.Empty;
    public DateTime IssueDateUtc { get; set; }
    public decimal BaseAmount { get; set; }
    public decimal FuelAdjustmentAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public bool HasAddenda { get; set; }
    public bool HasCartaPorteComplement { get; set; }
    public string? AddendaType { get; set; }
    public string? SupportDocumentFolio { get; set; }
    public string Status { get; set; } = "PENDIENTE";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Reporte operativo y control de timbrado/cancelación CFDI 4.0 de finiquitos (L840: brwFiniquitoReporteTimbrado.aspx).
/// </summary>
public class SettlementCfdiStampReportRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string SettlementFolio { get; set; } = string.Empty;
    public string Serie { get; set; } = string.Empty;
    public string PayrollPeriodCode { get; set; } = string.Empty;
    public string EmployeeCode { get; set; } = string.Empty;
    public string EmployeeFullName { get; set; } = string.Empty;
    public string EmployeeRfc { get; set; } = string.Empty;
    public int? DepositBatchId { get; set; }
    public string? BankReference { get; set; }
    public decimal GrossAmount { get; set; }
    public decimal TotalDeductions { get; set; }
    public decimal NetSettlementAmount { get; set; }
    public string StampStatus { get; set; } = "PENDIENTE";
    public string? FiscalUuid { get; set; }
    public string? PacName { get; set; }
    public DateTime? StampedAtUtc { get; set; }
    public DateTime? CancelSentAtUtc { get; set; }
    public string? PdfDocumentName { get; set; }
    public string? LastStampError { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Proyección semanal de ingresos, egresos y varianza de flujo de efectivo (L841: brwflujoefectivosemanal.aspx).
/// </summary>
public class WeeklyCashFlowForecastRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public DateTime ForecastDateUtc { get; set; }
    public int WeekYear { get; set; }
    public int WeekNumber { get; set; }
    public string FlowType { get; set; } = "INGRESO";
    public string Category { get; set; } = string.Empty;
    public decimal ProjectedAmount { get; set; }
    public decimal RealizedAmount { get; set; }
    public decimal Variance { get; set; }
    public string CertaintyLevel { get; set; } = "ALTO";
    public string Status { get; set; } = "PROYECTADO";
    public string Description { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
