using System;
using System.Collections.Generic;
using Vortex.Domain.Entities;

namespace Vortex.Application.Features.YardManagement;

public record YardFacilityDto(
    int Id,
    int CompanyId,
    string YardCode,
    string YardName,
    int BaseLocationId,
    string BaseLocationName,
    decimal Latitude,
    decimal Longitude,
    int TotalSlotCapacity,
    int TotalDockBays,
    bool IsCrossDockFacility,
    bool IsActive,
    string Address,
    string SecurityContactPhone,
    string Comments,
    string YardSignatureSha256
);

public record CreateYardFacilityCommand(
    string YardCode,
    string YardName,
    int BaseLocationId,
    string BaseLocationName,
    decimal Latitude,
    decimal Longitude,
    int TotalSlotCapacity,
    int TotalDockBays,
    bool IsCrossDockFacility,
    string Address,
    string SecurityContactPhone,
    string Comments
);

public record UpdateYardFacilityCommand(
    int Id,
    string YardName,
    int BaseLocationId,
    string BaseLocationName,
    decimal Latitude,
    decimal Longitude,
    int TotalSlotCapacity,
    int TotalDockBays,
    bool IsCrossDockFacility,
    bool IsActive,
    string Address,
    string SecurityContactPhone,
    string Comments
);

public record YardVehicleCheckInDto(
    int Id,
    int CompanyId,
    int YardFacilityId,
    string YardName,
    string GatePassFolio,
    YardAccessType AccessType,
    YardVehicleType VehicleType,
    string EconomicNumber,
    string LicensePlate,
    string Trailer1Number,
    string Trailer2Number,
    string DollyNumber,
    int DriverId,
    string DriverName,
    string CarrierCompany,
    DateTime EventDateTimeUtc,
    decimal OdometerKm,
    string SecuritySealNumber,
    bool Inspection17PointsPassed,
    bool HasCargoDiscrepancy,
    string GateGuardUser,
    string Observations,
    string CheckInSignatureSha256
);

public record RegisterGatePassCommand(
    int YardFacilityId,
    string GatePassFolio,
    YardAccessType AccessType,
    YardVehicleType VehicleType,
    string EconomicNumber,
    string LicensePlate,
    string Trailer1Number,
    string Trailer2Number,
    string DollyNumber,
    int DriverId,
    string DriverName,
    string CarrierCompany,
    DateTime EventDateTimeUtc,
    decimal OdometerKm,
    string SecuritySealNumber,
    bool Inspection17PointsPassed,
    bool HasCargoDiscrepancy,
    string GateGuardUser,
    string Observations
);

public record YardShuntMovementDto(
    int Id,
    int CompanyId,
    int YardFacilityId,
    string YardName,
    string MovementFolio,
    string MovementType,
    YardMovementStatus Status,
    string TargetEquipmentNumber,
    string OriginNode,
    string DestinationNode,
    int HostlerDriverId,
    string HostlerDriverName,
    string HostlerEconomicNumber,
    DateTime RequestedTimeUtc,
    DateTime? StartTimeUtc,
    DateTime? CompletedTimeUtc,
    int AssociatedTripId,
    int AssociatedCustomerId,
    string CustomerName,
    bool IsFalseMove,
    string FalseMoveReason,
    string Remarks,
    string MovementSignatureSha256
);

public record CreateShuntMovementCommand(
    int YardFacilityId,
    string MovementFolio,
    string MovementType,
    string TargetEquipmentNumber,
    string OriginNode,
    string DestinationNode,
    int HostlerDriverId,
    string HostlerDriverName,
    string HostlerEconomicNumber,
    int AssociatedTripId,
    int AssociatedCustomerId,
    string CustomerName,
    string Remarks
);

public record CompleteShuntMovementCommand(
    int Id,
    DateTime CompletedTimeUtc,
    bool IsFalseMove,
    string FalseMoveReason,
    string Remarks
);

public record YardMovementTrackingDto(
    int Id,
    int CompanyId,
    int YardShuntMovementId,
    string MovementFolio,
    int SettlementBatchId,
    DateTime TrackingDateUtc,
    string HandoverType,
    string UnitNumber,
    string OperatorName,
    decimal StartKm,
    decimal EndKm,
    decimal DistanceCoveredKm,
    int DurationMinutes,
    bool IsPayableToOperator,
    bool IsSettled,
    decimal SettlementRateAmount,
    string InternalComments
);

public record RecordMovementTrackingCommand(
    int YardShuntMovementId,
    DateTime TrackingDateUtc,
    string HandoverType,
    string UnitNumber,
    string OperatorName,
    decimal StartKm,
    decimal EndKm,
    int DurationMinutes,
    bool IsPayableToOperator,
    decimal SettlementRateAmount,
    string InternalComments
);

public record YardParkingSlotDto(
    int Id,
    int CompanyId,
    int YardFacilityId,
    string YardName,
    string BlockZone,
    int SlotNumber,
    string SlotName,
    bool IsDockBay,
    YardParkingSlotStatus Status,
    string OccupyingEquipmentNumber,
    string OccupyingVin,
    DateTime? OccupiedSinceUtc,
    int DwellHours,
    string AssignedCustomerName,
    string Notes
);

public record AssignParkingSlotCommand(
    int SlotId,
    string OccupyingEquipmentNumber,
    string OccupyingVin,
    string AssignedCustomerName,
    string Notes
);

public record ReleaseParkingSlotCommand(
    int SlotId,
    string Notes
);

public record YardDemurrageTariffDto(
    int Id,
    int CompanyId,
    int YardFacilityId,
    string YardName,
    string TariffCode,
    string ConceptDescription,
    int CustomerId,
    string CustomerName,
    int FreeHoursAllowed,
    decimal RatePerHourAfterFreeTime,
    string Currency,
    bool AutomaticBilling,
    bool IsActive,
    string Notes
);

public record SaveYardDemurrageTariffCommand(
    int YardFacilityId,
    string TariffCode,
    string ConceptDescription,
    int CustomerId,
    string CustomerName,
    int FreeHoursAllowed,
    decimal RatePerHourAfterFreeTime,
    string Currency,
    bool AutomaticBilling,
    string Notes
);

public record CalculateDemurrageResultDto(
    int YardFacilityId,
    string EquipmentNumber,
    DateTime ArrivalDateTimeUtc,
    DateTime DepartureDateTimeUtc,
    decimal TotalHoursElapsed,
    int FreeHoursAllowed,
    decimal BillableHours,
    decimal RatePerHour,
    decimal TotalDemurrageAmount,
    string Currency,
    bool RequiresSpecialAuthorization
);

public record YardManagementKpisDto(
    int TotalYards,
    int ActiveVehiclesInYard,
    int TotalSlots,
    int OccupiedSlots,
    decimal YardOccupancyPercentage,
    int PendingShuntMovements,
    int CompletedMovementsToday,
    int CriticalDwellAlertsCount,
    decimal TotalDemurrageGeneratedMonth
);
