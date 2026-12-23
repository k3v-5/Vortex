using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class IncomeStatementTitleNodeConfiguration : IEntityTypeConfiguration<IncomeStatementTitleNode>
{
    public void Configure(EntityTypeBuilder<IncomeStatementTitleNode> entity)
    {
        entity.ToTable("IncomeStatementTitleNodes", "Accounting");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TitleName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.ConfigurationId, e.SortOrder })
            .HasDatabaseName("IX_IncomeStatementTitleNodes_Company_Config_Sort");
        entity.HasOne(e => e.Configuration)
            .WithMany()
            .HasForeignKey(e => e.ConfigurationId)
            .OnDelete(DeleteBehavior.Cascade);
        entity.HasOne<Company>()
            .WithMany()
            .HasForeignKey(e => e.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class IncomeStatementSubtitleNodeConfiguration : IEntityTypeConfiguration<IncomeStatementSubtitleNode>
{
    public void Configure(EntityTypeBuilder<IncomeStatementSubtitleNode> entity)
    {
        entity.ToTable("IncomeStatementSubtitleNodes", "Accounting");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.SubtitleName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.TitleNodeId, e.SortOrder })
            .HasDatabaseName("IX_IncomeStatementSubtitleNodes_Company_Title_Sort");
        entity.HasOne(e => e.TitleNode)
            .WithMany(t => t.Subtitles)
            .HasForeignKey(e => e.TitleNodeId)
            .OnDelete(DeleteBehavior.Cascade);
        entity.HasOne<Company>()
            .WithMany()
            .HasForeignKey(e => e.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class IncomeStatementAccountNodeConfiguration : IEntityTypeConfiguration<IncomeStatementAccountNode>
{
    public void Configure(EntityTypeBuilder<IncomeStatementAccountNode> entity)
    {
        entity.ToTable("IncomeStatementAccountNodes", "Accounting");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AccountNumber).HasMaxLength(60).IsRequired();
        entity.Property(e => e.AccountName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.SubtitleNodeId, e.SortOrder })
            .HasDatabaseName("IX_IncomeStatementAccountNodes_Company_Subtitle_Sort");
        entity.HasOne(e => e.SubtitleNode)
            .WithMany(s => s.Accounts)
            .HasForeignKey(e => e.SubtitleNodeId)
            .OnDelete(DeleteBehavior.Cascade);
        entity.HasOne<Company>()
            .WithMany()
            .HasForeignKey(e => e.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class IncomeStatementRelatedTitleLinkConfiguration : IEntityTypeConfiguration<IncomeStatementRelatedTitleLink>
{
    public void Configure(EntityTypeBuilder<IncomeStatementRelatedTitleLink> entity)
    {
        entity.ToTable("IncomeStatementRelatedTitleLinks", "Accounting");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.OperatorSymbol).HasMaxLength(10).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.TitleNodeId, e.RelatedTitleNodeId })
            .HasDatabaseName("IX_IncomeStatementRelatedTitleLinks_Company_Title_Related");
        entity.HasOne(e => e.TitleNode)
            .WithMany()
            .HasForeignKey(e => e.TitleNodeId)
            .OnDelete(DeleteBehavior.Cascade);
        entity.HasOne<Company>()
            .WithMany()
            .HasForeignKey(e => e.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class PreventiveMonitoringDateKmRecordConfiguration : IEntityTypeConfiguration<PreventiveMonitoringDateKmRecord>
{
    public void Configure(EntityTypeBuilder<PreventiveMonitoringDateKmRecord> entity)
    {
        entity.ToTable("PreventiveMonitoringDateKmRecords", "Workshop");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.EconomicNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.VehicleId })
            .HasDatabaseName("IX_PreventiveMonitoringDateKmRecords_Company_Vehicle");
        entity.HasOne<Company>()
            .WithMany()
            .HasForeignKey(e => e.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class ProductMasterLegacyRecordConfiguration : IEntityTypeConfiguration<ProductMasterLegacyRecord>
{
    public void Configure(EntityTypeBuilder<ProductMasterLegacyRecord> entity)
    {
        entity.ToTable("ProductMasterLegacyRecords", "Warehouse");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Code).HasMaxLength(80).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(300).IsRequired();
        entity.Property(e => e.UnitOfMeasure).HasMaxLength(40).IsRequired();
        entity.Property(e => e.CurrencyCode).HasMaxLength(10).IsRequired();
        entity.Property(e => e.UnitPrice).HasPrecision(18, 4);
        entity.Property(e => e.AuthorizerName).HasMaxLength(150);
        entity.Property(e => e.UsefulLifeValue).HasPrecision(18, 2);
        entity.Property(e => e.ImageExtension).HasMaxLength(20);
        entity.Property(e => e.DocumentExtension).HasMaxLength(20);
        entity.Property(e => e.Specifications).HasMaxLength(1000);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.Code })
            .HasDatabaseName("IX_ProductMasterLegacyRecords_Company_Code");
        entity.HasOne<Company>()
            .WithMany()
            .HasForeignKey(e => e.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class ProductWarehouseAssignmentRecordConfiguration : IEntityTypeConfiguration<ProductWarehouseAssignmentRecord>
{
    public void Configure(EntityTypeBuilder<ProductWarehouseAssignmentRecord> entity)
    {
        entity.ToTable("ProductWarehouseAssignmentRecords", "Warehouse");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.WarehouseName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.CurrentStock).HasPrecision(18, 4);
        entity.Property(e => e.MinimumStock).HasPrecision(18, 4);
        entity.Property(e => e.MaximumStock).HasPrecision(18, 4);
        entity.Property(e => e.LocationBin).HasMaxLength(80);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.ProductId, e.WarehouseId })
            .HasDatabaseName("IX_ProductWarehouseAssignmentRecords_Company_Product_Warehouse");
        entity.HasOne(e => e.Product)
            .WithMany(p => p.WarehouseAssignments)
            .HasForeignKey(e => e.ProductId)
            .OnDelete(DeleteBehavior.Cascade);
        entity.HasOne<Company>()
            .WithMany()
            .HasForeignKey(e => e.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
