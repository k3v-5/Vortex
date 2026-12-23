using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record JournalVoucherImportWave17Request(
    int CompanyId,
    string Folio,
    string Series,
    string Concept,
    decimal TotalDebits,
    decimal TotalCredits);

public record ArAgingCfdiItemWave17Dto(
    int InvoiceId,
    string Folio,
    string FiscalUuid,
    string CustomerName,
    decimal TotalAmount,
    decimal OutstandingBalance,
    int OverdueDays);

public record ManageSeveranceConceptWave17Request(
    int CompanyId,
    int SeveranceSettlementId,
    string ActionType,
    decimal AdjustmentAmount,
    string Reason);

public record GpsCarCarrierItemWave17Dto(
    int UnitId,
    string EconomicNumber,
    string VehicleType,
    string Status,
    decimal Latitude,
    decimal Longitude);

public record TripLiquidationFlagWave17Request(
    int CompanyId,
    int AssignmentOrderId,
    bool ReadyToLiquidate,
    string? NewOrigin = null,
    string? NewDestination = null);

public record ExpenseToCheckManageWave17Request(
    int CompanyId,
    int TravelExpenseAdvanceId,
    string ActionType,
    string? Notes = null);

public record TreasuryIncomeExpenseWave17Request(
    int CompanyId,
    int BankAccountId,
    bool IsIncome,
    decimal Amount,
    string Concept,
    string ReferenceNumber);
