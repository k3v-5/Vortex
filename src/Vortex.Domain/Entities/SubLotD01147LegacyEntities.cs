using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// brwConfiguracionWebControlDinamicosPorUsuario.aspx (L764) - Reglas dinámicas de controles web por usuario y empresa.
/// </summary>
public class UserDynamicWebControlRuleConfigRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int TargetUserId { get; set; }
    public string TargetUserLogin { get; set; } = string.Empty;
    public string Module { get; set; } = string.Empty;
    public string SubModule { get; set; } = string.Empty;
    public string ComponentType { get; set; } = string.Empty;
    public string ComponentId { get; set; } = string.Empty;
    public string ComponentProperty { get; set; } = string.Empty;
    public string PropertyDataType { get; set; } = "string";
    public string ComponentValue { get; set; } = string.Empty;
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
/// brwConfiguraNombreArchivoDescarga.aspx (L765) - Patrones de nombre de archivo de descarga fijos por empresa.
/// </summary>
public class CompanyDownloadFileNamePolicyRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string? InvoiceFileName { get; set; }
    public string? CreditNoteFileName { get; set; }
    public string? DebitNoteFileName { get; set; }
    public string? PaymentsFileName { get; set; }
    public string? ActiveBillingReportFileName { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwConfiguraNombreArchivoDescarga.aspx (L765) - Patrones de nombre de archivo para documentos dinámicos de despacho.
/// </summary>
public class CompanyDynamicDocumentFileNameRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int DocumentId { get; set; }
    public string DocumentName { get; set; } = string.Empty;
    public string KeywordType { get; set; } = "FACTURA";
    public string? FileNamePattern { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwConfirmacionCargaCombustible.aspx (L766) - Confirmación de cargas de combustible (Diesel/Urea/Gas) vinculadas a vale.
/// </summary>
public class FuelChargeConfirmationRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int VoucherId { get; set; }
    public string FuelType { get; set; } = "DIESEL";
    public DateTime ChargeDateUtc { get; set; } = DateTime.UtcNow;
    public string UnitNumber { get; set; } = string.Empty;
    public string OperatorName { get; set; } = string.Empty;
    public int? ProviderId { get; set; }
    public int? WarehouseId { get; set; }
    public decimal OdometerOrHourmeter { get; set; }
    public decimal VoucherLiters { get; set; }
    public decimal DieselPumpLiters { get; set; }
    public decimal DieselUnitPrice { get; set; }
    public decimal DieselSubtotal { get; set; }
    public decimal UreaLiters { get; set; }
    public decimal UreaUnitPrice { get; set; }
    public decimal GasLiters { get; set; }
    public decimal GasUnitPrice { get; set; }
    public decimal TotalChargeAmount { get; set; }
    public string? TicketNumber { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwConfirmacionCitasTaller.aspx (L767) - Confirmación y rechazo de citas programadas al taller.
/// </summary>
public class WorkshopAppointmentConfirmationRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string AppointmentFolio { get; set; } = string.Empty;
    public string UnitNumber { get; set; } = string.Empty;
    public string WorkshopName { get; set; } = string.Empty;
    public DateTime ScheduledDateUtc { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "PENDIENTE";
    public string? ConfirmedOrRejectedBy { get; set; }
    public DateTime? ConfirmedOrRejectedAtUtc { get; set; }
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
/// brwConfirmaMovRevoltura.aspx (L768) - Confirmación y finalización de movimiento de preparación/revoltura.
/// </summary>
public class MixturePreparationConfirmationRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string MixtureFolio { get; set; } = string.Empty;
    public string FormulaPreparer { get; set; } = string.Empty;
    public decimal ScheduledQuantity { get; set; }
    public decimal ConfirmedQuantity { get; set; }
    public string Status { get; set; } = "PENDIENTE";
    public DateTime? FinalizedAtUtc { get; set; }
    public string? FinalizedBy { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwConfirmarPagos.aspx (L769) - Consulta y totalización fiscal dinámica de confirmación de pagos a proveedores.
/// </summary>
public class SupplierPaymentConfirmationRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string PurchaseOrderNumber { get; set; } = string.Empty;
    public string SupplierName { get; set; } = string.Empty;
    public string FiscalUuid { get; set; } = string.Empty;
    public string Series { get; set; } = string.Empty;
    public string InvoiceNumber { get; set; } = string.Empty;
    public DateTime InvoiceDateUtc { get; set; } = DateTime.UtcNow;
    public DateTime? PaymentDateUtc { get; set; }
    public string Status { get; set; } = "PENDIENTE";
    public string CurrencyCode { get; set; } = "MXN";
    public decimal Subtotal { get; set; }
    public decimal TransferredTaxAmount { get; set; }
    public decimal WithheldTaxAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal BalanceAmount { get; set; }
    public int? ExpensePolicyNumber { get; set; }
    public string? Reference { get; set; }
    public string? ExpenseConcept { get; set; }
    public string? DynamicTaxesJson { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
