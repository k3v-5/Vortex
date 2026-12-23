using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class PayrollFiniquitoTreasuryDepositLegacyRecordConfiguration : IEntityTypeConfiguration<PayrollFiniquitoTreasuryDepositLegacyRecord>
{
    public void Configure(EntityTypeBuilder<PayrollFiniquitoTreasuryDepositLegacyRecord> entity)
    {
        entity.ToTable("PayrollFiniquitoTreasuryDeposits", "Payroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Trabajador).HasMaxLength(200);
        entity.Property(e => e.BancoNombre).HasMaxLength(120);
        entity.Property(e => e.TipoDeposito).HasMaxLength(20).HasDefaultValue("03");
        entity.Property(e => e.Periodo).HasMaxLength(40);
        entity.Property(e => e.ImporteNeto).HasPrecision(18, 2);
        entity.Property(e => e.Consecutivo).HasMaxLength(40);
        entity.Property(e => e.Referencia).HasMaxLength(120);
        entity.Property(e => e.Estatus).HasMaxLength(30).HasDefaultValue("PENDIENTE");
        entity.Property(e => e.CreatedBy).HasMaxLength(50).HasDefaultValue("SYSTEM");
        entity.Property(e => e.UpdatedBy).HasMaxLength(50);
        entity.Property(e => e.DeletedBy).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.EsFiscal, e.IsDeleted, e.Estatus });
    }
}

internal sealed class PayrollCompanyStateTaxLegacyRecordConfiguration : IEntityTypeConfiguration<PayrollCompanyStateTaxLegacyRecord>
{
    public void Configure(EntityTypeBuilder<PayrollCompanyStateTaxLegacyRecord> entity)
    {
        entity.ToTable("PayrollCompanyStateTaxes", "Payroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Porcentaje).HasPrecision(8, 4);
        entity.Property(e => e.Estatus).HasMaxLength(20).HasDefaultValue("ACTIVO");
        entity.Property(e => e.CreatedBy).HasMaxLength(50).HasDefaultValue("SYSTEM");
        entity.Property(e => e.UpdatedBy).HasMaxLength(50);
        entity.Property(e => e.DeletedBy).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.IsDeleted });
    }
}
