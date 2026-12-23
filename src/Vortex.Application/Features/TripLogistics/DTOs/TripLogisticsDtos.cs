using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.TripLogistics.DTOs;

public record TripMasterLogDto(
    int Id,
    int CompanyId,
    string Folio,
    string Series,
    int AssignmentOrderId,
    int UnitId,
    string UnitEconomicNumber,
    int? Trailer1Id,
    string? Trailer1Number,
    int? DollyId,
    int? Trailer2Id,
    string? Trailer2Number,
    int PrimaryOperatorId,
    string PrimaryOperatorName,
    int? TeamOperatorId,
    string? TeamOperatorName,
    bool IsTeamCrew,
    string TripType,
    string MovementType,
    string Corridor,
    string OriginTerminal,
    string DestinationTerminal,
    DateTime ScheduledDepartureUtc,
    DateTime ScheduledArrivalUtc,
    decimal EstimatedTotalKm,
    decimal EstimatedFuelLiters,
    decimal OperatorAdvanceAmount,
    string Status,
    string Notes,
    DateTime CreatedAtUtc
);

public record CreateTripMasterLogRequest(
    string Folio,
    string Series,
    int AssignmentOrderId,
    int UnitId,
    string UnitEconomicNumber,
    int? Trailer1Id,
    string? Trailer1Number,
    int? DollyId,
    int? Trailer2Id,
    string? Trailer2Number,
    int PrimaryOperatorId,
    string PrimaryOperatorName,
    int? TeamOperatorId,
    string? TeamOperatorName,
    bool IsTeamCrew,
    string TripType,
    string MovementType,
    string Corridor,
    string OriginTerminal,
    string DestinationTerminal,
    DateTime ScheduledDepartureUtc,
    DateTime ScheduledArrivalUtc,
    decimal EstimatedTotalKm,
    decimal EstimatedFuelLiters,
    decimal OperatorAdvanceAmount,
    string Notes
);

public record UpdateTripMasterLogStatusRequest(
    string Status,
    string Notes
);

public record TripLogisticsTrackingRecordDto(
    int Id,
    int CompanyId,
    int TripMasterLogId,
    int AssignmentOrderId,
    string FolioBitacora,
    int UnitId,
    string CurrentLocation,
    decimal OdometerKm,
    string Status,
    string SubStatus,
    DateTime EventTimestampUtc,
    int DelayMinutes,
    int? DelayCauseId,
    string DelayCauseDescription,
    bool IsCriticalTracking,
    DateTime? NextReviewUtc,
    bool HasRestPeriod,
    DateTime? RestStartUtc,
    DateTime? RestEndUtc,
    string Observations
);

public record CreateTripTrackingRecordRequest(
    int TripMasterLogId,
    int AssignmentOrderId,
    string FolioBitacora,
    int UnitId,
    string CurrentLocation,
    decimal OdometerKm,
    string Status,
    string SubStatus,
    DateTime EventTimestampUtc,
    int DelayMinutes,
    int? DelayCauseId,
    string DelayCauseDescription,
    bool IsCriticalTracking,
    DateTime? NextReviewUtc,
    bool HasRestPeriod,
    DateTime? RestStartUtc,
    DateTime? RestEndUtc,
    string Observations
);

public record CargoLashingAssignmentDto(
    int Id,
    int CompanyId,
    int TripMasterLogId,
    int AssignmentOrderId,
    int WorkerId,
    string WorkerName,
    DateTime LashingDateUtc,
    string ShiftType,
    decimal DaytimeHours,
    decimal NighttimeHours,
    bool MealAllowanceIncluded,
    bool IsForeignLashing,
    bool IsHoliday,
    decimal LaborCost,
    string Status,
    string Notes
);

public record CreateCargoLashingAssignmentRequest(
    int TripMasterLogId,
    int AssignmentOrderId,
    int WorkerId,
    string WorkerName,
    DateTime LashingDateUtc,
    string ShiftType,
    decimal DaytimeHours,
    decimal NighttimeHours,
    bool MealAllowanceIncluded,
    bool IsForeignLashing,
    bool IsHoliday,
    decimal LaborCost,
    string Notes
);

public record TripEmptyLegRecordDto(
    int Id,
    int CompanyId,
    int TripMasterLogId,
    int AssignmentOrderId,
    string ReasonConcept,
    string OriginCity,
    string DestinationCity,
    decimal AuthorizedKm,
    decimal ActualKm,
    decimal AuthorizedFuelLiters,
    string AuthorizerUser,
    bool IsAuthorized,
    DateTime? AuthorizedAtUtc,
    string JustificationNotes,
    string Status
);

public record CreateTripEmptyLegRequest(
    int TripMasterLogId,
    int AssignmentOrderId,
    string ReasonConcept,
    string OriginCity,
    string DestinationCity,
    decimal AuthorizedKm,
    decimal ActualKm,
    decimal AuthorizedFuelLiters,
    string JustificationNotes
);

public record AuthorizeTripEmptyLegRequest(
    string AuthorizerUser,
    bool IsAuthorized,
    string JustificationNotes
);

public record TripLogCancellationRecordDto(
    int Id,
    int CompanyId,
    int TripMasterLogId,
    int AssignmentOrderId,
    string CancellationReason,
    string DetailedComments,
    DateTime CancellationDateUtc,
    decimal PenaltyAmount,
    bool IsCustomerPenalized,
    string Status,
    string DictamenNotes,
    string DictaminedByUser
);

public record CreateTripCancellationRequest(
    int TripMasterLogId,
    int AssignmentOrderId,
    string CancellationReason,
    string DetailedComments,
    DateTime CancellationDateUtc,
    decimal PenaltyAmount,
    bool IsCustomerPenalized
);

public record DictamineTripCancellationRequest(
    string Status,
    string DictamenNotes,
    string DictaminedByUser
);

public record TripFuelConciliationRecordDto(
    int Id,
    int CompanyId,
    int TripMasterLogId,
    int AssignmentOrderId,
    string FuelVoucherFolio,
    string GasStationName,
    DateTime FuelDateUtc,
    decimal Liters,
    decimal PricePerLiter,
    decimal TotalAmount,
    decimal OdometerAtRefuel,
    bool IsConciliated,
    DateTime? ConciliatedAtUtc,
    string ConciliatedBy,
    string Status,
    string Notes
);

public record CreateTripFuelConciliationRequest(
    int TripMasterLogId,
    int AssignmentOrderId,
    string FuelVoucherFolio,
    string GasStationName,
    DateTime FuelDateUtc,
    decimal Liters,
    decimal PricePerLiter,
    decimal TotalAmount,
    decimal OdometerAtRefuel,
    string Notes
);

public record TripCustomerOrderLinkDto(
    int Id,
    int CompanyId,
    int TripMasterLogId,
    int AssignmentOrderId,
    int CustomerOrderId,
    string CustomerName,
    string DistributorCode,
    int DeliverySequence,
    int PiecesCount,
    decimal GrossWeightKg,
    string DeliveryStatus,
    string Notes
);

public record CreateTripCustomerOrderLinkRequest(
    int TripMasterLogId,
    int AssignmentOrderId,
    int CustomerOrderId,
    string CustomerName,
    string DistributorCode,
    int DeliverySequence,
    int PiecesCount,
    decimal GrossWeightKg,
    string DeliveryStatus,
    string Notes
);

public record TripEventObservationRecordDto(
    int Id,
    int CompanyId,
    int TripMasterLogId,
    int AssignmentOrderId,
    string EventType,
    DateTime EventTimestampUtc,
    int DelayMinutes,
    string DelayChargedTo,
    string Notes,
    string AttachmentUrl,
    string CreatedByUser
);

public record CreateTripEventObservationRequest(
    int TripMasterLogId,
    int AssignmentOrderId,
    string EventType,
    DateTime EventTimestampUtc,
    int DelayMinutes,
    string DelayChargedTo,
    string Notes,
    string AttachmentUrl,
    string CreatedByUser
);

public record TripLogisticsSummaryDto(
    int TotalMasterLogs,
    int ActiveInTransitLogs,
    int CompletedLogs,
    int TotalCargoLashings,
    int TotalEmptyLegs,
    int TotalConciliatedFuelRecords,
    decimal TotalConciliatedLiters,
    decimal TotalConciliatedAmount
);

public record EmptyTripDispatchLogDto(
    int Id,
    int CompanyId,
    string TripReference,
    int UnitId,
    string UnitEconomicNumber,
    int PrimaryOperatorId,
    string PrimaryOperatorName,
    int? HelperOperatorId,
    string? HelperOperatorName,
    int? OriginLocalityId,
    string OriginLocalityName,
    int? DestinationLocalityId,
    string DestinationLocalityName,
    int? EmptyTripConceptId,
    string RouteName,
    decimal DieselLiters,
    decimal TotalKm,
    decimal OperatorAdvance,
    decimal HelperAdvance,
    DateTime ScheduledDepartureUtc,
    DateTime? ActualDepartureUtc,
    bool IsCarCarrier,
    bool IsLiquidated,
    bool DocumentationGenerated,
    bool FuelVouchersGenerated,
    string Status,
    string Observations,
    DateTime CreatedAtUtc
);

public record SaveEmptyTripDispatchLogRequest(
    int? Id,
    string TripReference,
    int UnitId,
    string UnitEconomicNumber,
    int PrimaryOperatorId,
    string PrimaryOperatorName,
    int? HelperOperatorId,
    string? HelperOperatorName,
    int? OriginLocalityId,
    string OriginLocalityName,
    int? DestinationLocalityId,
    string DestinationLocalityName,
    int? EmptyTripConceptId,
    string RouteName,
    string DepartureDateTimeText,
    decimal DieselLiters,
    decimal TotalKm,
    decimal OperatorAdvance,
    decimal HelperAdvance,
    bool IsCarCarrier,
    bool WithoutRouteStretchesMode,
    string? Observations
);
