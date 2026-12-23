using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// =================================================================================================
// L836: brwexpedientedocumentalproveedores.aspx -> stp_ExpedienteDocumentalProveedores_Browser_v1
// =================================================================================================

public record VendorComplianceDocumentLegacyDto(
    int Id,
    int CompanyId,
    int VendorId,
    string VendorName,
    string VendorRfc,
    string DocumentType,
    string DocumentFolio,
    string FileName,
    string Sha256Hash,
    DateTime IssueDateUtc,
    DateTime ExpiryDateUtc,
    bool IsExpired,
    string VerificationStatus,
    string? VerifiedBy,
    string? ComplianceNotes);

public record UpsertVendorComplianceDocumentLegacyRequest(
    int Id,
    int CompanyId,
    int VendorId,
    string VendorName,
    string VendorRfc,
    string DocumentType,
    string DocumentFolio,
    string FileName,
    string? Sha256Hash,
    DateTime IssueDateUtc,
    DateTime ExpiryDateUtc,
    string? ComplianceNotes,
    string User = "SYSTEM");

public record VerifyVendorComplianceDocumentLegacyRequest(
    int CompanyId,
    int DocumentId,
    bool Approved,
    string? ComplianceNotes,
    string VerifiedBy = "SYSTEM");

// =================================================================================================
// L837: brwFacturacionPendientes_R2.aspx -> stp_FacturacionPendientes_17 / Proformas / Prefactura
// =================================================================================================

public record PendingVinBillingItemLegacyDto(
    int Id,
    int CompanyId,
    int ClienteId,
    string ClienteFactura,
    string CorridorType,
    string DistributorName,
    string FolioBitacora,
    int IdOrdenOperativa,
    DateTime FechaOrdenUtc,
    string LocalidadOrigen,
    string LocalidadDestino,
    string UltimoDestino,
    string Referencia,
    int IdVin,
    string Vin,
    decimal Importe,
    string Moneda,
    decimal KmCliente,
    string TarifaRutaMostrar,
    string CartaPorteFolio,
    int? PreInvoiceFolio);

public record PendingVinBillingQueryResultLegacyDto(
    int TotalRows,
    decimal TotalImporte,
    decimal TotalKmCliente,
    List<PendingVinBillingItemLegacyDto> Items);

public record UpsertPendingVinBillingItemLegacyRequest(
    int Id,
    int CompanyId,
    int ClienteId,
    string ClienteFactura,
    string CorridorType,
    string DistributorName,
    string FolioBitacora,
    int IdOrdenOperativa,
    DateTime FechaOrdenUtc,
    string LocalidadOrigen,
    string LocalidadDestino,
    string UltimoDestino,
    string Referencia,
    int IdVin,
    string Vin,
    decimal Importe,
    string Moneda,
    decimal KmCliente,
    string TarifaRutaMostrar,
    string CartaPorteFolio);

public record GeneratePreInvoiceFromPendingVinsLegacyRequest(
    int CompanyId,
    int ClienteId,
    List<int> VinIds,
    string User = "SYSTEM");

public record GeneratePreInvoiceFromPendingVinsLegacyResultDto(
    int PreInvoiceFolio,
    int BilledVinCount,
    decimal TotalBilledAmount);

public record RecalculatePendingVinTariffsLegacyRequest(
    int CompanyId,
    List<int> VinIds,
    decimal MultiplierFactor,
    string User = "SYSTEM");

public record MatchUploadedVinsLegacyRequest(
    int CompanyId,
    int ClienteId,
    List<string> UploadedVins);

public record MatchUploadedVinsLegacyResultDto(
    int TotalUploaded,
    List<int> FoundVinIds,
    List<string> FoundVins,
    List<string> DuplicateVins,
    List<string> NotFoundVins);

// =================================================================================================
// L838-L839: brwfacturasPorTimbrar.aspx & brwfacturasPorTimbrarNissan.aspx
// =================================================================================================

public record PendingStampPreInvoiceLegacyDto(
    int Id,
    int CompanyId,
    int CustomerId,
    string ClientChannel,
    string Serie,
    string Folio,
    string CustomerName,
    string CustomerRfc,
    string OriginCity,
    string DestinationCity,
    string OriginDistributor,
    string DestinationDistributor,
    DateTime IssueDateUtc,
    decimal BaseAmount,
    decimal FuelAdjustmentAmount,
    decimal TotalAmount,
    bool HasAddenda,
    bool HasCartaPorteComplement,
    string? AddendaType,
    string? SupportDocumentFolio,
    string Status);

public record UpsertPendingStampPreInvoiceLegacyRequest(
    int Id,
    int CompanyId,
    int CustomerId,
    string ClientChannel,
    string Serie,
    string Folio,
    string CustomerName,
    string CustomerRfc,
    string OriginCity,
    string DestinationCity,
    string OriginDistributor,
    string DestinationDistributor,
    DateTime IssueDateUtc,
    decimal BaseAmount,
    decimal FuelAdjustmentAmount,
    bool HasAddenda,
    bool HasCartaPorteComplement,
    string? AddendaType);

public record AttachSupportToPendingStampPreInvoiceLegacyRequest(
    int CompanyId,
    int PreInvoiceId,
    string SupportFileName,
    string FileExtension,
    string User = "SYSTEM");

// =================================================================================================
// L840: brwFiniquitoReporteTimbrado.aspx -> stp_FiniquitoReporteTimbrado / Timbrado / Cancelación
// =================================================================================================

public record SettlementCfdiStampReportLegacyDto(
    int Id,
    int CompanyId,
    string SettlementFolio,
    string Serie,
    string PayrollPeriodCode,
    string EmployeeCode,
    string EmployeeFullName,
    string EmployeeRfc,
    int? DepositBatchId,
    string? BankReference,
    decimal GrossAmount,
    decimal TotalDeductions,
    decimal NetSettlementAmount,
    string StampStatus,
    string? FiscalUuid,
    string? PacName,
    DateTime? StampedAtUtc,
    DateTime? CancelSentAtUtc,
    string? PdfDocumentName,
    string? LastStampError);

public record UpsertSettlementCfdiReportItemLegacyRequest(
    int Id,
    int CompanyId,
    string SettlementFolio,
    string Serie,
    string PayrollPeriodCode,
    string EmployeeCode,
    string EmployeeFullName,
    string EmployeeRfc,
    int? DepositBatchId,
    string? BankReference,
    decimal GrossAmount,
    decimal TotalDeductions,
    string? PacName);

public record StampSettlementCfdiLegacyRequest(
    int CompanyId,
    List<int> SettlementIds,
    string? PacName,
    string User = "SYSTEM");

public record CancelSettlementCfdiLegacyRequest(
    int CompanyId,
    List<int> SettlementIds,
    string CancellationReasonCode,
    string User = "SYSTEM");

public record RecordSettlementStampErrorLegacyRequest(
    int CompanyId,
    int SettlementId,
    string ErrorMessage,
    string User = "SYSTEM");

public record SettlementCfdiDocumentPacketLegacyDto(
    int SettlementId,
    string SettlementFolio,
    bool HasPdf,
    bool HasXml,
    string PdfFileName,
    string XmlFileName,
    string? FiscalUuid);

// =================================================================================================
// L841: brwflujoefectivosemanal.aspx -> stp_FlujoEfectivoSemanal_Browser_v1
// =================================================================================================

public record WeeklyCashFlowForecastLegacyDto(
    int Id,
    int CompanyId,
    DateTime ForecastDateUtc,
    int WeekYear,
    int WeekNumber,
    string FlowType,
    string Category,
    decimal ProjectedAmount,
    decimal RealizedAmount,
    decimal Variance,
    string CertaintyLevel,
    string Status,
    string Description);

public record WeeklyCashFlowSummaryLegacyDto(
    decimal TotalProjectedInflow,
    decimal TotalProjectedOutflow,
    decimal NetProjectedFlow,
    decimal NetRealizedFlow,
    decimal TotalVariance,
    List<WeeklyCashFlowForecastLegacyDto> Items);

public record UpsertWeeklyCashFlowForecastLegacyRequest(
    int Id,
    int CompanyId,
    DateTime ForecastDateUtc,
    int WeekYear,
    int WeekNumber,
    string FlowType,
    string Category,
    decimal ProjectedAmount,
    decimal RealizedAmount,
    string CertaintyLevel,
    string Status,
    string Description,
    string User = "SYSTEM");
