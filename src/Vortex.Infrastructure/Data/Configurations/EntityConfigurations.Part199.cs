using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class CompanyEmailTemplateConfigRecordConfiguration : IEntityTypeConfiguration<CompanyEmailTemplateConfigRecord>
{
    public void Configure(EntityTypeBuilder<CompanyEmailTemplateConfigRecord> entity)
    {
        entity.ToTable("CompanyEmailTemplateConfigRecords", "Master");
        entity.HasKey(e => e.Id).HasName("PK_CompanyEmailTemplateConfigRecords");
        entity.Property(e => e.TemplateType).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Subject).HasMaxLength(250).IsRequired();
        entity.Property(e => e.BodyHtml).HasMaxLength(4000).IsRequired();
        entity.Property(e => e.CcEmails).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasIndex(e => new { e.CompanyId, e.TemplateType })
            .HasDatabaseName("IX_CompanyEmailTemplateConfigRecords_Company_Type");
    }
}

internal sealed class ManualBeneficiaryEmailTemplateRecordConfiguration : IEntityTypeConfiguration<ManualBeneficiaryEmailTemplateRecord>
{
    public void Configure(EntityTypeBuilder<ManualBeneficiaryEmailTemplateRecord> entity)
    {
        entity.ToTable("ManualBeneficiaryEmailTemplateRecords", "Master");
        entity.HasKey(e => e.Id).HasName("PK_ManualBeneficiaryEmailTemplateRecords");
        entity.Property(e => e.BeneficiaryName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.TemplateType).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Subject).HasMaxLength(250).IsRequired();
        entity.Property(e => e.BodyHtml).HasMaxLength(4000).IsRequired();
        entity.Property(e => e.RecipientEmails).HasMaxLength(500).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasIndex(e => new { e.CompanyId, e.BeneficiaryId, e.TemplateType })
            .HasDatabaseName("IX_ManualBeneficiaryEmailTemplateRecords_Company_Ben_Type");
    }
}

internal sealed class CompanyPdfTemplateSelectionRecordConfiguration : IEntityTypeConfiguration<CompanyPdfTemplateSelectionRecord>
{
    public void Configure(EntityTypeBuilder<CompanyPdfTemplateSelectionRecord> entity)
    {
        entity.ToTable("CompanyPdfTemplateSelectionRecords", "Master");
        entity.HasKey(e => e.Id).HasName("PK_CompanyPdfTemplateSelectionRecords");
        entity.Property(e => e.TemplateType).HasMaxLength(100).IsRequired();
        entity.Property(e => e.TemplateCode).HasMaxLength(80).IsRequired();
        entity.Property(e => e.PreviewTokenKey).HasMaxLength(80);
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasIndex(e => new { e.CompanyId, e.TemplateType })
            .HasDatabaseName("IX_CompanyPdfTemplateSelectionRecords_Company_Type");
    }
}

internal sealed class CompanyReshipmentRuleConfigRecordConfiguration : IEntityTypeConfiguration<CompanyReshipmentRuleConfigRecord>
{
    public void Configure(EntityTypeBuilder<CompanyReshipmentRuleConfigRecord> entity)
    {
        entity.ToTable("CompanyReshipmentRuleConfigRecords", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_CompanyReshipmentRuleConfigRecords");
        entity.Property(e => e.RuleCode).HasMaxLength(80).IsRequired();
        entity.Property(e => e.RuleName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(400);
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasIndex(e => new { e.CompanyId, e.RuleCode })
            .HasDatabaseName("IX_CompanyReshipmentRuleConfigRecords_Company_Rule");
    }
}

internal sealed class CompanyBusinessRuleConfigRecordConfiguration : IEntityTypeConfiguration<CompanyBusinessRuleConfigRecord>
{
    public void Configure(EntityTypeBuilder<CompanyBusinessRuleConfigRecord> entity)
    {
        entity.ToTable("CompanyBusinessRuleConfigRecords", "Master");
        entity.HasKey(e => e.Id).HasName("PK_CompanyBusinessRuleConfigRecords");
        entity.Property(e => e.RuleCode).HasMaxLength(80).IsRequired();
        entity.Property(e => e.RuleName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.DomainCategory).HasMaxLength(60).IsRequired();
        entity.Property(e => e.LastModifiedReason).HasMaxLength(250);
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasIndex(e => new { e.CompanyId, e.RuleCode })
            .HasDatabaseName("IX_CompanyBusinessRuleConfigRecords_Company_Rule");
    }
}

internal sealed class DynamicWebControlRuleConfigRecordConfiguration : IEntityTypeConfiguration<DynamicWebControlRuleConfigRecord>
{
    public void Configure(EntityTypeBuilder<DynamicWebControlRuleConfigRecord> entity)
    {
        entity.ToTable("DynamicWebControlRuleConfigRecords", "Master");
        entity.HasKey(e => e.Id).HasName("PK_DynamicWebControlRuleConfigRecords");
        entity.Property(e => e.Module).HasMaxLength(120).IsRequired();
        entity.Property(e => e.SubModule).HasMaxLength(120);
        entity.Property(e => e.ComponentType).HasMaxLength(80).IsRequired();
        entity.Property(e => e.ComponentId).HasMaxLength(120).IsRequired();
        entity.Property(e => e.ComponentProperty).HasMaxLength(80).IsRequired();
        entity.Property(e => e.PropertyDataType).HasMaxLength(20).IsRequired();
        entity.Property(e => e.ComponentValue).HasMaxLength(400);
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasIndex(e => new { e.CompanyId, e.Module, e.ComponentId, e.ComponentProperty })
            .HasDatabaseName("IX_DynamicWebControlRuleConfigRecords_Company_Mod_Comp_Prop");
    }
}
