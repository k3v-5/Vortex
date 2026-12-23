using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class TireUsageTypeCatalogRecordConfiguration : IEntityTypeConfiguration<TireUsageTypeCatalogRecord>
{
    public void Configure(EntityTypeBuilder<TireUsageTypeCatalogRecord> entity)
    {
        entity.ToTable("TireUsageTypeCatalogs", "TireWarehouse");
        entity.HasKey(e => e.Id).HasName("PK_TireUsageTypeCatalogs");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.Name).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.Name })
            .HasDatabaseName("IX_TireUsageTypeCatalogs_Company_Name");
    }
}
