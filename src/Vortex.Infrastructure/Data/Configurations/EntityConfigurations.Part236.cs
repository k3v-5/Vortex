using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class AvlAssetPositionExtendedLegacyRecordConfiguration : IEntityTypeConfiguration<AvlAssetPositionExtendedLegacyRecord>
{
    public void Configure(EntityTypeBuilder<AvlAssetPositionExtendedLegacyRecord> e)
    {
        e.ToTable("AvlAssetPositionExtendedLegacyRecords", "Fleet");
        e.HasKey(x => x.Id).HasName("PK_AvlAssetPositionExtendedLegacyRecords");
        e.HasIndex(x => new { x.CompanyId, x.MobileAssetId, x.AssetType }).HasDatabaseName("IX_AvlAssetPositionExtendedLegacyRecords_Company_Asset_Type");
        e.Property(x => x.AssetName).HasMaxLength(80);
        e.Property(x => x.AssetType).HasMaxLength(60);
        e.Property(x => x.BaseName).HasMaxLength(100);
        e.Property(x => x.ProviderName).HasMaxLength(80);
        e.Property(x => x.EcmGpsConnection).HasMaxLength(60);
        e.Property(x => x.ShowMode).HasMaxLength(30);
        e.Property(x => x.LocationDescription).HasMaxLength(250);
        e.Property(x => x.RowColor).HasMaxLength(30);
        e.Property(x => x.BitacoraFolio).HasMaxLength(60);
        e.Property(x => x.DriverName).HasMaxLength(160);
        e.Property(x => x.Trailer1Code).HasMaxLength(40);
        e.Property(x => x.RouteSummary).HasMaxLength(160);
        e.Property(x => x.ClientName).HasMaxLength(180);
        e.Property(x => x.SpeedKmH).HasColumnType("decimal(18,4)");
        e.Property(x => x.Latitude).HasColumnType("decimal(18,6)");
        e.Property(x => x.Longitude).HasColumnType("decimal(18,6)");
        e.HasQueryFilter(x => !x.IsDeleted);
    }
}
