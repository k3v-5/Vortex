using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// 1. Bandeja Correo Detalle (L680)
public record EmailOutboxFilterRequest(
    int CompanyId,
    int? MailBoxId = null,
    string? Search = null,
    bool? HasAttachments = null,
    bool? IsRead = null);

public record EmailOutboxItemDto(
    int Id,
    int CompanyId,
    int MailBoxId,
    string SenderEmail,
    string RecipientEmail,
    string Subject,
    string Body,
    DateTime ReceivedDate,
    bool HasAttachments,
    bool IsRead,
    DateTime? ReadAtUtc,
    string? ReadBy,
    string AttachmentFileName,
    string AttachmentFileType,
    long AttachmentFileSize,
    int? InvoiceId,
    int? CustomerVendorId);

public record AttachFileToEmailRequest(
    int CompanyId,
    int EmailId,
    string AttachmentFileName,
    string AttachmentFileType,
    long AttachmentFileSize,
    int? InvoiceId);

public record MarkEmailAsReadRequest(
    int CompanyId,
    int EmailId,
    string ReadBy);

// 2. Beneficiarios y Cartera (L681)
public record BeneficiaryPortfolioFilterRequest(
    int CompanyId,
    string? BeneficiaryType = null,
    string? Search = null,
    string? Status = null);

public record BeneficiaryPortfolioItemDto(
    int Id,
    int CompanyId,
    string BeneficiaryCode,
    string BeneficiaryName,
    string TaxId,
    string BeneficiaryType,
    decimal CreditLimit,
    int CreditDays,
    decimal CurrentBalance,
    decimal OverdueBalance,
    string PaymentTerms,
    string BankName,
    string BankAccount,
    string Clabe,
    string ContactEmail,
    string ContactPhone,
    string Status);

public record UpdateBeneficiaryCreditTermsRequest(
    int CompanyId,
    int BeneficiaryId,
    decimal CreditLimit,
    int CreditDays,
    string PaymentTerms);

// 3. Beneficiario Adjuntos (L682)
public record BeneficiaryAttachmentFilterRequest(
    int CompanyId,
    int? BeneficiaryId = null,
    string? DocumentType = null,
    bool? IsVerified = null);

public record BeneficiaryAttachmentItemDto(
    int Id,
    int CompanyId,
    int BeneficiaryId,
    string DocumentType,
    string DocumentName,
    string FileName,
    string FileExtension,
    long FileSizeBytes,
    string StoragePath,
    DateTime UploadedAtUtc,
    string UploadedBy,
    bool IsVerified,
    DateTime? VerifiedAtUtc,
    string? VerifiedBy,
    string? VerificationNotes,
    DateTime? ExpirationDate,
    string Status);

public record UploadBeneficiaryAttachmentRequest(
    int CompanyId,
    int BeneficiaryId,
    string DocumentType,
    string DocumentName,
    string FileName,
    string FileExtension,
    long FileSizeBytes,
    string StoragePath,
    string UploadedBy,
    DateTime? ExpirationDate);

public record VerifyBeneficiaryAttachmentRequest(
    int CompanyId,
    int AttachmentId,
    bool IsApproved,
    string? VerificationNotes,
    string VerifiedBy);

// 4. Bitácora Cancelación (L683)
public record TripCancellationAuditFilterRequest(
    int CompanyId,
    int? UnitId = null,
    int? OperatorId = null,
    DateTime? StartDate = null,
    DateTime? EndDate = null,
    string? CancellationReasonCode = null);

public record TripCancellationAuditItemDto(
    int Id,
    int CompanyId,
    int TripId,
    string TripFolio,
    int UnitId,
    string UnitNumber,
    int OperatorId,
    string OperatorName,
    string CancellationReasonCode,
    string CancellationReasonDescription,
    string CancelledBy,
    DateTime CancellationDate,
    string OriginLocation,
    string DestinationLocation,
    decimal RecoveredFuelLiters,
    decimal CancellationCost,
    bool IsFuelVoucherCancelled,
    string Status);

public record CancelTripWithAuditRequest(
    int CompanyId,
    int TripId,
    string TripFolio,
    int UnitId,
    string UnitNumber,
    int OperatorId,
    string OperatorName,
    string CancellationReasonCode,
    string CancellationReasonDescription,
    string CancelledBy,
    string OriginLocation,
    string DestinationLocation,
    decimal RecoveredFuelLiters,
    decimal CancellationCost,
    bool CancelFuelVouchers);

// 5. Bitácora ECM Descargas (L684)
public record EcmDownloadLogFilterRequest(
    int CompanyId,
    int? UnitId = null,
    DateTime? StartDate = null,
    DateTime? EndDate = null,
    string? Status = null);

public record EcmDownloadLogItemDto(
    int Id,
    int CompanyId,
    int UnitId,
    string UnitNumber,
    DateTime DownloadDate,
    string EngineSerialNumber,
    decimal OdometerKm,
    decimal TotalOperatingHours,
    decimal IdleHours,
    decimal TotalFuelConsumedLiters,
    decimal IdleFuelConsumedLiters,
    decimal AverageFuelYieldKmPerLiter,
    decimal MaxSpeedKmH,
    int PanicBrakingCount,
    int ActiveFaultCodesCount,
    string Status,
    string DownloadTechnician,
    string FileName);

public record RegisterEcmEngineDownloadRecordRequest(
    int CompanyId,
    int UnitId,
    string UnitNumber,
    DateTime DownloadDate,
    string EngineSerialNumber,
    decimal OdometerKm,
    decimal TotalOperatingHours,
    decimal IdleHours,
    decimal TotalFuelConsumedLiters,
    decimal IdleFuelConsumedLiters,
    decimal AverageFuelYieldKmPerLiter,
    decimal MaxSpeedKmH,
    int PanicBrakingCount,
    int ActiveFaultCodesCount,
    string DownloadTechnician,
    string FileName);

// 6. Horas de Servicio ELD (L685)
public record EldHoursOfServiceFilterRequest(
    int CompanyId,
    int? OperatorId = null,
    int? UnitId = null,
    DateTime? StartDate = null,
    DateTime? EndDate = null,
    string? DutyStatus = null,
    bool? HasViolation = null);

public record EldHoursOfServiceItemDto(
    int Id,
    int CompanyId,
    int OperatorId,
    string OperatorName,
    int UnitId,
    string UnitNumber,
    DateTime LogDate,
    string DutyStatus,
    DateTime EventStartUtc,
    DateTime? EventEndUtc,
    int DurationMinutes,
    int CumulativeDrivingMinutes,
    int CumulativeShiftMinutes,
    bool IsMandatoryBreakTaken,
    bool HasViolation,
    string? ViolationType,
    string LocationGps,
    string Status);

public record RegisterEldDutyEventRequest(
    int CompanyId,
    int OperatorId,
    string OperatorName,
    int UnitId,
    string UnitNumber,
    DateTime LogDate,
    string DutyStatus,
    DateTime EventStartUtc,
    DateTime? EventEndUtc,
    int DurationMinutes,
    int CumulativeDrivingMinutes,
    int CumulativeShiftMinutes,
    bool IsMandatoryBreakTaken,
    string LocationGps);
