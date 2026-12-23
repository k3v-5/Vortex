using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class PayrollGlobalPerceptionConfigRecordConfiguration : IEntityTypeConfiguration<PayrollGlobalPerceptionConfigRecord>
{
    public void Configure(EntityTypeBuilder<PayrollGlobalPerceptionConfigRecord> entity)
    {
        entity.ToTable("PayrollGlobalPerceptionConfigs", "Payroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Tope).HasPrecision(18, 4);
        entity.Property(e => e.TipoTope).HasMaxLength(30).HasDefaultValue("UMA");
        entity.Property(e => e.Excento).HasPrecision(18, 4);
        entity.Property(e => e.TipoExcento).HasMaxLength(30).HasDefaultValue("UMA");
        entity.Property(e => e.ImporteFijo).HasPrecision(18, 2);
        entity.Property(e => e.CreatedBy).HasMaxLength(50).HasDefaultValue("SYSTEM");
        entity.Property(e => e.UpdatedBy).HasMaxLength(50);
        entity.Property(e => e.DeletedBy).HasMaxLength(50);
        entity.HasOne<PayrollGlobalConceptDefinitionRecord>()
            .WithOne()
            .HasForeignKey<PayrollGlobalPerceptionConfigRecord>(e => e.GlobalConceptId)
            .OnDelete(DeleteBehavior.Cascade);
        entity.HasIndex(e => new { e.CompanyId, e.GlobalConceptId, e.IsDeleted });
    }
}

internal sealed class PayrollPeriodicityLegacyRecordConfiguration : IEntityTypeConfiguration<PayrollPeriodicityLegacyRecord>
{
    public void Configure(EntityTypeBuilder<PayrollPeriodicityLegacyRecord> entity)
    {
        entity.ToTable("PayrollPeriodicityCatalogs", "Payroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Codigo).HasMaxLength(40).IsRequired();
        entity.Property(e => e.Nombre).HasMaxLength(160).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(50).HasDefaultValue("SYSTEM");
        entity.Property(e => e.UpdatedBy).HasMaxLength(50);
        entity.Property(e => e.DeletedBy).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.Codigo, e.IsDeleted });
    }
}

internal sealed class PayrollCompanyPeriodLegacyRecordConfiguration : IEntityTypeConfiguration<PayrollCompanyPeriodLegacyRecord>
{
    public void Configure(EntityTypeBuilder<PayrollCompanyPeriodLegacyRecord> entity)
    {
        entity.ToTable("PayrollCompanyPeriods", "Payroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TipoPeriodoNombre).HasMaxLength(120);
        entity.Property(e => e.Periodo).HasMaxLength(60).IsRequired();
        entity.Property(e => e.BatchToken).HasMaxLength(80);
        entity.Property(e => e.CreatedBy).HasMaxLength(50).HasDefaultValue("SYSTEM");
        entity.Property(e => e.UpdatedBy).HasMaxLength(50);
        entity.Property(e => e.DeletedBy).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.Ejercicio, e.IdNominaTipoPeriodo, e.IsDeleted });
        entity.HasIndex(e => new { e.CompanyId, e.BatchToken, e.IsDeleted });
    }
}

internal sealed class PayrollCompanyPeriodConfigRecordConfiguration : IEntityTypeConfiguration<PayrollCompanyPeriodConfigRecord>
{
    public void Configure(EntityTypeBuilder<PayrollCompanyPeriodConfigRecord> entity)
    {
        entity.ToTable("PayrollCompanyPeriodConfigs", "Payroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.PeriodicidadPago).HasMaxLength(60);
        entity.Property(e => e.TipoCalculoIsr).HasMaxLength(60);
        entity.Property(e => e.RentaNetaPtu).HasPrecision(18, 2);
        entity.Property(e => e.PorcentajeParticipacionPtu).HasPrecision(8, 4);
        entity.Property(e => e.Estatus).HasMaxLength(30).HasDefaultValue("ACTIVO");
        entity.Property(e => e.CreatedBy).HasMaxLength(50).HasDefaultValue("SYSTEM");
        entity.Property(e => e.UpdatedBy).HasMaxLength(50);
        entity.Property(e => e.DeletedBy).HasMaxLength(50);
        entity.HasOne<PayrollCompanyPeriodLegacyRecord>()
            .WithOne()
            .HasForeignKey<PayrollCompanyPeriodConfigRecord>(e => e.CompanyPeriodId)
            .OnDelete(DeleteBehavior.Cascade);
        entity.HasIndex(e => new { e.CompanyId, e.CompanyPeriodId, e.IsDeleted });
    }
}
