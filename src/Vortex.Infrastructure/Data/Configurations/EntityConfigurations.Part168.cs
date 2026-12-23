using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class ValidationRuleMetadataExtensionConfiguration : IEntityTypeConfiguration<ValidationRuleMetadataExtension>
{
    public void Configure(EntityTypeBuilder<ValidationRuleMetadataExtension> entity)
    {
        entity.ToTable("ValidationRuleMetadataExtensions", "Master");
        entity.HasKey(e => e.Id).HasName("PK_ValidationRuleMetadataExtensions");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(e => e.ValidationRule).WithMany().HasForeignKey(e => e.WorkflowActiveValidationRuleId).OnDelete(DeleteBehavior.Cascade);
        entity.Property(e => e.RuleKind).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CallSite).HasMaxLength(200);
        entity.Property(e => e.ConditionFunctionName).HasMaxLength(200);
        entity.Property(e => e.MenuOption).HasMaxLength(200);
        entity.Property(e => e.ComponentName).HasMaxLength(120);
        entity.Property(e => e.AspxScreen).HasMaxLength(120);
        entity.Property(e => e.ModuleName).HasMaxLength(120);
        entity.Property(e => e.StpRuleName).HasMaxLength(150);
        entity.Property(e => e.CompanyParameterField).HasMaxLength(120);
        entity.Property(e => e.CompanyParameterName).HasMaxLength(160);
        entity.Property(e => e.CompanyParameterDataType).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CompanyParameterValue).HasMaxLength(200);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.WorkflowActiveValidationRuleId }).IsUnique()
            .HasDatabaseName("IX_ValidationRuleMetadataExtensions_Company_Rule");
    }
}

internal sealed class CustomScreenValidationSettingConfiguration : IEntityTypeConfiguration<CustomScreenValidationSetting>
{
    public void Configure(EntityTypeBuilder<CustomScreenValidationSetting> entity)
    {
        entity.ToTable("CustomScreenValidationSettings", "Master");
        entity.HasKey(e => e.Id).HasName("PK_CustomScreenValidationSettings");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.Component).HasMaxLength(120).IsRequired();
        entity.Property(e => e.Module).HasMaxLength(120).IsRequired();
        entity.Property(e => e.SubModule).HasMaxLength(120).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.Component, e.Module, e.SubModule }).IsUnique()
            .HasDatabaseName("IX_CustomScreenValidationSettings_Company_Comp_Mod");
    }
}

internal sealed class CompanyDynamicValidationFlagConfiguration : IEntityTypeConfiguration<CompanyDynamicValidationFlag>
{
    public void Configure(EntityTypeBuilder<CompanyDynamicValidationFlag> entity)
    {
        entity.ToTable("CompanyDynamicValidationFlags", "Master");
        entity.HasKey(e => e.Id).HasName("PK_CompanyDynamicValidationFlags");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.FlagFieldName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.RuleCode).HasMaxLength(120).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(240).IsRequired();
        entity.Property(e => e.MenuOption).HasMaxLength(160);
        entity.Property(e => e.CallSite).HasMaxLength(160);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.FlagFieldName }).IsUnique()
            .HasDatabaseName("IX_CompanyDynamicValidationFlags_Company_Field");
    }
}

internal sealed class UserValidationOverrideSettingConfiguration : IEntityTypeConfiguration<UserValidationOverrideSetting>
{
    public void Configure(EntityTypeBuilder<UserValidationOverrideSetting> entity)
    {
        entity.ToTable("UserValidationOverrideSettings", "Master");
        entity.HasKey(e => e.Id).HasName("PK_UserValidationOverrideSettings");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.Username).HasMaxLength(100).IsRequired();
        entity.Property(e => e.RuleCode).HasMaxLength(120).IsRequired();
        entity.Property(e => e.RuleDescription).HasMaxLength(240);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.Username, e.RuleCode }).IsUnique()
            .HasDatabaseName("IX_UserValidationOverrideSettings_Company_User_Rule");
    }
}

internal sealed class CustomerCreditValidationRuleCatalogConfiguration : IEntityTypeConfiguration<CustomerCreditValidationRuleCatalog>
{
    public void Configure(EntityTypeBuilder<CustomerCreditValidationRuleCatalog> entity)
    {
        entity.ToTable("CustomerCreditValidationRules", "Credit");
        entity.HasKey(e => e.Id).HasName("PK_CustomerCreditValidationRules");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.RuleName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(300).IsRequired();
        entity.Property(e => e.SqlFunctionName).HasMaxLength(120);
        entity.Property(e => e.ApplicableComponent).HasMaxLength(120);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.RuleName }).IsUnique()
            .HasDatabaseName("IX_CustomerCreditValidationRules_Company_Name");
    }
}

internal sealed class CustomerValidationRuleAssignmentConfiguration : IEntityTypeConfiguration<CustomerValidationRuleAssignment>
{
    public void Configure(EntityTypeBuilder<CustomerValidationRuleAssignment> entity)
    {
        entity.ToTable("CustomerValidationRuleAssignments", "Credit");
        entity.HasKey(e => e.Id).HasName("PK_CustomerValidationRuleAssignments");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(e => e.Customer).WithMany().HasForeignKey(e => e.CustomerId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(e => e.ValidationCatalog).WithMany().HasForeignKey(e => e.ValidationCatalogId).OnDelete(DeleteBehavior.Cascade);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.CustomerId, e.ValidationCatalogId }).IsUnique()
            .HasDatabaseName("IX_CustomerValidationRuleAssignments_Company_Cust_Rule");
    }
}

internal sealed class TravelExpenseReasonCatalogConfiguration : IEntityTypeConfiguration<TravelExpenseReasonCatalog>
{
    public void Configure(EntityTypeBuilder<TravelExpenseReasonCatalog> entity)
    {
        entity.ToTable("TravelExpenseReasons", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_TravelExpenseReasons");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.Description).HasMaxLength(160).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.Description }).IsUnique()
            .HasDatabaseName("IX_TravelExpenseReasons_Company_Description");
    }
}

internal sealed class TravelExpenseRequestExtensionConfiguration : IEntityTypeConfiguration<TravelExpenseRequestExtension>
{
    public void Configure(EntityTypeBuilder<TravelExpenseRequestExtension> entity)
    {
        entity.ToTable("TravelExpenseRequestExtensions", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_TravelExpenseRequestExtensions");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(e => e.TravelExpenseAdvance).WithMany().HasForeignKey(e => e.TravelExpenseAdvanceId).OnDelete(DeleteBehavior.Cascade);
        entity.Property(e => e.ReasonDescription).HasMaxLength(160);
        entity.Property(e => e.DestinationStateName).HasMaxLength(120);
        entity.Property(e => e.VehicleTypeCode).HasMaxLength(30);
        entity.Property(e => e.PolicyConceptText).HasMaxLength(250);
        entity.Property(e => e.SentToReviewBy).HasMaxLength(100);
        entity.Property(e => e.LegacyStatusLabel).HasMaxLength(40).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.TravelExpenseAdvanceId }).IsUnique()
            .HasDatabaseName("IX_TravelExpenseRequestExtensions_Company_Advance");
    }
}

internal sealed class TravelExpenseRequestCompanionConfiguration : IEntityTypeConfiguration<TravelExpenseRequestCompanion>
{
    public void Configure(EntityTypeBuilder<TravelExpenseRequestCompanion> entity)
    {
        entity.ToTable("TravelExpenseRequestCompanions", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_TravelExpenseRequestCompanions");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(e => e.TravelExpenseAdvance).WithMany().HasForeignKey(e => e.TravelExpenseAdvanceId).OnDelete(DeleteBehavior.Cascade);
        entity.Property(e => e.CompanionFullName).HasMaxLength(160).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.TravelExpenseAdvanceId, e.CompanionEmployeeId }).IsUnique()
            .HasDatabaseName("IX_TravelExpenseRequestCompanions_Company_Advance_Worker");
    }
}
