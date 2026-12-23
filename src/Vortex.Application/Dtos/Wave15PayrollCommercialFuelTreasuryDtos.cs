using System;

namespace Vortex.Application.Dtos;

public record WorkerTaxesReportItemWave15Dto(
    int ReceiptId,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeName,
    string Folio,
    decimal TaxableIncome,
    decimal IsrWithheld,
    decimal NetPay);

public record CancelCustomerBalanceWave15Request(
    int CompanyId,
    int InvoiceId,
    bool Uncancel,
    decimal CancelAmount,
    string Reason);

public record AuthorizeAgreementWave15Request(
    int CompanyId,
    int AgreementId,
    string AgreementKind,
    string ActionType,
    string? Notes = null);

public record GenericFileOrSoisUploadWave15Request(
    int CompanyId,
    string TargetEntityType,
    int TargetEntityId,
    string FileName,
    string? SoisBatchReference = null);

public record FuelStationLayoutOrLoadWave15Request(
    int CompanyId,
    string Mode,
    int UnitId,
    string UnitCode,
    string StationName,
    decimal Liters,
    decimal UnitPrice,
    decimal BorderPrice = 0m);

public record FuelLoadResultWave15Dto(
    int VoucherId,
    string Folio,
    decimal Subtotal,
    decimal IvaAmount,
    decimal TotalAmount);

public record ReconcileIaveTollWave15Request(
    int CompanyId,
    int? TollTagId,
    string TagNumber,
    decimal ReconciliationAmount,
    string? ClarificationNotes = null);

public record AuthorizeExpenseClearanceWave15Request(
    int CompanyId,
    int TravelExpenseAdvanceId,
    string ActionType,
    string? Notes = null);
