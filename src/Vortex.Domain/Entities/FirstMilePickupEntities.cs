using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public enum FirstMilePickupStatus
{
    Scheduled,
    EnRouteToOrigin,
    AtOriginLoading,
    Completed,
    IncidentDelayed,
    Cancelled
}

public enum CrossDockStatus
{
    SortingInProcess,
    Consolidated,
    LoadedOnTrunk,
    DispatchedInTransit,
    ReceivedAtDestHub
}

public enum PickupIncidentType
{
    ClientClosedOrAbsent,
    CargoNotReady,
    ExcessWeightOrVolume,
    DamagedPackagingPreExisting,
    IncompleteFiscalDocuments,
    AccessRestrictedNoPermit,
    Other
}

public class FirstMilePickupOrder : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string PickupFolio { get; set; } = string.Empty;
    public int? OrderId { get; set; }
    public int CustomerId { get; set; }
    public string CustomerRfc { get; set; } = string.Empty;
    public string CustomerBusinessName { get; set; } = string.Empty;
    public string OriginLocationCode { get; set; } = string.Empty;
    public string OriginAddress { get; set; } = string.Empty;
    public string ContactPerson { get; set; } = string.Empty;
    public string ContactPhone { get; set; } = string.Empty;
    public DateTime ScheduledPickupDateUtc { get; set; }
    public TimeSpan? TimeWindowStart { get; set; }
    public TimeSpan? TimeWindowEnd { get; set; }
    public DateTime? ActualArrivalDateUtc { get; set; }
    public DateTime? ActualDepartureDateUtc { get; set; }
    public FirstMilePickupStatus Status { get; set; } = FirstMilePickupStatus.Scheduled;
    public int? AssignedDriverEmployeeId { get; set; }
    public string? AssignedDriverName { get; set; }
    public string? AssignedTractorEconomicNumber { get; set; }
    public int TotalPackagesCount { get; set; }
    public decimal TotalGrossWeightKg { get; set; }
    public decimal TotalVolumetricWeightKg { get; set; }
    public decimal ServiceAgreedAmount { get; set; }
    public string Currency { get; set; } = "MXN";
    public string? DigitalProofOfDeliveryPodToken { get; set; }
    public string? ReceiverSignatureName { get; set; }
    public string? GeneralNotes { get; set; }

    public ICollection<PickupWaybillPackageItem> Packages { get; set; } = new List<PickupWaybillPackageItem>();
    public ICollection<PickupDeliveryIncidentRecord> Incidents { get; set; } = new List<PickupDeliveryIncidentRecord>();

    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string? UpdatedBy { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }
    public bool IsDeleted { get; set; }
    public string? DeletedBy { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
}

public class PickupWaybillPackageItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int FirstMilePickupOrderId { get; set; }
    public FirstMilePickupOrder? FirstMilePickupOrder { get; set; }

    public string WaybillTrackingCode { get; set; } = string.Empty;
    public string ProductDescription { get; set; } = string.Empty;
    public string PackagingTypeCode { get; set; } = "4H";
    public int QuantityPieces { get; set; } = 1;
    public decimal GrossWeightKg { get; set; }
    public decimal LengthCm { get; set; }
    public decimal WidthCm { get; set; }
    public decimal HeightCm { get; set; }
    public decimal VolumetricWeightKg { get; set; }
    public decimal BillableWeightKg { get; set; }
    public string SatProductServiceCode { get; set; } = "78101802";
    public bool IsHazardousMaterial { get; set; }
    public string? UnHazardousCode { get; set; }
    public decimal DeclaredCommercialValue { get; set; }
    public bool IsScannedAtPickup { get; set; }
    public DateTime? ScannedAtPickupDateUtc { get; set; }
    public bool IsScannedAtCrossDockHub { get; set; }
    public DateTime? ScannedAtCrossDockHubDateUtc { get; set; }
    public string BarcodeToken { get; set; } = string.Empty;

    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string? UpdatedBy { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }
    public bool IsDeleted { get; set; }
    public string? DeletedBy { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
}

public class CrossDockHubConsolidation : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string HubManifestFolio { get; set; } = string.Empty;
    public int SourceHubWarehouseId { get; set; }
    public string SourceHubWarehouseName { get; set; } = string.Empty;
    public int DestinationHubWarehouseId { get; set; }
    public string DestinationHubWarehouseName { get; set; } = string.Empty;
    public DateTime InboundArrivalDateUtc { get; set; } = DateTime.UtcNow;
    public string SortingDockNumber { get; set; } = "ANDEN-01";
    public string OutboundLoadingDockNumber { get; set; } = "ANDEN-08";
    public int TotalConsolidatedPackages { get; set; }
    public decimal TotalConsolidatedWeightKg { get; set; }
    public int? LinehaulTrunkAssignmentOrderId { get; set; }
    public CrossDockStatus Status { get; set; } = CrossDockStatus.SortingInProcess;
    public string SupervisorEmployeeName { get; set; } = string.Empty;
    public string? Notes { get; set; }

    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string? UpdatedBy { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }
    public bool IsDeleted { get; set; }
    public string? DeletedBy { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
}

public class PickupDeliveryIncidentRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int FirstMilePickupOrderId { get; set; }
    public FirstMilePickupOrder? FirstMilePickupOrder { get; set; }

    public string IncidentFolio { get; set; } = string.Empty;
    public PickupIncidentType IncidentType { get; set; } = PickupIncidentType.Other;
    public DateTime ReportedAtUtc { get; set; } = DateTime.UtcNow;
    public string ReportedByDriverName { get; set; } = string.Empty;
    public string DetailedDescription { get; set; } = string.Empty;
    public string? EvidencePhotoUrl { get; set; }
    public string ResolutionStatus { get; set; } = "PendingSupervisorReview";
    public string? ResolutionNotes { get; set; }
    public int DelayTimeInMinutes { get; set; }

    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string? UpdatedBy { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }
    public bool IsDeleted { get; set; }
    public string? DeletedBy { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
}

public class PickupZoneTariffAgreement : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string AgreementCode { get; set; } = string.Empty;
    public string ZoneName { get; set; } = string.Empty;
    public string ZoneClassification { get; set; } = "MetropolitanUrban";
    public decimal BasePickupFee { get; set; }
    public decimal IncludedWeightBaseKg { get; set; } = 100m;
    public decimal PricePerExcessKg { get; set; } = 3.50m;
    public decimal SpecialHandlingPalletFee { get; set; } = 150m;
    public int FreeWaitTimeMinutes { get; set; } = 45;
    public decimal DetentionFeePerHour { get; set; } = 450m;
    public bool IsActive { get; set; } = true;
    public string? Notes { get; set; }

    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string? UpdatedBy { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }
    public bool IsDeleted { get; set; }
    public string? DeletedBy { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
}
