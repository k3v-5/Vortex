using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class LegacyPaymentTypeCatalogRecordConfiguration : IEntityTypeConfiguration<LegacyPaymentTypeCatalogRecord>
{
    public void Configure(EntityTypeBuilder<LegacyPaymentTypeCatalogRecord> entity)
    {
        entity.ToTable("PaymentTypeCatalogs", "Billing");
        entity.HasKey(e => e.Id).HasName("PK_PaymentTypeCatalogs");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.Clave).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Nombre).HasMaxLength(50).IsRequired();
        entity.Property(e => e.NombreCorto).HasMaxLength(10).IsRequired();
        entity.Property(e => e.CodigoSat).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.Clave })
            .HasDatabaseName("IX_PaymentTypeCatalogs_Company_Clave");
    }
}

internal sealed class PayrollWeekTypeCatalogRecordConfiguration : IEntityTypeConfiguration<PayrollWeekTypeCatalogRecord>
{
    public void Configure(EntityTypeBuilder<PayrollWeekTypeCatalogRecord> entity)
    {
        entity.ToTable("WeekTypeCatalogs", "Payroll");
        entity.HasKey(e => e.Id).HasName("PK_WeekTypeCatalogs");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.Name).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(500);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.Name })
            .HasDatabaseName("IX_WeekTypeCatalogs_Company_Name");
    }
}

internal sealed class ServiceTypeCatalogRecordConfiguration : IEntityTypeConfiguration<ServiceTypeCatalogRecord>
{
    public void Configure(EntityTypeBuilder<ServiceTypeCatalogRecord> entity)
    {
        entity.ToTable("ServiceTypeCatalogs", "Workshop");
        entity.HasKey(e => e.Id).HasName("PK_ServiceTypeCatalogs");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.Code).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Name).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Corridor).HasMaxLength(20);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.Code })
            .HasDatabaseName("IX_ServiceTypeCatalogs_Company_Code");
    }
}

internal sealed class VehicleTypeCatalogRecordConfiguration : IEntityTypeConfiguration<VehicleTypeCatalogRecord>
{
    public void Configure(EntityTypeBuilder<VehicleTypeCatalogRecord> entity)
    {
        entity.ToTable("VehicleTypeCatalogs", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_VehicleTypeCatalogs");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).IsRequired(false).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.Code).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Name).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SubType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.Code })
            .HasDatabaseName("IX_VehicleTypeCatalogs_Company_Code");
    }
}
