using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class BitacoraVinDamageRecordConfiguration : IEntityTypeConfiguration<BitacoraVinDamageRecord>
{
    public void Configure(EntityTypeBuilder<BitacoraVinDamageRecord> entity)
    {
        entity.ToTable("BitacoraVinDamageRecords", "Operations");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Vin).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DamageCode).HasMaxLength(10).IsRequired();
        entity.Property(e => e.PartCode).HasMaxLength(10).IsRequired();
        entity.Property(e => e.DamageTypeCode).HasMaxLength(10).IsRequired();
        entity.Property(e => e.SeverityCode).HasMaxLength(10).IsRequired();
        entity.Property(e => e.SideCode).HasMaxLength(10).IsRequired();
        entity.Property(e => e.InsurancePolicy).HasMaxLength(50);
        entity.Property(e => e.Declaration).HasMaxLength(100);
        entity.Property(e => e.DamageOrigin).HasMaxLength(100);
        entity.Property(e => e.DeductibleAmount).HasPrecision(18, 2);
        entity.Property(e => e.RepairCost).HasPrecision(18, 2);
        entity.Property(e => e.ChargeAmount).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(20).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.BitacoraId, e.Vin, e.DamageCode });
    }
}

internal sealed class BitacoraVinDamageAttachmentConfiguration : IEntityTypeConfiguration<BitacoraVinDamageAttachment>
{
    public void Configure(EntityTypeBuilder<BitacoraVinDamageAttachment> entity)
    {
        entity.ToTable("BitacoraVinDamageAttachments", "Operations");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Vin).HasMaxLength(50).IsRequired();
        entity.Property(e => e.FileName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.FileExtension).HasMaxLength(10).IsRequired();
        entity.Property(e => e.FileUrl).HasMaxLength(500).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(20).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.Vin });
    }
}

internal sealed class PayrollLegacyDeductionCatalogItemConfiguration : IEntityTypeConfiguration<PayrollLegacyDeductionCatalogItem>
{
    public void Configure(EntityTypeBuilder<PayrollLegacyDeductionCatalogItem> entity)
    {
        entity.ToTable("PayrollLegacyDeductionCatalogItems", "Payroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Code).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Concept).HasMaxLength(250).IsRequired();
        entity.Property(e => e.AmountOrRate).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(20).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.Code });
    }
}

internal sealed class PayrollDeductionGroupCatalogConfiguration : IEntityTypeConfiguration<PayrollDeductionGroupCatalog>
{
    public void Configure(EntityTypeBuilder<PayrollDeductionGroupCatalog> entity)
    {
        entity.ToTable("PayrollDeductionGroupCatalogs", "Payroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.GroupName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(20).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.GroupName });
    }
}

internal sealed class PayrollDeductionGroupPercentageConfiguration : IEntityTypeConfiguration<PayrollDeductionGroupPercentage>
{
    public void Configure(EntityTypeBuilder<PayrollDeductionGroupPercentage> entity)
    {
        entity.ToTable("PayrollDeductionGroupPercentages", "Payroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Percentage).HasPrecision(18, 2);
        entity.Property(e => e.CapAmount).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(20).IsRequired();
        entity.HasOne(e => e.DeductionGroup)
            .WithMany()
            .HasForeignKey(e => e.DeductionGroupId)
            .OnDelete(DeleteBehavior.Cascade);
        entity.HasIndex(e => new { e.CompanyId, e.DeductionGroupId });
    }
}

internal sealed class OperatorDeductionGroupPercentageConfiguration : IEntityTypeConfiguration<OperatorDeductionGroupPercentage>
{
    public void Configure(EntityTypeBuilder<OperatorDeductionGroupPercentage> entity)
    {
        entity.ToTable("OperatorDeductionGroupPercentages", "Payroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Percentage).HasPrecision(18, 2);
        entity.Property(e => e.CapAmount).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(20).IsRequired();
        entity.HasOne(e => e.DeductionGroup)
            .WithMany()
            .HasForeignKey(e => e.DeductionGroupId)
            .OnDelete(DeleteBehavior.Cascade);
        entity.HasIndex(e => new { e.CompanyId, e.OperatorEmployeeId });
    }
}
