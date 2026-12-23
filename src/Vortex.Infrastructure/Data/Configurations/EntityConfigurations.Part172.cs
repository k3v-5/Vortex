using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class PricingMailConfigurationRecordConfiguration : IEntityTypeConfiguration<PricingMailConfigurationRecord>
{
    public void Configure(EntityTypeBuilder<PricingMailConfigurationRecord> entity)
    {
        entity.ToTable("PricingMailConfigurationRecords", "Commercial");
        entity.HasKey(e => e.Id).HasName("PK_PricingMailConfigurationRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.EmailAddress).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Username).HasMaxLength(200).IsRequired();
        entity.Property(e => e.MailCredentialValue).HasMaxLength(200).IsRequired();
        entity.Property(e => e.ServerHost).HasMaxLength(200).IsRequired();
        entity.Property(e => e.ServerPort).HasMaxLength(50).IsRequired();
        entity.Property(e => e.MailType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.BodyText).HasMaxLength(4000).IsRequired();
        entity.Property(e => e.HtmlSignature).HasMaxLength(4000).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.MailType, e.StatusReg })
            .HasDatabaseName("IX_PricingMailCfg_Comp_Type_Status");
    }
}

internal sealed class PricingNoteCatalogRecordConfiguration : IEntityTypeConfiguration<PricingNoteCatalogRecord>
{
    public void Configure(EntityTypeBuilder<PricingNoteCatalogRecord> entity)
    {
        entity.ToTable("PricingNoteCatalogRecords", "Commercial");
        entity.HasKey(e => e.Id).HasName("PK_PricingNoteCatalogRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.NoteText).HasMaxLength(800).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.StatusReg })
            .HasDatabaseName("IX_PricingNoteCatalog_Comp_Status");
    }
}

internal sealed class PricingSystemParameterExtendedRecordConfiguration : IEntityTypeConfiguration<PricingSystemParameterExtendedRecord>
{
    public void Configure(EntityTypeBuilder<PricingSystemParameterExtendedRecord> entity)
    {
        entity.ToTable("PricingSystemParameterExtendedRecords", "Commercial");
        entity.HasKey(e => e.Id).HasName("PK_PricingSystemParameterExtendedRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.Code).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Name).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(500).IsRequired();
        entity.Property(e => e.CalculationRule).HasMaxLength(1000).IsRequired();
        entity.Property(e => e.SumLoadFactor).HasPrecision(18, 4);
        entity.Property(e => e.SumUnloadFactor).HasPrecision(18, 4);
        entity.Property(e => e.DivideRouteKmsFactor).HasPrecision(18, 4);
        entity.Property(e => e.DivideRouteHrsFactor).HasPrecision(18, 4);
        entity.HasIndex(e => new { e.CompanyId, e.Code, e.StatusReg })
            .HasDatabaseName("IX_PricingSysParamExt_Comp_Code_Status");
    }
}

internal sealed class PricingAuthorizationHierarchyPermissionRecordConfiguration : IEntityTypeConfiguration<PricingAuthorizationHierarchyPermissionRecord>
{
    public void Configure(EntityTypeBuilder<PricingAuthorizationHierarchyPermissionRecord> entity)
    {
        entity.ToTable("PricingAuthorizationHierarchyPermissionRecords", "Commercial");
        entity.HasKey(e => e.Id).HasName("PK_PricingAuthorizationHierarchyPermissionRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne<SystemUser>().WithMany().HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.AllowedValue).HasPrecision(18, 4);
        entity.Property(e => e.Observations).HasMaxLength(500).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.UserId, e.StatusReg })
            .HasDatabaseName("IX_PricingAuthPerm_Comp_User_Status");
    }
}

internal sealed class PricingSeriesCatalogRecordConfiguration : IEntityTypeConfiguration<PricingSeriesCatalogRecord>
{
    public void Configure(EntityTypeBuilder<PricingSeriesCatalogRecord> entity)
    {
        entity.ToTable("PricingSeriesCatalogRecords", "Commercial");
        entity.HasKey(e => e.Id).HasName("PK_PricingSeriesCatalogRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.SeriesType).HasMaxLength(100).IsRequired();
        entity.Property(e => e.SubType).HasMaxLength(100).IsRequired();
        entity.Property(e => e.SeriesName).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.DocumentType).HasMaxLength(100).IsRequired();
        entity.Property(e => e.RelatedSeriesCsv).HasMaxLength(200).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.SeriesName, e.Status })
            .HasDatabaseName("IX_PricingSeriesCat_Comp_Series_Status");
    }
}

internal sealed class PricingCatalogTypeRecordConfiguration : IEntityTypeConfiguration<PricingCatalogTypeRecord>
{
    public void Configure(EntityTypeBuilder<PricingCatalogTypeRecord> entity)
    {
        entity.ToTable("PricingCatalogTypeRecords", "Commercial");
        entity.HasKey(e => e.Id).HasName("PK_PricingCatalogTypeRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.Name).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.StatusReg })
            .HasDatabaseName("IX_PricingCatalogType_Comp_Status");
    }
}

internal sealed class PricingCatalogTypeAnswerRecordConfiguration : IEntityTypeConfiguration<PricingCatalogTypeAnswerRecord>
{
    public void Configure(EntityTypeBuilder<PricingCatalogTypeAnswerRecord> entity)
    {
        entity.ToTable("PricingCatalogTypeAnswerRecords", "Commercial");
        entity.HasKey(e => e.Id).HasName("PK_PricingCatalogTypeAnswerRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne<PricingCatalogTypeRecord>().WithMany().HasForeignKey(e => e.PricingCatalogTypeId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.AnswerText).HasMaxLength(150).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.PricingCatalogTypeId, e.StatusReg })
            .HasDatabaseName("IX_PricingCatalogAnswer_Comp_Type_Status");
    }
}
