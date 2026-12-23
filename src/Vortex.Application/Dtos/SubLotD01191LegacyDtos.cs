using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// L1028: brwRelacionViajeFacturasProveedoresE.aspx
public record CarrierTripAuthorizationCandidateLegacyDto(
    int AssignmentId,
    int CarrierId,
    string AssignmentFolio,
    string OriginCity,
    string DestinationCity,
    decimal AgreedFreightRate,
    int LinkedInvoicesCount,
    string Status);

public record BatchTripIdsLegacyRequest(
    int CompanyId,
    IReadOnlyList<int> AssignmentIds,
    string? User = null);

public record BatchTripAuthorizationResultLegacyDto(
    int ProcessedTripsCount,
    int AuthorizedInvoicesCount,
    string Message);

// L1029: brwReporteAdjuntosDeEntregas.aspx
public record DeliveryAttachmentReportItemLegacyDto(
    int TripMasterLogId,
    int AssignmentOrderId,
    string FolioBitacora,
    string UnitEconomicNumber,
    string PrimaryOperatorName,
    string OriginTerminal,
    string DestinationTerminal,
    string EvidencesStatus,
    bool HasDocuments,
    bool IsMesaControlReleased,
    bool IsCollectionsReleased,
    string TripStatus);

public record SaveTripLiberationCheckLegacyRequest(
    int CompanyId,
    int TripMasterLogId,
    bool IsChecked,
    string LiberationType,
    string? Comments = null,
    string? User = null);

public record BatchLiberateTripsLegacyRequest(
    int CompanyId,
    IReadOnlyList<int> TripMasterLogIds,
    string? User = null);

// L1030: brwReporteadorHyundai.aspx
public record HyundaiEdiControlItemLegacyDto(
    int VinMasterId,
    string Vin,
    string OemManufacturer,
    int? AssignmentId,
    string AssignmentFolio,
    string DriverName,
    string UnitEconomicNumber,
    string CurrentStatus,
    bool IsEdiReported,
    DateTime? LastUpdatedUtc);

public record BatchMarkHyundaiEdiReportedLegacyRequest(
    int CompanyId,
    IReadOnlyList<int> VinMasterIds,
    string? User = null);

// L1031 & L1032: brwReporteAgrupacionRecibosAmarradores.aspx & brwReporteAgrupadoNominaAmarradores.aspx
public record CargoLashingGroupedReceiptItemLegacyDto(
    int ReceiptId,
    int PeriodId,
    int WorkerId,
    string WorkerName,
    string EmployeeNumber,
    DateTime ReceiptDate,
    decimal GrossPerceptions,
    decimal TotalDeductions,
    decimal NetPayment,
    string Status,
    string? MailStatus);

public record CargoLashingGroupedReceiptsReportLegacyDto(
    string Mode,
    bool ShowXmlPdfMailColumns,
    int TotalCount,
    decimal TotalPerceptions,
    decimal TotalDeductions,
    decimal TotalNetPayment,
    IReadOnlyList<CargoLashingGroupedReceiptItemLegacyDto> Items);

public record BatchCargoLashingReceiptIdsLegacyRequest(
    int CompanyId,
    IReadOnlyList<int> ReceiptIds,
    string? User = null);

public record UpdateCargoLashingMailStatusLegacyRequest(
    int CompanyId,
    int ReceiptId,
    bool Sent,
    string? MailMessage = null);

public record CargoLashingGroupedPayrollSummaryLegacyDto(
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    int ReceiptsCount,
    decimal TotalTaxablePerceptions,
    decimal TotalGuaranteedAdjustments,
    decimal TotalDeductions,
    decimal TotalNetPayment);

// L1033: brwReporteAnticiposGastosViaje.aspx
public record TravelExpenseAdvanceReportItemLegacyDto(
    int AdvanceId,
    string AdvanceNumber,
    int AssignmentOrderId,
    string TripReference,
    int OperatorId,
    string OperatorName,
    decimal Amount,
    string Currency,
    string DisbursementMethod,
    string RecipientAccount,
    string RecipientBank,
    int ConceptId,
    string Status,
    bool HasBankAccount,
    bool HasAccountingReference,
    string RowColorHex,
    DateTime CreatedAtUtc);

public record TravelExpenseAdvanceReportResultLegacyDto(
    DateTime EffectiveStartDateUtc,
    DateTime EffectiveEndDateUtc,
    int TotalCount,
    decimal TotalAmount,
    int HighlightedMissingConfigCount,
    IReadOnlyList<TravelExpenseAdvanceReportItemLegacyDto> Items);
