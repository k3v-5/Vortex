using System;

namespace Vortex.Domain.Entities;

/// <summary>
/// Detalle de correos y adjuntos de facturación (Legacy dbo.e_pricing_BandejaCorreo / dbo.e_pricing_BandejaCorreoAdjuntos).
/// brwBandejaCorreoDetalle.aspx (L680).
/// </summary>
public class EmailOutboxDetailAttachmentRecord
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int MailBoxId { get; set; }
    public string SenderEmail { get; set; } = string.Empty;
    public string RecipientEmail { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public DateTime ReceivedDate { get; set; }
    public bool HasAttachments { get; set; }
    public bool IsRead { get; set; }
    public DateTime? ReadAtUtc { get; set; }
    public string? ReadBy { get; set; }
    public string AttachmentFileName { get; set; } = string.Empty;
    public string AttachmentFileType { get; set; } = string.Empty;
    public long AttachmentFileSize { get; set; }
    public int? InvoiceId { get; set; }
    public int? CustomerVendorId { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Cartera y límites de crédito de beneficiarios/clientes (Legacy dbo.e_Beneficiarios / dbo.e_CarteraClientes).
/// brwbeneficiario.aspx (L681).
/// </summary>
public class BeneficiaryCustomerPortfolioRecord
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string BeneficiaryCode { get; set; } = string.Empty;
    public string BeneficiaryName { get; set; } = string.Empty;
    public string TaxId { get; set; } = string.Empty;
    public string BeneficiaryType { get; set; } = "PROVEEDOR";
    public decimal CreditLimit { get; set; }
    public int CreditDays { get; set; }
    public decimal CurrentBalance { get; set; }
    public decimal OverdueBalance { get; set; }
    public string PaymentTerms { get; set; } = string.Empty;
    public string BankName { get; set; } = string.Empty;
    public string BankAccount { get; set; } = string.Empty;
    public string Clabe { get; set; } = string.Empty;
    public string ContactEmail { get; set; } = string.Empty;
    public string ContactPhone { get; set; } = string.Empty;
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Expediente digital y adjuntos de beneficiarios (Legacy dbo.e_BeneficiarioAdjuntos).
/// brwbeneficiarioadjunto.aspx (L682).
/// </summary>
public class BeneficiaryAttachmentRecord
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int BeneficiaryId { get; set; }
    public string DocumentType { get; set; } = string.Empty;
    public string DocumentName { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public string FileExtension { get; set; } = string.Empty;
    public long FileSizeBytes { get; set; }
    public string StoragePath { get; set; } = string.Empty;
    public DateTime UploadedAtUtc { get; set; } = DateTime.UtcNow;
    public string UploadedBy { get; set; } = "System";
    public bool IsVerified { get; set; }
    public DateTime? VerifiedAtUtc { get; set; }
    public string? VerifiedBy { get; set; }
    public string? VerificationNotes { get; set; }
    public DateTime? ExpirationDate { get; set; }
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Auditoría de cancelación de viajes y tramos (Legacy dbo.e_Bitacora_Cancelacion).
/// brwBitacoraCancelacion.aspx (L683).
/// </summary>
public class TripCancellationAuditLogRecord
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int TripId { get; set; }
    public string TripFolio { get; set; } = string.Empty;
    public int UnitId { get; set; }
    public string UnitNumber { get; set; } = string.Empty;
    public int OperatorId { get; set; }
    public string OperatorName { get; set; } = string.Empty;
    public string CancellationReasonCode { get; set; } = string.Empty;
    public string CancellationReasonDescription { get; set; } = string.Empty;
    public string CancelledBy { get; set; } = "System";
    public DateTime CancellationDate { get; set; } = DateTime.UtcNow;
    public string OriginLocation { get; set; } = string.Empty;
    public string DestinationLocation { get; set; } = string.Empty;
    public decimal RecoveredFuelLiters { get; set; }
    public decimal CancellationCost { get; set; }
    public bool IsFuelVoucherCancelled { get; set; }
    public string Status { get; set; } = "CANCELADO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Bitácora de descargas y auditoría ECM de motor (Legacy dbo.e_DocumentosDescargaECM).
/// brwBitacoraECM.aspx (L684).
/// </summary>
public class EngineControlModuleDownloadLogRecord
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int UnitId { get; set; }
    public string UnitNumber { get; set; } = string.Empty;
    public DateTime DownloadDate { get; set; }
    public string EngineSerialNumber { get; set; } = string.Empty;
    public decimal OdometerKm { get; set; }
    public decimal TotalOperatingHours { get; set; }
    public decimal IdleHours { get; set; }
    public decimal TotalFuelConsumedLiters { get; set; }
    public decimal IdleFuelConsumedLiters { get; set; }
    public decimal AverageFuelYieldKmPerLiter { get; set; }
    public decimal MaxSpeedKmH { get; set; }
    public int PanicBrakingCount { get; set; }
    public int ActiveFaultCodesCount { get; set; }
    public string Status { get; set; } = "PROCESADO";
    public string DownloadTechnician { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Bitácora de Horas de Servicio y cumplimiento ELD NOM-087 (Legacy dbo.e_BitacoraHorasServicioELD).
/// brwbitacorahorasservicioeld.aspx (L685).
/// </summary>
public class ElectronicLoggingDeviceHoursOfServiceLogRecord
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int OperatorId { get; set; }
    public string OperatorName { get; set; } = string.Empty;
    public int UnitId { get; set; }
    public string UnitNumber { get; set; } = string.Empty;
    public DateTime LogDate { get; set; }
    public string DutyStatus { get; set; } = "DRIVING";
    public DateTime EventStartUtc { get; set; }
    public DateTime? EventEndUtc { get; set; }
    public int DurationMinutes { get; set; }
    public int CumulativeDrivingMinutes { get; set; }
    public int CumulativeShiftMinutes { get; set; }
    public bool IsMandatoryBreakTaken { get; set; }
    public bool HasViolation { get; set; }
    public string? ViolationType { get; set; }
    public string LocationGps { get; set; } = string.Empty;
    public string Status { get; set; } = "VALIDO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
