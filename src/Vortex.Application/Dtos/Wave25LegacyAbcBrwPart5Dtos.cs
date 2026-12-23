using System;

namespace Vortex.Application.Dtos;

public record FreightOrderDispatchOrderWave25Request(
    int CompanyId,
    string OrderKind,
    string OrderFolio,
    string? TripNumber,
    string? BookingReference,
    DateTime? LoadingDateUtc,
    DateTime? UnloadingDateUtc,
    string? Trailer1Number = null,
    string? Trailer2Number = null);

public record WorkshopAppointmentsExternalOrderWave25Request(
    int CompanyId,
    string ModuleKind,
    string Folio,
    int UnitId,
    decimal EstimatedAmount = 0m);

public record YardOriginsDestHistoryWave25Request(
    int CompanyId,
    string ModuleKind,
    int YardLocationId,
    string ReferenceCode,
    string UnitEconomicNumber = "U-W25");

public record TreasuryLayoutsLedgersDepositsWave25Request(
    int CompanyId,
    string OperationKind,
    string Folio,
    decimal Amount,
    string? AccountCode = null);

public record PettyCashReplenishmentsExtraordinaryWave25Request(
    int CompanyId,
    int FundId,
    string OperationKind,
    string Folio,
    decimal Amount);

public record BillingPendingStampingSettlementsWave25Request(
    int CompanyId,
    string DocumentKind,
    string Folio,
    decimal Amount,
    string CurrencyCode = "MXN");

public record AssignmentAvailabilityDispersionRouteWave25Request(
    int CompanyId,
    string ModuleKind,
    string Folio,
    int UnitId = 0);

public record GovernanceCrmAttachmentsKpiWarehouseWave25Request(
    int CompanyId,
    string ModuleKind,
    string Code,
    string Title);
