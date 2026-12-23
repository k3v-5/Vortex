using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class SystemStartupMessageRecordConfiguration : IEntityTypeConfiguration<SystemStartupMessageRecord>
{
    public void Configure(EntityTypeBuilder<SystemStartupMessageRecord> entity)
    {
        entity.ToTable("SystemStartupMessages", "System");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Message).IsRequired().HasMaxLength(500);
        entity.Property(e => e.Priority).IsRequired().HasMaxLength(30);
        entity.Property(e => e.Status).IsRequired().HasMaxLength(20);
        entity.HasIndex(e => new { e.CompanyId, e.Status });
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class SystemNavigationMenuRecordConfiguration : IEntityTypeConfiguration<SystemNavigationMenuRecord>
{
    public void Configure(EntityTypeBuilder<SystemNavigationMenuRecord> entity)
    {
        entity.ToTable("SystemNavigationMenus", "Security");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Title).IsRequired().HasMaxLength(120);
        entity.Property(e => e.Code).HasMaxLength(50);
        entity.Property(e => e.Reference).HasMaxLength(200);
        entity.Property(e => e.Description).HasMaxLength(250);
        entity.Property(e => e.Target).HasMaxLength(50);
        entity.Property(e => e.ManualDescription).HasMaxLength(200);
        entity.Property(e => e.ManualFile).HasMaxLength(200);
        entity.Property(e => e.DiagramFile).HasMaxLength(200);
        entity.Property(e => e.DiagramDescription).HasMaxLength(200);
        entity.Property(e => e.GenericReport).HasMaxLength(1000);
        entity.HasIndex(e => new { e.CompanyId, e.ParentModuleId });
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class CafeteriaDiningMenuItemRecordConfiguration : IEntityTypeConfiguration<CafeteriaDiningMenuItemRecord>
{
    public void Configure(EntityTypeBuilder<CafeteriaDiningMenuItemRecord> entity)
    {
        entity.ToTable("CafeteriaDiningMenuItems", "Payroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
        entity.Property(e => e.Description).HasMaxLength(250);
        entity.Property(e => e.Price).HasPrecision(18, 2);
        entity.Property(e => e.PhotoPath).HasMaxLength(300);
        entity.HasIndex(e => new { e.CompanyId, e.Name });
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}
