using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public enum TollTagStatus
{
    Active = 1,
    Inactive = 2,
    Blocked = 3,
    Suspended = 4,
    Lost = 5
}

public enum TollCrossingStatus
{
    Pending = 1,
    Reconciled = 2,
    DiscrepancyAxles = 3,
    UnauthorizedCrossing = 4,
    InClarification = 5,
    DeductedFromDriver = 6,
    DeductedFromSubcontractor = 7
}

public enum GpsVerificationStatus
{
    Matched = 1,
    TimeDiscrepancy = 2,
    RouteDeviation = 3,
    NotDetected = 4
}

public enum TollStatementStatus
{
    Imported = 1,
    PartiallyReconciled = 2,
    FullyReconciled = 3,
    Closed = 4
}

public enum TollDiscrepancyType
{
    AxleMismatch = 1,
    UnauthorizedBooth = 2,
    TimeDeviationGps = 3,
    DuplicateCharge = 4,
    RateOvercharge = 5
}

public enum TollDiscrepancyResolution
{
    Pending = 1,
    OperatorDeduction = 2,
    CarrierDeduction = 3,
    ConcessionaireCreditNote = 4,
    CompanyAbsorbed = 5
}

public class ElectronicTollBooth : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string SctName { get; set; } = string.Empty;
    public int ConcessionaireProviderId { get; set; }
    public string ProviderName { get; set; } = string.Empty;
    public string RouteType { get; set; } = "Cruce"; 
    public string StandardAxleClass { get; set; } = "C5"; 
    public decimal Rate2Axles { get; set; }
    public decimal Rate3Axles { get; set; }
    public decimal Rate4Axles { get; set; }
    public decimal Rate5Axles { get; set; }
    public decimal Rate6Axles { get; set; }
    public decimal Rate7Axles { get; set; }
    public decimal Rate8Axles { get; set; }
    public decimal Rate9Axles { get; set; }
    public decimal TaxRate { get; set; } = 0.16m;
    public bool IsActive { get; set; } = true;
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public string Comments { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TollAuditDeviceTag : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string TagNumber { get; set; } = string.Empty;
    public string Provider { get; set; } = "IAVE"; 
    public string SerialNumber { get; set; } = string.Empty;
    public TollTagStatus Status { get; set; } = TollTagStatus.Active;
    public decimal Balance { get; set; }
    public DateTime? LastRechargeDateUtc { get; set; }
    public string Comments { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class VehicleTagAssignment : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int VehicleId { get; set; }
    public string EconomicNumber { get; set; } = string.Empty;
    public string VehiclePlate { get; set; } = string.Empty;
    public int TagId { get; set; }
    public string TagNumber { get; set; } = string.Empty;
    public string TagProvider { get; set; } = "IAVE";
    public DateTime AssignedDateUtc { get; set; } = DateTime.UtcNow;
    public DateTime? UnassignedDateUtc { get; set; }
    public bool IsActive { get; set; } = true;
    public string AssignedBy { get; set; } = string.Empty;
    public string Comments { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TollCrossingEvent : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string CrossingFolio { get; set; } = string.Empty;
    public string TagNumber { get; set; } = string.Empty;
    public string EconomicNumber { get; set; } = string.Empty;
    public int? VehicleId { get; set; }
    public int? DriverId { get; set; }
    public string DriverName { get; set; } = string.Empty;
    public int? TripAssignmentId { get; set; }
    public string TripFolio { get; set; } = string.Empty;
    public DateTime CrossingDateTimeUtc { get; set; }
    public int? BoothId { get; set; }
    public string BoothCode { get; set; } = string.Empty;
    public string BoothName { get; set; } = string.Empty;
    public string LaneNumber { get; set; } = string.Empty;
    public string BilledAxleClass { get; set; } = "C5"; 
    public string AuthorizedAxleClass { get; set; } = "C5"; 
    public decimal ChargedAmount { get; set; }
    public decimal ExpectedAmount { get; set; }
    public decimal DifferenceAmount { get; set; }
    public TollCrossingStatus Status { get; set; } = TollCrossingStatus.Pending;
    public string VerificationSource { get; set; } = "IAVE";
    public int? ConcessionaireInvoiceId { get; set; }
    public string InvoiceUuid { get; set; } = string.Empty;
    public GpsVerificationStatus GpsVerificationStatus { get; set; } = GpsVerificationStatus.Matched;
    public DateTime? ReconciliationDateUtc { get; set; }
    public string ReconciledBy { get; set; } = string.Empty;
    public string Comments { get; set; } = string.Empty;
    public string AuditSignatureSha256 { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TollConcessionaireStatement : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int ProviderId { get; set; }
    public string ProviderName { get; set; } = string.Empty;
    public string StatementFolio { get; set; } = string.Empty;
    public DateTime StatementDateUtc { get; set; }
    public string InvoiceUuid { get; set; } = string.Empty;
    public decimal TotalGrossAmount { get; set; }
    public decimal TotalVatAmount { get; set; }
    public decimal TotalNetAmount { get; set; }
    public int CrossingCount { get; set; }
    public int ReconciledCount { get; set; }
    public int DiscrepancyCount { get; set; }
    public TollStatementStatus Status { get; set; } = TollStatementStatus.Imported;
    public DateTime? ReconciledAtUtc { get; set; }
    public DateTime? ClosedAtUtc { get; set; }
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TollDiscrepancyAudit : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int CrossingEventId { get; set; }
    public string CrossingFolio { get; set; } = string.Empty;
    public TollDiscrepancyType DiscrepancyType { get; set; }
    public string ExpectedValue { get; set; } = string.Empty;
    public string BilledValue { get; set; } = string.Empty;
    public decimal FinancialImpact { get; set; }
    public int? OperatorId { get; set; }
    public string OperatorName { get; set; } = string.Empty;
    public int? SubcontractorCarrierId { get; set; }
    public string CarrierName { get; set; } = string.Empty;
    public TollDiscrepancyResolution Resolution { get; set; } = TollDiscrepancyResolution.Pending;
    public string ResolvedBy { get; set; } = string.Empty;
    public DateTime? ResolvedAtUtc { get; set; }
    public string SettlementFolio { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
