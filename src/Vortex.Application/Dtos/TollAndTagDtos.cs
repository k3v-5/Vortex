using System;

namespace Vortex.Application.Dtos;

public record HighwayTollBoothDto(
    int Id,
    int CompanyId,
    string BoothCode,
    string BoothName,
    string HighwaySection,
    string ConcessionaireName,
    string State,
    string Municipality,
    double Latitude,
    double Longitude,
    decimal RateC2,
    decimal RateC3,
    decimal RateC4,
    decimal RateC5,
    decimal RateC6,
    decimal RateC7,
    decimal RateC8,
    decimal RateC9,
    string Status,
    string? Notes,
    DateTime CreatedAtUtc
);

public record CreateHighwayTollBoothDto(
    string BoothCode,
    string BoothName,
    string HighwaySection,
    string ConcessionaireName,
    string State,
    string Municipality,
    double Latitude,
    double Longitude,
    decimal RateC2,
    decimal RateC3,
    decimal RateC4,
    decimal RateC5,
    decimal RateC6,
    decimal RateC7,
    decimal RateC8,
    decimal RateC9,
    string? Notes
);

public record UpdateHighwayTollBoothDto(
    string BoothName,
    string HighwaySection,
    string ConcessionaireName,
    string State,
    string Municipality,
    double Latitude,
    double Longitude,
    decimal RateC2,
    decimal RateC3,
    decimal RateC4,
    decimal RateC5,
    decimal RateC6,
    decimal RateC7,
    decimal RateC8,
    decimal RateC9,
    string Status,
    string? Notes
);

public record ElectronicTollTagDto(
    int Id,
    int CompanyId,
    string TagNumber,
    string TagProvider,
    string? AssignedVehicleEconomicNumber,
    string? AssignedDriverFullName,
    decimal BalanceAmount,
    string Status,
    DateTime ActivationDateUtc,
    DateTime? LastRechargeDateUtc,
    string? Notes,
    DateTime CreatedAtUtc
);

public record CreateElectronicTollTagDto(
    string TagNumber,
    string TagProvider,
    string? AssignedVehicleEconomicNumber,
    string? AssignedDriverFullName,
    decimal BalanceAmount,
    string? Notes
);

public record UpdateElectronicTollTagDto(
    string TagProvider,
    string? AssignedVehicleEconomicNumber,
    string? AssignedDriverFullName,
    decimal BalanceAmount,
    string Status,
    string? Notes
);

public record TollRouteConfigDto(
    int Id,
    int CompanyId,
    string RouteCode,
    string RouteName,
    string OriginCity,
    string DestinationCity,
    int TotalDistanceKm,
    decimal ExpectedTollCostC5,
    decimal ExpectedTollCostC9,
    string Status,
    string? Notes,
    DateTime CreatedAtUtc
);

public record CreateTollRouteConfigDto(
    string RouteCode,
    string RouteName,
    string OriginCity,
    string DestinationCity,
    int TotalDistanceKm,
    decimal ExpectedTollCostC5,
    decimal ExpectedTollCostC9,
    string? Notes
);

public record UpdateTollRouteConfigDto(
    string RouteName,
    string OriginCity,
    string DestinationCity,
    int TotalDistanceKm,
    decimal ExpectedTollCostC5,
    decimal ExpectedTollCostC9,
    string Status,
    string? Notes
);

public record TollCrossRecordDto(
    int Id,
    int CompanyId,
    string CrossFolio,
    string TagNumber,
    int? TollBoothId,
    string TollBoothName,
    string HighwayName,
    string VehicleEconomicNumber,
    string? DriverFullName,
    string? TripAssignmentFolio,
    DateTime CrossDateUtc,
    string AxleConfigurationKey,
    decimal DebitedAmount,
    string MatchedStatus,
    string? SatInvoiceUuid,
    string? DisputedReason,
    bool IsApprovedForSettlement,
    string? Notes,
    DateTime CreatedAtUtc
);

public record CreateTollCrossRecordDto(
    string TagNumber,
    int? TollBoothId,
    string TollBoothName,
    string HighwayName,
    string VehicleEconomicNumber,
    string? DriverFullName,
    string? TripAssignmentFolio,
    DateTime CrossDateUtc,
    string AxleConfigurationKey,
    decimal DebitedAmount,
    string? Notes
);

public record ReconcileTollCrossDto(
    string TripAssignmentFolio,
    string? Notes
);

public record AssociateSatInvoiceUuidDto(
    string SatInvoiceUuid,
    string? Notes
);

public record TollDisputeClaimDto(
    int Id,
    int CompanyId,
    string ClaimFolio,
    int CrossRecordId,
    string TagNumber,
    string DisputeReason,
    string ClaimStatus,
    decimal ClaimAmount,
    decimal RefundAmount,
    string? ConcessionaireTicketNumber,
    string? ResolutionNotes,
    DateTime CreatedAtUtc
);

public record CreateTollDisputeClaimDto(
    int CrossRecordId,
    string DisputeReason,
    decimal ClaimAmount,
    string? ConcessionaireTicketNumber,
    string? ResolutionNotes
);

public record ResolveTollDisputeClaimDto(
    string ClaimStatus,
    decimal RefundAmount,
    string? ConcessionaireTicketNumber,
    string ResolutionNotes
);

public record TollAndTagDashboardSummaryDto(
    int TotalActiveBooths,
    int TotalActiveTags,
    int TotalCrossesToday,
    decimal TotalTollAmountToday,
    int PendingReconciliationCount,
    int ReconciledCrossesCount,
    int OffRouteOrDisputedCount,
    decimal TotalDisputedAmount
);
