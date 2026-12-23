using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class UnitAccessoryAssignmentHeader : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public int? BitacoraId { get; set; }
    public int UnitId { get; set; }
    public int? DollyId { get; set; }
    public int? ResponsibleId { get; set; }
    public int? OperatorId { get; set; }
    public int? DistributorDestinationId { get; set; }
    public DateTime SurveyDateUtc { get; set; } = DateTime.UtcNow;
    public string LoanExitType { get; set; } = string.Empty;
    public int? Flatbed1Id { get; set; }
    public int? Flatbed2Id { get; set; }
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class UnitAccessoryAssignmentItem : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public int HeaderId { get; set; }
    public int UnitId { get; set; }
    public int ArticleId { get; set; }
    public string ArticleCode { get; set; } = string.Empty;
    public string ArticleName { get; set; } = string.Empty;
    public int? WarehouseId { get; set; }
    public bool IsEco { get; set; }
    public bool IsFlatbed1 { get; set; }
    public bool IsFlatbed2 { get; set; }
    public bool IsExtraEquipment { get; set; }
    public int QtyEco { get; set; }
    public int QtyFlatbed1 { get; set; }
    public int QtyFlatbed2 { get; set; }
    public int QtyExtraEquipment { get; set; }
    public int OriginalRequestedEco { get; set; }
    public int OriginalRequestedFlatbed1 { get; set; }
    public int OriginalRequestedFlatbed2 { get; set; }
    public int OriginalRequestedExtra { get; set; }
    public int OriginalRequestedTotal { get; set; }
    public int TotalProcessQty { get; set; }
    public string ProcessStatus { get; set; } = "ACTIVO";
    public string ProcessToken { get; set; } = string.Empty;
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class UnitAccessoryAssignmentHistoryLog : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public int HeaderId { get; set; }
    public int ItemId { get; set; }
    public int ArticleId { get; set; }
    public string ProcessStage { get; set; } = string.Empty;
    public string ProcessToken { get; set; } = string.Empty;
    public int QtyEco { get; set; }
    public int QtyFlatbed1 { get; set; }
    public int QtyFlatbed2 { get; set; }
    public int QtyExtraEquipment { get; set; }
    public int TotalProcessQty { get; set; }
    public DateTime SnapshotAtUtc { get; set; } = DateTime.UtcNow;
    public string RecordedBy { get; set; } = "SYSTEM";
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class LegacyMeasurementUnitRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int? CompanyId { get; set; }
    public bool IsGlobalCatalog { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ForeignUnitLegacyCatalogRecord : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public int? UnitId { get; set; }
    public string EconomicNumber { get; set; } = string.Empty;
    public int? BrandId { get; set; }
    public string BrandName { get; set; } = string.Empty;
    public string ModelName { get; set; } = string.Empty;
    public string ModelYear { get; set; } = string.Empty;
    public string Vin { get; set; } = string.Empty;
    public string FrontPlate { get; set; } = string.Empty;
    public string AssetType { get; set; } = "REMOLQUE";
    public string VehicleType { get; set; } = string.Empty;
    public string UnitSubType { get; set; } = string.Empty;
    public string TrailerSize { get; set; } = string.Empty;
    public decimal HourMeter { get; set; }
    public string OriginState { get; set; } = string.Empty;
    public int? AmericanCarrierLineId { get; set; }
    public string AmericanCarrierLineName { get; set; } = string.Empty;
    public string SctConfiguration { get; set; } = string.Empty;
    public string UsDotNumber { get; set; } = string.Empty;
    public string McNumber { get; set; } = string.Empty;
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
