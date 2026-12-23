using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class ScreenVisualGuideConfiguration : IEntityTypeConfiguration<ScreenVisualGuide>
{
    public void Configure(EntityTypeBuilder<ScreenVisualGuide> entity)
    {
        entity.ToTable("ScreenVisualGuides", "Control");
        entity.HasKey(e => e.Id).HasName("PK_ScreenVisualGuides");
        entity.Property(e => e.GuideCode).HasMaxLength(100).IsRequired();
        entity.Property(e => e.TitleEs).HasMaxLength(180).IsRequired();
        entity.Property(e => e.TitleEn).HasMaxLength(180).IsRequired();
        entity.Property(e => e.SummaryEs).HasMaxLength(600).IsRequired();
        entity.Property(e => e.SummaryEn).HasMaxLength(600).IsRequired();
        entity.Property(e => e.AssetBucket).HasMaxLength(60).IsRequired();
        entity.Property(e => e.AssetObjectKey).HasMaxLength(240).IsRequired();
        entity.Property(e => e.ApprovalStatus).HasMaxLength(24).IsRequired();
        entity.Property(e => e.ApprovedBy).HasMaxLength(120);
        entity.Property(e => e.CreatedBy).HasMaxLength(120).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(120);
        entity.Property(e => e.DeletedBy).HasMaxLength(120);
        entity.HasOne(e => e.ScreenManifest)
            .WithMany(m => m.VisualGuides)
            .HasForeignKey(e => e.ScreenManifestId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_ScreenVisualGuides_ScreenManifests");
        entity.HasIndex(e => new { e.ScreenManifestId, e.CompanyId, e.GuideCode })
            .IsUnique()
            .HasDatabaseName("IX_ScreenVisualGuides_Manifest_Comp_Code");
    }
}

internal sealed class ScreenVisualGuideStepConfiguration : IEntityTypeConfiguration<ScreenVisualGuideStep>
{
    public void Configure(EntityTypeBuilder<ScreenVisualGuideStep> entity)
    {
        entity.ToTable("ScreenVisualGuideSteps", "Control");
        entity.HasKey(e => e.Id).HasName("PK_ScreenVisualGuideSteps");
        entity.Property(e => e.DomTargetId).HasMaxLength(140).IsRequired();
        entity.Property(e => e.TitleEs).HasMaxLength(160).IsRequired();
        entity.Property(e => e.TitleEn).HasMaxLength(160).IsRequired();
        entity.Property(e => e.InstructionEs).HasMaxLength(600).IsRequired();
        entity.Property(e => e.InstructionEn).HasMaxLength(600).IsRequired();
        entity.Property(e => e.HotspotXPercent).HasPrecision(6, 2);
        entity.Property(e => e.HotspotYPercent).HasPrecision(6, 2);
        entity.Property(e => e.HotspotWidthPercent).HasPrecision(6, 2);
        entity.Property(e => e.HotspotHeightPercent).HasPrecision(6, 2);
        entity.Property(e => e.SensitivityLevel).HasMaxLength(20).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(120).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(120);
        entity.Property(e => e.DeletedBy).HasMaxLength(120);
        entity.HasOne(e => e.ScreenVisualGuide)
            .WithMany(g => g.Steps)
            .HasForeignKey(e => e.ScreenVisualGuideId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_ScreenVisualGuideSteps_ScreenVisualGuides");
        entity.HasIndex(e => new { e.ScreenVisualGuideId, e.StepOrder })
            .IsUnique()
            .HasDatabaseName("IX_ScreenVisualGuideSteps_Guide_Order");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}
