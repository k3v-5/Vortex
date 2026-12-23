using System;
using System.Collections.Generic;
using Vortex.Domain.Entities;

namespace Vortex.Application.Dtos;

public record PickupWaybillPackageItemDto(
    int Id,
    int FirstMilePickupOrderId,
    string WaybillTrackingCode,
    string ProductDescription,
    string PackagingTypeCode,
    int QuantityPieces,
    decimal GrossWeightKg,
    decimal LengthCm,
    decimal WidthCm,
    decimal HeightCm,
    decimal VolumetricWeightKg,
    decimal BillableWeightKg,
    string SatProductServiceCode,
    bool IsHazardousMaterial,
    string? UnHazardousCode,
    decimal DeclaredCommercialValue,
    bool IsScannedAtPickup,
    DateTime? ScannedAtPickupDateUtc,
    bool IsScannedAtCrossDockHub,
    DateTime? ScannedAtCrossDockHubDateUtc,
    string BarcodeToken
);

public record PickupDeliveryIncidentRecordDto(
    int Id,
    int FirstMilePickupOrderId,
    string IncidentFolio,
    PickupIncidentType IncidentType,
    DateTime ReportedAtUtc,
    string ReportedByDriverName,
    string DetailedDescription,
    string? EvidencePhotoUrl,
    string ResolutionStatus,
    string? ResolutionNotes,
    int DelayTimeInMinutes
);

public record FirstMilePickupOrderDto(
    int Id,
    int CompanyId,
    string PickupFolio,
    int? OrderId,
    int CustomerId,
    string CustomerRfc,
    string CustomerBusinessName,
    string OriginLocationCode,
    string OriginAddress,
    string ContactPerson,
    string ContactPhone,
    DateTime ScheduledPickupDateUtc,
    TimeSpan? TimeWindowStart,
    TimeSpan? TimeWindowEnd,
    DateTime? ActualArrivalDateUtc,
    DateTime? ActualDepartureDateUtc,
    FirstMilePickupStatus Status,
    int? AssignedDriverEmployeeId,
    string? AssignedDriverName,
    string? AssignedTractorEconomicNumber,
    int TotalPackagesCount,
    decimal TotalGrossWeightKg,
    decimal TotalVolumetricWeightKg,
    decimal ServiceAgreedAmount,
    string Currency,
    string? DigitalProofOfDeliveryPodToken,
    string? ReceiverSignatureName,
    string? GeneralNotes,
    IReadOnlyList<PickupWaybillPackageItemDto> Packages,
    IReadOnlyList<PickupDeliveryIncidentRecordDto> Incidents
);

public record AddPackageToPickupDto(
    string WaybillTrackingCode,
    string ProductDescription,
    string PackagingTypeCode,
    int QuantityPieces,
    decimal GrossWeightKg,
    decimal LengthCm,
    decimal WidthCm,
    decimal HeightCm,
    string SatProductServiceCode,
    bool IsHazardousMaterial,
    string? UnHazardousCode,
    decimal DeclaredCommercialValue
);

public record CreateFirstMilePickupOrderDto(
    int CompanyId,
    string PickupFolio,
    int? OrderId,
    int CustomerId,
    string CustomerRfc,
    string CustomerBusinessName,
    string OriginLocationCode,
    string OriginAddress,
    string ContactPerson,
    string ContactPhone,
    DateTime ScheduledPickupDateUtc,
    TimeSpan? TimeWindowStart,
    TimeSpan? TimeWindowEnd,
    int? AssignedDriverEmployeeId,
    string? AssignedDriverName,
    string? AssignedTractorEconomicNumber,
    decimal ServiceAgreedAmount,
    string? Currency,
    string? GeneralNotes,
    List<AddPackageToPickupDto> Packages
);

public record CompletePickupOrderDto(
    int Id,
    DateTime ActualDepartureDateUtc,
    string ReceiverSignatureName,
    string DigitalProofOfDeliveryPodToken,
    string CompletedByUser
);

public record CrossDockHubConsolidationDto(
    int Id,
    int CompanyId,
    string HubManifestFolio,
    int SourceHubWarehouseId,
    string SourceHubWarehouseName,
    int DestinationHubWarehouseId,
    string DestinationHubWarehouseName,
    DateTime InboundArrivalDateUtc,
    string SortingDockNumber,
    string OutboundLoadingDockNumber,
    int TotalConsolidatedPackages,
    decimal TotalConsolidatedWeightKg,
    int? LinehaulTrunkAssignmentOrderId,
    CrossDockStatus Status,
    string SupervisorEmployeeName,
    string? Notes
);

public record CreateCrossDockHubConsolidationDto(
    int CompanyId,
    string HubManifestFolio,
    int SourceHubWarehouseId,
    string SourceHubWarehouseName,
    int DestinationHubWarehouseId,
    string DestinationHubWarehouseName,
    string SortingDockNumber,
    string OutboundLoadingDockNumber,
    int TotalConsolidatedPackages,
    decimal TotalConsolidatedWeightKg,
    int? LinehaulTrunkAssignmentOrderId,
    string SupervisorEmployeeName,
    string? Notes
);

public record UpdateCrossDockStatusDto(
    int Id,
    CrossDockStatus NewStatus,
    string UpdatedByUser,
    string? Notes
);

public record ReportPickupIncidentDto(
    int FirstMilePickupOrderId,
    string IncidentFolio,
    PickupIncidentType IncidentType,
    string ReportedByDriverName,
    string DetailedDescription,
    string? EvidencePhotoUrl,
    int DelayTimeInMinutes
);

public record PickupZoneTariffAgreementDto(
    int Id,
    int CompanyId,
    string AgreementCode,
    string ZoneName,
    string ZoneClassification,
    decimal BasePickupFee,
    decimal IncludedWeightBaseKg,
    decimal PricePerExcessKg,
    decimal SpecialHandlingPalletFee,
    int FreeWaitTimeMinutes,
    decimal DetentionFeePerHour,
    bool IsActive,
    string? Notes
);

public record CreatePickupZoneTariffAgreementDto(
    int CompanyId,
    string AgreementCode,
    string ZoneName,
    string ZoneClassification,
    decimal BasePickupFee,
    decimal IncludedWeightBaseKg,
    decimal PricePerExcessKg,
    decimal SpecialHandlingPalletFee,
    int FreeWaitTimeMinutes,
    decimal DetentionFeePerHour,
    string? Notes
);

public record FirstMilePickupDashboardSummaryDto(
    int TotalScheduledPickupsToday,
    int TotalActivePickupsInProgress,
    int TotalCompletedPickupsThisMonth,
    int TotalOpenIncidentsReported,
    int TotalConsolidatedHubManifests,
    decimal TotalBillableWeightHandledKg,
    decimal TotalPickupRevenueAmount,
    decimal TotalDetentionFeeAssessedAmount
);

public record CancelFirstMilePickupDto(
    string CancelledByUser,
    string Reason
);

