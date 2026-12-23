using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class PayrollPtuPeriodSummaryRecordConfiguration : IEntityTypeConfiguration<PayrollPtuPeriodSummaryRecord>
{
    public void Configure(EntityTypeBuilder<PayrollPtuPeriodSummaryRecord> entity)
    {
        entity.ToTable("PayrollPtuPeriodSummaries", "Payroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.RentaNetaPtu).HasPrecision(18, 2);
        entity.Property(e => e.PorcentajeParticipacionPtu).HasPrecision(8, 4);
        entity.Property(e => e.MontoParticipacion).HasPrecision(18, 2);
        entity.Property(e => e.TotalRemuneracionPagada).HasPrecision(18, 2);
        entity.Property(e => e.TotalDiasTrabajados).HasPrecision(18, 4);
        entity.Property(e => e.FactorIngresos).HasPrecision(18, 8);
        entity.Property(e => e.FactorDias).HasPrecision(18, 8);
        entity.Property(e => e.Observaciones).HasMaxLength(300);
        entity.Property(e => e.CreatedBy).HasMaxLength(50).HasDefaultValue("SYSTEM");
        entity.Property(e => e.UpdatedBy).HasMaxLength(50);
        entity.Property(e => e.DeletedBy).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.IdPeriodo, e.IsDeleted });
    }
}

internal sealed class PayrollOperativeLogbookSourceRecordConfiguration : IEntityTypeConfiguration<PayrollOperativeLogbookSourceRecord>
{
    public void Configure(EntityTypeBuilder<PayrollOperativeLogbookSourceRecord> entity)
    {
        entity.ToTable("PayrollOperativeLogbookSources", "Payroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.NoNomina).HasMaxLength(30);
        entity.Property(e => e.Trabajador).HasMaxLength(200);
        entity.Property(e => e.TrabajadorRfc).HasMaxLength(20);
        entity.Property(e => e.Nss).HasMaxLength(20);
        entity.Property(e => e.Contrato).HasMaxLength(80);
        entity.Property(e => e.LogbookFolio).HasMaxLength(60);
        entity.Property(e => e.KilometrosRecorridos).HasPrecision(12, 2);
        entity.Property(e => e.SueldoBaseImporte).HasPrecision(18, 2);
        entity.Property(e => e.ComisionViajeImporte).HasPrecision(18, 2);
        entity.Property(e => e.BonosBitacoraImporte).HasPrecision(18, 2);
        entity.Property(e => e.DeduccionIsrImporte).HasPrecision(18, 2);
        entity.Property(e => e.CreatedBy).HasMaxLength(50).HasDefaultValue("SYSTEM");
        entity.Property(e => e.UpdatedBy).HasMaxLength(50);
        entity.Property(e => e.DeletedBy).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.IdPeriodo, e.NoNomina, e.IsDeleted });
    }
}

internal sealed class PayrollOperativeLiquidationSourceRecordConfiguration : IEntityTypeConfiguration<PayrollOperativeLiquidationSourceRecord>
{
    public void Configure(EntityTypeBuilder<PayrollOperativeLiquidationSourceRecord> entity)
    {
        entity.ToTable("PayrollOperativeLiquidationSources", "Payroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.NoNomina).HasMaxLength(30);
        entity.Property(e => e.Trabajador).HasMaxLength(200);
        entity.Property(e => e.TrabajadorRfc).HasMaxLength(20);
        entity.Property(e => e.Nss).HasMaxLength(20);
        entity.Property(e => e.Contrato).HasMaxLength(80);
        entity.Property(e => e.LiquidationFolio).HasMaxLength(60);
        entity.Property(e => e.FleteBrutoImporte).HasPrecision(18, 2);
        entity.Property(e => e.ComisionOperadorImporte).HasPrecision(18, 2);
        entity.Property(e => e.GastosComprobadosImporte).HasPrecision(18, 2);
        entity.Property(e => e.AnticiposDeduccionImporte).HasPrecision(18, 2);
        entity.Property(e => e.DeduccionIsrImporte).HasPrecision(18, 2);
        entity.Property(e => e.CreatedBy).HasMaxLength(50).HasDefaultValue("SYSTEM");
        entity.Property(e => e.UpdatedBy).HasMaxLength(50);
        entity.Property(e => e.DeletedBy).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.IdPeriodo, e.NoNomina, e.IsDeleted });
    }
}
