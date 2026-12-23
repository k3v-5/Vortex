using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class WorkshopPreventiveTaskLegacyRecordConfiguration : IEntityTypeConfiguration<WorkshopPreventiveTaskLegacyRecord>
{
    public void Configure(EntityTypeBuilder<WorkshopPreventiveTaskLegacyRecord> entity)
    {
        entity.ToTable("WorkshopPreventiveTasks", "Workshop");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Nombre).HasMaxLength(200);
        entity.Property(e => e.Descripcion).HasMaxLength(500);
        entity.Property(e => e.Estatus).HasMaxLength(30).HasDefaultValue("ACTIVO");
        entity.Property(e => e.Codigo).HasMaxLength(60);
        entity.Property(e => e.TipoUnidadMedida).HasMaxLength(20).HasDefaultValue("KM");
        entity.Property(e => e.CreatedBy).HasMaxLength(50).HasDefaultValue("SYSTEM");
        entity.Property(e => e.UpdatedBy).HasMaxLength(50);
        entity.Property(e => e.DeletedBy).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.IsDeleted, e.IdMttoSistema });
    }
}

internal sealed class WorkshopPreventiveTaskActionDetailLegacyRecordConfiguration : IEntityTypeConfiguration<WorkshopPreventiveTaskActionDetailLegacyRecord>
{
    public void Configure(EntityTypeBuilder<WorkshopPreventiveTaskActionDetailLegacyRecord> entity)
    {
        entity.ToTable("WorkshopPreventiveTaskActionDetails", "Workshop");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Observaciones).HasMaxLength(500);
        entity.Property(e => e.HorasManoObra).HasPrecision(18, 2);
        entity.Property(e => e.HorasTotales).HasPrecision(18, 2);
        entity.Property(e => e.CreatedBy).HasMaxLength(50).HasDefaultValue("SYSTEM");
        entity.Property(e => e.UpdatedBy).HasMaxLength(50);
        entity.Property(e => e.DeletedBy).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.IsDeleted, e.IdMttoTarea });
    }
}

internal sealed class PayrollAguinaldoTreasuryDepositLegacyRecordConfiguration : IEntityTypeConfiguration<PayrollAguinaldoTreasuryDepositLegacyRecord>
{
    public void Configure(EntityTypeBuilder<PayrollAguinaldoTreasuryDepositLegacyRecord> entity)
    {
        entity.ToTable("PayrollYearEndBonusTreasuryDeposits", "Payroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Trabajador).HasMaxLength(200);
        entity.Property(e => e.BancoNombre).HasMaxLength(120);
        entity.Property(e => e.Periodo).HasMaxLength(60);
        entity.Property(e => e.ImporteNeto).HasPrecision(18, 2);
        entity.Property(e => e.ConsecutivoBajio).HasMaxLength(50);
        entity.Property(e => e.Referencia).HasMaxLength(100);
        entity.Property(e => e.Estatus).HasMaxLength(30).HasDefaultValue("PENDIENTE");
        entity.Property(e => e.CreatedBy).HasMaxLength(50).HasDefaultValue("SYSTEM");
        entity.Property(e => e.UpdatedBy).HasMaxLength(50);
        entity.Property(e => e.DeletedBy).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.IsDeleted, e.EsFiscal, e.Estatus });
    }
}

internal sealed class PayrollTreasuryLayoutHistoryLegacyRecordConfiguration : IEntityTypeConfiguration<PayrollTreasuryLayoutHistoryLegacyRecord>
{
    public void Configure(EntityTypeBuilder<PayrollTreasuryLayoutHistoryLegacyRecord> entity)
    {
        entity.ToTable("PayrollTreasuryLayoutHistories", "Payroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.NombreArchivo).HasMaxLength(180);
        entity.Property(e => e.ContenidoLayout).HasMaxLength(4000);
        entity.Property(e => e.TipoTesoreria).HasMaxLength(40).HasDefaultValue("AGUINALDO");
        entity.Property(e => e.CreatedBy).HasMaxLength(50).HasDefaultValue("SYSTEM");
        entity.Property(e => e.UpdatedBy).HasMaxLength(50);
        entity.Property(e => e.DeletedBy).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.IsDeleted, e.TipoTesoreria });
    }
}

internal sealed class PayrollCategoryCatalogLegacyRecordConfiguration : IEntityTypeConfiguration<PayrollCategoryCatalogLegacyRecord>
{
    public void Configure(EntityTypeBuilder<PayrollCategoryCatalogLegacyRecord> entity)
    {
        entity.ToTable("PayrollCategoryCatalogs", "Payroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Nombre).HasMaxLength(150);
        entity.Property(e => e.Sdi).HasPrecision(18, 4);
        entity.Property(e => e.SueldoSemanal).HasPrecision(18, 2);
        entity.Property(e => e.SueldoMensual).HasPrecision(18, 2);
        entity.Property(e => e.CreatedBy).HasMaxLength(50).HasDefaultValue("SYSTEM");
        entity.Property(e => e.UpdatedBy).HasMaxLength(50);
        entity.Property(e => e.DeletedBy).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.IsDeleted, e.Nombre });
    }
}

internal sealed class PayrollCategoryBonusLegacyRecordConfiguration : IEntityTypeConfiguration<PayrollCategoryBonusLegacyRecord>
{
    public void Configure(EntityTypeBuilder<PayrollCategoryBonusLegacyRecord> entity)
    {
        entity.ToTable("PayrollCategoryBonuses", "Payroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ConceptoNombre).HasMaxLength(150);
        entity.Property(e => e.Importe).HasPrecision(18, 2);
        entity.Property(e => e.CreatedBy).HasMaxLength(50).HasDefaultValue("SYSTEM");
        entity.Property(e => e.UpdatedBy).HasMaxLength(50);
        entity.Property(e => e.DeletedBy).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.IsDeleted, e.IdCategoria });
    }
}
