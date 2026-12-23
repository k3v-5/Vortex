using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class YardTerminal : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string TerminalCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public int TotalTractorCapacity { get; set; }
    public int TotalTrailerCapacity { get; set; }
    public int TotalReeferSlots { get; set; }
    public decimal SurfaceSquareMeters { get; set; }
    public bool HasGateSecurity { get; set; }
    public bool HasScaleWim { get; set; }
    public int SectionsCount { get; set; }
    public int RowsCount { get; set; }
    public int ColumnsPerSectionCount { get; set; }
    public string Status { get; set; } = "ACTIVE";
    public string? Remarks { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public virtual ICollection<YardZoneBlock> ZoneBlocks { get; set; } = new List<YardZoneBlock>();
}

public class YardZoneBlock : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int TerminalId { get; set; }
    public int BlockNumber { get; set; }
    public string BlockCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string ZoneType { get; set; } = "STAGING";
    public int CapacitySlots { get; set; }
    public string Status { get; set; } = "ACTIVE";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public virtual YardTerminal? Terminal { get; set; }
    public virtual ICollection<YardParkingBaySlot> Slots { get; set; } = new List<YardParkingBaySlot>();
}

public class YardParkingBaySlot : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int ZoneBlockId { get; set; }
    public int RowNumber { get; set; }
    public int SlotIndexNumber { get; set; }
    public string SlotNumber { get; set; } = string.Empty;
    public string AllowedVehicleType { get; set; } = "TRAILER_53";
    public bool IsReeferPowered { get; set; }
    public string OccupancyStatus { get; set; } = "AVAILABLE";
    public string? CurrentVehicleEconomicNumber { get; set; }
    public string? CurrentVehicleVin { get; set; }
    public DateTime? OccupiedSinceUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public virtual YardZoneBlock? ZoneBlock { get; set; }
}

public class YardVehicleStayRecord : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int TerminalId { get; set; }
    public string StayFolio { get; set; } = string.Empty;
    public string VehicleType { get; set; } = "TRACTOR";
    public string EconomicNumber { get; set; } = string.Empty;
    public string LicensePlates { get; set; } = string.Empty;
    public string Vin { get; set; } = string.Empty;
    public string OperatorName { get; set; } = string.Empty;
    public string CarrierName { get; set; } = string.Empty;
    public string EntryReason { get; set; } = "UNLOADING";
    public int? AssignedSlotId { get; set; }
    public string? AssignedSlotNumber { get; set; }
    public DateTime EntryTimeUtc { get; set; } = DateTime.UtcNow;
    public DateTime? ExitTimeUtc { get; set; }
    public string? SecuritySealNumberIn { get; set; }
    public string? SecuritySealNumberOut { get; set; }
    public decimal FuelLevelPercentageIn { get; set; }
    public decimal FuelLevelPercentageOut { get; set; }
    public decimal OdometerReadingIn { get; set; }
    public decimal OdometerReadingOut { get; set; }
    public bool HasCipatInspection { get; set; }
    public string Status { get; set; } = "IN_YARD";
    public string? Remarks { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public virtual YardTerminal? Terminal { get; set; }
}

public class YardInternalMoveOrder : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int StayRecordId { get; set; }
    public string MoveFolio { get; set; } = string.Empty;
    public string VehicleEconomicNumber { get; set; } = string.Empty;
    public string SourceSlotNumber { get; set; } = string.Empty;
    public string TargetSlotNumber { get; set; } = string.Empty;
    public string YardDriverEmployeeName { get; set; } = string.Empty;
    public string MoveReason { get; set; } = "DOCK_ALIGNMENT";
    public string Priority { get; set; } = "NORMAL";
    public string MoveStatus { get; set; } = "PENDING";
    public DateTime RequestedTimeUtc { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedTimeUtc { get; set; }
    public string? Remarks { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public virtual YardVehicleStayRecord? StayRecord { get; set; }
}

public class YardManeuverVoucher : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int TerminalId { get; set; }
    public string VoucherFolio { get; set; } = string.Empty;
    public string ManeuverType { get; set; } = "UNLOADING";
    public string ManeuverProviderName { get; set; } = string.Empty;
    public string RelatedOrderFolio { get; set; } = string.Empty;
    public int LaborPersonnelCount { get; set; }
    public decimal AgreedAmount { get; set; }
    public decimal VatAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public string Currency { get; set; } = "MXN";
    public string VoucherStatus { get; set; } = "AUTHORIZED";
    public string AuthorizedByUserName { get; set; } = string.Empty;
    public string? ApprovalSignatureToken { get; set; }
    public string? Remarks { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class YardServiceCatalog : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string ServiceCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string UnitOfMeasure { get; set; } = "EVENTO";
    public decimal BasePrice { get; set; }
    public bool IsTaxable { get; set; } = true;
    public string Status { get; set; } = "ACTIVE";
    public int? FirstServiceInterval { get; set; }
    public int? EveryServiceInterval { get; set; }
    public int? AlertThreshold1 { get; set; }
    public int? AlertThreshold2 { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class YardServiceExecution : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int TerminalId { get; set; }
    public int ServiceCatalogId { get; set; }
    public string ServiceCode { get; set; } = string.Empty;
    public string ServiceName { get; set; } = string.Empty;
    public string TargetVehicleEconomicNumber { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalCost { get; set; }
    public string PerformedByOperatorName { get; set; } = string.Empty;
    public DateTime ExecutionDateUtc { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "COMPLETED";
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class YardInventoryCheckRecord : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int StayRecordId { get; set; }
    public string CheckFolio { get; set; } = string.Empty;
    public string InspectorName { get; set; } = string.Empty;
    public DateTime InspectionDateUtc { get; set; } = DateTime.UtcNow;
    public bool CabinClean { get; set; } = true;
    public bool TiresPressureOk { get; set; } = true;
    public bool LightsFunctioning { get; set; } = true;
    public bool CargoSealsIntact { get; set; } = true;
    public bool HazmatPlacardsValid { get; set; } = true;
    public bool TarpaulinsTiedOk { get; set; } = true;
    public int CipatPointsVerified { get; set; } = 17;
    public string ResultEvaluation { get; set; } = "PASSED";
    public string? Observations { get; set; }

    public virtual YardVehicleStayRecord? StayRecord { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class YardManeuverInvoiceReconciliation : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int ManeuverVoucherId { get; set; }
    public string VoucherFolio { get; set; } = string.Empty;
    public decimal VoucherAmount { get; set; }
    public string InvoiceUuid { get; set; } = string.Empty;
    public string InvoiceSeriesFolio { get; set; } = string.Empty;
    public string VendorTaxIdRfc { get; set; } = string.Empty;
    public string VendorLegalName { get; set; } = string.Empty;
    public decimal InvoicedAmount { get; set; }
    public decimal VarianceAmount { get; set; }
    public string ReconciliationStatus { get; set; } = "CONCILIADO";
    public string ReconciledByUserName { get; set; } = string.Empty;
    public DateTime ReconciliationDateUtc { get; set; } = DateTime.UtcNow;
    public string? DigitalToken { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
