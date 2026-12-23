using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class VehicleBrandLegacyRecordConfiguration : IEntityTypeConfiguration<VehicleBrandLegacyRecord>
{
    public void Configure(EntityTypeBuilder<VehicleBrandLegacyRecord> entity)
    {
        entity.ToTable("VehicleBrandLegacyRecords", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.BrandName).IsRequired().HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.BrandName });
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class ProductBrandLegacyRecordConfiguration : IEntityTypeConfiguration<ProductBrandLegacyRecord>
{
    public void Configure(EntityTypeBuilder<ProductBrandLegacyRecord> entity)
    {
        entity.ToTable("ProductBrandLegacyRecords", "Warehouse");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.BrandCode).IsRequired().HasMaxLength(50);
        entity.Property(e => e.Description).IsRequired().HasMaxLength(150);
        entity.HasIndex(e => new { e.CompanyId, e.BrandCode });
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class RecoveredWorkshopMaterialRecordConfiguration : IEntityTypeConfiguration<RecoveredWorkshopMaterialRecord>
{
    public void Configure(EntityTypeBuilder<RecoveredWorkshopMaterialRecord> entity)
    {
        entity.ToTable("RecoveredWorkshopMaterialRecords", "Workshop");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.WarehouseName).HasMaxLength(150);
        entity.Property(e => e.ArticleName).HasMaxLength(150);
        entity.Property(e => e.CurrentStock).HasPrecision(18, 2);
        entity.Property(e => e.Quantity).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.WarehouseId });
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class OperatorSalaryMatrixRuleRecordConfiguration : IEntityTypeConfiguration<OperatorSalaryMatrixRuleRecord>
{
    public void Configure(EntityTypeBuilder<OperatorSalaryMatrixRuleRecord> entity)
    {
        entity.ToTable("OperatorSalaryMatrixRuleRecords", "Settlements");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.BeneficiaryName).HasMaxLength(150);
        entity.Property(e => e.InitialKm).HasPrecision(18, 2);
        entity.Property(e => e.FinalKm).HasPrecision(18, 2);
        entity.Property(e => e.LoadedGuaranteedSalary).HasPrecision(18, 2);
        entity.Property(e => e.EmptyGuaranteedSalary).HasPrecision(18, 2);
        entity.Property(e => e.AssistantGuaranteedSalary).HasPrecision(18, 2);
        entity.Property(e => e.AssistantEmptyGuaranteedSalary).HasPrecision(18, 2);
        entity.Property(e => e.LeadOperatorPercentage).HasPrecision(18, 2);
        entity.Property(e => e.AssistantOperatorPercentage).HasPrecision(18, 2);
        entity.Property(e => e.LeadOperatorLoadedKmRate).HasPrecision(18, 2);
        entity.Property(e => e.LeadOperatorEmptyKmRate).HasPrecision(18, 2);
        entity.Property(e => e.AssistantLoadedKmRate).HasPrecision(18, 2);
        entity.Property(e => e.AssistantEmptyKmRate).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.BeneficiaryId });
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class TireSizeCatalogLegacyRecordConfiguration : IEntityTypeConfiguration<TireSizeCatalogLegacyRecord>
{
    public void Configure(EntityTypeBuilder<TireSizeCatalogLegacyRecord> entity)
    {
        entity.ToTable("TireSizeCatalogLegacyRecords", "TireWarehouse");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.SizeName).IsRequired().HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.SizeName });
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}
