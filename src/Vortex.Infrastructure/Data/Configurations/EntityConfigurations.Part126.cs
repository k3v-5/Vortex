using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class PayrollMinimumWageZoneLegacyRecordConfiguration : IEntityTypeConfiguration<PayrollMinimumWageZoneLegacyRecord>
{
    public void Configure(EntityTypeBuilder<PayrollMinimumWageZoneLegacyRecord> entity)
    {
        entity.ToTable("PayrollMinimumWageZoneLegacies", "Payroll");
        entity.HasKey(e => e.Id).HasName("PK_PayrollMinimumWageZoneLegacies");
        entity.Property(e => e.ZonaA).HasPrecision(18, 4);
        entity.Property(e => e.ZonaB).HasPrecision(18, 4);
        entity.Property(e => e.ZonaC).HasPrecision(18, 4);
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.FechaInicio })
            .HasDatabaseName("IX_PayrollMinimumWageZoneLegacies_CompanyId_FechaInicio");
    }
}

internal sealed class PayrollCanacarImssFactorLegacyRecordConfiguration : IEntityTypeConfiguration<PayrollCanacarImssFactorLegacyRecord>
{
    public void Configure(EntityTypeBuilder<PayrollCanacarImssFactorLegacyRecord> entity)
    {
        entity.ToTable("PayrollCanacarImssFactors", "Payroll");
        entity.HasKey(e => e.Id).HasName("PK_PayrollCanacarImssFactors");
        entity.Property(e => e.CategoriaConductor).HasMaxLength(150).IsRequired();
        entity.Property(e => e.FactorCotizacion).HasPrecision(18, 4);
        entity.Property(e => e.Uma).HasPrecision(18, 4);
        entity.Property(e => e.SbcCalculado).HasPrecision(18, 2);
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.IsActive })
            .HasDatabaseName("IX_PayrollCanacarImssFactors_CompanyId_Active");
    }
}

internal sealed class PayrollImssFeeScheduleLegacyRecordConfiguration : IEntityTypeConfiguration<PayrollImssFeeScheduleLegacyRecord>
{
    public void Configure(EntityTypeBuilder<PayrollImssFeeScheduleLegacyRecord> entity)
    {
        entity.ToTable("PayrollImssFeeSchedules", "Payroll");
        entity.HasKey(e => e.Id).HasName("PK_PayrollImssFeeSchedules");
        entity.Property(e => e.ContributorRole).HasMaxLength(20).IsRequired();
        entity.Property(e => e.EgEspecieGastosMedicos1).HasPrecision(18, 6);
        entity.Property(e => e.EgEspecieFija2).HasPrecision(18, 6);
        entity.Property(e => e.EgEspecieMas3Smdf3).HasPrecision(18, 6);
        entity.Property(e => e.EgPrestacionesDinero4).HasPrecision(18, 6);
        entity.Property(e => e.InvalidezYVida5).HasPrecision(18, 6);
        entity.Property(e => e.CesantiaYVejez6).HasPrecision(18, 6);
        entity.Property(e => e.Guarderias7).HasPrecision(18, 6);
        entity.Property(e => e.Retiro8).HasPrecision(18, 6);
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.ContributorRole, e.Vigencia })
            .HasDatabaseName("IX_PayrollImssFeeSchedules_CompanyId_Role_Vigencia");
    }
}
