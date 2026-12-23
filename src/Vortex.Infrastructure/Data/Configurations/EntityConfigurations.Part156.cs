using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class TaxContributorOperationTypeCatalogRecordConfiguration : IEntityTypeConfiguration<TaxContributorOperationTypeCatalogRecord>
{
    public void Configure(EntityTypeBuilder<TaxContributorOperationTypeCatalogRecord> entity)
    {
        entity.ToTable("TaxContributorOperationTypes", "Master");
        entity.HasKey(e => e.Id).HasName("PK_TaxContributorOperationTypes");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.Code).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.Code })
            .HasDatabaseName("IX_TaxContributorOperationTypes_Company_Code");
    }
}

internal sealed class LoanAgreementTypeLegacyProfileConfiguration : IEntityTypeConfiguration<LoanAgreementTypeLegacyProfile>
{
    public void Configure(EntityTypeBuilder<LoanAgreementTypeLegacyProfile> entity)
    {
        entity.ToTable("LoanAgreementTypeLegacyProfiles", "EmployeeLoans");
        entity.HasKey(e => e.Id).HasName("PK_LoanAgreementTypeLegacyProfiles");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(e => e.LoanAgreementType)
            .WithMany()
            .HasForeignKey(e => e.LoanAgreementTypeId)
            .OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.AuthorizedEmployeeName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.CfdiReportKey).HasMaxLength(50);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.LoanAgreementTypeId })
            .IsUnique()
            .HasDatabaseName("IX_LoanAgreementTypeLegacyProfiles_Company_Type");
    }
}

internal sealed class SupplierTypeCatalogRecordConfiguration : IEntityTypeConfiguration<SupplierTypeCatalogRecord>
{
    public void Configure(EntityTypeBuilder<SupplierTypeCatalogRecord> entity)
    {
        entity.ToTable("SupplierTypeCatalogs", "AccountsPayable");
        entity.HasKey(e => e.Id).HasName("PK_SupplierTypeCatalogs");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.Name).HasMaxLength(120).IsRequired();
        entity.Property(e => e.Comment).HasMaxLength(300).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.Name })
            .HasDatabaseName("IX_SupplierTypeCatalogs_Company_Name");
    }
}

internal sealed class SatRelationTypeCatalogRecordConfiguration : IEntityTypeConfiguration<SatRelationTypeCatalogRecord>
{
    public void Configure(EntityTypeBuilder<SatRelationTypeCatalogRecord> entity)
    {
        entity.ToTable("SatRelationTypes", "Billing");
        entity.HasKey(e => e.Id).HasName("PK_SatRelationTypes");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.CodigoSat).HasMaxLength(20).IsRequired();
        entity.Property(e => e.DescripcionSat).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.CodigoSat })
            .HasDatabaseName("IX_SatRelationTypes_Company_CodigoSat");
    }
}

internal sealed class DocumentAttachmentTypeCatalogRecordConfiguration : IEntityTypeConfiguration<DocumentAttachmentTypeCatalogRecord>
{
    public void Configure(EntityTypeBuilder<DocumentAttachmentTypeCatalogRecord> entity)
    {
        entity.ToTable("DocumentAttachmentTypes", "Governance");
        entity.HasKey(e => e.Id).HasName("PK_DocumentAttachmentTypes");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne<AttachmentTypeGroupCatalogItem>().WithMany().HasForeignKey(e => e.GroupId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.ShortName).HasMaxLength(60).IsRequired();
        entity.Property(e => e.Comments).HasMaxLength(300);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.ShortName })
            .HasDatabaseName("IX_DocumentAttachmentTypes_Company_ShortName");
    }
}

internal sealed class DocumentAttachmentValidationRuleLinkConfiguration : IEntityTypeConfiguration<DocumentAttachmentValidationRuleLink>
{
    public void Configure(EntityTypeBuilder<DocumentAttachmentValidationRuleLink> entity)
    {
        entity.ToTable("DocumentAttachmentValidationRuleLinks", "Governance");
        entity.HasKey(e => e.Id).HasName("PK_DocumentAttachmentValidationRuleLinks");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne<DocumentAttachmentTypeCatalogRecord>()
            .WithMany()
            .HasForeignKey(e => e.DocumentAttachmentTypeId)
            .OnDelete(DeleteBehavior.Restrict);
        entity.HasOne<WorkflowActiveValidationRule>()
            .WithMany()
            .HasForeignKey(e => e.ValidationRuleId)
            .OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.RuleKind).HasMaxLength(20).IsRequired();
        entity.Property(e => e.ParameterDataType).HasMaxLength(20).IsRequired();
        entity.Property(e => e.ParameterValue).HasMaxLength(100).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.DocumentAttachmentTypeId, e.ValidationRuleId, e.RuleKind })
            .IsUnique()
            .HasDatabaseName("IX_DocumentAttachmentValidationRuleLinks_Unique");
    }
}

internal sealed class PettyCashMovementTypeCatalogRecordConfiguration : IEntityTypeConfiguration<PettyCashMovementTypeCatalogRecord>
{
    public void Configure(EntityTypeBuilder<PettyCashMovementTypeCatalogRecord> entity)
    {
        entity.ToTable("PettyCashMovementTypeCatalogs", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_PettyCashMovementTypeCatalogs");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.Name).HasMaxLength(100).IsRequired();
        entity.Property(e => e.DefaultAmount).HasPrecision(18, 2);
        entity.Property(e => e.DefaultCurrency).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.Name })
            .HasDatabaseName("IX_PettyCashMovementTypeCatalogs_Company_Name");
    }
}
