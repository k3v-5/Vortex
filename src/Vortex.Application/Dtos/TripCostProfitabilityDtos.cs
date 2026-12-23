using System;
using Vortex.Domain.Entities;

namespace Vortex.Application.Dtos;

public record TripCostParametersDto(
    int Id,
    int CompanyId,
    decimal CostDieselBase,
    decimal CostMaintenancePerKm,
    decimal CostInsurancePerKm,
    decimal AdministrativeExpensesPercentage,
    string Status,
    string? SystemComments,
    DateTime CreatedAtUtc);

public record SaveTripCostParametersDto(
    decimal CostDieselBase,
    decimal CostMaintenancePerKm,
    decimal CostInsurancePerKm,
    decimal AdministrativeExpensesPercentage,
    string? SystemComments);

public record TripCostMatrixDto(
    int Id,
    int CompanyId,
    string VehicleConfiguration,
    string OperatorCategory,
    decimal LoadedRatePerKm,
    decimal EmptyRatePerKm,
    decimal LoadedRateFullPerKm,
    decimal EmptyRateFullPerKm,
    decimal MinKm,
    decimal MaxKm,
    decimal LocalTripFlatRate,
    string Currency,
    string Status,
    string? SystemComments,
    DateTime CreatedAtUtc);

public record SaveTripCostMatrixDto(
    string VehicleConfiguration,
    string OperatorCategory,
    decimal LoadedRatePerKm,
    decimal EmptyRatePerKm,
    decimal LoadedRateFullPerKm,
    decimal EmptyRateFullPerKm,
    decimal MinKm,
    decimal MaxKm,
    decimal LocalTripFlatRate,
    string Currency,
    string? SystemComments);

public record TripClosureTypeDto(
    int Id,
    int CompanyId,
    string Code,
    string Name,
    string Description,
    bool RequiresSupervisorApproval,
    bool DeductsOperatingBonus,
    bool IsActive,
    DateTime CreatedAtUtc);

public record SaveTripClosureTypeDto(
    string Code,
    string Name,
    string Description,
    bool RequiresSupervisorApproval,
    bool DeductsOperatingBonus,
    bool IsActive);

public record TripProfitabilityAnalysisDto(
    int Id,
    int CompanyId,
    string TripFolio,
    int? AssignmentOrderId,
    int? FreightOrderId,
    string CustomerName,
    string Origin,
    string Destination,
    string TractorUnitCode,
    string DriverFullName,
    decimal TotalDistanceKm,
    decimal FreightRevenue,
    decimal DieselFuelCost,
    decimal TollCost,
    decimal DriverPayrollCost,
    decimal MaintenanceProjectedCost,
    decimal AdministrativeExpensesCost,
    decimal TotalOperatingCost,
    decimal ContributionMargin,
    decimal NetProfitMarginPercentage,
    decimal CostPerKm,
    int? ClosureTypeId,
    string? ClosureTypeName,
    TripOperationalClosureStatus ClosureStatus,
    TripProfitabilityRating ProfitabilityStatus,
    string? ClosingDigitalSignatureSha256,
    string? ClosureNotes,
    DateTime CreatedAtUtc);

public record CalculateTripProfitabilityRequestDto(
    string TripFolio,
    int? AssignmentOrderId,
    int? FreightOrderId,
    string CustomerName,
    string Origin,
    string Destination,
    string TractorUnitCode,
    string DriverFullName,
    decimal TotalDistanceKm,
    decimal FreightRevenue,
    decimal DieselFuelCost,
    decimal TollCost,
    decimal DriverPayrollCost);

public record RegisterTripClosureRequestDto(
    int TripProfitabilityId,
    int ClosureTypeId,
    string ClosureNotes,
    bool SupervisorAuthorized);

public record AuditTripFinancialsRequestDto(
    int TripProfitabilityId,
    string AuditorNotes,
    bool Approved);

public record TripHistoricalAuditLogDto(
    int Id,
    int CompanyId,
    string TripFolio,
    string EventType,
    string PreviousStatus,
    string NewStatus,
    string Description,
    string TriggeredByUser,
    DateTime EventTimestampUtc,
    string ActionHashSha256,
    string? Comments);

public record TripCostsSummaryDto(
    int TotalTripsAnalyzed,
    int TripsPendingTariff,
    int ClosedTrips,
    decimal AverageContributionMargin,
    decimal AverageNetMarginPercentage,
    decimal TotalRevenue,
    decimal TotalOperatingCost,
    decimal TotalNetProfit);
