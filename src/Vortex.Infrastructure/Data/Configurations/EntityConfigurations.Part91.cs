using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class BeneficiaryDisbursementAccountLegacyProfileConfiguration : IEntityTypeConfiguration<BeneficiaryDisbursementAccountLegacyProfile>
{
    public void Configure(EntityTypeBuilder<BeneficiaryDisbursementAccountLegacyProfile> entity)
    {
        entity.ToTable("BeneficiaryDisbursementAccountLegacyProfiles", "AccountsPayable");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.HolderName).HasMaxLength(250).IsRequired();
        entity.Property(e => e.AddressLine).HasMaxLength(300);
        entity.Property(e => e.Email).HasMaxLength(200);
        entity.Property(e => e.Phone).HasMaxLength(50);
        entity.Property(e => e.ExpeditionPlace).HasMaxLength(150);
        entity.Property(e => e.BranchName).HasMaxLength(150);
        entity.Property(e => e.ContactName).HasMaxLength(150);
        entity.Property(e => e.Alias).HasMaxLength(120);
        entity.Property(e => e.Reference).HasMaxLength(50);
        entity.Property(e => e.Concept).HasMaxLength(250);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasOne(e => e.DisbursementAccount)
            .WithOne()
            .HasForeignKey<BeneficiaryDisbursementAccountLegacyProfile>(e => e.BeneficiaryDisbursementAccountId)
            .OnDelete(DeleteBehavior.Cascade);
        entity.HasIndex(e => new { e.CompanyId, e.BeneficiaryDisbursementAccountId }).IsUnique();
    }
}

internal sealed class SubcontractorBankAccountLegacyProfileConfiguration : IEntityTypeConfiguration<SubcontractorBankAccountLegacyProfile>
{
    public void Configure(EntityTypeBuilder<SubcontractorBankAccountLegacyProfile> entity)
    {
        entity.ToTable("SubcontractorBankAccountLegacyProfiles", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.HolderName).HasMaxLength(250).IsRequired();
        entity.Property(e => e.AddressLine).HasMaxLength(300);
        entity.Property(e => e.Email).HasMaxLength(200);
        entity.Property(e => e.Phone).HasMaxLength(50);
        entity.Property(e => e.ExpeditionPlace).HasMaxLength(150);
        entity.Property(e => e.BranchName).HasMaxLength(150);
        entity.Property(e => e.ContactName).HasMaxLength(150);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasOne(e => e.SubcontractorBankAccount)
            .WithOne()
            .HasForeignKey<SubcontractorBankAccountLegacyProfile>(e => e.SubcontractorBankAccountId)
            .OnDelete(DeleteBehavior.Cascade);
        entity.HasIndex(e => new { e.CompanyId, e.SubcontractorBankAccountId }).IsUnique();
    }
}

internal sealed class LegacyCurrencyCatalogItemConfiguration : IEntityTypeConfiguration<LegacyCurrencyCatalogItem>
{
    public void Configure(EntityTypeBuilder<LegacyCurrencyCatalogItem> entity)
    {
        entity.ToTable("LegacyCurrencyCatalogItems", "Treasury");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CurrencyCode).HasMaxLength(30).IsRequired();
        entity.Property(e => e.DisplayName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.CurrencyCode }).IsUnique();
    }
}

internal sealed class AccountingAccountLegacyProfileConfiguration : IEntityTypeConfiguration<AccountingAccountLegacyProfile>
{
    public void Configure(EntityTypeBuilder<AccountingAccountLegacyProfile> entity)
    {
        entity.ToTable("AccountingAccountLegacyProfiles", "Accounting");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CostCenterCategory).HasMaxLength(80);
        entity.Property(e => e.ShowCancellation).HasMaxLength(10);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasOne(e => e.AccountingAccount)
            .WithOne()
            .HasForeignKey<AccountingAccountLegacyProfile>(e => e.AccountingAccountId)
            .OnDelete(DeleteBehavior.Cascade);
        entity.HasIndex(e => new { e.CompanyId, e.AccountingAccountId }).IsUnique();
    }
}

internal sealed class AccountingAccountCatalogTypeItemConfiguration : IEntityTypeConfiguration<AccountingAccountCatalogTypeItem>
{
    public void Configure(EntityTypeBuilder<AccountingAccountCatalogTypeItem> entity)
    {
        entity.ToTable("AccountingAccountCatalogTypeItems", "Accounting");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CatalogGroup).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Code).HasMaxLength(60).IsRequired();
        entity.Property(e => e.Name).HasMaxLength(120).IsRequired();
        entity.Property(e => e.ParentTypeCode).HasMaxLength(60);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.CatalogGroup, e.Code }).IsUnique();
    }
}

internal sealed class EmployerObligationCatalogConfiguration : IEntityTypeConfiguration<EmployerObligationCatalog>
{
    public void Configure(EntityTypeBuilder<EmployerObligationCatalog> entity)
    {
        entity.ToTable("EmployerObligationCatalogs", "Payroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.PayrollCode).HasMaxLength(60).IsRequired();
        entity.Property(e => e.ConceptName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.PayrollCode }).IsUnique();
    }
}

internal sealed class EmployerContributionAccountMapConfiguration : IEntityTypeConfiguration<EmployerContributionAccountMap>
{
    public void Configure(EntityTypeBuilder<EmployerContributionAccountMap> entity)
    {
        entity.ToTable("EmployerContributionAccountMaps", "Payroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.PayrollCode).HasMaxLength(60).IsRequired();
        entity.Property(e => e.Name).HasMaxLength(200).IsRequired();
        entity.Property(e => e.DebitAccountNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CreditAccountNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.PayrollCode, e.Status });
    }
}
