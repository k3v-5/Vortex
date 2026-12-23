using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class KnowledgeChunkConfiguration : IEntityTypeConfiguration<KnowledgeChunk>
{
    public void Configure(EntityTypeBuilder<KnowledgeChunk> entity)
    {
        entity.ToTable("KnowledgeChunks", "Control");
        entity.HasKey(e => e.Id).HasName("PK_KnowledgeChunks");
        entity.Property(e => e.ScreenKey).HasMaxLength(120).IsRequired();
        entity.Property(e => e.SourceType).HasMaxLength(40).IsRequired();
        entity.Property(e => e.SourceKey).HasMaxLength(160).IsRequired();
        entity.Property(e => e.RequiredPermission).HasMaxLength(120).IsRequired();
        entity.Property(e => e.SensitivityLevel).HasMaxLength(20).IsRequired();
        entity.Property(e => e.TitleEs).HasMaxLength(200).IsRequired();
        entity.Property(e => e.TitleEn).HasMaxLength(200).IsRequired();
        entity.Property(e => e.ContentEs).HasMaxLength(2400).IsRequired();
        entity.Property(e => e.ContentEn).HasMaxLength(2400).IsRequired();
        entity.Property(e => e.CitationLabel).HasMaxLength(220).IsRequired();
        entity.Property(e => e.UiActionHint).HasMaxLength(240);
        entity.Property(e => e.UiActionHintEn).HasMaxLength(240);
        entity.Property(e => e.ContentHash).HasMaxLength(64).IsRequired();
        entity.Property(e => e.EmbeddingModel).HasMaxLength(80).IsRequired();
        entity.Property(e => e.EmbeddingVectorJson).IsRequired();
        entity.Property(e => e.SearchableTokens).HasMaxLength(2000).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(120).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(120);
        entity.Property(e => e.DeletedBy).HasMaxLength(120);
        entity.HasIndex(e => new { e.CompanyId, e.ScreenKey, e.SourceType, e.SourceKey })
            .IsUnique()
            .HasDatabaseName("IX_KnowledgeChunks_Comp_Screen_Type_Key");
        entity.HasIndex(e => new { e.ScreenKey, e.SensitivityLevel })
            .HasDatabaseName("IX_KnowledgeChunks_Screen_Sens");
    }
}
