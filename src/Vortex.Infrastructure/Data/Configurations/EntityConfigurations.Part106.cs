using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class TireInspectionLegacyExtensionConfiguration : IEntityTypeConfiguration<TireInspectionLegacyExtension>
{
    public void Configure(EntityTypeBuilder<TireInspectionLegacyExtension> entity)
    {
        entity.ToTable("TireInspectionLegacyExtensions", "TireWarehouse");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.MovementType).HasMaxLength(32).IsRequired();
        entity.Property(e => e.ProviderName).HasMaxLength(180).IsRequired();
        entity.Property(e => e.LegacyStatus).HasMaxLength(32).IsRequired();
        entity.Property(e => e.DepthValue).HasPrecision(8, 2);
        entity.Property(e => e.UnitOdometerKm).HasPrecision(14, 2);
        entity.Property(e => e.TireOdometerKm).HasPrecision(14, 2);
        entity.Property(e => e.KilometersTraveled).HasPrecision(14, 2);
        entity.HasIndex(e => new { e.CompanyId, e.TireLifecycleInspectionId })
            .IsUnique()
            .HasDatabaseName("IX_TireInspLegacyExt_Company_Parent");
        entity.HasOne(e => e.TireLifecycleInspection)
            .WithOne()
            .HasForeignKey<TireInspectionLegacyExtension>(e => e.TireLifecycleInspectionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class PhysicalInspectionFormatActivityConfiguration : IEntityTypeConfiguration<PhysicalInspectionFormatActivity>
{
    public void Configure(EntityTypeBuilder<PhysicalInspectionFormatActivity> entity)
    {
        entity.ToTable("PhysicalInspectionFormatActivities", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ActivityName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.CategoryCode).HasMaxLength(50).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.FormatNumber, e.SequenceOrder })
            .HasDatabaseName("IX_PhysInspFmtAct_Company_Fmt_Seq");
    }
}

internal sealed class PreTripInspectionLegacyExtensionConfiguration : IEntityTypeConfiguration<PreTripInspectionLegacyExtension>
{
    public void Configure(EntityTypeBuilder<PreTripInspectionLegacyExtension> entity)
    {
        entity.ToTable("PreTripInspectionLegacyExtensions", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.SemaphoreChoice).HasMaxLength(32).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.PreTripInspectionRecordId })
            .IsUnique()
            .HasDatabaseName("IX_PreTripLegacyExt_Company_Parent");
        entity.HasOne(e => e.PreTripInspectionRecord)
            .WithOne()
            .HasForeignKey<PreTripInspectionLegacyExtension>(e => e.PreTripInspectionRecordId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class MaintenanceTaskSupplyLegacyExtensionConfiguration : IEntityTypeConfiguration<MaintenanceTaskSupplyLegacyExtension>
{
    public void Configure(EntityTypeBuilder<MaintenanceTaskSupplyLegacyExtension> entity)
    {
        entity.ToTable("MaintenanceTaskSupplyLegacyExtensions", "Workshop");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CanceledBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.MaintenanceTaskRequiredSupplyId })
            .IsUnique()
            .HasDatabaseName("IX_MttoTaskSupplyLegacyExt_Company_Parent");
        entity.HasOne(e => e.MaintenanceTaskRequiredSupply)
            .WithOne()
            .HasForeignKey<MaintenanceTaskSupplyLegacyExtension>(e => e.MaintenanceTaskRequiredSupplyId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
