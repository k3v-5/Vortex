using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public sealed record YardPendingEntryLegacyDto(
    int Id,
    int ParkingTerminalId,
    string Vin,
    string TruckEconomicNumber,
    string DriverName,
    string LicensePlates,
    string OperationType,
    string BlockName,
    string StallName,
    string RowName,
    string WarehouseLocation,
    string Status,
    DateTime CreatedAtUtc);

public sealed record YardDepartureDetailLegacyDto(
    int Id,
    int YardDepartureBatchId,
    int YardVehicleMovementId,
    string Vin,
    string PreviousEntryStatus,
    string Status);

public sealed record YardDepartureBatchLegacyDto(
    int Id,
    int CompanyId,
    int ParkingTerminalId,
    string LicensePlates,
    string OperationType,
    string DriverName,
    string TruckEconomicNumber,
    string OriginLocation,
    string DestinationLocation,
    DateTime DepartureDateUtc,
    string Comments,
    string Status,
    IReadOnlyList<YardDepartureDetailLegacyDto> Details,
    DateTime CreatedAtUtc);

public sealed record RegisterYardDepartureBatchLegacyRequest(
    int ParkingTerminalId,
    string LicensePlates,
    string OperationType,
    string DriverName,
    string TruckEconomicNumber,
    string? OriginLocation,
    string? DestinationLocation,
    DateTime? DepartureDateUtc,
    string? Comments,
    IReadOnlyList<int> SelectedEntryIds);

public sealed record RequisitionChecklistSectionLegacyDto(
    int Id,
    int CompanyId,
    string SectionCode,
    string SectionName,
    int Order,
    string TargetWorkerCategory,
    bool IsMandatory,
    string Status,
    DateTime CreatedAtUtc,
    string CreatedBy);

public sealed record SaveRequisitionChecklistSectionLegacyRequest(
    int Id,
    string Concept,
    string? SectionCode = null,
    int? Order = null,
    string? TargetWorkerCategory = null,
    bool IsMandatory = true);

public sealed record YardLocationOptionDto(
    int Id,
    string Name,
    bool IsOrigin,
    bool IsDestination,
    decimal? Latitude,
    decimal? Longitude);

public sealed record YardTripTypeOptionDto(
    int Id,
    string Code,
    string Name);

public sealed record YardExpenseTypeOptionDto(
    Guid Id,
    string Code,
    string Name,
    decimal DefaultTariff);

public sealed record YardTrackingCatalogsLegacyDto(
    IReadOnlyList<YardLocationOptionDto> Locations,
    IReadOnlyList<YardTripTypeOptionDto> TripTypes,
    IReadOnlyList<YardExpenseTypeOptionDto> ExpenseTypes);

public sealed record YardRouteCoordinatesLegacyDto(
    decimal? OriginLatitude,
    decimal? OriginLongitude,
    decimal? DestinationLatitude,
    decimal? DestinationLongitude);

public sealed record TerminalYardMovementOrderLinkDto(
    int Id,
    int SpottingMovementId,
    int OrderId,
    string OrderFolio,
    string ContainerNumber,
    string Status);

public sealed record TerminalYardMovementExpenseItemLegacyDto(
    int Id,
    int SpottingMovementId,
    string ExpenseType,
    decimal Amount,
    string Currency,
    string? AuthorizedBy,
    string? ReceiptOrTicketNumber,
    string? ExpenseDescription,
    DateTime CreatedAtUtc);

public sealed record TerminalYardMovementTrackingLegacyDto(
    int Id,
    int CompanyId,
    int YardFacilityId,
    string Folio,
    string HostlerOperatorName,
    string EconomicUnit,
    string? SpotterTruckUnitNumber,
    int? OriginLocationId,
    string OriginName,
    int? DestinationLocationId,
    string DestinationName,
    string TripTypeCode,
    string TripTypeName,
    DateTime MovementDateUtc,
    string Observations,
    string LegacyStatus,
    IReadOnlyList<TerminalYardMovementOrderLinkDto> Orders,
    IReadOnlyList<TerminalYardMovementExpenseItemLegacyDto> Expenses);

public sealed record SaveYardMovementTrackingLegacyRequest(
    int Id,
    int YardFacilityId,
    string HostlerOperatorName,
    string EconomicUnit,
    string? SpotterTruckUnitNumber,
    int? OriginLocationId,
    int? DestinationLocationId,
    string? TripTypeCode,
    string? TripTypeName,
    DateTime? MovementDateUtc,
    string? Observations);

public sealed record AddYardMovementOrderLegacyRequest(
    int SpottingMovementId,
    int OrderId,
    string? OrderFolio = null,
    string? ContainerNumber = null);

public sealed record AddYardMovementExpenseLegacyRequest(
    int SpottingMovementId,
    string ExpenseType,
    decimal Amount,
    string? Currency = "MXN",
    string? AuthorizedBy = null,
    string? ReceiptOrTicketNumber = null,
    string? ExpenseDescription = null);
