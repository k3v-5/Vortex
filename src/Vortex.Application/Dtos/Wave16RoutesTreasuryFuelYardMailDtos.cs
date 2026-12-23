using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record RouteSegmentsBitacoraWave16Request(
    int CompanyId,
    int AssignmentOrderId,
    string ActionType,
    string? Origin,
    string? Destination,
    string? CartaPorteFolio = null,
    string? TrackingNotes = null);

public record UnitTelemetryAvailabilityWave16Dto(
    int UnitId,
    string EconomicNumber,
    string Status,
    decimal Latitude,
    decimal Longitude,
    decimal SpeedKmh);

public record ReconcileBankDepositWave16Request(
    int CompanyId,
    int BankAccountId,
    string ReferenceNumber,
    decimal Amount,
    string Concept);

public record ReconcileDieselVoucherWave16Request(
    int CompanyId,
    int? FuelVoucherId,
    int UnitId,
    string UnitCode,
    string TicketNumber,
    decimal Liters,
    decimal UnitPrice);

public record PettyCashFundBalanceWave16Dto(
    int FundId,
    string FundCode,
    string FundName,
    decimal AssignedLimitAmount,
    decimal CurrentBalance,
    string Status);

public record YardGateEntryWave16Request(
    int CompanyId,
    int YardLocationId,
    string AccessType,
    string? UnitEconomicNumber,
    string? Trailer1EconomicNumber,
    string? DriverFullName,
    bool IsLoaded = false);

public record SendVendorNotificationMailWave16Request(
    int CompanyId,
    int TargetEntityId,
    string NotificationType,
    string RecipientEmail);
