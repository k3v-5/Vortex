using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class AccountingCxpApplicationRecordConfiguration : IEntityTypeConfiguration<AccountingCxpApplicationRecord>
{
    public void Configure(EntityTypeBuilder<AccountingCxpApplicationRecord> entity)
    {
        entity.ToTable("AccountingCxpApplicationRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_AccountingCxpApplicationRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.PolicyFolio).HasMaxLength(40);
        entity.Property(e => e.InvoiceFolio).HasMaxLength(40);
        entity.Property(e => e.BeneficiaryName).HasMaxLength(180);
        entity.Property(e => e.AppliedAmount).HasPrecision(18, 4);
        entity.Property(e => e.ApplicationType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Reference).HasMaxLength(80);
        entity.Property(e => e.Concept).HasMaxLength(150);
        entity.Property(e => e.ExchangeRate).HasPrecision(18, 4);
        entity.Property(e => e.CurrencyCode).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.ApplicationDateUtc, e.Status }).HasDatabaseName("IX_AcctCxpApp_Comp_Date_Stat");
    }
}

internal sealed class CxpOrderApplicationRecordConfiguration : IEntityTypeConfiguration<CxpOrderApplicationRecord>
{
    public void Configure(EntityTypeBuilder<CxpOrderApplicationRecord> entity)
    {
        entity.ToTable("CxpOrderApplicationRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_CxpOrderApplicationRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.AppliedAmount).HasPrecision(18, 4);
        entity.Property(e => e.SourceScreen).HasMaxLength(60).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Notes).HasMaxLength(300);
        entity.HasIndex(e => new { e.CompanyId, e.VendorInvoiceId, e.ServiceOrderId }).HasDatabaseName("IX_CxpOrdApp_Comp_Inv_Ord");
    }
}

internal sealed class ToolAccessoryTypeCatalogConfiguration : IEntityTypeConfiguration<ToolAccessoryTypeCatalog>
{
    public void Configure(EntityTypeBuilder<ToolAccessoryTypeCatalog> entity)
    {
        entity.ToTable("ToolAccessoryTypeCatalogs", "Master");
        entity.HasKey(e => e.Id).HasName("PK_ToolAccessoryTypeCatalogs");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.Code).HasMaxLength(30);
        entity.Property(e => e.Name).HasMaxLength(180).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.Name }).HasDatabaseName("IX_ToolAccType_Comp_Name");
    }
}

internal sealed class ToolAccessorySubTypeCatalogConfiguration : IEntityTypeConfiguration<ToolAccessorySubTypeCatalog>
{
    public void Configure(EntityTypeBuilder<ToolAccessorySubTypeCatalog> entity)
    {
        entity.ToTable("ToolAccessorySubTypeCatalogs", "Master");
        entity.HasKey(e => e.Id).HasName("PK_ToolAccessorySubTypeCatalogs");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.Code).HasMaxLength(30);
        entity.Property(e => e.Name).HasMaxLength(180).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.TypeId, e.Name }).HasDatabaseName("IX_ToolAccSubType_Comp_Type_Name");
    }
}

internal sealed class ToolAccessoryAssignmentHeaderConfiguration : IEntityTypeConfiguration<ToolAccessoryAssignmentHeader>
{
    public void Configure(EntityTypeBuilder<ToolAccessoryAssignmentHeader> entity)
    {
        entity.ToTable("ToolAccessoryAssignmentHeaders", "Master");
        entity.HasKey(e => e.Id).HasName("PK_ToolAccessoryAssignmentHeaders");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.DestinationText).HasMaxLength(250);
        entity.Property(e => e.Observations).HasMaxLength(500);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.TypeId, e.SubTypeId }).HasDatabaseName("IX_ToolAccHdr_Comp_Type_Sub");
    }
}

internal sealed class ToolAccessoryAssignmentDetailConfiguration : IEntityTypeConfiguration<ToolAccessoryAssignmentDetail>
{
    public void Configure(EntityTypeBuilder<ToolAccessoryAssignmentDetail> entity)
    {
        entity.ToTable("ToolAccessoryAssignmentDetails", "Master");
        entity.HasKey(e => e.Id).HasName("PK_ToolAccessoryAssignmentDetails");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(e => e.Header).WithMany(h => h.Details).HasForeignKey(e => e.HeaderId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.WorkerName).HasMaxLength(180).IsRequired();
        entity.Property(e => e.UnitEconomicNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Observations).HasMaxLength(300);
        entity.Property(e => e.DeletionComment).HasMaxLength(300);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.HeaderId, e.UnitId, e.Status }).HasDatabaseName("IX_ToolAccDet_Comp_Hdr_Unit");
    }
}

internal sealed class ToolAccessoryAssignmentProductItemConfiguration : IEntityTypeConfiguration<ToolAccessoryAssignmentProductItem>
{
    public void Configure(EntityTypeBuilder<ToolAccessoryAssignmentProductItem> entity)
    {
        entity.ToTable("ToolAccessoryAssignmentProductItems", "Master");
        entity.HasKey(e => e.Id).HasName("PK_ToolAccessoryAssignmentProductItems");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(e => e.Detail).WithMany(d => d.ProductItems).HasForeignKey(e => e.DetailId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.AvailableStockSnapshot).HasPrecision(18, 4);
        entity.Property(e => e.RequestedQuantity).HasPrecision(18, 4);
        entity.Property(e => e.ReservedQuantity).HasPrecision(18, 4);
        entity.Property(e => e.AssignedQuantity).HasPrecision(18, 4);
        entity.Property(e => e.ConfirmedQuantity).HasPrecision(18, 4);
        entity.Property(e => e.ReturnedQuantity).HasPrecision(18, 4);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.DetailId, e.ProductId }).HasDatabaseName("IX_ToolAccProd_Comp_Det_Prod");
    }
}

internal sealed class ToolAccessoryResponsibleHistoryConfiguration : IEntityTypeConfiguration<ToolAccessoryResponsibleHistory>
{
    public void Configure(EntityTypeBuilder<ToolAccessoryResponsibleHistory> entity)
    {
        entity.ToTable("ToolAccessoryResponsibleHistories", "Master");
        entity.HasKey(e => e.Id).HasName("PK_ToolAccessoryResponsibleHistories");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.OperationType).HasMaxLength(40).IsRequired();
        entity.Property(e => e.Observations).HasMaxLength(300);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.DetailId, e.ChangeDateUtc }).HasDatabaseName("IX_ToolAccHist_Comp_Det_Date");
    }
}
