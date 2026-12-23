using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// L770: brwConfirmarRecepcion.aspx
public record UpsertWarehouseItemReceiptLegacyRequest(
    int CompanyId,
    string ItemCode,
    string ProductName,
    string WarehouseName,
    decimal Quantity,
    decimal UnitCost,
    decimal TaxAmount,
    string RequesterName,
    string? RequesterEmail,
    string Destination,
    string User);

public record AuthorizeWarehouseItemReceiptLegacyRequest(
    int CompanyId,
    int ReceiptId,
    string User);

public record ConfirmWarehouseItemReceiptsBatchLegacyRequest(
    int CompanyId,
    List<int> ReceiptIds,
    int ReceiverId,
    string ReceiverUserType,
    string ReceiverPinOrPassword,
    string User);

public record WarehouseItemReceiptLegacyDto(
    int Id,
    int CompanyId,
    string ItemCode,
    string ProductName,
    string WarehouseName,
    decimal Quantity,
    decimal UnitCost,
    decimal TaxAmount,
    decimal TotalCost,
    string RequesterName,
    string Destination,
    string Status,
    string? AuthorizedBy,
    int? ConfirmedReceiverId,
    string? ConfirmedReceiverType,
    string NotificationSubject);

// L771: brwConfirmarRecepcionTaller.aspx
public record UpsertWorkshopPartReceiptLegacyRequest(
    int CompanyId,
    int MaintenanceOrderId,
    int MaintenanceDetailId,
    int? AssignedWorkerId,
    string ItemCode,
    string ProductName,
    string WarehouseName,
    decimal Quantity,
    decimal UnitCost,
    string User);

public record ConfirmWorkshopPartReceiptsBatchLegacyRequest(
    int CompanyId,
    List<int> ReceiptIds,
    int ReceiverId,
    string ReceiverUserType,
    string ReceiverPinOrPassword,
    string User);

public record WorkshopPartReceiptLegacyDto(
    int Id,
    int CompanyId,
    int MaintenanceOrderId,
    int MaintenanceDetailId,
    int? AssignedWorkerId,
    string ItemCode,
    string ProductName,
    string WarehouseName,
    decimal Quantity,
    decimal UnitCost,
    decimal DofExchangeRateApplied,
    bool IsDofRateApplied,
    string Status,
    string? AuthorizedBy,
    int? ConfirmedReceiverId,
    string? ConfirmedReceiverType);

// L772: brwConfirmarTicketComedor.aspx
public record UpsertCafeteriaTicketLegacyRequest(
    int CompanyId,
    string TicketFolio,
    string WorkerName,
    DateTime TicketDateUtc,
    decimal MealAmount,
    string User);

public record ConfirmCafeteriaTicketsBatchLegacyRequest(
    int CompanyId,
    List<int> TicketIds,
    string ConfirmationDateDdMmYyyy,
    string ConfirmationTimeHhMm,
    string User);

public record CafeteriaTicketLegacyDto(
    int Id,
    int CompanyId,
    string TicketFolio,
    string WorkerName,
    DateTime TicketDateUtc,
    decimal MealAmount,
    bool IsConfirmed,
    DateTime? ConfirmedDateTimeUtc,
    string? ConfirmedBy);

// L773: brwConfirmarTraspasoAlmacen.aspx
public record UpsertInterWarehouseTransferLegacyRequest(
    int CompanyId,
    string TransferFolio,
    int SourceWarehouseId,
    int DestinationWarehouseId,
    string DestinationWarehouseName,
    string ProductName,
    decimal SentQuantity,
    DateTime TransferDateUtc,
    string User);

public record ConfirmInterWarehouseTransferLegacyRequest(
    int CompanyId,
    int TransferId,
    decimal ConfirmedQuantity,
    DateTime ConfirmedDateUtc,
    string User);

public record InterWarehouseTransferLegacyDto(
    int Id,
    int CompanyId,
    string TransferFolio,
    int SourceWarehouseId,
    int DestinationWarehouseId,
    string DestinationWarehouseName,
    string ProductName,
    decimal SentQuantity,
    decimal ConfirmedQuantity,
    DateTime TransferDateUtc,
    DateTime? ConfirmedDateUtc,
    string Status);

public record InterWarehouseTransferQueryResultLegacyDto(
    List<InterWarehouseTransferLegacyDto> Items,
    bool ShowConfirmActionColumns);

// L774: brwConfirmarTraspasosCargasAutoconsumoEntreAlmacen.aspx
public record UpsertSelfConsumptionFuelTransferLegacyRequest(
    int CompanyId,
    string RequestFolio,
    int SourceWarehouseId,
    int DestinationWarehouseId,
    string DestinationWarehouseName,
    decimal RequestedLiters,
    DateTime RequestDateUtc,
    string User);

public record ConfirmSelfConsumptionFuelTransferLegacyRequest(
    int CompanyId,
    int RequestId,
    decimal ConfirmedLiters,
    DateTime ConfirmedDateUtc,
    string User);

public record RejectSelfConsumptionFuelTransferLegacyRequest(
    int CompanyId,
    int RequestId,
    string User);

public record SelfConsumptionFuelTransferLegacyDto(
    int Id,
    int CompanyId,
    string RequestFolio,
    int SourceWarehouseId,
    int DestinationWarehouseId,
    string DestinationWarehouseName,
    decimal RequestedLiters,
    decimal ConfirmedLiters,
    DateTime RequestDateUtc,
    DateTime? ConfirmedDateUtc,
    string Status,
    string? ProcessedBy);

// L775: brwcontabilidadelectronica_balanza.aspx
public record UpsertElectronicAccountingTrialBalanceLineLegacyRequest(
    int CompanyId,
    int PeriodId,
    int FiscalYear,
    int FiscalMonth,
    string CompanyRfc,
    string SendType,
    string AccountNumber,
    string AccountName,
    string? SatGroupingCode,
    int AccountLevel,
    decimal InitialBalance,
    decimal DebitAmount,
    decimal CreditAmount,
    string User);

public record GenerateElectronicAccountingTrialBalanceFileLegacyRequest(
    int CompanyId,
    int PeriodId,
    string SendType,
    string OutputFormat,
    int? AccountLevel,
    string User);

public record ElectronicAccountingTrialBalanceLineLegacyDto(
    int Id,
    int CompanyId,
    int PeriodId,
    int FiscalYear,
    int FiscalMonth,
    string CompanyRfc,
    string SendType,
    string AccountNumber,
    string AccountName,
    string? SatGroupingCode,
    int AccountLevel,
    decimal InitialBalance,
    decimal DebitAmount,
    decimal CreditAmount,
    decimal FinalBalance);

public record ElectronicAccountingTrialBalanceExportLegacyDto(
    int PeriodId,
    string FileName,
    string OutputFormat,
    int LineCount,
    decimal TotalDebit,
    decimal TotalCredit);
