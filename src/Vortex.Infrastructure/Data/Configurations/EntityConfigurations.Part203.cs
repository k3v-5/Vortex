using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class BatchCxpAccountingQueueRecordConfiguration : IEntityTypeConfiguration<BatchCxpAccountingQueueRecord>
{
    public void Configure(EntityTypeBuilder<BatchCxpAccountingQueueRecord> entity)
    {
        entity.ToTable("BatchCxpAccountingQueueRecords", "Billing");
        entity.HasKey(e => e.Id).HasName("PK_BatchCxpAccountingQueueRecords");
        entity.Property(e => e.SupplierName).IsRequired().HasMaxLength(200);
        entity.Property(e => e.Series).HasMaxLength(30);
        entity.Property(e => e.Folio).IsRequired().HasMaxLength(60);
        entity.Property(e => e.FiscalUuid).HasMaxLength(64);
        entity.Property(e => e.PolicyId).HasMaxLength(60);
        entity.Property(e => e.TotalAmount).HasPrecision(18, 4);
        entity.Property(e => e.AccountingStatus).IsRequired().HasMaxLength(30);
        entity.Property(e => e.LastProcessMessage).HasMaxLength(300);
        entity.Property(e => e.CreatedBy).IsRequired().HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.AccountingStatus, e.InvoiceDateUtc })
            .HasDatabaseName("IX_BatchCxpAccountingQueueRecords_CompanyStatusDate");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class CrmContactDirectoryRecordConfiguration : IEntityTypeConfiguration<CrmContactDirectoryRecord>
{
    public void Configure(EntityTypeBuilder<CrmContactDirectoryRecord> entity)
    {
        entity.ToTable("CrmContactDirectoryRecords", "Commercial");
        entity.HasKey(e => e.Id).HasName("PK_CrmContactDirectoryRecords");
        entity.Property(e => e.CrmCompanyName).IsRequired().HasMaxLength(200);
        entity.Property(e => e.LocationName).HasMaxLength(200);
        entity.Property(e => e.ContactName).IsRequired().HasMaxLength(200);
        entity.Property(e => e.ContactType).IsRequired().HasMaxLength(60);
        entity.Property(e => e.Email).HasMaxLength(200);
        entity.Property(e => e.Phone).HasMaxLength(60);
        entity.Property(e => e.SalesRepName).HasMaxLength(150);
        entity.Property(e => e.ServiceType).HasMaxLength(100);
        entity.Property(e => e.CreatedBy).IsRequired().HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.CrmCompanyId, e.ContactName })
            .HasDatabaseName("IX_CrmContactDirectoryRecords_CompanyCrmContact");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class CrmContactTaskFollowUpRecordConfiguration : IEntityTypeConfiguration<CrmContactTaskFollowUpRecord>
{
    public void Configure(EntityTypeBuilder<CrmContactTaskFollowUpRecord> entity)
    {
        entity.ToTable("CrmContactTaskFollowUpRecords", "Commercial");
        entity.HasKey(e => e.Id).HasName("PK_CrmContactTaskFollowUpRecords");
        entity.Property(e => e.EntryKind).IsRequired().HasMaxLength(20);
        entity.Property(e => e.Description).IsRequired().HasMaxLength(500);
        entity.Property(e => e.LocationOrPlace).HasMaxLength(200);
        entity.Property(e => e.Status).IsRequired().HasMaxLength(30);
        entity.Property(e => e.ClosingComment).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).IsRequired().HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.CrmContactId, e.EntryKind, e.Status })
            .HasDatabaseName("IX_CrmContactTaskFollowUpRecords_CompanyContactKind");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class VendorInvoiceReceiptVoucherRecordConfiguration : IEntityTypeConfiguration<VendorInvoiceReceiptVoucherRecord>
{
    public void Configure(EntityTypeBuilder<VendorInvoiceReceiptVoucherRecord> entity)
    {
        entity.ToTable("VendorInvoiceReceiptVoucherRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_VendorInvoiceReceiptVoucherRecords");
        entity.Property(e => e.ReceiptFolio).IsRequired().HasMaxLength(60);
        entity.Property(e => e.BeneficiaryName).IsRequired().HasMaxLength(200);
        entity.Property(e => e.TerminalCode).HasMaxLength(40);
        entity.Property(e => e.PdfTemplateCode).IsRequired().HasMaxLength(20);
        entity.Property(e => e.Subtotal).HasPrecision(18, 4);
        entity.Property(e => e.IvaAmount).HasPrecision(18, 4);
        entity.Property(e => e.RetentionAmount).HasPrecision(18, 4);
        entity.Property(e => e.TotalAmount).HasPrecision(18, 4);
        entity.Property(e => e.Status).IsRequired().HasMaxLength(30);
        entity.Property(e => e.CreatedBy).IsRequired().HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.ReceiptFolio })
            .HasDatabaseName("IX_VendorInvoiceReceiptVoucherRecords_CompanyFolio");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class YardGateUnitMovementRecordConfiguration : IEntityTypeConfiguration<YardGateUnitMovementRecord>
{
    public void Configure(EntityTypeBuilder<YardGateUnitMovementRecord> entity)
    {
        entity.ToTable("YardGateUnitMovementRecords", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_YardGateUnitMovementRecords");
        entity.Property(e => e.UnitNumber).IsRequired().HasMaxLength(60);
        entity.Property(e => e.TrailerNumber).HasMaxLength(60);
        entity.Property(e => e.YardName).IsRequired().HasMaxLength(150);
        entity.Property(e => e.GateNumber).IsRequired().HasMaxLength(40);
        entity.Property(e => e.DriverName).IsRequired().HasMaxLength(150);
        entity.Property(e => e.SealNumber).HasMaxLength(60);
        entity.Property(e => e.Status).IsRequired().HasMaxLength(30);
        entity.Property(e => e.CreatedBy).IsRequired().HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.YardName, e.Status })
            .HasDatabaseName("IX_YardGateUnitMovementRecords_CompanyYardStatus");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class AgreementRouteSegmentTollRecordConfiguration : IEntityTypeConfiguration<AgreementRouteSegmentTollRecord>
{
    public void Configure(EntityTypeBuilder<AgreementRouteSegmentTollRecord> entity)
    {
        entity.ToTable("AgreementRouteSegmentTollRecords", "Commercial");
        entity.HasKey(e => e.Id).HasName("PK_AgreementRouteSegmentTollRecords");
        entity.Property(e => e.OriginName).IsRequired().HasMaxLength(150);
        entity.Property(e => e.DestinationName).IsRequired().HasMaxLength(150);
        entity.Property(e => e.LoadType).IsRequired().HasMaxLength(20);
        entity.Property(e => e.MovementType).IsRequired().HasMaxLength(40);
        entity.Property(e => e.Kilometers).HasPrecision(18, 4);
        entity.Property(e => e.TollAmount).HasPrecision(18, 4);
        entity.Property(e => e.CreatedBy).IsRequired().HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.AgreementId, e.DisplayOrder })
            .HasDatabaseName("IX_AgreementRouteSegmentTollRecords_CompanyAgreementOrder");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class AllyCarrierCommercialAgreementRecordConfiguration : IEntityTypeConfiguration<AllyCarrierCommercialAgreementRecord>
{
    public void Configure(EntityTypeBuilder<AllyCarrierCommercialAgreementRecord> entity)
    {
        entity.ToTable("AllyCarrierCommercialAgreementRecords", "Commercial");
        entity.HasKey(e => e.Id).HasName("PK_AllyCarrierCommercialAgreementRecords");
        entity.Property(e => e.AgreementCode).IsRequired().HasMaxLength(60);
        entity.Property(e => e.AllyCarrierName).IsRequired().HasMaxLength(200);
        entity.Property(e => e.OriginName).IsRequired().HasMaxLength(150);
        entity.Property(e => e.DestinationName).IsRequired().HasMaxLength(150);
        entity.Property(e => e.UnitCategory).IsRequired().HasMaxLength(80);
        entity.Property(e => e.AgreedFreightRate).HasPrecision(18, 4);
        entity.Property(e => e.CurrencyCode).IsRequired().HasMaxLength(10);
        entity.Property(e => e.Status).IsRequired().HasMaxLength(30);
        entity.Property(e => e.CreatedBy).IsRequired().HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.AgreementCode })
            .HasDatabaseName("IX_AllyCarrierCommercialAgreementRecords_CompanyCode");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}
