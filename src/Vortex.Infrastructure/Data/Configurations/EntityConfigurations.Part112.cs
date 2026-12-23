using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class GeographicLocalityLegacyRecordConfiguration : IEntityTypeConfiguration<GeographicLocalityLegacyRecord>
{
    public void Configure(EntityTypeBuilder<GeographicLocalityLegacyRecord> entity)
    {
        entity.ToTable("GeographicLocalityLegacyRecords", "Logistics");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.LocalityName).IsRequired().HasMaxLength(150);
        entity.Property(e => e.Street).HasMaxLength(200);
        entity.Property(e => e.StateName).HasMaxLength(100);
        entity.Property(e => e.MunicipalityName).HasMaxLength(100);
        entity.Property(e => e.Neighborhood).HasMaxLength(150);
        entity.Property(e => e.CountryName).HasMaxLength(100);
        entity.Property(e => e.PostalCode).IsRequired().HasMaxLength(20);
        entity.Property(e => e.LocalityCode).HasMaxLength(50);
        entity.Property(e => e.Latitude).HasPrecision(18, 6);
        entity.Property(e => e.Longitude).HasPrecision(18, 6);
        entity.HasIndex(e => new { e.CompanyId, e.LocalityName });
        entity.HasIndex(e => new { e.CompanyId, e.PostalCode });
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class LocalityPostalCodeItemRecordConfiguration : IEntityTypeConfiguration<LocalityPostalCodeItemRecord>
{
    public void Configure(EntityTypeBuilder<LocalityPostalCodeItemRecord> entity)
    {
        entity.ToTable("LocalityPostalCodeItemRecords", "Logistics");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.PostalCode).IsRequired().HasMaxLength(20);
        entity.Property(e => e.MunicipalityName).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.LocalityId, e.PostalCode });
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class LocalityAgreementUsageRecordConfiguration : IEntityTypeConfiguration<LocalityAgreementUsageRecord>
{
    public void Configure(EntityTypeBuilder<LocalityAgreementUsageRecord> entity)
    {
        entity.ToTable("LocalityAgreementUsageRecords", "Logistics");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TableName).IsRequired().HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.LocalityId });
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class MaintenanceCatalogLegacyRecordConfiguration : IEntityTypeConfiguration<MaintenanceCatalogLegacyRecord>
{
    public void Configure(EntityTypeBuilder<MaintenanceCatalogLegacyRecord> entity)
    {
        entity.ToTable("MaintenanceCatalogLegacyRecords", "Workshop");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Name).IsRequired().HasMaxLength(150);
        entity.Property(e => e.Description).HasMaxLength(300);
        entity.Property(e => e.AccountingAccountName).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.Name });
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class TireBrandCatalogLegacyRecordConfiguration : IEntityTypeConfiguration<TireBrandCatalogLegacyRecord>
{
    public void Configure(EntityTypeBuilder<TireBrandCatalogLegacyRecord> entity)
    {
        entity.ToTable("TireBrandCatalogLegacyRecords", "TireWarehouse");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.BrandName).IsRequired().HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.BrandName });
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}
