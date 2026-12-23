using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// brwContabilizarCXPMasivamente.aspx (L782) - Cola de contabilización masiva de facturas CxP.
/// </summary>
public class BatchCxpAccountingQueueRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string SupplierName { get; set; } = string.Empty;
    public string Series { get; set; } = string.Empty;
    public string Folio { get; set; } = string.Empty;
    public string FiscalUuid { get; set; } = string.Empty;
    public string? PolicyId { get; set; }
    public DateTime InvoiceDateUtc { get; set; } = DateTime.UtcNow;
    public decimal TotalAmount { get; set; }
    public string AccountingStatus { get; set; } = "PENDIENTE";
    public string? LastProcessMessage { get; set; }
    public DateTime? ProcessedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwContactosCRM.aspx (L783) - Directorio de contactos comerciales CRM.
/// </summary>
public class CrmContactDirectoryRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int CrmCompanyId { get; set; }
    public string CrmCompanyName { get; set; } = string.Empty;
    public int? LocationId { get; set; }
    public string? LocationName { get; set; }
    public string ContactName { get; set; } = string.Empty;
    public string ContactType { get; set; } = "COMERCIAL";
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? SalesRepName { get; set; }
    public string? ServiceType { get; set; }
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
/// brwContactosCRM.aspx (L783) - Tareas pendientes, historial de cierre y notas de seguimiento CRM.
/// </summary>
public class CrmContactTaskFollowUpRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int CrmContactId { get; set; }
    public string EntryKind { get; set; } = "TAREA";
    public string Description { get; set; } = string.Empty;
    public DateTime ScheduledDateUtc { get; set; } = DateTime.UtcNow;
    public string? LocationOrPlace { get; set; }
    public string Status { get; set; } = "ACTIVO";
    public int DurationMinutes { get; set; }
    public string? ClosingComment { get; set; }
    public int AttachmentCount { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwcontrarecibofact.aspx (L784) - Control de contrarecibos de facturas de proveedores/clientes.
/// </summary>
public class VendorInvoiceReceiptVoucherRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string ReceiptFolio { get; set; } = string.Empty;
    public string BeneficiaryName { get; set; } = string.Empty;
    public string TerminalCode { get; set; } = string.Empty;
    public DateTime IssueDateUtc { get; set; } = DateTime.UtcNow;
    public DateTime? DueDateUtc { get; set; }
    public string PdfTemplateCode { get; set; } = "DEFAULT";
    public int InvoiceCount { get; set; } = 1;
    public decimal Subtotal { get; set; }
    public decimal IvaAmount { get; set; }
    public decimal RetentionAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = "EMITIDO";
    public DateTime? EmailSentUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwcontrolpuertasgate.aspx (L785) - Control de entradas y salidas de unidades en patio/gate.
/// </summary>
public class YardGateUnitMovementRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string UnitNumber { get; set; } = string.Empty;
    public string? TrailerNumber { get; set; }
    public string YardName { get; set; } = string.Empty;
    public string GateNumber { get; set; } = string.Empty;
    public string DriverName { get; set; } = string.Empty;
    public string? SealNumber { get; set; }
    public DateTime CheckInUtc { get; set; } = DateTime.UtcNow;
    public DateTime? CheckOutUtc { get; set; }
    public string Status { get; set; } = "EN_PATIO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwConvenioDetalleRuta.aspx (L786) - Detalle de tramos y casetas asociados a un convenio comercial o pedido.
/// </summary>
public class AgreementRouteSegmentTollRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int AgreementId { get; set; }
    public int? OrderId { get; set; }
    public int SegmentId { get; set; }
    public string OriginName { get; set; } = string.Empty;
    public string DestinationName { get; set; } = string.Empty;
    public string LoadType { get; set; } = "CARGADO";
    public string MovementType { get; set; } = "SENCILLO";
    public int? MovementCategoryId { get; set; }
    public int DisplayOrder { get; set; } = 1;
    public decimal Kilometers { get; set; }
    public decimal TollAmount { get; set; }
    public bool HasTollAgreement { get; set; }
    public bool IsReturnSegment { get; set; }
    public bool IsConfirmed { get; set; }
    public int EvidenceCount { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwconveniosaliados.aspx (L787) - Convenios comerciales vigentes con transportistas aliados.
/// </summary>
public class AllyCarrierCommercialAgreementRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string AgreementCode { get; set; } = string.Empty;
    public string AllyCarrierName { get; set; } = string.Empty;
    public string OriginName { get; set; } = string.Empty;
    public string DestinationName { get; set; } = string.Empty;
    public string UnitCategory { get; set; } = string.Empty;
    public decimal AgreedFreightRate { get; set; }
    public string CurrencyCode { get; set; } = "MXN";
    public DateTime EffectiveFromUtc { get; set; } = DateTime.UtcNow;
    public DateTime? EffectiveToUtc { get; set; }
    public string Status { get; set; } = "VIGENTE";
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
