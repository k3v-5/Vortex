using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class TireAssetCatalogRecordConfiguration : IEntityTypeConfiguration<TireAssetCatalogRecord>
{
    public void Configure(EntityTypeBuilder<TireAssetCatalogRecord> entity)
    {
        entity.ToTable("TireAssetCatalogRecords", "TireWarehouse");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TireCode).IsRequired().HasMaxLength(50);
        entity.Property(e => e.TireSeries).IsRequired().HasMaxLength(50);
        entity.Property(e => e.Month).HasMaxLength(10);
        entity.Property(e => e.Year).HasMaxLength(10);
        entity.Property(e => e.TireTypeName).HasMaxLength(100);
        entity.Property(e => e.SupplierName).HasMaxLength(150);
        entity.Property(e => e.UnitCost).HasPrecision(18, 2);
        entity.Property(e => e.CurrentKm).HasPrecision(18, 2);
        entity.Property(e => e.LifeKm).HasPrecision(18, 2);
        entity.Property(e => e.AssignedUnitName).HasMaxLength(50);
        entity.Property(e => e.AssignedUnitType).HasMaxLength(50);
        entity.Property(e => e.Position).HasMaxLength(20);
        entity.Property(e => e.DotCode).HasMaxLength(50);
        entity.Property(e => e.Observations).HasMaxLength(500);
        entity.HasIndex(e => new { e.CompanyId, e.ConsecutiveNumber });
        entity.HasIndex(e => new { e.CompanyId, e.TireCode });
        entity.HasOne<SoilTerrainTypeRecord>()
            .WithMany()
            .HasForeignKey(e => e.SoilTerrainTypeId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class TireRetreadOrderRecordConfiguration : IEntityTypeConfiguration<TireRetreadOrderRecord>
{
    public void Configure(EntityTypeBuilder<TireRetreadOrderRecord> entity)
    {
        entity.ToTable("TireRetreadOrderRecords", "TireWarehouse");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.BatchToken).IsRequired().HasMaxLength(100);
        entity.Property(e => e.RetreadTime).HasMaxLength(20);
        entity.Property(e => e.SupplierReason).HasMaxLength(200);
        entity.Property(e => e.RetreadType).IsRequired().HasMaxLength(100);
        entity.Property(e => e.Status).IsRequired().HasMaxLength(50);
        entity.Property(e => e.TotalAmount).HasPrecision(18, 2);
        entity.Property(e => e.Observations).HasMaxLength(500);
        entity.HasIndex(e => new { e.CompanyId, e.BatchToken });
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class TireRetreadOrderDetailItemConfiguration : IEntityTypeConfiguration<TireRetreadOrderDetailItem>
{
    public void Configure(EntityTypeBuilder<TireRetreadOrderDetailItem> entity)
    {
        entity.ToTable("TireRetreadOrderDetailItems", "TireWarehouse");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.BatchToken).IsRequired().HasMaxLength(100);
        entity.Property(e => e.TireCode).HasMaxLength(50);
        entity.Property(e => e.Cost).HasPrecision(18, 2);
        entity.Property(e => e.Observations).HasMaxLength(200);
        entity.HasIndex(e => new { e.CompanyId, e.BatchToken });
        entity.HasIndex(e => new { e.CompanyId, e.TireRetreadOrderId });
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class TireBrandModelAssignmentRecordConfiguration : IEntityTypeConfiguration<TireBrandModelAssignmentRecord>
{
    public void Configure(EntityTypeBuilder<TireBrandModelAssignmentRecord> entity)
    {
        entity.ToTable("TireBrandModelAssignmentRecords", "TireWarehouse");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.BrandName).IsRequired().HasMaxLength(100);
        entity.Property(e => e.ModelName).HasMaxLength(100);
        entity.Property(e => e.SizeName).HasMaxLength(50);
        entity.Property(e => e.BrandSeries).HasMaxLength(50);
        entity.Property(e => e.Cost).HasPrecision(18, 2);
        entity.Property(e => e.CurrentUnitType).HasMaxLength(50);
        entity.Property(e => e.KilometersTraveled).HasPrecision(18, 2);
        entity.Property(e => e.EntryCondition).HasMaxLength(50);
        entity.Property(e => e.TireTreadType).HasMaxLength(50);
        entity.Property(e => e.ControlSeries).HasMaxLength(50);
        entity.Property(e => e.DotCode).HasMaxLength(50);
        entity.Property(e => e.Observations).HasMaxLength(500);
        entity.HasIndex(e => new { e.CompanyId, e.TireNumber });
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class TireConditionCatalogRecordConfiguration : IEntityTypeConfiguration<TireConditionCatalogRecord>
{
    public void Configure(EntityTypeBuilder<TireConditionCatalogRecord> entity)
    {
        entity.ToTable("TireConditionCatalogRecords", "TireWarehouse");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ConditionCode).IsRequired().HasMaxLength(50);
        entity.Property(e => e.ConditionName).IsRequired().HasMaxLength(100);
        entity.Property(e => e.Description).HasMaxLength(250);
        entity.HasIndex(e => new { e.CompanyId, e.ConditionCode });
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}
