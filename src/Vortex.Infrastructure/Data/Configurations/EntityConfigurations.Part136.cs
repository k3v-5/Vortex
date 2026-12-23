using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class ScreenPonderationClassificationCatalogConfiguration : IEntityTypeConfiguration<ScreenPonderationClassificationCatalog>
{
    public void Configure(EntityTypeBuilder<ScreenPonderationClassificationCatalog> entity)
    {
        entity.ToTable("ScreenPonderationClassificationCatalogs", "Administration");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Code).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Name).HasMaxLength(120).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(300);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.Code })
            .IsUnique()
            .HasDatabaseName("IX_ScreenPonderationClassificationCatalogs_CompanyId_Code");
        entity.HasOne<Company>()
            .WithMany()
            .HasForeignKey(e => e.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
