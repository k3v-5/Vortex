namespace Vortex.Application.Features.LoadPlanningAndLogistics.DTOs;

public record LogisticsLoadPlanDto(
    int Id,
    int CompanyId,
    string PlanFolio,
    string Description,
    string OriginTerminal,
    string DestinationTerminal,
    DateTime ScheduledDepartureDateUtc,
    DateTime? ActualDepartureDateUtc,
    string AssignedTractorNumber,
    string AssignedCarHaulerMadrinaNumber,
    string AssignedOperatorName,
    int MaxVehicleCapacity,
    int LoadedVehicleCount,
    decimal TotalWeightKg,
    string Status,
    string SupervisorValidationSignature,
    DateTime CreatedAtUtc,
    string CreatedBy
);

public record CreateLogisticsLoadPlanRequest(
    int CompanyId,
    string PlanFolio,
    string Description,
    string OriginTerminal,
    string DestinationTerminal,
    DateTime ScheduledDepartureDateUtc,
    string AssignedTractorNumber,
    string AssignedCarHaulerMadrinaNumber,
    string AssignedOperatorName,
    int MaxVehicleCapacity,
    decimal TotalWeightKg
);

public record TransportOrderRequestDto(
    int Id,
    int CompanyId,
    string OrderFolio,
    int ClientId,
    string ClientName,
    string PickupAddress,
    string DeliveryAddress,
    DateTime RequestedDeliveryDateUtc,
    int RequestedVehicleCount,
    int AssignedVehicleCount,
    decimal AgreedFreightRate,
    string CurrencyCode,
    int? AssociatedLoadPlanId,
    string Status,
    string SpecialInstructions,
    DateTime CreatedAtUtc,
    string CreatedBy
);

public record CreateTransportOrderRequest(
    int CompanyId,
    string OrderFolio,
    int ClientId,
    string ClientName,
    string PickupAddress,
    string DeliveryAddress,
    DateTime RequestedDeliveryDateUtc,
    int RequestedVehicleCount,
    decimal AgreedFreightRate,
    string CurrencyCode,
    string SpecialInstructions
);

public record CarHaulerMadrinaYardItemDto(
    int Id,
    int CompanyId,
    string MadrinaNumber,
    string LicensePlate,
    string SerialOrDollyNumber,
    int VehicleCapacity,
    int CurrentOccupiedSlots,
    string CurrentYardLocation,
    DateTime? InspectionExpirationDateUtc,
    string OperationalStatus,
    bool HasFrontLicensePlate,
    string PhysicalConditionNotes,
    DateTime CreatedAtUtc,
    string CreatedBy
);

public record CreateCarHaulerMadrinaYardItemRequest(
    int CompanyId,
    string MadrinaNumber,
    string LicensePlate,
    string SerialOrDollyNumber,
    int VehicleCapacity,
    string CurrentYardLocation,
    DateTime? InspectionExpirationDateUtc,
    bool HasFrontLicensePlate,
    string PhysicalConditionNotes
);

public record VehicleVinTrackingItemDto(
    int Id,
    int CompanyId,
    string VinNumber,
    string Brand,
    string Model,
    int ModelYear,
    string Color,
    int? AssociatedTransportOrderId,
    int? AssociatedLoadPlanId,
    string AssignedCarHaulerNumber,
    int PositionDeckIndex,
    string Status,
    bool HasTransitDamageReported,
    string DamageDescription,
    DateTime CreatedAtUtc,
    string CreatedBy
);

public record CreateVehicleVinTrackingItemRequest(
    int CompanyId,
    string VinNumber,
    string Brand,
    string Model,
    int ModelYear,
    string Color,
    int? AssociatedTransportOrderId,
    int? AssociatedLoadPlanId,
    string AssignedCarHaulerNumber,
    int PositionDeckIndex,
    string Status
);

public record CargoRiggingEquipmentAssignmentDto(
    int Id,
    int CompanyId,
    string AssignmentFolio,
    string EquipmentType,
    string SerialOrCode,
    int Quantity,
    string AssignedTractorOrTrailerNumber,
    string AssignedOperatorName,
    DateTime AssignedDateUtc,
    DateTime? ReturnDateUtc,
    string Status,
    string InspectionConditionNotes,
    DateTime CreatedAtUtc,
    string CreatedBy
);

public record CreateCargoRiggingEquipmentAssignmentRequest(
    int CompanyId,
    string AssignmentFolio,
    string EquipmentType,
    string SerialOrCode,
    int Quantity,
    string AssignedTractorOrTrailerNumber,
    string AssignedOperatorName,
    string InspectionConditionNotes
);

public record CargoTypeClassificationDto(
    int Id,
    int CompanyId,
    string CargoCode,
    string Name,
    string Category,
    decimal MaxAllowableWeightKg,
    bool RequiresSpecialRiggingPermit,
    bool IsActive,
    string Description,
    DateTime CreatedAtUtc,
    string CreatedBy
);

public record CreateCargoTypeClassificationRequest(
    int CompanyId,
    string CargoCode,
    string Name,
    string Category,
    decimal MaxAllowableWeightKg,
    bool RequiresSpecialRiggingPermit,
    string Description
);

public record LoadPlanningAndLogisticsKpiDto(
    int ActiveLoadPlansCount,
    int PendingTransportOrdersCount,
    int AvailableCarHaulersCount,
    int TrackedVinsInTransitCount,
    decimal ActiveFreightRevenueMxn
);

public record ValidateAndDispatchLoadPlanRequest(
    int LoadPlanId,
    string SupervisorName,
    string DispatchNotes
);
