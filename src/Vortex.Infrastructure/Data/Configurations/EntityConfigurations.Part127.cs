using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class PayrollTaxIsrBracketLegacyRecordConfiguration : IEntityTypeConfiguration<PayrollTaxIsrBracketLegacyRecord>
{
    public void Configure(EntityTypeBuilder<PayrollTaxIsrBracketLegacyRecord> entity)
    {
        entity.ToTable("PayrollTaxIsrBrackets", "Payroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Periodicidad).HasMaxLength(40).IsRequired();
        entity.Property(e => e.LimiteInferior).HasPrecision(18, 4);
        entity.Property(e => e.CuotaFija).HasPrecision(18, 4);
        entity.Property(e => e.Porcentaje).HasPrecision(18, 4);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.Periodicidad, e.VigenteDesde });
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class PayrollEmploymentSubsidyBracketLegacyRecordConfiguration : IEntityTypeConfiguration<PayrollEmploymentSubsidyBracketLegacyRecord>
{
    public void Configure(EntityTypeBuilder<PayrollEmploymentSubsidyBracketLegacyRecord> entity)
    {
        entity.ToTable("PayrollEmploymentSubsidyBrackets", "Payroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Periodicidad).HasMaxLength(40).IsRequired();
        entity.Property(e => e.LimiteInferior).HasPrecision(18, 4);
        entity.Property(e => e.Subsidio).HasPrecision(18, 4);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.Periodicidad, e.VigenteDesde });
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class PayrollTreasuryNoFiscalCxpRecordConfiguration : IEntityTypeConfiguration<PayrollTreasuryNoFiscalCxpRecord>
{
    public void Configure(EntityTypeBuilder<PayrollTreasuryNoFiscalCxpRecord> entity)
    {
        entity.ToTable("PayrollTreasuryNoFiscalCxps", "Payroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.IdRecibos).HasMaxLength(2000).IsRequired();
        entity.Property(e => e.ProveedorNombre).HasMaxLength(200).IsRequired();
        entity.Property(e => e.MontoRecibos).HasPrecision(18, 2);
        entity.Property(e => e.Iva).HasPrecision(18, 2);
        entity.Property(e => e.Comision).HasPrecision(18, 2);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.FechaCxp });
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}
