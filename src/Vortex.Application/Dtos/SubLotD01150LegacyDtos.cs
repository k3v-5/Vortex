using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// L782: brwContabilizarCXPMasivamente.aspx
public record UpsertBatchCxpQueueItemLegacyRequest(
    int CompanyId,
    string SupplierName,
    string? Series,
    string Folio,
    string? FiscalUuid,
    string? PolicyId,
    DateTime InvoiceDateUtc,
    decimal TotalAmount,
    string User);

public record ProcessBatchCxpAccountingLegacyRequest(
    int CompanyId,
    List<int> QueueItemIds,
    string User);

public record BatchCxpAccountingResultRowLegacyDto(
    int Id,
    string SupplierName,
    string Series,
    string Folio,
    string FiscalUuid,
    string? PolicyId,
    string Status,
    string Message);

public record BatchCxpAccountingSummaryLegacyDto(
    int TotalSelected,
    int ProcessedSuccessCount,
    string SummaryMessage,
    List<BatchCxpAccountingResultRowLegacyDto> Results);

// L783: brwContactosCRM.aspx
public record SaveCrmContactDirectoryLegacyRequest(
    int CompanyId,
    int? ContactId,
    int CrmCompanyId,
    string CrmCompanyName,
    int? LocationId,
    string? LocationName,
    string ContactName,
    string ContactType,
    string? Email,
    string? Phone,
    string? SalesRepName,
    string? ServiceType,
    string User);

public record CrmContactDirectoryLegacyDto(
    int Id,
    int CompanyId,
    int CrmCompanyId,
    string CrmCompanyName,
    int? LocationId,
    string? LocationName,
    string ContactName,
    string ContactType,
    string? Email,
    string? Phone,
    string? SalesRepName,
    string? ServiceType,
    bool IsActive);

public record CreateCrmContactTaskOrNoteLegacyRequest(
    int CompanyId,
    int CrmContactId,
    string EntryKind,
    string Description,
    DateTime? ScheduledDateUtc,
    string? LocationOrPlace,
    string User);

public record CloseCrmContactTaskLegacyRequest(
    int CompanyId,
    int TaskId,
    int DurationMinutes,
    string ClosingComment,
    int AttachmentCount,
    string User);

public record CrmContactTaskFollowUpLegacyDto(
    int Id,
    int CrmContactId,
    string EntryKind,
    string Description,
    DateTime ScheduledDateUtc,
    string? LocationOrPlace,
    string Status,
    int DurationMinutes,
    string? ClosingComment,
    int AttachmentCount);

// L784: brwcontrarecibofact.aspx
public record UpsertVendorInvoiceReceiptVoucherLegacyRequest(
    int CompanyId,
    string ReceiptFolio,
    string BeneficiaryName,
    string? TerminalCode,
    DateTime IssueDateUtc,
    DateTime? DueDateUtc,
    string? PdfTemplateCode,
    int InvoiceCount,
    decimal Subtotal,
    decimal IvaAmount,
    decimal RetentionAmount,
    string User);

public record VendorInvoiceReceiptVoucherLegacyDto(
    int Id,
    int CompanyId,
    string ReceiptFolio,
    string BeneficiaryName,
    string TerminalCode,
    DateTime IssueDateUtc,
    DateTime? DueDateUtc,
    string PdfTemplateCode,
    int InvoiceCount,
    decimal Subtotal,
    decimal IvaAmount,
    decimal RetentionAmount,
    decimal TotalAmount,
    string Status,
    string PdfAttachmentFileName,
    DateTime? EmailSentUtc);

// L785: brwcontrolpuertasgate.aspx
public record RegisterYardGateCheckInLegacyRequest(
    int CompanyId,
    string UnitNumber,
    string? TrailerNumber,
    string YardName,
    string GateNumber,
    string DriverName,
    string? SealNumber,
    DateTime? CheckInUtc,
    string User);

public record RegisterYardGateCheckOutLegacyRequest(
    int CompanyId,
    int MovementId,
    DateTime? CheckOutUtc,
    string User);

public record YardGateUnitMovementLegacyDto(
    int Id,
    int CompanyId,
    string UnitNumber,
    string? TrailerNumber,
    string YardName,
    string GateNumber,
    string DriverName,
    string? SealNumber,
    DateTime CheckInUtc,
    DateTime? CheckOutUtc,
    string Status);

// L786: brwConvenioDetalleRuta.aspx
public record AddAgreementRouteSegmentLegacyRequest(
    int CompanyId,
    int AgreementId,
    int? OrderId,
    int SegmentId,
    string OriginName,
    string DestinationName,
    string LoadType,
    string MovementType,
    int? MovementCategoryId,
    decimal Kilometers,
    decimal TollAmount,
    bool HasTollAgreement,
    bool IsReturnSegment,
    bool IsConfirmed,
    int EvidenceCount,
    bool HasUnstampedOrders,
    bool InsertAtBeginning,
    string User);

public record ReorderAgreementRouteSegmentLegacyRequest(
    int CompanyId,
    int RouteSegmentRecordId,
    string Direction,
    string User);

public record AgreementRouteSegmentLegacyDto(
    int Id,
    int AgreementId,
    int? OrderId,
    int SegmentId,
    string OriginName,
    string DestinationName,
    string LoadType,
    string MovementType,
    int? MovementCategoryId,
    int DisplayOrder,
    decimal Kilometers,
    decimal TollAmount,
    bool HasTollAgreement,
    bool IsReturnSegment,
    bool IsConfirmed,
    int EvidenceCount);

public record AgreementRouteDetailSummaryLegacyDto(
    int AgreementId,
    List<AgreementRouteSegmentLegacyDto> Segments,
    decimal TotalKilometers,
    decimal TotalTollsAmount,
    decimal CashTollsAmount);

// L787: brwconveniosaliados.aspx
public record UpsertAllyCarrierAgreementLegacyRequest(
    int CompanyId,
    string AgreementCode,
    string AllyCarrierName,
    string OriginName,
    string DestinationName,
    string UnitCategory,
    decimal AgreedFreightRate,
    string? CurrencyCode,
    DateTime EffectiveFromUtc,
    DateTime? EffectiveToUtc,
    bool IsActive,
    string User);

public record AllyCarrierAgreementLegacyDto(
    int Id,
    int CompanyId,
    string AgreementCode,
    string AllyCarrierName,
    string OriginName,
    string DestinationName,
    string UnitCategory,
    decimal AgreedFreightRate,
    string CurrencyCode,
    DateTime EffectiveFromUtc,
    DateTime? EffectiveToUtc,
    string Status,
    bool IsActive);
