using System;

namespace Vortex.Domain.Entities;

/// <summary>
/// Representa el registro de flujo avanzado de cancelación CFDI 4.0 con reasignación de pedidos y sustitución (brwCancelacionCFDI_v2.aspx - L698).
/// </summary>
public class InvoiceCancellationWorkflowV2Record
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int InvoiceId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public string Series { get; set; } = string.Empty;
    public string FiscalUuid { get; set; } = string.Empty;
    public int? SubstituteInvoiceId { get; set; }
    public string? SubstituteFolio { get; set; }
    public string? SubstituteUuid { get; set; }
    public string CancellationReasonCode { get; set; } = "02";
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = "PENDIENTE";
    public string? SatResponseCode { get; set; }
    public DateTime? SatCancellationDate { get; set; }
    public string? Notes { get; set; }

    // Auditoría Canónica
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Representa el registro de almacenamiento y metadatos de archivos de bóveda SAT (brwcargadearchivosmetadata.aspx - L699).
/// </summary>
public class FileMetadataVaultUploadRecord
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string OriginalFileName { get; set; } = string.Empty;
    public string FileExtension { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long FileSizeBytes { get; set; }
    public string ChecksumSha256 { get; set; } = string.Empty;
    public string VaultStoragePath { get; set; } = string.Empty;
    public string Category { get; set; } = "METADATA_SAT";
    public string Status { get; set; } = "ACTIVO";
    public string? Notes { get; set; }

    // Auditoría Canónica
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Representa el seguimiento y control operativo de cargas de diesel (brwcargasdiesel.aspx - L700).
/// </summary>
public class FuelDieselDispatchTrackingRecord
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public DateTime DispatchDate { get; set; }
    public string UnitCode { get; set; } = string.Empty;
    public string DriverName { get; set; } = string.Empty;
    public string StationName { get; set; } = string.Empty;
    public int? WarehouseId { get; set; }
    public decimal VolumeLiters { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalCost { get; set; }
    public decimal OdometerReading { get; set; }
    public string FuelType { get; set; } = "DIESEL";
    public string Status { get; set; } = "REGISTRADO";
    public string? Notes { get; set; }

    // Auditoría Canónica
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Representa el control de cargas de combustible diesel pendientes o aplicadas a liquidación (brwCargasDieselALiquidar.aspx - L701).
/// </summary>
public class FuelDieselSettlementPendingRecord
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int FuelChargeId { get; set; }
    public DateTime ChargeDate { get; set; }
    public string UnitCode { get; set; } = string.Empty;
    public int? DriverId { get; set; }
    public string DriverName { get; set; } = string.Empty;
    public string? TripFolio { get; set; }
    public string? SettlementFolio { get; set; }
    public decimal VolumeLiters { get; set; }
    public decimal TotalAmount { get; set; }
    public string SettlementStatus { get; set; } = "PENDIENTE";
    public DateTime? SettleActionDate { get; set; }
    public string? SettleUser { get; set; }
    public string? Notes { get; set; }

    // Auditoría Canónica
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Representa el control maestro de cargas de diesel con conciliación telemática ECM y almacén (brwCargasDieselMaster.aspx - L702).
/// </summary>
public class FuelDieselMasterControlRecord
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public DateTime ChargeDate { get; set; }
    public int? UnitId { get; set; }
    public string UnitCode { get; set; } = string.Empty;
    public int? DriverId { get; set; }
    public string DriverName { get; set; } = string.Empty;
    public int? TripLogId { get; set; }
    public string? TripLogFolio { get; set; }
    public int? SettlementId { get; set; }
    public int? WarehouseId { get; set; }
    public int? FuelSupplierId { get; set; }
    public string? ExternalTicketFolio { get; set; }
    public decimal LitersPump { get; set; }
    public decimal LitersEcm { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal OdometerStart { get; set; }
    public decimal OdometerEnd { get; set; }
    public decimal EfficiencyKmPerLiter { get; set; }
    public string EcmDownloadSyncStatus { get; set; } = "SIN_ECM";

    // Auditoría Canónica
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Representa el registro de auditoría y cancelación de complementos Carta Porte ante el SAT (brwCartaPorteCancela.aspx - L703).
/// </summary>
public class CartaPorteCancellationAuditRecord
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int CartaPorteId { get; set; }
    public string UnitCode { get; set; } = string.Empty;
    public string DriverName { get; set; } = string.Empty;
    public string InvoiceFolio { get; set; } = string.Empty;
    public string FiscalUuid { get; set; } = string.Empty;
    public DateTime RequestDate { get; set; }
    public string CancellationReasonSat { get; set; } = "02";
    public string? SubstituteUuid { get; set; }
    public string? SatStatusCode { get; set; }
    public string? SatStatusMessage { get; set; }
    public string CancellationStatus { get; set; } = "SOLICITADO";
    public int? RegeneratedCartaPorteId { get; set; }
    public string? Notes { get; set; }

    // Auditoría Canónica
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
