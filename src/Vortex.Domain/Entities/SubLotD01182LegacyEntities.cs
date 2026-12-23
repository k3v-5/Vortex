using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class LoadPlanOrderGenerationLegacyRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public string BatchToken { get; set; } = string.Empty;
    public int AgreementId { get; set; }
    public string AgreementCode { get; set; } = string.Empty;
    public int ClientId { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public string OriginName { get; set; } = string.Empty;
    public string DestinationName { get; set; } = string.Empty;
    public string TrailerCode { get; set; } = string.Empty;
    public string UnitCode { get; set; } = string.Empty;
    public DateTime LoadAppointmentUtc { get; set; }
    public DateTime UnloadAppointmentUtc { get; set; }
    public DateTime? CrossDateUtc { get; set; }
    public string BookingRef { get; set; } = string.Empty;
    public string SealLow { get; set; } = string.Empty;
    public string SealHigh { get; set; } = string.Empty;
    public string SealUltra { get; set; } = string.Empty;
    public string PurchaseOrderRef { get; set; } = string.Empty;
    public string FolioOtm { get; set; } = string.Empty;
    public string Status { get; set; } = "GENERADO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class LoadPlanCalendarEntryLegacyRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public DateTime ScheduledDateUtc { get; set; }
    public string TripType { get; set; } = string.Empty;
    public string ClientName { get; set; } = string.Empty;
    public string BusinessLine { get; set; } = string.Empty;
    public string SubBusinessLine { get; set; } = string.Empty;
    public string OriginName { get; set; } = string.Empty;
    public string DestinationName { get; set; } = string.Empty;
    public string TrailerCode { get; set; } = string.Empty;
    public string LoadConfirmation { get; set; } = string.Empty;
    public string PickUpNumber { get; set; } = string.Empty;
    public string TractorCode { get; set; } = string.Empty;
    public string OperatorName { get; set; } = string.Empty;
    public string Status { get; set; } = "PENDIENTE";
    public string RowColor { get; set; } = "#FFFFFF";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class AvlAssetLastPositionLegacyRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public int MobileAssetId { get; set; }
    public string AssetName { get; set; } = string.Empty;
    public bool IgnitionOn { get; set; }
    public string LocationDescription { get; set; } = string.Empty;
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public string RowColor { get; set; } = "#";
    public int PanicButtonCount { get; set; }
    public int GsmSignalLevel { get; set; }
    public decimal DistanceKm { get; set; }
    public DateTime PositionTimestampUtc { get; set; } = DateTime.UtcNow;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
