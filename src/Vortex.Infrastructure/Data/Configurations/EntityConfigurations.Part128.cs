using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class PayrollUmaLegacyRecordConfiguration : IEntityTypeConfiguration<PayrollUmaLegacyRecord>
{
    public void Configure(EntityTypeBuilder<PayrollUmaLegacyRecord> entity)
    {
        entity.ToTable("PayrollUmaLegacies", "Payroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Valor).HasPrecision(18, 4);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.FechaInicio });
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class PayrollUmiInfonavitLegacyRecordConfiguration : IEntityTypeConfiguration<PayrollUmiInfonavitLegacyRecord>
{
    public void Configure(EntityTypeBuilder<PayrollUmiInfonavitLegacyRecord> entity)
    {
        entity.ToTable("PayrollUmiInfonavitLegacies", "Payroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Valor).HasPrecision(18, 4);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.FechaInicio });
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class PayrollPeriodTypeCatalogLegacyRecordConfiguration : IEntityTypeConfiguration<PayrollPeriodTypeCatalogLegacyRecord>
{
    public void Configure(EntityTypeBuilder<PayrollPeriodTypeCatalogLegacyRecord> entity)
    {
        entity.ToTable("PayrollPeriodTypeCatalogs", "Payroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Nombre).HasMaxLength(150).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.Nombre });
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}
