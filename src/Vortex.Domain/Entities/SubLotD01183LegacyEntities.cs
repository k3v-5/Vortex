using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class AvlAssetPositionExtendedLegacyRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public int MobileAssetId { get; set; }
    public string AssetName { get; set; } = string.Empty;
    public string AssetType { get; set; } = string.Empty;
    public int BaseId { get; set; }
    public string BaseName { get; set; } = string.Empty;
    public string ProviderName { get; set; } = string.Empty;
    public string EcmGpsConnection { get; set; } = string.Empty;
    public string ShowMode { get; set; } = "TODOS";
    public bool IgnitionOn { get; set; }
    public decimal SpeedKmH { get; set; }
    public string LocationDescription { get; set; } = string.Empty;
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public string RowColor { get; set; } = "#";
    public string BitacoraFolio { get; set; } = string.Empty;
    public string DriverName { get; set; } = string.Empty;
    public string Trailer1Code { get; set; } = string.Empty;
    public string RouteSummary { get; set; } = string.Empty;
    public string ClientName { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
