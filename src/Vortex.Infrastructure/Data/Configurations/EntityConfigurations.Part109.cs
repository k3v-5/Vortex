using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class SettlementCommentCatalogItemConfiguration : IEntityTypeConfiguration<SettlementCommentCatalogItem>
{
    public void Configure(EntityTypeBuilder<SettlementCommentCatalogItem> entity)
    {
        entity.ToTable("SettlementCommentCatalogItems", "Settlements");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Description).HasMaxLength(500).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(20).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.Status })
            .HasDatabaseName("IX_SettlementCommentCatalog_Company_Status");
    }
}

internal sealed class SettlementBonusBenefitRuleConfiguration : IEntityTypeConfiguration<SettlementBonusBenefitRule>
{
    public void Configure(EntityTypeBuilder<SettlementBonusBenefitRule> entity)
    {
        entity.ToTable("SettlementBonusBenefitRules", "Settlements");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.BenefitConceptName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.PercentageOfSalary).HasPrecision(18, 4);
        entity.Property(e => e.FixedAmount).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.BenefitConceptId, e.WorkerEmployeeId, e.SalaryTabulatorCatalogId })
            .HasDatabaseName("IX_SettlementBonusBenefitRule_Company_Scope");
    }
}

internal sealed class SettlementExpenseConceptLegacyExtensionConfiguration : IEntityTypeConfiguration<SettlementExpenseConceptLegacyExtension>
{
    public void Configure(EntityTypeBuilder<SettlementExpenseConceptLegacyExtension> entity)
    {
        entity.ToTable("SettlementExpenseConceptLegacyExtensions", "Settlements");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.WorkerAccountType).HasMaxLength(50).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.SettlementExpenseConceptCatalogItemId })
            .IsUnique()
            .HasDatabaseName("IX_SettlementExpenseConceptLegacyExt_Company_Concept");
        entity.HasOne(e => e.ConceptCatalogItem)
            .WithOne()
            .HasForeignKey<SettlementExpenseConceptLegacyExtension>(e => e.SettlementExpenseConceptCatalogItemId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class SettlementConceptRuleConfiguration : IEntityTypeConfiguration<SettlementConceptRule>
{
    public void Configure(EntityTypeBuilder<SettlementConceptRule> entity)
    {
        entity.ToTable("SettlementConceptRules", "Settlements");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.RuleCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.RuleDescription).HasMaxLength(200).IsRequired();
        entity.Property(e => e.CalculationScope).HasMaxLength(50).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.SettlementExpenseConceptCatalogItemId, e.RuleCode })
            .HasDatabaseName("IX_SettlementConceptRule_Company_Concept_Rule");
    }
}

internal sealed class OperatorTripSettlementLegacyExtensionConfiguration : IEntityTypeConfiguration<OperatorTripSettlementLegacyExtension>
{
    public void Configure(EntityTypeBuilder<OperatorTripSettlementLegacyExtension> entity)
    {
        entity.ToTable("OperatorTripSettlementLegacyExtensions", "Settlements");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.WeeklyExchangeRate).HasPrecision(18, 4);
        entity.Property(e => e.NetUsdAmount).HasPrecision(18, 2);
        entity.Property(e => e.OdometerYieldRuleUsed).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.OperatorTripSettlementId })
            .IsUnique()
            .HasDatabaseName("IX_OperatorTripSettlementLegacyExt_Company_Settlement");
        entity.HasOne(e => e.OperatorTripSettlement)
            .WithOne()
            .HasForeignKey<OperatorTripSettlementLegacyExtension>(e => e.OperatorTripSettlementId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
