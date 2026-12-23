using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class PayrollIndividualBonusDeductionLegacyRecordConfiguration : IEntityTypeConfiguration<PayrollIndividualBonusDeductionLegacyRecord>
{
    public void Configure(EntityTypeBuilder<PayrollIndividualBonusDeductionLegacyRecord> entity)
    {
        entity.ToTable("PayrollIndividualBonusDeductions", "PayrollIncidents");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ConceptoNomina).HasMaxLength(150);
        entity.Property(e => e.TipoAgregado).HasMaxLength(30).HasDefaultValue("MANUAL");
        entity.Property(e => e.Importe).HasPrecision(18, 2);
        entity.Property(e => e.ImporteTotal).HasPrecision(18, 2);
        entity.Property(e => e.Observaciones).HasMaxLength(500);
        entity.Property(e => e.Estatus).HasMaxLength(30).HasDefaultValue("ACTIVO");
        entity.Property(e => e.CreatedBy).HasMaxLength(50).HasDefaultValue("SYSTEM");
        entity.Property(e => e.UpdatedBy).HasMaxLength(50);
        entity.Property(e => e.DeletedBy).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.IsDeleted, e.IdTrabajador, e.Tipo });
    }
}

internal sealed class PayrollLegacyLayoutHeaderRecordConfiguration : IEntityTypeConfiguration<PayrollLegacyLayoutHeaderRecord>
{
    public void Configure(EntityTypeBuilder<PayrollLegacyLayoutHeaderRecord> entity)
    {
        entity.ToTable("PayrollLayoutHeaders", "PayrollIncidents");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.LayoutCategory).HasMaxLength(30).HasDefaultValue("ORDINARY");
        entity.Property(e => e.TipoSeleccion).HasMaxLength(30).HasDefaultValue("PERIODO");
        entity.Property(e => e.NombreArchivo).HasMaxLength(200);
        entity.Property(e => e.TipoCambio).HasPrecision(18, 6);
        entity.Property(e => e.UsuarioCarga).HasMaxLength(80);
        entity.Property(e => e.Estatus).HasMaxLength(30).HasDefaultValue("ACTIVO");
        entity.Property(e => e.CreatedBy).HasMaxLength(50).HasDefaultValue("SYSTEM");
        entity.Property(e => e.UpdatedBy).HasMaxLength(50);
        entity.Property(e => e.DeletedBy).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.IsDeleted, e.LayoutCategory, e.IdPeriodo });
    }
}

internal sealed class PayrollLegacyLayoutDetailRecordConfiguration : IEntityTypeConfiguration<PayrollLegacyLayoutDetailRecord>
{
    public void Configure(EntityTypeBuilder<PayrollLegacyLayoutDetailRecord> entity)
    {
        entity.ToTable("PayrollLayoutDetails", "PayrollIncidents");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Trabajador).HasMaxLength(200);
        entity.Property(e => e.Concepto).HasMaxLength(150);
        entity.Property(e => e.TipoConcepto).HasMaxLength(30).HasDefaultValue("PERCEPCION");
        entity.Property(e => e.Importe).HasPrecision(18, 2);
        entity.Property(e => e.Referencia).HasMaxLength(100);
        entity.Property(e => e.Estatus).HasMaxLength(30).HasDefaultValue("ACTIVO");
        entity.Property(e => e.CreatedBy).HasMaxLength(50).HasDefaultValue("SYSTEM");
        entity.Property(e => e.UpdatedBy).HasMaxLength(50);
        entity.Property(e => e.DeletedBy).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.IsDeleted, e.IdLayout });
    }
}
