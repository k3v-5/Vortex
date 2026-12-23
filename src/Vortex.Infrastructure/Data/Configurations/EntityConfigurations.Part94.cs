using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class DeductionByGroupCatalogItemConfiguration : IEntityTypeConfiguration<DeductionByGroupCatalogItem>
{
    public void Configure(EntityTypeBuilder<DeductionByGroupCatalogItem> entity)
    {
        entity.ToTable("DeductionByGroupCatalogItems", "Payroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CapAmount).HasPrecision(18, 2);
        entity.Property(e => e.Percentage).HasPrecision(18, 2);
        entity.Property(e => e.DeductionType).HasMaxLength(50);
        entity.Property(e => e.Status).HasMaxLength(20).IsRequired();
        entity.HasOne(e => e.DeductionGroup)
            .WithMany()
            .HasForeignKey(e => e.DeductionGroupId)
            .OnDelete(DeleteBehavior.Cascade);
        entity.HasIndex(e => new { e.CompanyId, e.DeductionGroupId, e.DeductionConceptId });
    }
}

internal sealed class OperatorDeductionByGroupItemConfiguration : IEntityTypeConfiguration<OperatorDeductionByGroupItem>
{
    public void Configure(EntityTypeBuilder<OperatorDeductionByGroupItem> entity)
    {
        entity.ToTable("OperatorDeductionByGroupItems", "Payroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CapAmount).HasPrecision(18, 2);
        entity.Property(e => e.Percentage).HasPrecision(18, 2);
        entity.Property(e => e.DeductionType).HasMaxLength(50);
        entity.Property(e => e.Status).HasMaxLength(20).IsRequired();
        entity.HasOne(e => e.DeductionGroup)
            .WithMany()
            .HasForeignKey(e => e.DeductionGroupId)
            .OnDelete(DeleteBehavior.Cascade);
        entity.HasIndex(e => new { e.CompanyId, e.OperatorEmployeeId, e.DeductionGroupId, e.DeductionConceptId });
    }
}

internal sealed class AnnualCollectionGlobalDeductionConfiguration : IEntityTypeConfiguration<AnnualCollectionGlobalDeduction>
{
    public void Configure(EntityTypeBuilder<AnnualCollectionGlobalDeduction> entity)
    {
        entity.ToTable("AnnualCollectionGlobalDeductions", "Payroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.WorkerSubTypeDescription).HasMaxLength(100);
        entity.Property(e => e.TotalAmount).HasPrecision(18, 2);
        entity.Property(e => e.DailyDiscount).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(20).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.DeductionConceptId, e.WorkerSubTypeId });
    }
}

internal sealed class AnnualCollectionOperatorDeductionConfiguration : IEntityTypeConfiguration<AnnualCollectionOperatorDeduction>
{
    public void Configure(EntityTypeBuilder<AnnualCollectionOperatorDeduction> entity)
    {
        entity.ToTable("AnnualCollectionOperatorDeductions", "Payroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TotalAmount).HasPrecision(18, 2);
        entity.Property(e => e.DailyDiscount).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(20).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.OperatorEmployeeId, e.DeductionConceptId });
    }
}
