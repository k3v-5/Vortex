using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.IndustrialMachineryWeighing.Dtos;

public record WeighingScaleTicketDto(
    int Id,
    int CompanyId,
    string TicketFolio,
    string WeighingType,
    decimal GrossWeightKg,
    decimal TareWeightKg,
    decimal NetWeightKg,
    decimal PricePerTon,
    decimal TotalAmount,
    int? ClientId,
    string ClientBusinessName,
    string VehiclePlates,
    string DriverName,
    string ProductName,
    string ScaleTerminalCode,
    string Status,
    string? Notes,
    DateTime CreatedAtUtc
);

public record CreateWeighingScaleTicketRequest(
    string TicketFolio,
    string WeighingType,
    decimal GrossWeightKg,
    decimal TareWeightKg,
    decimal PricePerTon,
    int? ClientId,
    string ClientBusinessName,
    string VehiclePlates,
    string DriverName,
    string ProductName,
    string? ScaleTerminalCode,
    string? Notes
);

public record MaterialCollectionOrderDto(
    int Id,
    int CompanyId,
    string CollectionFolio,
    int? ShippingOrderId,
    int ClientId,
    string ClientName,
    DateTime ScheduledDate,
    string CollectionAddress,
    int RouteOrder,
    decimal EstimatedWeightKg,
    decimal AgreedAmount,
    string Status,
    string? AssignedVehiclePlates,
    string? DriverName,
    string? Observation,
    List<CollectionItemCargoManifestDto> Items,
    DateTime CreatedAtUtc
);

public record CreateMaterialCollectionOrderRequest(
    string CollectionFolio,
    int? ShippingOrderId,
    int ClientId,
    string ClientName,
    DateTime ScheduledDate,
    string CollectionAddress,
    int RouteOrder,
    decimal EstimatedWeightKg,
    decimal AgreedAmount,
    string? AssignedVehiclePlates,
    string? DriverName,
    string? Observation,
    List<CreateCollectionItemRequest>? Items
);

public record CollectionItemCargoManifestDto(
    int Id,
    int CollectionOrderId,
    string SatProductCode,
    string SatUnitCode,
    string ProductDescription,
    decimal LoadingQuantity,
    decimal UnloadingQuantity,
    string UnitOfMeasure,
    string? StccHazardousCode,
    bool IsHazardousMaterial,
    string? CofeprisSectorCode,
    string? ActiveIngredientName,
    string? ChemicalName,
    string? BatchNumber,
    DateTime? ExpirationDate,
    string Status
);

public record CreateCollectionItemRequest(
    string SatProductCode,
    string SatUnitCode,
    string ProductDescription,
    decimal LoadingQuantity,
    decimal UnloadingQuantity,
    string UnitOfMeasure,
    string? StccHazardousCode,
    bool IsHazardousMaterial,
    string? CofeprisSectorCode,
    string? ActiveIngredientName,
    string? ChemicalName,
    string? BatchNumber,
    DateTime? ExpirationDate
);

public record IndustrialMachineryUnitDto(
    int Id,
    int CompanyId,
    string EconomicNumber,
    string MachineryType,
    string Brand,
    string Model,
    int ModelYear,
    string SerialVinNumber,
    decimal CurrentHourMeter,
    decimal OperatingCapacityTons,
    string AssignedBaseLocation,
    string Status,
    decimal HourlyRentalRate,
    string? Notes,
    DateTime CreatedAtUtc
);

public record RegisterMachineryUnitRequest(
    string EconomicNumber,
    string MachineryType,
    string Brand,
    string Model,
    int ModelYear,
    string SerialVinNumber,
    decimal CurrentHourMeter,
    decimal OperatingCapacityTons,
    string AssignedBaseLocation,
    decimal HourlyRentalRate,
    string? Notes
);

public record MachineryWorkOrderTaskDto(
    int Id,
    int CompanyId,
    int MachineryUnitId,
    int? ShippingOrderId,
    string TaskCode,
    string TaskDescription,
    DateTime WorkDate,
    decimal InitialHourMeter,
    decimal FinalHourMeter,
    decimal TotalHoursWorked,
    decimal HourlyRate,
    decimal SubtotalAmount,
    int OperatorEmployeeId,
    string OperatorName,
    string Status,
    string? SupervisorNotes,
    DateTime CreatedAtUtc
);

public record LogMachineryWorkTaskRequest(
    int MachineryUnitId,
    int? ShippingOrderId,
    string TaskCode,
    string TaskDescription,
    DateTime WorkDate,
    decimal InitialHourMeter,
    decimal FinalHourMeter,
    decimal HourlyRate,
    int OperatorEmployeeId,
    string OperatorName,
    string? SupervisorNotes
);

public record FerryCrossingTransitRecordDto(
    int Id,
    int CompanyId,
    string CrossingFolio,
    string FerryShippingLine,
    string RoutePath,
    string VesselName,
    DateTime DepartureScheduledUtc,
    DateTime? ArrivalActualUtc,
    string TractorPlates,
    string? TrailerPlates,
    decimal CrossingFareAmount,
    string BookingConfirmationCode,
    string Status,
    string? DriverName,
    DateTime CreatedAtUtc
);

public record RegisterFerryCrossingRequest(
    string CrossingFolio,
    string FerryShippingLine,
    string RoutePath,
    string VesselName,
    DateTime DepartureScheduledUtc,
    string TractorPlates,
    string? TrailerPlates,
    decimal CrossingFareAmount,
    string BookingConfirmationCode,
    string? DriverName
);

public record SanitaryLandfillHaulageUnitDto(
    int Id,
    int CompanyId,
    string EconomicNumber,
    string VehiclePlates,
    string EnvironmentalPermitNumber,
    string LandfillFacilityName,
    decimal AuthorizedVolumeCapacityM3,
    decimal MaxGrossPayloadTons,
    DateTime PermitExpirationDate,
    string AuthorizedWasteCategory,
    bool HasTarpCoverVerification,
    string Status,
    DateTime CreatedAtUtc
);

public record RegisterLandfillUnitRequest(
    string EconomicNumber,
    string VehiclePlates,
    string EnvironmentalPermitNumber,
    string LandfillFacilityName,
    decimal AuthorizedVolumeCapacityM3,
    decimal MaxGrossPayloadTons,
    DateTime PermitExpirationDate,
    string AuthorizedWasteCategory,
    bool HasTarpCoverVerification
);

public record CofeprisSanitaryRegulatoryProfileDto(
    int Id,
    int CompanyId,
    int ShippingOrderId,
    string SectorCofeprisCode,
    string SectorDescription,
    string ActiveIngredientName,
    string ChemicalFormalName,
    string SanitaryRegistrationFolio,
    string VucemImportPermitFolio,
    string CasChemicalAbstractNumber,
    bool RequiresColdChainMonitoring,
    decimal? TargetTemperatureCelsius,
    decimal? MaxTemperatureToleranceCelsius,
    string Status,
    DateTime CreatedAtUtc
);

public record SetCofeprisProfileRequest(
    int ShippingOrderId,
    string SectorCofeprisCode,
    string SectorDescription,
    string ActiveIngredientName,
    string ChemicalFormalName,
    string SanitaryRegistrationFolio,
    string VucemImportPermitFolio,
    string CasChemicalAbstractNumber,
    bool RequiresColdChainMonitoring,
    decimal? TargetTemperatureCelsius,
    decimal? MaxTemperatureToleranceCelsius
);

public record SpecializedTankerOrderDto(
    int Id,
    int CompanyId,
    int ShippingOrderId,
    string TankerEconomicNumber,
    decimal CapacityLiters,
    string TankMaterialGrade,
    int CompartmentsCount,
    bool IsFoodGradeCertified,
    bool HasVaporRecoverySystem,
    string WashoutCertificateFolio,
    DateTime WashoutCertificateDate,
    string Status,
    DateTime CreatedAtUtc
);

public record AssignSpecializedTankerRequest(
    int ShippingOrderId,
    string TankerEconomicNumber,
    decimal CapacityLiters,
    string TankMaterialGrade,
    int CompartmentsCount,
    bool IsFoodGradeCertified,
    bool HasVaporRecoverySystem,
    string WashoutCertificateFolio
);

public record MachineryOperationBeneficiaryTypeDto(
    int Id,
    int CompanyId,
    string OperationCode,
    string OperationName,
    string BeneficiaryCategory,
    bool AllowsDifferentialRates,
    bool RequiresSupervisorDigitalSign,
    string Status,
    DateTime CreatedAtUtc
);

public record CreateBeneficiaryTypeRequest(
    string OperationCode,
    string OperationName,
    string BeneficiaryCategory,
    bool AllowsDifferentialRates,
    bool RequiresSupervisorDigitalSign
);

public record IndustrialMachineryKpiSummaryDto(
    decimal TotalWeighingNetTonsToday,
    int ActiveCollectionOrdersCount,
    int AvailableMachineryUnitsCount,
    int FerryCrossingsBookedCount,
    int ValidatedCofeprisProfilesCount
);
