namespace Vortex.Application.Features.BorderCrossing.DTOs;

public record BorderCrossingSegmentDto(
    int Id,
    int SequenceNumber,
    string SegmentName,
    string Status,
    DateTime? StartedAtUtc,
    DateTime? CompletedAtUtc,
    double DistanceKm,
    string Notes);

public record BorderCrossingTransferDto(
    int Id,
    int CompanyId,
    string Folio,
    int? AssignmentOrderId,
    string OrderFolio,
    string MovementType,
    string Status,
    DateTime MovementDateUtc,
    string TractorEconomicNumber,
    string TrailerEconomicNumber,
    string OperatorName,
    bool IsInHouseTractor,
    string TransferVendorName,
    string OriginLocation,
    string DestinationLocation,
    string BorderPortName,
    string CustomsBrokerName,
    string EntryNumberOrPedimento,
    double DistanceKm,
    decimal CrossingCost,
    string Currency,
    decimal ExchangeRate,
    decimal CrossingCostMxn,
    bool IsDryRun,
    string? DryRunReason,
    decimal DryRunChargeAmount,
    DateTime? ConfirmedAtUtc,
    DateTime? CompletedAtUtc,
    string Notes,
    IReadOnlyList<BorderCrossingSegmentDto> Segments);

public record TripProfitabilityRecordDto(
    int Id,
    int CompanyId,
    int AssignmentOrderId,
    string OrderFolio,
    string CustomerName,
    string RouteName,
    DateTime CompletionDateUtc,
    double TotalDistanceKm,
    decimal FreightRevenueMxn,
    decimal AccessorialRevenueMxn,
    decimal TotalRevenueMxn,
    decimal FuelCostMxn,
    decimal TollsCostMxn,
    decimal OperatorWagesMxn,
    decimal BorderTransferCostMxn,
    decimal OtherDirectCostsMxn,
    decimal TotalDirectCostsMxn,
    decimal GrossProfitMxn,
    double ProfitMarginPercent,
    decimal RevenuePerKm,
    decimal CostPerKm,
    decimal MarginPerKm,
    string ProfitabilityEvaluation);

public record CreateBorderCrossingRequest(
    int? AssignmentOrderId,
    string OrderFolio,
    string MovementType,
    string OriginLocation,
    string DestinationLocation,
    string BorderPortName,
    string CustomsBrokerName,
    string EntryNumberOrPedimento,
    decimal CrossingCost,
    string Currency,
    decimal? ExchangeRate,
    string TractorEconomicNumber,
    string TrailerEconomicNumber,
    string OperatorName,
    bool IsInHouseTractor,
    string? TransferVendorName);

public record MarkDryRunRequest(
    int TransferId,
    string Reason);

public record UpdateTransferStatusRequest(
    string Status);

public record CalculateTripProfitabilityRequest(
    int AssignmentOrderId,
    string OrderFolio,
    string CustomerName,
    string RouteName,
    double TotalDistanceKm,
    decimal FreightRevenueMxn,
    decimal AccessorialRevenueMxn,
    decimal FuelCostMxn,
    decimal TollsCostMxn,
    decimal OperatorWagesMxn,
    decimal BorderTransferCostMxn,
    decimal OtherDirectCostsMxn);

public record ProfitabilityExecutiveSummaryDto(
    int TotalTripsAnalyzed,
    decimal TotalRevenueMxn,
    decimal TotalDirectCostsMxn,
    decimal TotalGrossProfitMxn,
    double AverageMarginPercent,
    decimal AverageRevenuePerKm,
    decimal AverageCostPerKm,
    int HighlyProfitableTripsCount,
    int LowMarginTripsCount,
    int DeficitTripsCount,
    IReadOnlyList<TripProfitabilityRecordDto> RecentTrips);
