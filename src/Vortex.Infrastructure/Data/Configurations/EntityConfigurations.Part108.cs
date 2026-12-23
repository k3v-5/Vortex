using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class BusinessLineLegacyExtensionConfiguration : IEntityTypeConfiguration<BusinessLineLegacyExtension>
{
    public void Configure(EntityTypeBuilder<BusinessLineLegacyExtension> entity)
    {
        entity.ToTable("BusinessLineLegacyExtensions", "Telecom");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.OwnerName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.TelecomBusinessLineId })
            .IsUnique()
            .HasDatabaseName("IX_BusinessLineLegacyExt_Company_Line");
        entity.HasOne(e => e.TelecomBusinessLine)
            .WithOne()
            .HasForeignKey<BusinessLineLegacyExtension>(e => e.TelecomBusinessLineId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class CargoLasherConceptLegacyExtensionConfiguration : IEntityTypeConfiguration<CargoLasherConceptLegacyExtension>
{
    public void Configure(EntityTypeBuilder<CargoLasherConceptLegacyExtension> entity)
    {
        entity.ToTable("CargoLasherConceptLegacyExtensions", "Settlements");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.RelatedAccountCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.RelatedAccountName).HasMaxLength(200).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.CargoLasherConceptCatalogId })
            .IsUnique()
            .HasDatabaseName("IX_LasherConceptLegacyExt_Company_Concept");
        entity.HasOne(e => e.CargoLasherConceptCatalog)
            .WithOne()
            .HasForeignKey<CargoLasherConceptLegacyExtension>(e => e.CargoLasherConceptCatalogId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
