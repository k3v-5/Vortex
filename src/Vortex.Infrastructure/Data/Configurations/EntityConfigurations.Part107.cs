using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class MaintenanceTaskActionSupplyLegacyExtensionConfiguration : IEntityTypeConfiguration<MaintenanceTaskActionSupplyLegacyExtension>
{
    public void Configure(EntityTypeBuilder<MaintenanceTaskActionSupplyLegacyExtension> entity)
    {
        entity.ToTable("MaintenanceTaskActionSupplyLegacyExtensions", "Workshop");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TaskGroupName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.CanceledBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.MaintenanceTaskRequiredSupplyId })
            .IsUnique()
            .HasDatabaseName("IX_MttoTaskActSupplyExt_Company_Parent");
        entity.HasOne(e => e.MaintenanceTaskRequiredSupply)
            .WithOne()
            .HasForeignKey<MaintenanceTaskActionSupplyLegacyExtension>(e => e.MaintenanceTaskRequiredSupplyId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class ContainerLegacyCatalogEntryConfiguration : IEntityTypeConfiguration<ContainerLegacyCatalogEntry>
{
    public void Configure(EntityTypeBuilder<ContainerLegacyCatalogEntry> entity)
    {
        entity.ToTable("ContainerLegacyCatalogEntries", "EquipmentChecklist");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CatalogType).HasMaxLength(32).IsRequired();
        entity.Property(e => e.Code).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Name).HasMaxLength(120).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.CatalogType, e.Code })
            .IsUnique()
            .HasDatabaseName("IX_ContLegacyCat_Company_Type_Code");
    }
}

internal sealed class ContainerInventoryLegacyExtensionConfiguration : IEntityTypeConfiguration<ContainerInventoryLegacyExtension>
{
    public void Configure(EntityTypeBuilder<ContainerInventoryLegacyExtension> entity)
    {
        entity.ToTable("ContainerInventoryLegacyExtensions", "EquipmentChecklist");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.UnitReceiveNumber).HasMaxLength(64);
        entity.Property(e => e.DeliveryUnitNumber).HasMaxLength(64);
        entity.Property(e => e.ClientName).HasMaxLength(200);
        entity.Property(e => e.SubClientName).HasMaxLength(200);
        entity.Property(e => e.CpFolio).HasMaxLength(64);
        entity.Property(e => e.TripType).HasMaxLength(64);
        entity.Property(e => e.BookingReference).HasMaxLength(100);
        entity.Property(e => e.SealCode).HasMaxLength(64);
        entity.Property(e => e.OriginLocality).HasMaxLength(150);
        entity.Property(e => e.SubStatus).HasMaxLength(64);
        entity.Property(e => e.ContainerSize).HasMaxLength(64);
        entity.Property(e => e.MeasureType).HasMaxLength(64);
        entity.Property(e => e.Observations).HasMaxLength(500);
        entity.HasIndex(e => new { e.CompanyId, e.YardContainerInventoryId })
            .IsUnique()
            .HasDatabaseName("IX_ContInvLegacyExt_Company_Parent");
        entity.HasOne(e => e.YardContainerInventory)
            .WithOne()
            .HasForeignKey<ContainerInventoryLegacyExtension>(e => e.YardContainerInventoryId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class ContainerInventoryAttachmentConfiguration : IEntityTypeConfiguration<ContainerInventoryAttachment>
{
    public void Configure(EntityTypeBuilder<ContainerInventoryAttachment> entity)
    {
        entity.ToTable("ContainerInventoryAttachments", "EquipmentChecklist");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.FileName).HasMaxLength(260).IsRequired();
        entity.Property(e => e.FileUrl).HasMaxLength(500).IsRequired();
        entity.Property(e => e.ContentType).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.YardContainerInventoryId })
            .HasDatabaseName("IX_ContInvAttach_Company_Cont");
        entity.HasOne(e => e.YardContainerInventory)
            .WithMany()
            .HasForeignKey(e => e.YardContainerInventoryId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class RequisitionChecklistWorkerTypeCatalogConfiguration : IEntityTypeConfiguration<RequisitionChecklistWorkerTypeCatalog>
{
    public void Configure(EntityTypeBuilder<RequisitionChecklistWorkerTypeCatalog> entity)
    {
        entity.ToTable("RequisitionChecklistWorkerTypeCatalogs", "Governance");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Code).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Name).HasMaxLength(120).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.Code })
            .IsUnique()
            .HasDatabaseName("IX_ReqChkWorkerType_Company_Code");
    }
}

internal sealed class RequisitionChecklistItemLegacyExtensionConfiguration : IEntityTypeConfiguration<RequisitionChecklistItemLegacyExtension>
{
    public void Configure(EntityTypeBuilder<RequisitionChecklistItemLegacyExtension> entity)
    {
        entity.ToTable("RequisitionChecklistItemLegacyExtensions", "Governance");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ApplicabilityName).HasMaxLength(120);
        entity.HasIndex(e => new { e.CompanyId, e.RequisitionChecklistItemId })
            .IsUnique()
            .HasDatabaseName("IX_ReqChkItemExt_Company_Parent");
        entity.HasOne(e => e.RequisitionChecklistItem)
            .WithOne()
            .HasForeignKey<RequisitionChecklistItemLegacyExtension>(e => e.RequisitionChecklistItemId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class WeeklyCalendarWeekCatalogConfiguration : IEntityTypeConfiguration<WeeklyCalendarWeekCatalog>
{
    public void Configure(EntityTypeBuilder<WeeklyCalendarWeekCatalog> entity)
    {
        entity.ToTable("WeeklyCalendarWeekCatalogs", "Commercial");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Label).HasMaxLength(160).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.CalendarYear, e.WeekNumber })
            .IsUnique()
            .HasDatabaseName("IX_WeeklyCalWeek_Company_Yr_Wk");
    }
}

internal sealed class WeeklyKilometerLegacyExtensionConfiguration : IEntityTypeConfiguration<WeeklyKilometerLegacyExtension>
{
    public void Configure(EntityTypeBuilder<WeeklyKilometerLegacyExtension> entity)
    {
        entity.ToTable("WeeklyKilometerLegacyExtensions", "Commercial");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.WeekLabel).HasMaxLength(160);
        entity.HasIndex(e => new { e.CompanyId, e.WeeklyKilometerLogId })
            .IsUnique()
            .HasDatabaseName("IX_WeeklyKmExt_Company_Parent");
        entity.HasOne(e => e.WeeklyKilometerLog)
            .WithOne()
            .HasForeignKey<WeeklyKilometerLegacyExtension>(e => e.WeeklyKilometerLogId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
