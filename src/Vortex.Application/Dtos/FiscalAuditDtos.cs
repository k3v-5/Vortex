using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record SatDownloadRequestDto(
    int Id,
    int CompanyId,
    string RequestSatId,
    string RequestType,
    string Direction,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    string IssuerRfc,
    string ReceiverRfc,
    string Status,
    int SatStatusCode,
    string? SatStatusMessage,
    int PackagesCount,
    string? PackageIds,
    DateTime CreatedAtUtc,
    string CreatedBy);

public record CreateSatDownloadRequestCommand(
    int CompanyId,
    string RequestType, 
    string Direction,   
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    string? IssuerRfc,
    string? ReceiverRfc,
    string CreatedBy);

public record MetadataPackageItemDto(
    string Uuid,
    string IssuerRfc,
    string IssuerName,
    string ReceiverRfc,
    string ReceiverName,
    string PacRfc,
    DateTime IssueDateUtc,
    DateTime CertificationDateUtc,
    decimal TotalAmount,
    string VoucherType, 
    string SatStatus,   
    DateTime? CancellationDateUtc,
    string? CancellationStatus,
    string Currency,
    string? Series,
    string? Folio);

public record ImportMetadataPackageCommand(
    int CompanyId,
    int? DownloadRequestId,
    List<MetadataPackageItemDto> Records,
    string ImportedBy);

public record SatMetadataRecordDto(
    int Id,
    int CompanyId,
    int? DownloadRequestId,
    string Uuid,
    string IssuerRfc,
    string IssuerName,
    string ReceiverRfc,
    string ReceiverName,
    string PacRfc,
    DateTime IssueDateUtc,
    DateTime CertificationDateUtc,
    decimal TotalAmount,
    string VoucherType,
    string SatStatus,
    DateTime? CancellationDateUtc,
    string? CancellationStatus,
    string Currency,
    string? Series,
    string? Folio,
    DateTime CreatedAtUtc);

public record RunFiscalReconciliationCommand(
    int CompanyId,
    int FiscalYear,
    int FiscalMonth,
    string Direction, 
    string ExecutedBy);

public record FiscalReconciliationItemDto(
    int Id,
    int FiscalReconciliationId,
    string Uuid,
    string IssuerRfc,
    string IssuerName,
    string ReceiverRfc,
    string ReceiverName,
    string VoucherType,
    decimal SatAmount,
    decimal ErpAmount,
    decimal DifferenceAmount,
    string SatStatus,
    string ErpStatus,
    DateTime? SatCancellationDateUtc,
    string DiscrepancyType,
    string RiskLevel,
    string? BlacklistSituation,
    string RemediationRecommendation,
    bool IsResolved,
    string? ResolutionNotes);

public record FiscalReconciliationDto(
    int Id,
    int CompanyId,
    string Folio,
    int FiscalYear,
    int FiscalMonth,
    string Direction,
    DateTime ExecutionDateUtc,
    string Status,
    int TotalSatRecords,
    int TotalErpRecords,
    int MatchedRecordsCount,
    int DiscrepanciesCount,
    int CriticalRiskCount,
    decimal TotalAmountSat,
    decimal TotalAmountErp,
    decimal NetDiscrepancyAmount,
    string OverallRiskLevel,
    string? PolicyEvaluationRemarks,
    string? ExecutedBy,
    List<FiscalReconciliationItemDto> Items);

public record RegisterBlacklistRecordCommand(
    string Rfc,
    string LegalName,
    string ListType,           
    string TaxpayerSituation,   
    string? OfficialNoticeNumberPresumed,
    DateTime? NoticeDatePresumedUtc,
    string? OfficialNoticeNumberDefinitive,
    DateTime? NoticeDateDefinitiveUtc,
    DateTime DofPublicationDateUtc,
    DateTime SatPortalPublicationDateUtc,
    string? DofPublicationUrl,
    string? LegalClearanceFileNumber,
    string CreatedBy);

public record SatBlacklistRecordDto(
    int Id,
    string Rfc,
    string LegalName,
    string ListType,
    string TaxpayerSituation,
    string? OfficialNoticeNumberPresumed,
    DateTime? NoticeDatePresumedUtc,
    string? OfficialNoticeNumberDefinitive,
    DateTime? NoticeDateDefinitiveUtc,
    DateTime DofPublicationDateUtc,
    DateTime SatPortalPublicationDateUtc,
    string? DofPublicationUrl,
    string? LegalClearanceFileNumber,
    bool IsActiveRisk,
    DateTime CreatedAtUtc);

public record AuditVendorRequestDto(
    int CompanyId,
    string Rfc,
    string BusinessName,
    string AuditorUser);

public record FiscalRiskAssessmentDto(
    string Rfc,
    string BusinessName,
    string RiskLevel,
    bool IsBlocked,
    string BlockingReason,
    int ActiveSatCancelledInvoices,
    decimal FiscalExposureAmount,
    string BlacklistStatus,
    string PolicyApplied,
    DateTime EvaluationDateUtc);
