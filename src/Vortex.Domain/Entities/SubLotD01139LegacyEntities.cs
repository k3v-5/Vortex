using System;

namespace Vortex.Domain.Entities;

/// <summary>
/// Dictamen Técnico de Certificación Físico-Mecánica NOM-068 Remolques (brwcertificacionnom068remolques.aspx - L716).
/// </summary>
public class TrailerNom068InspectionCertificateRecord
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string CertificateFolio { get; set; } = string.Empty;
    public string TrailerNumber { get; set; } = string.Empty;
    public string TrailerVin { get; set; } = string.Empty;
    public string Plates { get; set; } = string.Empty;
    public DateTime InspectionDateUtc { get; set; } = DateTime.UtcNow;
    public DateTime ExpirationDateUtc { get; set; } = DateTime.UtcNow.AddMonths(6);
    public string AuthorizedInspectionUnit { get; set; } = string.Empty;
    public string TechnicianLicense { get; set; } = string.Empty;
    public string StickerNumber { get; set; } = string.Empty;
    public decimal BrakesScore { get; set; }
    public decimal SuspensionScore { get; set; }
    public decimal TiresScore { get; set; }
    public decimal LightsAndElectricalScore { get; set; }
    public bool IsApproved { get; set; }
    public string? CertificatePdfPath { get; set; }
    public string? Observations { get; set; }
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Certificado de Pre-Enfriado y Hermeticidad en Patio (brwcertificadospreenfriado.aspx - L717).
/// </summary>
public class YardPreCoolingCertificateRecord
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string CertificateFolio { get; set; } = string.Empty;
    public string TrailerEconomicNumber { get; set; } = string.Empty;
    public string ReeferEquipmentCode { get; set; } = string.Empty;
    public string InspectionYardLocation { get; set; } = string.Empty;
    public DateTime InspectionDateUtc { get; set; } = DateTime.UtcNow;
    public decimal AmbientTemperatureCelsius { get; set; }
    public decimal InitialBoxTemperatureCelsius { get; set; }
    public decimal TargetPreCoolTemperatureCelsius { get; set; }
    public decimal FinalPreCoolTemperatureCelsius { get; set; }
    public int PreCoolingDurationMinutes { get; set; }
    public bool AreDoorSealsIntact { get; set; }
    public bool IsInspectionApproved { get; set; }
    public string InspectorFullName { get; set; } = string.Empty;
    public string? Observations { get; set; }
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Registro de Reporte Contadores de CFDIs Emitidos (brwCFDIEmitidos.aspx - L718).
/// Legacy SP: stp_reporte_contadores_CFDI_emitidos_v4.
/// </summary>
public class IssuedCfdiCounterReportRecord
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int InvoiceId { get; set; }
    public int CustomerId { get; set; }
    public string Series { get; set; } = string.Empty;
    public string Folio { get; set; } = string.Empty;
    public string FiscalUuid { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string IssuerRfc { get; set; } = string.Empty;
    public string ReceiverRfc { get; set; } = string.Empty;
    public string DocumentType { get; set; } = "I";
    public DateTime IssuedDateUtc { get; set; } = DateTime.UtcNow;
    public DateTime? StampedDateUtc { get; set; }
    public string CurrencyCode { get; set; } = "MXN";
    public decimal ExchangeRate { get; set; } = 1m;
    public decimal SubtotalAmount { get; set; }
    public decimal IvaAmount { get; set; }
    public decimal IvaRetainedAmount { get; set; }
    public decimal NetAmount { get; set; }
    public string Status { get; set; } = "VIGENTE";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Plantilla Diseñada Dinámicamente de Checklists (brwchecklistdesigner.aspx - L719).
/// Legacy: dbo.ChecklistsGenerico / stp_CheckListGenerico_*.
/// </summary>
public class DynamicChecklistTemplateRecord
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string ElementsJson { get; set; } = "[]";
    public int VersionNumber { get; set; } = 1;
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Checklist Completado y Snapshot HTML Auditado (brwchecklistmanager.aspx - L720).
/// Legacy: dbo.ChecklistsCompletados / stp_CheckListCompletados_*.
/// </summary>
public class DynamicChecklistCompletionRecord
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int ChecklistTemplateId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string CompletedDataJson { get; set; } = "[]";
    public string RenderedHtml { get; set; } = string.Empty;
    public string CompletedByUser { get; set; } = string.Empty;
    public string Status { get; set; } = "COMPLETADO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Cita de Muelle y Descarga en Patio Operativo (brwcitasmuelledock.aspx - L721).
/// </summary>
public class YardDockAppointmentRecord
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public string YardName { get; set; } = string.Empty;
    public string AppointmentType { get; set; } = "CARGA";
    public DateTime ScheduledStartUtc { get; set; } = DateTime.UtcNow;
    public DateTime ScheduledEndUtc { get; set; } = DateTime.UtcNow.AddHours(1);
    public string AssignedDockDoor { get; set; } = string.Empty;
    public string VehiclePlates { get; set; } = string.Empty;
    public string DriverName { get; set; } = string.Empty;
    public string? CargoDescription { get; set; }
    public int PalletsOrPackagesCount { get; set; }
    public string Status { get; set; } = "PROGRAMADA";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
