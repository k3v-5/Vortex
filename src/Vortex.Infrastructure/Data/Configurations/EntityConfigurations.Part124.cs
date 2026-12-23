using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class PayrollBenefitAssignmentLegacyRecordConfiguration : IEntityTypeConfiguration<PayrollBenefitAssignmentLegacyRecord>
{
    public void Configure(EntityTypeBuilder<PayrollBenefitAssignmentLegacyRecord> entity)
    {
        entity.ToTable("PayrollBenefitAssignments", "Payroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CodigoNomina).HasMaxLength(60).IsRequired();
        entity.Property(e => e.ConceptoNombre).HasMaxLength(160);
        entity.Property(e => e.PorcentajeDeSueldo).HasPrecision(18, 4);
        entity.Property(e => e.TrabajadorNombre).HasMaxLength(180);
        entity.Property(e => e.CreatedBy).HasMaxLength(50).HasDefaultValue("SYSTEM");
        entity.Property(e => e.UpdatedBy).HasMaxLength(50);
        entity.Property(e => e.DeletedBy).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.IdTrabajador, e.IdNominaCatalogo, e.IsDeleted });
    }
}

internal sealed class PayrollProvisionLegacyDefinitionRecordConfiguration : IEntityTypeConfiguration<PayrollProvisionLegacyDefinitionRecord>
{
    public void Configure(EntityTypeBuilder<PayrollProvisionLegacyDefinitionRecord> entity)
    {
        entity.ToTable("PayrollProvisionLegacyDefinitions", "Payroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Concepto).HasMaxLength(160).IsRequired();
        entity.Property(e => e.CodigoNomina).HasMaxLength(60).IsRequired();
        entity.Property(e => e.Cuenta).HasMaxLength(80);
        entity.Property(e => e.PeriodicidadPagoSAT).HasMaxLength(30);
        entity.Property(e => e.FormaDePago).HasMaxLength(30);
        entity.Property(e => e.TipoPorcentaje).HasMaxLength(30);
        entity.Property(e => e.SueldoPorcentaje).HasPrecision(18, 4);
        entity.Property(e => e.CodigoConceptoNomina).HasMaxLength(60);
        entity.Property(e => e.MontoFijo).HasPrecision(18, 2);
        entity.Property(e => e.CodigoConceptoNominaPercepcion).HasMaxLength(60);
        entity.Property(e => e.Estatus).HasMaxLength(30).HasDefaultValue("ACTIVO");
        entity.Property(e => e.CreatedBy).HasMaxLength(50).HasDefaultValue("SYSTEM");
        entity.Property(e => e.UpdatedBy).HasMaxLength(50);
        entity.Property(e => e.DeletedBy).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.CodigoNomina, e.IsDeleted });
    }
}

internal sealed class PayrollDefaultPeriodPreferenceRecordConfiguration : IEntityTypeConfiguration<PayrollDefaultPeriodPreferenceRecord>
{
    public void Configure(EntityTypeBuilder<PayrollDefaultPeriodPreferenceRecord> entity)
    {
        entity.ToTable("PayrollDefaultPeriodPreferences", "Payroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ModuleKey).HasMaxLength(40).HasDefaultValue("ADMINISTRATIVO");
        entity.Property(e => e.CreatedBy).HasMaxLength(50).HasDefaultValue("SYSTEM");
        entity.Property(e => e.UpdatedBy).HasMaxLength(50);
        entity.Property(e => e.DeletedBy).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.ModuleKey, e.IsDeleted });
    }
}

internal sealed class PayrollReceiptLegacyHeaderRecordConfiguration : IEntityTypeConfiguration<PayrollReceiptLegacyHeaderRecord>
{
    public void Configure(EntityTypeBuilder<PayrollReceiptLegacyHeaderRecord> entity)
    {
        entity.ToTable("PayrollReceiptLegacyHeaders", "Payroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ReceiptKind).HasMaxLength(30).HasDefaultValue("ADMINISTRATIVO");
        entity.Property(e => e.NoNomina).HasMaxLength(40);
        entity.Property(e => e.Trabajador).HasMaxLength(180).IsRequired();
        entity.Property(e => e.TrabajadorRfc).HasMaxLength(20);
        entity.Property(e => e.Nss).HasMaxLength(20);
        entity.Property(e => e.Contrato).HasMaxLength(80);
        entity.Property(e => e.TipoJornada).HasMaxLength(60);
        entity.Property(e => e.Sdi).HasPrecision(18, 4);
        entity.Property(e => e.SalarioBaseCotApar).HasPrecision(18, 4);
        entity.Property(e => e.MotivoEliminacion).HasMaxLength(400);
        entity.Property(e => e.CreatedBy).HasMaxLength(50).HasDefaultValue("SYSTEM");
        entity.Property(e => e.UpdatedBy).HasMaxLength(50);
        entity.Property(e => e.DeletedBy).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.ReceiptKind, e.IdPeriodo, e.IsDeleted });
    }
}

internal sealed class PayrollReceiptLegacyConceptLineRecordConfiguration : IEntityTypeConfiguration<PayrollReceiptLegacyConceptLineRecord>
{
    public void Configure(EntityTypeBuilder<PayrollReceiptLegacyConceptLineRecord> entity)
    {
        entity.ToTable("PayrollReceiptLegacyConceptLines", "Payroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.LineType).HasMaxLength(10).IsRequired();
        entity.Property(e => e.ConceptoNombre).HasMaxLength(180).IsRequired();
        entity.Property(e => e.Importe).HasPrecision(18, 2);
        entity.Property(e => e.ImporteGravado).HasPrecision(18, 2);
        entity.Property(e => e.ImporteExento).HasPrecision(18, 2);
        entity.Property(e => e.Color).HasMaxLength(20);
        entity.Property(e => e.ColorLetra).HasMaxLength(20);
        entity.Property(e => e.CreatedBy).HasMaxLength(50).HasDefaultValue("SYSTEM");
        entity.Property(e => e.UpdatedBy).HasMaxLength(50);
        entity.Property(e => e.DeletedBy).HasMaxLength(50);
        entity.HasOne<PayrollReceiptLegacyHeaderRecord>()
            .WithMany()
            .HasForeignKey(e => e.ReceiptId)
            .OnDelete(DeleteBehavior.Cascade);
        entity.HasIndex(e => new { e.CompanyId, e.ReceiptId, e.LineType, e.IsDeleted });
    }
}

internal sealed class PayrollFixedDailyBonusCatalogRecordConfiguration : IEntityTypeConfiguration<PayrollFixedDailyBonusCatalogRecord>
{
    public void Configure(EntityTypeBuilder<PayrollFixedDailyBonusCatalogRecord> entity)
    {
        entity.ToTable("PayrollFixedDailyBonusCatalogs", "Payroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Codigo).HasMaxLength(40).IsRequired();
        entity.Property(e => e.Nombre).HasMaxLength(160).IsRequired();
        entity.Property(e => e.ImporteDiario).HasPrecision(18, 2);
        entity.Property(e => e.CreatedBy).HasMaxLength(50).HasDefaultValue("SYSTEM");
        entity.Property(e => e.UpdatedBy).HasMaxLength(50);
        entity.Property(e => e.DeletedBy).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.Codigo, e.IsDeleted });
    }
}

internal sealed class PayrollReceiptLegacyDayEntryRecordConfiguration : IEntityTypeConfiguration<PayrollReceiptLegacyDayEntryRecord>
{
    public void Configure(EntityTypeBuilder<PayrollReceiptLegacyDayEntryRecord> entity)
    {
        entity.ToTable("PayrollReceiptLegacyDayEntries", "Payroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.EntryKind).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Codigo).HasMaxLength(40).IsRequired();
        entity.Property(e => e.Descripcion).HasMaxLength(180);
        entity.Property(e => e.Importe).HasPrecision(18, 2);
        entity.Property(e => e.CreatedBy).HasMaxLength(50).HasDefaultValue("SYSTEM");
        entity.Property(e => e.UpdatedBy).HasMaxLength(50);
        entity.Property(e => e.DeletedBy).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.EntryKind, e.IdTrabajador, e.IdPeriodo, e.Fecha, e.IsDeleted });
    }
}
