using System;

namespace Vortex.Application.Dtos;

public record WorkerPortalCellSchoolWave16Request(
    int CompanyId,
    string ActionType,
    int EmployeeId,
    string? PortalAccessUser = null,
    int? WorkCellId = null,
    decimal? SchoolAllowanceAmount = null);

public record SavingsFundNotificationWave16Request(
    int CompanyId,
    int SavingsAccountId,
    decimal EstablishedAmount,
    decimal RequestedAmount,
    string? Notes = null);

public record AdvanceBonusExpenseWave16Request(
    int CompanyId,
    int TravelExpenseAdvanceId,
    string ExpenseType,
    decimal SubtotalAmount,
    decimal VatPercentage,
    decimal VatRetentionPercentage,
    bool IsProductivityBonus = false,
    string? Notes = null);

public record CustomerAgreementDocFlagWave16Request(
    int CompanyId,
    int AgreementId,
    string DocumentCode,
    bool IsRequired,
    bool PrintWithInvoice,
    string? Notes = null);

public record RegenerateCartaPortePdfWave16Request(
    int CompanyId,
    int ComprobanteId,
    string PdfFileName,
    string? TrackingNotes = null);

public record WarehouseProductStockDispatchWave16Request(
    int CompanyId,
    int WarehouseStoreId,
    int? StockItemId,
    string ActionType,
    decimal Quantity = 0m);

public record PreventiveSupplyItemWave16Dto(
    int RequisitionId,
    int WorkOrderId,
    string ProductCode,
    string PartDescription,
    decimal QuantityRequested,
    string Status);
