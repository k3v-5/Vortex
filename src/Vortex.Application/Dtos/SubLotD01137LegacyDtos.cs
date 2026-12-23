using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// ============================================================================
// L704 - brwcasetas.aspx: Catálogo de Casetas y Autopistas
// ============================================================================
public record HighwayTollBoothItemLegacyDto(
    int Id,
    int CompanyId,
    string TollBoothCode,
    string TollBoothName,
    string HighwayName,
    string ConcessionaireName,
    decimal BaseTollAmount,
    string TagType,
    string Status,
    string? Notes,
    DateTime CreatedAtUtc,
    string CreatedBy);

public record SaveHighwayTollBoothLegacyRequest(
    int Id,
    int CompanyId,
    string TollBoothCode,
    string TollBoothName,
    string HighwayName,
    string ConcessionaireName,
    decimal BaseTollAmount,
    string TagType,
    string Status,
    string? Notes,
    string User);

// ============================================================================
// L705 - brwCasetasAutorizar.aspx: Autorización de Casetas para Liquidar
// ============================================================================
public record TollBoothExpenseAuthorizationItemLegacyDto(
    int Id,
    int CompanyId,
    int TripLogId,
    string TripLogFolio,
    string TollBoothName,
    string TicketFolio,
    decimal NetAmount,
    string AuthorizationStatus,
    string? RequestEmailRecipient,
    string? AuthorizedBy,
    DateTime? AuthorizationDateUtc,
    string? Notes,
    DateTime CreatedAtUtc,
    string CreatedBy);

public record SaveTollBoothTicketFolioLegacyRequest(
    int Id,
    int CompanyId,
    string TicketFolio,
    decimal NetAmount,
    string User);

public record RequestTollBoothAuthorizationLegacyRequest(
    int CompanyId,
    int TripLogId,
    string TripLogFolio,
    string RecipientEmail,
    string? CcEmail,
    string User);

// ============================================================================
// L706 - brwCasetasCFDI.aspx: Conciliación de Comprobantes CFDI de Casetas
// ============================================================================
public record TollConcessionCfdiReconciliationItemLegacyDto(
    int Id,
    int CompanyId,
    int TripLogId,
    int TollExpenseId,
    int CfdiInvoiceId,
    string FiscalUuid,
    string Series,
    string Folio,
    string ConcessionaireRfc,
    decimal ExpenseAmount,
    decimal CfdiAmount,
    decimal VarianceAmount,
    decimal TolerancePercentage,
    string ReconciliationStatus,
    string? Notes,
    DateTime CreatedAtUtc,
    string CreatedBy);

public record LinkTollCfdiExpenseLegacyRequest(
    int CompanyId,
    int TripLogId,
    int TollExpenseId,
    int CfdiInvoiceId,
    string FiscalUuid,
    string Series,
    string Folio,
    string ConcessionaireRfc,
    decimal ExpenseAmount,
    decimal CfdiAmount,
    string User);

public record DeleteTollCfdiRelationLegacyRequest(
    int Id,
    int CompanyId,
    bool DeleteAllForTrip,
    string User);

// ============================================================================
// L707 - brwCasetasCFDIAutorizar.aspx: Autorización Directiva de CFDI Casetas
// ============================================================================
public record TollCfdiAuthorizationItemLegacyDto(
    int Id,
    int CompanyId,
    int ReconciliationId,
    string TripLogFolio,
    string TicketFolio,
    string DriverName,
    decimal AuthorizedAmount,
    string AuthorizationStatus,
    string AuthorizedBy,
    DateTime AuthorizationDateUtc,
    string? Notes,
    DateTime CreatedAtUtc,
    string CreatedBy);

public record AuthorizeTollCfdiReconciliationBatchLegacyRequest(
    int CompanyId,
    IReadOnlyList<int> ReconciliationIds,
    int AuthorizeAction, // 1: Autorizar, 0: Rechazar
    string User);

// ============================================================================
// L708 - brwCasetasCFDIComp.aspx: Expediente Digital Complementario CFDI Casetas
// ============================================================================
public record TollConcessionCfdiComplementItemLegacyDto(
    int Id,
    int CompanyId,
    int ReconciliationId,
    string TripLogFolio,
    string TicketFolio,
    string FiscalUuid,
    string? PdfStoragePath,
    string? XmlStoragePath,
    bool HasPdfAttachment,
    bool HasXmlAttachment,
    string ValidationStatus,
    string? Notes,
    DateTime CreatedAtUtc,
    string CreatedBy);

public record UploadTollCfdiEvidenceLegacyRequest(
    int CompanyId,
    int ReconciliationId,
    string TripLogFolio,
    string TicketFolio,
    string FiscalUuid,
    string? PdfStoragePath,
    string? XmlStoragePath,
    string User);

// ============================================================================
// L709 - brwcasetasiavecobradas.aspx: Cruces de Peaje Cobrados con TAG / IAVE
// ============================================================================
public record TollElectronicTagCrossingItemLegacyDto(
    int Id,
    int CompanyId,
    string TagIdentifier,
    string UnitCode,
    DateTime CrossingDateUtc,
    string TollPlazaCode,
    string TollPlazaName,
    decimal ChargedAmount,
    decimal BalanceAfterCrossing,
    string CrossingStatus,
    string? ExternalTransactionId,
    DateTime CreatedAtUtc,
    string CreatedBy);

public record RegisterTollElectronicTagCrossingLegacyRequest(
    int CompanyId,
    string TagIdentifier,
    string UnitCode,
    DateTime CrossingDateUtc,
    string TollPlazaCode,
    string TollPlazaName,
    decimal ChargedAmount,
    decimal BalanceAfterCrossing,
    string? ExternalTransactionId,
    string User);
