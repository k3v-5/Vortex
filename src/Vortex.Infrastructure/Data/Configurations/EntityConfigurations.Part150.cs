using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class ExternalCardSystemCatalogItemConfiguration : IEntityTypeConfiguration<ExternalCardSystemCatalogItem>
{
    public void Configure(EntityTypeBuilder<ExternalCardSystemCatalogItem> entity)
    {
        entity.ToTable("ExternalCardSystemCatalogItems", "Treasury");
        entity.HasKey(e => e.Id);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.ExternalSystemCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SystemName).HasMaxLength(120).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.ExternalSystemCode });
    }
}

internal sealed class ExternalCardProductCatalogItemConfiguration : IEntityTypeConfiguration<ExternalCardProductCatalogItem>
{
    public void Configure(EntityTypeBuilder<ExternalCardProductCatalogItem> entity)
    {
        entity.ToTable("ExternalCardProductCatalogItems", "Treasury");
        entity.HasKey(e => e.Id);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne<ExternalCardSystemCatalogItem>().WithMany().HasForeignKey(e => e.ExternalSystemId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.ProductCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ProductName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.DefaultCardType).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.ExternalSystemId, e.ProductCode });
    }
}

internal sealed class ExternalSystemCardRecordConfiguration : IEntityTypeConfiguration<ExternalSystemCardRecord>
{
    public void Configure(EntityTypeBuilder<ExternalSystemCardRecord> entity)
    {
        entity.ToTable("ExternalSystemCards", "Treasury");
        entity.HasKey(e => e.Id);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne<ExternalCardSystemCatalogItem>().WithMany().HasForeignKey(e => e.ExternalSystemId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.CardNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CardType).HasMaxLength(100);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DeactivationReason).HasMaxLength(500);
        entity.HasIndex(e => new { e.CompanyId, e.CardNumber });
    }
}

internal sealed class ExternalSystemCardWorkerAssignmentConfiguration : IEntityTypeConfiguration<ExternalSystemCardWorkerAssignment>
{
    public void Configure(EntityTypeBuilder<ExternalSystemCardWorkerAssignment> entity)
    {
        entity.ToTable("ExternalSystemCardWorkerAssignments", "Treasury");
        entity.HasKey(e => e.Id);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne<ExternalSystemCardRecord>().WithMany().HasForeignKey(e => e.ExternalCardId).OnDelete(DeleteBehavior.Cascade);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.ExternalCardId, e.Status });
    }
}

internal sealed class LowesCorporateCardConfiguration : IEntityTypeConfiguration<LowesCorporateCard>
{
    public void Configure(EntityTypeBuilder<LowesCorporateCard> entity)
    {
        entity.ToTable("LowesCorporateCards", "Treasury");
        entity.HasKey(e => e.Id);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.CardNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DeactivationReason).HasMaxLength(500);
        entity.HasIndex(e => new { e.CompanyId, e.CardNumber });
    }
}

internal sealed class LowesCardWorkerAssignmentConfiguration : IEntityTypeConfiguration<LowesCardWorkerAssignment>
{
    public void Configure(EntityTypeBuilder<LowesCardWorkerAssignment> entity)
    {
        entity.ToTable("LowesCardWorkerAssignments", "Treasury");
        entity.HasKey(e => e.Id);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne<LowesCorporateCard>().WithMany().HasForeignKey(e => e.LowesCardId).OnDelete(DeleteBehavior.Cascade);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.LowesCardId, e.Status });
    }
}

internal sealed class FleetTeamCompositionHistoryConfiguration : IEntityTypeConfiguration<FleetTeamCompositionHistory>
{
    public void Configure(EntityTypeBuilder<FleetTeamCompositionHistory> entity)
    {
        entity.ToTable("FleetTeamCompositionHistories", "Fleet");
        entity.HasKey(e => e.Id);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.ActionType).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.TeamId, e.CreatedAtUtc });
    }
}

internal sealed class MobileTelephonyAssignmentAccessoryConfiguration : IEntityTypeConfiguration<MobileTelephonyAssignmentAccessory>
{
    public void Configure(EntityTypeBuilder<MobileTelephonyAssignmentAccessory> entity)
    {
        entity.ToTable("MobileTelephonyAssignmentAccessories", "Operations");
        entity.HasKey(e => e.Id);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.AssignmentId, e.AccessoryId });
    }
}

internal sealed class MobileTelephonyAssignmentDocumentConfiguration : IEntityTypeConfiguration<MobileTelephonyAssignmentDocument>
{
    public void Configure(EntityTypeBuilder<MobileTelephonyAssignmentDocument> entity)
    {
        entity.ToTable("MobileTelephonyAssignmentDocuments", "Operations");
        entity.HasKey(e => e.Id);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.FileType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.FileName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.AssignmentId, e.Status });
    }
}

internal sealed class MobileTelephonyCarrierCatalogItemConfiguration : IEntityTypeConfiguration<MobileTelephonyCarrierCatalogItem>
{
    public void Configure(EntityTypeBuilder<MobileTelephonyCarrierCatalogItem> entity)
    {
        entity.ToTable("MobileTelephonyCarrierCatalogItems", "Operations");
        entity.HasKey(e => e.Id);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.CarrierCode).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CarrierName).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.CarrierCode });
    }
}
