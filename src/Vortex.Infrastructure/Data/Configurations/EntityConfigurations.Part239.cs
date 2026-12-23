using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class ScreenManifestConfiguration : IEntityTypeConfiguration<ScreenManifest>
{
    public void Configure(EntityTypeBuilder<ScreenManifest> entity)
    {
        entity.ToTable("ScreenManifests", "Control");
        entity.HasKey(e => e.Id).HasName("PK_ScreenManifests");
        entity.Property(e => e.ScreenKey).HasMaxLength(120).IsRequired();
        entity.Property(e => e.ModuleCode).HasMaxLength(40).IsRequired();
        entity.Property(e => e.RoutePath).HasMaxLength(160).IsRequired();
        entity.Property(e => e.TitleEs).HasMaxLength(180).IsRequired();
        entity.Property(e => e.TitleEn).HasMaxLength(180).IsRequired();
        entity.Property(e => e.PurposeEs).HasMaxLength(600).IsRequired();
        entity.Property(e => e.PurposeEn).HasMaxLength(600).IsRequired();
        entity.Property(e => e.RequiredPermission).HasMaxLength(120).IsRequired();
        entity.Property(e => e.MinSensitivityLevel).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Version).HasMaxLength(24).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(120).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(120);
        entity.Property(e => e.DeletedBy).HasMaxLength(120);
        entity.HasIndex(e => e.ScreenKey)
            .IsUnique()
            .HasDatabaseName("IX_ScreenManifests_ScreenKey");
        entity.HasIndex(e => e.ModuleCode)
            .HasDatabaseName("IX_ScreenManifests_ModuleCode");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class ScreenFieldSpecConfiguration : IEntityTypeConfiguration<ScreenFieldSpec>
{
    public void Configure(EntityTypeBuilder<ScreenFieldSpec> entity)
    {
        entity.ToTable("ScreenFieldSpecs", "Control");
        entity.HasKey(e => e.Id).HasName("PK_ScreenFieldSpecs");
        entity.Property(e => e.FieldKey).HasMaxLength(100).IsRequired();
        entity.Property(e => e.DomTargetId).HasMaxLength(140).IsRequired();
        entity.Property(e => e.LabelEs).HasMaxLength(160).IsRequired();
        entity.Property(e => e.LabelEn).HasMaxLength(160).IsRequired();
        entity.Property(e => e.DataType).HasMaxLength(40).IsRequired();
        entity.Property(e => e.ValidationRuleExpr).HasMaxLength(400);
        entity.Property(e => e.HelpTextEs).HasMaxLength(500);
        entity.Property(e => e.HelpTextEn).HasMaxLength(500);
        entity.Property(e => e.SensitivityLevel).HasMaxLength(20).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(120).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(120);
        entity.Property(e => e.DeletedBy).HasMaxLength(120);
        entity.HasOne(e => e.ScreenManifest)
            .WithMany(m => m.Fields)
            .HasForeignKey(e => e.ScreenManifestId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_ScreenFieldSpecs_ScreenManifests");
        entity.HasIndex(e => new { e.ScreenManifestId, e.FieldKey })
            .IsUnique()
            .HasDatabaseName("IX_ScreenFieldSpecs_Manifest_FieldKey");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class ScreenActionSpecConfiguration : IEntityTypeConfiguration<ScreenActionSpec>
{
    public void Configure(EntityTypeBuilder<ScreenActionSpec> entity)
    {
        entity.ToTable("ScreenActionSpecs", "Control");
        entity.HasKey(e => e.Id).HasName("PK_ScreenActionSpecs");
        entity.Property(e => e.ActionKey).HasMaxLength(100).IsRequired();
        entity.Property(e => e.DomTargetId).HasMaxLength(140).IsRequired();
        entity.Property(e => e.LabelEs).HasMaxLength(160).IsRequired();
        entity.Property(e => e.LabelEn).HasMaxLength(160).IsRequired();
        entity.Property(e => e.RequiredRbacAction).HasMaxLength(24).IsRequired();
        entity.Property(e => e.PreconditionsJson).HasMaxLength(1000);
        entity.Property(e => e.CreatedBy).HasMaxLength(120).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(120);
        entity.Property(e => e.DeletedBy).HasMaxLength(120);
        entity.HasOne(e => e.ScreenManifest)
            .WithMany(m => m.Actions)
            .HasForeignKey(e => e.ScreenManifestId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_ScreenActionSpecs_ScreenManifests");
        entity.HasIndex(e => new { e.ScreenManifestId, e.ActionKey })
            .IsUnique()
            .HasDatabaseName("IX_ScreenActionSpecs_Manifest_ActionKey");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class TenantFeatureFlagConfiguration : IEntityTypeConfiguration<TenantFeatureFlag>
{
    public void Configure(EntityTypeBuilder<TenantFeatureFlag> entity)
    {
        entity.ToTable("TenantFeatureFlags", "Control");
        entity.HasKey(e => e.Id).HasName("PK_TenantFeatureFlags");
        entity.Property(e => e.FlagKey).HasMaxLength(120).IsRequired();
        entity.Property(e => e.FlagValue).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Category).HasMaxLength(60).IsRequired();
        entity.Property(e => e.RolloutMode).HasMaxLength(40).IsRequired();
        entity.Property(e => e.DescriptionEs).HasMaxLength(400).IsRequired();
        entity.Property(e => e.DescriptionEn).HasMaxLength(400).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(120).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(120);
        entity.Property(e => e.DeletedBy).HasMaxLength(120);
        entity.HasIndex(e => new { e.CompanyId, e.FlagKey })
            .IsUnique()
            .HasDatabaseName("IX_TenantFeatureFlags_Company_FlagKey");
    }
}

internal sealed class ScreenBusinessRuleBindingConfiguration : IEntityTypeConfiguration<ScreenBusinessRuleBinding>
{
    public void Configure(EntityTypeBuilder<ScreenBusinessRuleBinding> entity)
    {
        entity.ToTable("ScreenBusinessRuleBindings", "Control");
        entity.HasKey(e => e.Id).HasName("PK_ScreenBusinessRuleBindings");
        entity.Property(e => e.RuleKey).HasMaxLength(140).IsRequired();
        entity.Property(e => e.FriendlyTitleEs).HasMaxLength(180).IsRequired();
        entity.Property(e => e.FriendlyTitleEn).HasMaxLength(180).IsRequired();
        entity.Property(e => e.ExplanationEs).HasMaxLength(800).IsRequired();
        entity.Property(e => e.ExplanationEn).HasMaxLength(800).IsRequired();
        entity.Property(e => e.ExpectedErrorMessageEs).HasMaxLength(400);
        entity.Property(e => e.ExpectedErrorMessageEn).HasMaxLength(400);
        entity.Property(e => e.CreatedBy).HasMaxLength(120).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(120);
        entity.Property(e => e.DeletedBy).HasMaxLength(120);
        entity.HasOne(e => e.ScreenManifest)
            .WithMany(m => m.BusinessRuleBindings)
            .HasForeignKey(e => e.ScreenManifestId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_ScreenBusinessRuleBindings_ScreenManifests");
        entity.HasIndex(e => new { e.ScreenManifestId, e.CompanyId, e.RuleKey })
            .IsUnique()
            .HasDatabaseName("IX_ScreenBusinessRuleBindings_Manifest_Comp_RuleKey");
    }
}
