using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class WarrantyClaimLegacyExtensionConfiguration : IEntityTypeConfiguration<WarrantyClaimLegacyExtension>
{
    public void Configure(EntityTypeBuilder<WarrantyClaimLegacyExtension> entity)
    {
        entity.ToTable("WarrantyClaimLegacyExtensions", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ClaimKind).HasMaxLength(20).IsRequired();
        entity.Property(e => e.ProductName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.UnitNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AgencyDealerName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.WarrantyVendorName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.WarrantyFamilyName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.WarrantyTypeName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.FailureType).HasMaxLength(40).IsRequired();
        entity.Property(e => e.Diagnosis).HasMaxLength(500).IsRequired();
        entity.Property(e => e.Resolution).HasMaxLength(500).IsRequired();
        entity.Property(e => e.RecoveredAmountMxn).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.ClaimKind, e.UnitId });
    }
}

internal sealed class WarrantyClaimLegacyPartItemConfiguration : IEntityTypeConfiguration<WarrantyClaimLegacyPartItem>
{
    public void Configure(EntityTypeBuilder<WarrantyClaimLegacyPartItem> entity)
    {
        entity.ToTable("WarrantyClaimLegacyPartItems", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ArticleDescription).HasMaxLength(250).IsRequired();
        entity.Property(e => e.Quantity).HasPrecision(18, 4);
        entity.Property(e => e.UnitPrice).HasPrecision(18, 2);
        entity.Property(e => e.LineTotal).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.WarrantyClaimLegacyExtensionId });
        entity.HasOne(e => e.WarrantyClaim)
            .WithMany(c => c.PartItems)
            .HasForeignKey(e => e.WarrantyClaimLegacyExtensionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class YardExpenseConceptCatalogItemConfiguration : IEntityTypeConfiguration<YardExpenseConceptCatalogItem>
{
    public void Configure(EntityTypeBuilder<YardExpenseConceptCatalogItem> entity)
    {
        entity.ToTable("YardExpenseConceptCatalogItems", "Operations");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ConceptName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.ConceptType).HasMaxLength(20).IsRequired();
        entity.Property(e => e.AccountingAccountCode).HasMaxLength(50);
        entity.Property(e => e.OperatorAccountTypeName).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.ConceptType, e.ConceptName });
    }
}

internal sealed class PettyCashExpenseCategoryLegacyExtensionConfiguration : IEntityTypeConfiguration<PettyCashExpenseCategoryLegacyExtension>
{
    public void Configure(EntityTypeBuilder<PettyCashExpenseCategoryLegacyExtension> entity)
    {
        entity.ToTable("PettyCashExpenseCategoryLegacyExtensions", "PettyCash");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AccountingConceptName).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.PettyCashExpenseCategoryId }).IsUnique();
    }
}

internal sealed class ExpenseConceptCapCatalogItemConfiguration : IEntityTypeConfiguration<ExpenseConceptCapCatalogItem>
{
    public void Configure(EntityTypeBuilder<ExpenseConceptCapCatalogItem> entity)
    {
        entity.ToTable("ExpenseConceptCapCatalogItems", "Operations");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ConceptCode).HasMaxLength(40).IsRequired();
        entity.Property(e => e.ConceptName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.MaxSingleAmountMxn).HasPrecision(18, 2);
        entity.Property(e => e.DailyOrPeriodConceptCapMxn).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.ConceptCode });
    }
}

internal sealed class TravelExpenseProofLegacyExtensionConfiguration : IEntityTypeConfiguration<TravelExpenseProofLegacyExtension>
{
    public void Configure(EntityTypeBuilder<TravelExpenseProofLegacyExtension> entity)
    {
        entity.ToTable("TravelExpenseProofLegacyExtensions", "Operations");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TripBitacoraFolio).HasMaxLength(60);
        entity.Property(e => e.LegacyStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.PaidAmountMxn).HasPrecision(18, 2);
        entity.Property(e => e.PaymentFrequency).HasMaxLength(40);
        entity.HasIndex(e => new { e.CompanyId, e.TravelExpenseProofId }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.OperatorId, e.LegacyStatus });
    }
}
