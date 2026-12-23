using System;

namespace Vortex.Application.Dtos;

public record YardBayTerminalDto(
    int Id,
    int CompanyId,
    string YardCode,
    string YardName,
    string Address,
    string City,
    string State,
    int TotalSlotsCapacity,
    int TotalRampBaysCapacity,
    string YardType,
    string Status,
    string? ManagerContactName,
    string? ContactPhone,
    string? Notes,
    DateTime CreatedAtUtc
);

public record CreateYardBayTerminalDto(
    string YardCode,
    string YardName,
    string Address,
    string City,
    string State,
    int TotalSlotsCapacity,
    int TotalRampBaysCapacity,
    string YardType,
    string? ManagerContactName,
    string? ContactPhone,
    string? Notes
);

public record UpdateYardBayTerminalDto(
    string YardName,
    string Address,
    string City,
    string State,
    int TotalSlotsCapacity,
    int TotalRampBaysCapacity,
    string YardType,
    string Status,
    string? ManagerContactName,
    string? ContactPhone,
    string? Notes
);

public record YardBaySlotDto(
    int Id,
    int CompanyId,
    int YardLocationId,
    string SlotNumber,
    string BlockZone,
    string SlotType,
    string OccupancyStatus,
    string? CurrentUnitEconomicNumber,
    string? CurrentTrailerEconomicNumber,
    string? CurrentVinOrContainer,
    DateTime? OccupiedSinceUtc,
    int DwellTimeMinutes,
    bool IsDwellTimeExceeded,
    string? Notes,
    DateTime CreatedAtUtc
);

public record CreateYardBaySlotDto(
    int YardLocationId,
    string SlotNumber,
    string BlockZone,
    string SlotType,
    string? Notes
);

public record UpdateYardBaySlotDto(
    string SlotNumber,
    string BlockZone,
    string SlotType,
    string OccupancyStatus,
    string? Notes
);

public record AssignSlotOccupantDto(
    string? CurrentUnitEconomicNumber,
    string? CurrentTrailerEconomicNumber,
    string? CurrentVinOrContainer,
    string? Notes
);

public record YardGateAccessDto(
    int Id,
    int CompanyId,
    int YardLocationId,
    string AccessFolio,
    string AccessType,
    string UnitEconomicNumber,
    string? Trailer1EconomicNumber,
    string? Trailer2EconomicNumber,
    string? DollyEconomicNumber,
    string DriverFullName,
    string? DriverLicenseNumber,
    double OdometerKm,
    double FuelLevelPercentage,
    string? SecuritySealNumber,
    bool Inspection17PointsPassed,
    string? InspectionObservations,
    string VisitReason,
    DateTime AccessDateUtc,
    string GateGuardUser,
    string Status,
    string? Notes,
    DateTime CreatedAtUtc
);

public record CreateYardGateAccessDto(
    int YardLocationId,
    string AccessType,
    string UnitEconomicNumber,
    string? Trailer1EconomicNumber,
    string? Trailer2EconomicNumber,
    string? DollyEconomicNumber,
    string DriverFullName,
    string? DriverLicenseNumber,
    double OdometerKm,
    double FuelLevelPercentage,
    string? SecuritySealNumber,
    bool Inspection17PointsPassed,
    string? InspectionObservations,
    string VisitReason,
    string? Notes
);

public record YardMovementOrderDto(
    int Id,
    int CompanyId,
    int YardLocationId,
    string MovementFolio,
    string UnitOrTrailerIdentifier,
    string? ContainerOrBooking,
    int? OriginSlotId,
    string OriginSlotCode,
    int? DestinationSlotId,
    string DestinationSlotCode,
    string MovementReason,
    string? YardMuleEconomicNumber,
    string YardOperatorFullName,
    string Status,
    DateTime ScheduledAtUtc,
    DateTime? StartedAtUtc,
    DateTime? CompletedAtUtc,
    int CycleDurationMinutes,
    decimal CostAmount,
    string? Notes,
    DateTime CreatedAtUtc
);

public record CreateYardMovementOrderDto(
    int YardLocationId,
    string UnitOrTrailerIdentifier,
    string? ContainerOrBooking,
    int? OriginSlotId,
    string OriginSlotCode,
    int? DestinationSlotId,
    string DestinationSlotCode,
    string MovementReason,
    string? YardMuleEconomicNumber,
    string YardOperatorFullName,
    string? Notes
);

public record StartMovementOrderDto(
    string? YardMuleEconomicNumber,
    string? YardOperatorFullName,
    string? Notes
);

public record CompleteMovementOrderDto(
    int CycleDurationMinutes,
    string? Notes
);

public record YardManeuverRateDto(
    int Id,
    int CompanyId,
    string RateCode,
    string ServiceDescription,
    decimal BaseAmount,
    decimal TaxVatPercentage,
    decimal TaxVatAmount,
    decimal TotalAmount,
    string Currency,
    bool IsCustomerBillable,
    string Status,
    string? Notes,
    DateTime CreatedAtUtc
);

public record CreateYardManeuverRateDto(
    string RateCode,
    string ServiceDescription,
    decimal BaseAmount,
    decimal TaxVatPercentage,
    string Currency,
    bool IsCustomerBillable,
    string? Notes
);

public record YardOperationsDashboardSummaryDto(
    int TotalYards,
    int TotalBaysAndSlots,
    int OccupiedSlots,
    int AvailableSlots,
    int SlotsWithExceededDwellTime,
    int ActiveMovementsCount,
    int CompletedMovementsToday,
    int GateAccessesToday,
    double OverallOccupancyRatePercentage
);
