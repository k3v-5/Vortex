using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// L806: brwDetalleRuta.aspx
public record TripRouteDetailSegmentItemLegacyDto(
    int Id,
    int SegmentOrder,
    string SegmentName,
    string MovementType,
    decimal Kms,
    bool IsCriticalRoute,
    int? FoundRouteId);

public record TripRouteDetailTollItemLegacyDto(
    int Id,
    string SegmentName,
    string TollBoothName,
    decimal Amount,
    bool HasAgreement);

public record TripRouteDetailReportLegacyDto(
    int BitacoraId,
    string TripReference,
    decimal TotalSegmentKms,
    decimal LoadedDriverPayKms,
    decimal EmptyDriverPayKms,
    decimal TotalTollsAmount,
    decimal CashTollsAmount,
    decimal AgreementTollsAmount,
    IReadOnlyList<TripRouteDetailSegmentItemLegacyDto> Segments,
    IReadOnlyList<TripRouteDetailTollItemLegacyDto> Tolls);

public record UpsertTripRouteDetailLegacyRequest(
    int CompanyId,
    int BitacoraId,
    string TripReference,
    decimal LoadedDriverPayKms,
    decimal EmptyDriverPayKms,
    IReadOnlyList<TripRouteDetailSegmentInputLegacyDto> Segments,
    IReadOnlyList<TripRouteDetailTollInputLegacyDto> Tolls,
    string User);

public record TripRouteDetailSegmentInputLegacyDto(
    int SegmentOrder,
    string SegmentName,
    string MovementType,
    decimal Kms,
    bool IsCriticalRoute,
    int? FoundRouteId);

public record TripRouteDetailTollInputLegacyDto(
    string SegmentName,
    string TollBoothName,
    decimal Amount,
    bool HasAgreement);

// L807: brwDevolucionDeposito.aspx
public record ClientDepositReturnLegacyDto(
    int Id,
    int CompanyId,
    string DepositFolio,
    string ClientName,
    DateTime DepositDateUtc,
    decimal Amount,
    string Status,
    int? AccountingAccountId,
    int? PolicyId,
    DateTime? CancellationDateUtc);

public record UpsertClientDepositReturnLegacyRequest(
    int CompanyId,
    string DepositFolio,
    string ClientName,
    DateTime DepositDateUtc,
    decimal Amount,
    string User);

public record CancelClientDepositReturnsLegacyRequest(
    int CompanyId,
    IReadOnlyList<int> DepositIds,
    int AccountingAccountId,
    DateTime CancellationDateUtc,
    string User);

public record UncancelClientDepositReturnsLegacyRequest(
    int CompanyId,
    IReadOnlyList<int> DepositIds,
    string User);

// L808: brwDevolucionesAlmacen.aspx
public record WarehouseEntryPendingReturnLegacyDto(
    int Id,
    int CompanyId,
    int EntryFolio,
    int InvoiceId,
    string SupplierRfc,
    string SupplierName,
    string ProductCode,
    string ProductName,
    DateTime EntryDateUtc,
    decimal OriginalQuantity,
    decimal AvailableQuantity,
    decimal UnitPrice);

public record UpsertWarehouseEntryPendingReturnLegacyRequest(
    int CompanyId,
    int EntryFolio,
    int InvoiceId,
    string SupplierRfc,
    string SupplierName,
    string ProductCode,
    string ProductName,
    DateTime EntryDateUtc,
    decimal OriginalQuantity,
    decimal UnitPrice,
    string User);

public record WarehouseSupplierReturnLineLegacyDto(
    int EntryPendingReturnId,
    decimal ReturnQuantity,
    decimal UnitPrice);

public record SubmitWarehouseSupplierReturnLegacyRequest(
    int CompanyId,
    int CreditNoteId,
    decimal InitialCreditNoteBalance,
    string ReturnReason,
    DateTime AppliedDateUtc,
    IReadOnlyList<WarehouseSupplierReturnLineLegacyDto> Lines,
    string User);

public record WarehouseSupplierReturnItemLegacyDto(
    int Id,
    int CompanyId,
    int EntryPendingReturnId,
    int EntryFolio,
    int InvoiceId,
    int CreditNoteId,
    decimal ReturnedQuantity,
    decimal UnitPrice,
    decimal TotalReturnAmount,
    string ReturnReason,
    DateTime AppliedDateUtc);

public record WarehouseSupplierReturnSummaryLegacyDto(
    int CreditNoteId,
    decimal RemainingCreditNoteBalance,
    decimal TotalReturnedAmount,
    IReadOnlyList<WarehouseSupplierReturnItemLegacyDto> Returns);

// L809: brwdevolucionesuniformesbaja.aspx
public record EmployeeUniformTerminationReturnLegacyDto(
    int Id,
    int CompanyId,
    string EmployeeNumber,
    string EmployeeName,
    DateTime TerminationDateUtc,
    string ItemCode,
    string ItemDescription,
    int ExpectedQuantity,
    int ReturnedQuantity,
    int MissingQuantity,
    decimal UnitReplacementCost,
    decimal PayrollDeductionAmount,
    bool ApplyPayrollDeduction,
    string ReturnStatus);

public record UpsertEmployeeUniformTerminationReturnLegacyRequest(
    int CompanyId,
    string EmployeeNumber,
    string EmployeeName,
    DateTime TerminationDateUtc,
    string ItemCode,
    string ItemDescription,
    int ExpectedQuantity,
    int ReturnedQuantity,
    decimal UnitReplacementCost,
    bool ApplyPayrollDeduction,
    string User);

// L810: brwdiagnosticofugasneumaticas.aspx
public record PneumaticAirLeakDiagnosticLegacyDto(
    int Id,
    int CompanyId,
    string DiagnosticFolio,
    string UnitNumber,
    string AxleOrCircuit,
    string ComponentLocation,
    decimal MinimumSafePsi,
    decimal MeasuredPsi,
    decimal PressureDropPsiPerMin,
    bool RequiresOutOfService,
    string Severity,
    string DiagnosticStatus,
    string? WorkOrderFolio,
    DateTime InspectedAtUtc);

public record UpsertPneumaticAirLeakDiagnosticLegacyRequest(
    int CompanyId,
    string DiagnosticFolio,
    string UnitNumber,
    string AxleOrCircuit,
    string ComponentLocation,
    decimal MinimumSafePsi,
    decimal MeasuredPsi,
    decimal PressureDropPsiPerMin,
    string DiagnosticStatus,
    string? WorkOrderFolio,
    DateTime InspectedAtUtc,
    string User);

// L811: brwdictamenesajustadorsiniestros.aspx
public record InsuranceAdjusterDictamenLegacyDto(
    int Id,
    int CompanyId,
    string ClaimFolio,
    string BitacoraFolio,
    string UnitNumber,
    string DriverName,
    string AdjusterName,
    string InsurerCompany,
    string PolicyNumber,
    DateTime IncidentDateUtc,
    DateTime? DictamenDateUtc,
    string LiabilityDetermination,
    decimal EstimatedDamageAmount,
    decimal DeductibleAmount,
    decimal RecoveredAmount,
    decimal NetExposureAmount,
    string DictamenStatus,
    string? DictamenNotes);

public record UpsertInsuranceAdjusterDictamenLegacyRequest(
    int CompanyId,
    string ClaimFolio,
    string BitacoraFolio,
    string UnitNumber,
    string DriverName,
    string AdjusterName,
    string InsurerCompany,
    string PolicyNumber,
    DateTime IncidentDateUtc,
    DateTime? DictamenDateUtc,
    string LiabilityDetermination,
    decimal EstimatedDamageAmount,
    decimal DeductibleAmount,
    decimal RecoveredAmount,
    string DictamenStatus,
    string? DictamenNotes,
    string User);
