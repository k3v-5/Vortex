using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class SupplierQuotePurchaseOrderAuthorizationRecordConfiguration : IEntityTypeConfiguration<SupplierQuotePurchaseOrderAuthorizationRecord>
{
    public void Configure(EntityTypeBuilder<SupplierQuotePurchaseOrderAuthorizationRecord> entity)
    {
        entity.ToTable("SupplierQuotePurchaseOrderAuthorizationRecords", "Commercial");
        entity.HasKey(e => e.Id).HasName("PK_SupplierQuotePurchaseOrderAuthorizationRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.SupplierQuoteFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SupplierName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.SupplierRfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.QuotedAmount).HasPrecision(18, 4);
        entity.Property(e => e.Currency).HasMaxLength(10).IsRequired();
        entity.Property(e => e.RequesterName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.DestinationType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SpecificDestination).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);

        entity.HasIndex(e => new { e.CompanyId, e.Status, e.IsDeleted })
            .HasDatabaseName("IX_SupplierQuotePurchaseOrderAuthorizationRecords_Company_Status");
    }
}

internal sealed class PettyCashReplenishmentAuthorizationRecordConfiguration : IEntityTypeConfiguration<PettyCashReplenishmentAuthorizationRecord>
{
    public void Configure(EntityTypeBuilder<PettyCashReplenishmentAuthorizationRecord> entity)
    {
        entity.ToTable("PettyCashReplenishmentAuthorizationRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_PettyCashReplenishmentAuthorizationRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.PettyCashBoxName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.BranchName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.ReplenishmentAmount).HasPrecision(18, 4);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.RequestedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.AuthorizerUser).HasMaxLength(100);
        entity.Property(e => e.RejectionReason).HasMaxLength(300);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);

        entity.HasIndex(e => new { e.CompanyId, e.Status, e.IsDeleted })
            .HasDatabaseName("IX_PettyCashReplenishmentAuthorizationRecords_Company_Status");
    }
}

internal sealed class VendorInvoiceBatchApprovalRecordConfiguration : IEntityTypeConfiguration<VendorInvoiceBatchApprovalRecord>
{
    public void Configure(EntityTypeBuilder<VendorInvoiceBatchApprovalRecord> entity)
    {
        entity.ToTable("VendorInvoiceBatchApprovalRecords", "Billing");
        entity.HasKey(e => e.Id).HasName("PK_VendorInvoiceBatchApprovalRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.InvoiceFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.InvoiceSeries).HasMaxLength(20).IsRequired();
        entity.Property(e => e.FiscalUuid).HasMaxLength(100).IsRequired();
        entity.Property(e => e.IssuerRfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.IssuerName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.ReceiverRfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.ReceiverName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.SubtotalAmount).HasPrecision(18, 4);
        entity.Property(e => e.TaxAmount).HasPrecision(18, 4);
        entity.Property(e => e.TotalAmount).HasPrecision(18, 4);
        entity.Property(e => e.Currency).HasMaxLength(10).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);

        entity.HasIndex(e => new { e.CompanyId, e.Status, e.IsDeleted })
            .HasDatabaseName("IX_VendorInvoiceBatchApprovalRecords_Company_Status");
        entity.HasIndex(e => new { e.FiscalUuid, e.IsDeleted })
            .HasDatabaseName("IX_VendorInvoiceBatchApprovalRecords_Uuid");
    }
}

internal sealed class ExtraordinaryExpenseApprovalRecordConfiguration : IEntityTypeConfiguration<ExtraordinaryExpenseApprovalRecord>
{
    public void Configure(EntityTypeBuilder<ExtraordinaryExpenseApprovalRecord> entity)
    {
        entity.ToTable("ExtraordinaryExpenseApprovalRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_ExtraordinaryExpenseApprovalRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.OperatorName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.OperatorNumber).HasMaxLength(30).IsRequired();
        entity.Property(e => e.UnitCode).HasMaxLength(30).IsRequired();
        entity.Property(e => e.ExpenseConcept).HasMaxLength(150).IsRequired();
        entity.Property(e => e.ExpenseAmount).HasPrecision(18, 4);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.AccountingVoucherNumber).HasMaxLength(50);
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);

        entity.HasIndex(e => new { e.CompanyId, e.Status, e.IsDeleted })
            .HasDatabaseName("IX_ExtraordinaryExpenseApprovalRecords_Company_Status");
    }
}

internal sealed class DriverSettlementAuthorizationRecordConfiguration : IEntityTypeConfiguration<DriverSettlementAuthorizationRecord>
{
    public void Configure(EntityTypeBuilder<DriverSettlementAuthorizationRecord> entity)
    {
        entity.ToTable("DriverSettlementAuthorizationRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_DriverSettlementAuthorizationRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.SettlementFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.OperatorName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.BaseName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.TripFolio).HasMaxLength(50);
        entity.Property(e => e.GrossAmount).HasPrecision(18, 4);
        entity.Property(e => e.DeductionsAmount).HasPrecision(18, 4);
        entity.Property(e => e.NetAmount).HasPrecision(18, 4);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.FiscalUuid).HasMaxLength(100);
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);

        entity.HasIndex(e => new { e.CompanyId, e.Status, e.IsDeleted })
            .HasDatabaseName("IX_DriverSettlementAuthorizationRecords_Company_Status");
    }
}

internal sealed class PrePayrollAuthorizationRecordConfiguration : IEntityTypeConfiguration<PrePayrollAuthorizationRecord>
{
    public void Configure(EntityTypeBuilder<PrePayrollAuthorizationRecord> entity)
    {
        entity.ToTable("PrePayrollAuthorizationRecords", "Payroll");
        entity.HasKey(e => e.Id).HasName("PK_PrePayrollAuthorizationRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.EmployeeNumber).HasMaxLength(30).IsRequired();
        entity.Property(e => e.EmployeeName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.CategoryName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.GrossSalary).HasPrecision(18, 4);
        entity.Property(e => e.TotalPerceptions).HasPrecision(18, 4);
        entity.Property(e => e.TotalDeductions).HasPrecision(18, 4);
        entity.Property(e => e.NetSalary).HasPrecision(18, 4);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);

        entity.HasIndex(e => new { e.CompanyId, e.Status, e.IsDeleted })
            .HasDatabaseName("IX_PrePayrollAuthorizationRecords_Company_Status");
    }
}
