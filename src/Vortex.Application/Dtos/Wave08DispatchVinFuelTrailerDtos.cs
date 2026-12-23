using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record FinalizeTripRouteWave08Request(
    int CompanyId,
    int AssignmentOrderId,
    DateTime ActualArrivalUtc,
    bool IsContainerReturn = false,
    string? ContainerNumber = null,
    string? ContainerDestination = null,
    string? ThirdPartyYard = null,
    string PerformedBy = "SYSTEM");

public record FinalizeTripRouteWave08Response(
    int AssignmentOrderId,
    string Folio,
    bool IsRouteFinished,
    DateTime RouteFinishedAtUtc,
    string Message);

public record ToggleTripBillingOnlyWave08Request(
    int CompanyId,
    int AssignmentOrderId,
    bool BillingOnlyFlag,
    string PerformedBy = "SYSTEM");

public record UpdateTripCorridorOrRefWave08Request(
    int CompanyId,
    int AssignmentOrderId,
    string? CorridorCode,
    string? ClientReference,
    string PerformedBy = "SYSTEM");

public record AddTripTrackingObservationWave08Request(
    int CompanyId,
    int TripLogId,
    string Category,
    string Title,
    string Comments,
    bool IsYardObservation = false,
    bool IsDelete = false,
    int? ObservationId = null,
    string PerformedBy = "SYSTEM");

public record TripTrackingObservationWave08Dto(
    int Id,
    int TripLogId,
    string Category,
    string Title,
    string Comments,
    DateTime RecordedAtUtc,
    string RecordedBy);

public record ReconciledTollWave08Dto(
    int Id,
    string Code,
    string Name,
    decimal BaseTariffAmount,
    string HighwayCode);

public record UpdateVinDirectionWave08Request(
    int CompanyId,
    IReadOnlyList<int> VinIds,
    string DealershipCode,
    string DealershipName,
    string? FerryTerminalCode = null,
    string PerformedBy = "SYSTEM");

public record UpdateVinDirectionWave08Response(
    int UpdatedCount,
    string DealershipName,
    string Message);

public record LinkFuelBitacoraOrOrderWave08Request(
    int CompanyId,
    int FuelLoadingEventId,
    int AssignmentOrderId,
    decimal LitersLoaded,
    decimal KilometersDelta,
    bool Unlink = false,
    string PerformedBy = "SYSTEM");

public record LinkFuelBitacoraOrOrderWave08Response(
    int LinkRecordId,
    string TripBitacoraFolio,
    decimal CalculatedYieldKmL,
    string Status);

public record QuickCreateTrailerUnitWave08Request(
    int CompanyId,
    string EconomicNumber,
    string SubTypeCode,
    string Plate,
    string Vin,
    int ModelYear = 2025,
    string PerformedBy = "SYSTEM");

public record QuickCreateTrailerUnitWave08Response(
    int UnitId,
    string EconomicNumber,
    string UnitType,
    string Status);
