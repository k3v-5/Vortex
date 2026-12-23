using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.YardOperationsYms.Dtos;

public record YardTerminalDto(
    int Id,
    int CompanyId,
    string TerminalCode,
    string Name,
    string Address,
    string City,
    string State,
    decimal Latitude,
    decimal Longitude,
    int TotalTractorCapacity,
    int TotalTrailerCapacity,
    int TotalReeferSlots,
    decimal SurfaceSquareMeters,
    bool HasGateSecurity,
    bool HasScaleWim,
    string Status,
    string Remarks,
    int ActiveZonesCount,
    int OccupiedSlotsCount,
    int TotalCapacity
);

public record CreateYardTerminalRequest(
    string TerminalCode,
    string Name,
    string Address,
    string City,
    string State,
    decimal Latitude,
    decimal Longitude,
    int TotalTractorCapacity,
    int TotalTrailerCapacity,
    int TotalReeferSlots,
    decimal SurfaceSquareMeters,
    bool HasGateSecurity,
    bool HasScaleWim,
    string Remarks
);

public record YardZoneBlockDto(
    int Id,
    int CompanyId,
    int TerminalId,
    string BlockCode,
    string Name,
    string ZoneType,
    int CapacitySlots,
    string Status,
    int OccupiedCount,
    int AvailableCount
);

public record CreateYardZoneBlockRequest(
    int TerminalId,
    string BlockCode,
    string Name,
    string ZoneType,
    int CapacitySlots
);

public record YardParkingBaySlotDto(
    int Id,
    int CompanyId,
    int ZoneBlockId,
    string SlotNumber,
    string AllowedVehicleType,
    bool IsReeferPowered,
    string OccupancyStatus,
    string? CurrentVehicleEconomicNumber,
    string? CurrentVehicleVin,
    DateTime? OccupiedSinceUtc,
    string ZoneName,
    string BlockCode
);

public record AssignBaySlotRequest(
    int SlotId,
    string EconomicNumber,
    string? Vin,
    string VehicleType
);

public record YardVehicleStayRecordDto(
    int Id,
    int CompanyId,
    int TerminalId,
    string TerminalName,
    string StayFolio,
    string VehicleType,
    string EconomicNumber,
    string LicensePlates,
    string? Vin,
    string OperatorName,
    string CarrierName,
    string EntryReason,
    int? AssignedSlotId,
    string AssignedSlotNumber,
    DateTime EntryTimeUtc,
    DateTime? ExitTimeUtc,
    string SecuritySealNumberIn,
    string? SecuritySealNumberOut,
    decimal FuelLevelPercentageIn,
    decimal? FuelLevelPercentageOut,
    decimal OdometerReadingIn,
    decimal? OdometerReadingOut,
    bool HasCipatInspection,
    string Status,
    string Remarks,
    decimal DwellHours,
    decimal EstimatedStayCost
);

public record RegisterVehicleEntryRequest(
    int TerminalId,
    string VehicleType,
    string EconomicNumber,
    string LicensePlates,
    string? Vin,
    string OperatorName,
    string CarrierName,
    string EntryReason,
    int? AssignedSlotId,
    string SecuritySealNumberIn,
    decimal FuelLevelPercentageIn,
    decimal OdometerReadingIn,
    string Remarks
);

public record RegisterVehicleExitRequest(
    int StayRecordId,
    string SecuritySealNumberOut,
    decimal FuelLevelPercentageOut,
    decimal OdometerReadingOut,
    string Remarks
);

public record YardInternalMoveOrderDto(
    int Id,
    int CompanyId,
    int StayRecordId,
    string MoveFolio,
    string VehicleEconomicNumber,
    string SourceSlotNumber,
    string TargetSlotNumber,
    string YardDriverEmployeeName,
    string MoveReason,
    string Priority,
    string MoveStatus,
    DateTime RequestedTimeUtc,
    DateTime? CompletedTimeUtc,
    string Remarks
);

public record CreateInternalMoveOrderRequest(
    int StayRecordId,
    string TargetSlotNumber,
    string YardDriverEmployeeName,
    string MoveReason,
    string Priority,
    string Remarks
);

public record CompleteInternalMoveOrderRequest(
    int MoveOrderId,
    string Remarks
);

public record YardManeuverVoucherDto(
    int Id,
    int CompanyId,
    int TerminalId,
    string VoucherFolio,
    string? RelatedOrderFolio,
    string ManeuverProviderName,
    string ManeuverType,
    int LaborPersonnelCount,
    decimal AgreedAmount,
    decimal VatAmount,
    decimal TotalAmount,
    string Currency,
    string AuthorizedByUserName,
    string? ApprovalSignatureToken,
    string VoucherStatus,
    string Remarks,
    DateTime CreatedAtUtc
);

public record CreateYardManeuverVoucherRequest(
    int TerminalId,
    string? RelatedOrderFolio,
    string ManeuverProviderName,
    string ManeuverType,
    int LaborPersonnelCount,
    decimal AgreedAmount,
    string Currency,
    string AuthorizedByUserName,
    string Remarks
);

public record YardServiceCatalogDto(
    int Id,
    int CompanyId,
    string ServiceCode,
    string Name,
    string Description,
    string UnitOfMeasure,
    decimal BasePrice,
    bool IsTaxable,
    string Status
);

public record CreateYardServiceCatalogRequest(
    string ServiceCode,
    string Name,
    string Description,
    string UnitOfMeasure,
    decimal BasePrice,
    bool IsTaxable
);

public record YardServiceExecutionDto(
    int Id,
    int CompanyId,
    int TerminalId,
    int ServiceCatalogId,
    string ServiceCode,
    string ServiceName,
    string TargetVehicleEconomicNumber,
    decimal Quantity,
    decimal UnitPrice,
    decimal TotalCost,
    string PerformedByOperatorName,
    DateTime ExecutionDateUtc,
    string Status,
    string Notes
);

public record ExecuteYardServiceRequest(
    int TerminalId,
    int ServiceCatalogId,
    string TargetVehicleEconomicNumber,
    decimal Quantity,
    string PerformedByOperatorName,
    string Notes
);

public record YardInventoryCheckRecordDto(
    int Id,
    int CompanyId,
    int StayRecordId,
    string CheckFolio,
    string InspectorName,
    bool CabinClean,
    bool TiresPressureOk,
    bool LightsFunctioning,
    bool CargoSealsIntact,
    bool TarpaulinsTiedOk,
    bool HazmatPlacardsValid,
    int CipatPointsVerified,
    string ResultEvaluation,
    string Observations,
    DateTime InspectionDateUtc
);

public record CreateInventoryCheckRecordRequest(
    int StayRecordId,
    string InspectorName,
    bool CabinClean,
    bool TiresPressureOk,
    bool LightsFunctioning,
    bool CargoSealsIntact,
    bool TarpaulinsTiedOk,
    bool HazmatPlacardsValid,
    int CipatPointsVerified,
    string ResultEvaluation,
    string Observations
);

public record YardManeuverInvoiceReconciliationDto(
    int Id,
    int CompanyId,
    int ManeuverVoucherId,
    string VoucherFolio,
    string VendorTaxIdRfc,
    string VendorLegalName,
    string InvoiceUuid,
    string InvoiceSeriesFolio,
    decimal VoucherAmount,
    decimal InvoicedAmount,
    decimal VarianceAmount,
    string ReconciliationStatus,
    string ReconciledByUserName,
    string? DigitalToken,
    DateTime ReconciliationDateUtc
);

public record ReconcileManeuverInvoiceRequest(
    int ManeuverVoucherId,
    string VendorTaxIdRfc,
    string VendorLegalName,
    string InvoiceUuid,
    string InvoiceSeriesFolio,
    decimal InvoicedAmount,
    string ReconciledByUserName
);

public record YardDashboardKpisDto(
    int TotalTerminals,
    int ActiveVehiclesInYard,
    int OccupiedBays,
    int AvailableBays,
    decimal OccupancyRatePercentage,
    int PendingMoveOrders,
    decimal IssuedVouchersTotalAmount,
    int ReconciledInvoicesCount
);

public record SaveLegacyParkingServiceRequest(
    int? Id,
    string Concept,
    string UnitOfMeasure,
    int? FirstService,
    int? EveryService,
    int? Alert1,
    int? Alert2,
    decimal BasePrice,
    bool IsTaxable,
    string? User
);

public record LegacyParkingServiceDto(
    int Id,
    int CompanyId,
    string ServiceCode,
    string Concept,
    string UnitOfMeasure,
    int? FirstService,
    int? EveryService,
    int? Alert1,
    int? Alert2,
    decimal BasePrice,
    string Status,
    string Message
);
