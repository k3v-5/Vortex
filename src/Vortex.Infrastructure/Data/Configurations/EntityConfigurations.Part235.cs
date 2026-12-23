using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class LoadPlanOrderGenerationLegacyRecordConfiguration : IEntityTypeConfiguration<LoadPlanOrderGenerationLegacyRecord>
{
    public void Configure(EntityTypeBuilder<LoadPlanOrderGenerationLegacyRecord> e)
    {
        e.ToTable("LoadPlanOrderGenerationLegacyRecords", "Fleet");
        e.HasKey(x => x.Id).HasName("PK_LoadPlanOrderGenerationLegacyRecords");
        e.HasIndex(x => new { x.CompanyId, x.BatchToken }).HasDatabaseName("IX_LoadPlanOrderGenerationLegacyRecords_Company_BatchToken");
        e.Property(x => x.BatchToken).HasMaxLength(80);
        e.Property(x => x.AgreementCode).HasMaxLength(60);
        e.Property(x => x.ClientName).HasMaxLength(180);
        e.Property(x => x.OriginName).HasMaxLength(120);
        e.Property(x => x.DestinationName).HasMaxLength(120);
        e.Property(x => x.TrailerCode).HasMaxLength(40);
        e.Property(x => x.UnitCode).HasMaxLength(40);
        e.Property(x => x.BookingRef).HasMaxLength(120);
        e.Property(x => x.SealLow).HasMaxLength(40);
        e.Property(x => x.SealHigh).HasMaxLength(40);
        e.Property(x => x.SealUltra).HasMaxLength(40);
        e.Property(x => x.PurchaseOrderRef).HasMaxLength(80);
        e.Property(x => x.FolioOtm).HasMaxLength(60);
        e.Property(x => x.Status).HasMaxLength(30);
        e.HasQueryFilter(x => !x.IsDeleted);
    }
}

internal sealed class LoadPlanCalendarEntryLegacyRecordConfiguration : IEntityTypeConfiguration<LoadPlanCalendarEntryLegacyRecord>
{
    public void Configure(EntityTypeBuilder<LoadPlanCalendarEntryLegacyRecord> e)
    {
        e.ToTable("LoadPlanCalendarEntryLegacyRecords", "Fleet");
        e.HasKey(x => x.Id).HasName("PK_LoadPlanCalendarEntryLegacyRecords");
        e.HasIndex(x => new { x.CompanyId, x.ScheduledDateUtc, x.Status }).HasDatabaseName("IX_LoadPlanCalendarEntryLegacyRecords_Company_Date_Status");
        e.Property(x => x.TripType).HasMaxLength(60);
        e.Property(x => x.ClientName).HasMaxLength(180);
        e.Property(x => x.BusinessLine).HasMaxLength(80);
        e.Property(x => x.SubBusinessLine).HasMaxLength(80);
        e.Property(x => x.OriginName).HasMaxLength(120);
        e.Property(x => x.DestinationName).HasMaxLength(120);
        e.Property(x => x.TrailerCode).HasMaxLength(40);
        e.Property(x => x.LoadConfirmation).HasMaxLength(100);
        e.Property(x => x.PickUpNumber).HasMaxLength(80);
        e.Property(x => x.TractorCode).HasMaxLength(40);
        e.Property(x => x.OperatorName).HasMaxLength(160);
        e.Property(x => x.Status).HasMaxLength(30);
        e.Property(x => x.RowColor).HasMaxLength(30);
        e.HasQueryFilter(x => !x.IsDeleted);
    }
}

internal sealed class AvlAssetLastPositionLegacyRecordConfiguration : IEntityTypeConfiguration<AvlAssetLastPositionLegacyRecord>
{
    public void Configure(EntityTypeBuilder<AvlAssetLastPositionLegacyRecord> e)
    {
        e.ToTable("AvlAssetLastPositionLegacyRecords", "Fleet");
        e.HasKey(x => x.Id).HasName("PK_AvlAssetLastPositionLegacyRecords");
        e.HasIndex(x => new { x.CompanyId, x.MobileAssetId }).HasDatabaseName("IX_AvlAssetLastPositionLegacyRecords_Company_Asset");
        e.Property(x => x.AssetName).HasMaxLength(80);
        e.Property(x => x.LocationDescription).HasMaxLength(250);
        e.Property(x => x.RowColor).HasMaxLength(30);
        e.Property(x => x.Latitude).HasColumnType("decimal(18,6)");
        e.Property(x => x.Longitude).HasColumnType("decimal(18,6)");
        e.Property(x => x.DistanceKm).HasColumnType("decimal(18,4)");
        e.HasQueryFilter(x => !x.IsDeleted);
    }
}
