using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class CompanyGroupTypeCatalogRecordConfiguration : IEntityTypeConfiguration<CompanyGroupTypeCatalogRecord>
{
    public void Configure(EntityTypeBuilder<CompanyGroupTypeCatalogRecord> entity)
    {
        entity.ToTable("CompanyGroupTypeCatalogs", "Governance");
        entity.HasKey(e => e.Id).HasName("PK_CompanyGroupTypeCatalogs");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.Name).HasMaxLength(120).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(300).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.Name })
            .HasDatabaseName("IX_CompanyGroupTypeCatalogs_Company_Name");
    }
}

internal sealed class TireTypeCatalogRecordConfiguration : IEntityTypeConfiguration<TireTypeCatalogRecord>
{
    public void Configure(EntityTypeBuilder<TireTypeCatalogRecord> entity)
    {
        entity.ToTable("TireTypeCatalogs", "TireWarehouse");
        entity.HasKey(e => e.Id).HasName("PK_TireTypeCatalogs");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.Name).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Brand).HasMaxLength(60).IsRequired();
        entity.Property(e => e.Model).HasMaxLength(60).IsRequired();
        entity.Property(e => e.ConstructionType).HasMaxLength(10);
        entity.Property(e => e.Size).HasMaxLength(60).IsRequired();
        entity.Property(e => e.MaxSpeed).HasMaxLength(10);
        entity.Property(e => e.EstimatedUsefulLifeKm).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.Name })
            .HasDatabaseName("IX_TireTypeCatalogs_Company_Name");
    }
}
