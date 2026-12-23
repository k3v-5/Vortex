using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class ProcurementPurchaseOrderConfiguration : IEntityTypeConfiguration<ProcurementPurchaseOrder>
{
    public void Configure(EntityTypeBuilder<ProcurementPurchaseOrder> entity)
    {
        entity.ToTable("ProcurementPurchaseOrders", "Procurement");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.OrderFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.RequisitionFolio).HasMaxLength(50);
        entity.Property(e => e.VendorName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.VendorRfc).HasMaxLength(20);
        entity.Property(e => e.DestinationType).HasMaxLength(30).HasDefaultValue("ALMACEN");
        entity.Property(e => e.DestinationName).HasMaxLength(150);
        entity.Property(e => e.Subtotal).HasPrecision(18, 2);
        entity.Property(e => e.TaxAmount).HasPrecision(18, 2);
        entity.Property(e => e.RetentionAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalAmount).HasPrecision(18, 2);
        entity.Property(e => e.Currency).HasMaxLength(10).HasDefaultValue("MXN");
        entity.Property(e => e.PaymentTerms).HasMaxLength(50).HasDefaultValue("CREDITO_30_DIAS");
        entity.Property(e => e.ApprovalStatus).HasMaxLength(30).HasDefaultValue("PENDING");
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.HasMany(e => e.Items).WithOne().HasForeignKey(e => e.PurchaseOrderId).OnDelete(DeleteBehavior.Cascade);
        entity.HasMany(e => e.ApprovalSteps).WithOne().HasForeignKey(e => e.PurchaseOrderId).OnDelete(DeleteBehavior.Cascade);
        entity.HasIndex(e => new { e.CompanyId, e.OrderFolio });
    }
}

internal sealed class ProcurementPurchaseOrderItemConfiguration : IEntityTypeConfiguration<ProcurementPurchaseOrderItem>
{
    public void Configure(EntityTypeBuilder<ProcurementPurchaseOrderItem> entity)
    {
        entity.ToTable("ProcurementPurchaseOrderItems", "Procurement");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.PartNumber).HasMaxLength(60).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(200).IsRequired();
        entity.Property(e => e.WarehouseName).HasMaxLength(100);
        entity.Property(e => e.Quantity).HasPrecision(18, 4);
        entity.Property(e => e.UnitOfMeasure).HasMaxLength(20).HasDefaultValue("PZA");
        entity.Property(e => e.UnitPrice).HasPrecision(18, 4);
        entity.Property(e => e.VatRate).HasPrecision(8, 4).HasDefaultValue(0.16m);
        entity.Property(e => e.VatAmount).HasPrecision(18, 2);
        entity.Property(e => e.RetentionRate).HasPrecision(8, 4);
        entity.Property(e => e.RetentionAmount).HasPrecision(18, 2);
        entity.Property(e => e.Subtotal).HasPrecision(18, 2);
        entity.Property(e => e.LineTotal).HasPrecision(18, 2);
        entity.Property(e => e.DeliveredQuantity).HasPrecision(18, 4);
        entity.Property(e => e.PendingQuantity).HasPrecision(18, 4);
        entity.Property(e => e.ItemStatus).HasMaxLength(30).HasDefaultValue("PENDING");
        entity.HasIndex(e => new { e.PurchaseOrderId, e.PartNumber });
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class ProcurementApprovalStepConfiguration : IEntityTypeConfiguration<ProcurementApprovalStep>
{
    public void Configure(EntityTypeBuilder<ProcurementApprovalStep> entity)
    {
        entity.ToTable("ProcurementApprovalSteps", "Procurement");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ApproverRole).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ApproverUserName).HasMaxLength(100);
        entity.Property(e => e.Decision).HasMaxLength(30).HasDefaultValue("PENDING");
        entity.Property(e => e.Comments).HasMaxLength(500);
        entity.Property(e => e.MaxAuthorizedAmount).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.PurchaseOrderId, e.StepOrder });
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class ProcurementVendorInvoiceConfiguration : IEntityTypeConfiguration<ProcurementVendorInvoice>
{
    public void Configure(EntityTypeBuilder<ProcurementVendorInvoice> entity)
    {
        entity.ToTable("ProcurementVendorInvoices", "Procurement");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.PurchaseOrderFolio).HasMaxLength(50);
        entity.Property(e => e.VendorName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.VendorRfc).HasMaxLength(20);
        entity.Property(e => e.InvoiceSeries).HasMaxLength(20).HasDefaultValue("FAC");
        entity.Property(e => e.InvoiceFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.FiscalUuid).HasMaxLength(40);
        entity.Property(e => e.Subtotal).HasPrecision(18, 2);
        entity.Property(e => e.TaxAmount).HasPrecision(18, 2);
        entity.Property(e => e.RetentionAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalAmount).HasPrecision(18, 2);
        entity.Property(e => e.Currency).HasMaxLength(10).HasDefaultValue("MXN");
        entity.Property(e => e.Status).HasMaxLength(30).HasDefaultValue("REGISTERED");
        entity.Property(e => e.PdfUrl).HasMaxLength(300);
        entity.Property(e => e.XmlUrl).HasMaxLength(300);
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.HasIndex(e => new { e.CompanyId, e.FiscalUuid });
    }
}

internal sealed class ProcurementPurchasePaymentConfiguration : IEntityTypeConfiguration<ProcurementPurchasePayment>
{
    public void Configure(EntityTypeBuilder<ProcurementPurchasePayment> entity)
    {
        entity.ToTable("ProcurementPurchasePayments", "Procurement");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.InvoiceFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.PaymentAmount).HasPrecision(18, 2);
        entity.Property(e => e.PaymentMethod).HasMaxLength(50).HasDefaultValue("TRANSFERENCIA_SPEI");
        entity.Property(e => e.BankAccountName).HasMaxLength(100);
        entity.Property(e => e.BankReference).HasMaxLength(50);
        entity.Property(e => e.Status).HasMaxLength(30).HasDefaultValue("SCHEDULED");
        entity.Property(e => e.ConfirmedBy).HasMaxLength(100);
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.HasIndex(e => new { e.CompanyId, e.InvoiceId });
    }
}

internal sealed class ProcurementVendorPriceListConfiguration : IEntityTypeConfiguration<ProcurementVendorPriceList>
{
    public void Configure(EntityTypeBuilder<ProcurementVendorPriceList> entity)
    {
        entity.ToTable("ProcurementVendorPriceLists", "Procurement");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.VendorName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.ListCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).HasDefaultValue("ACTIVE");
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.HasMany(e => e.Items).WithOne().HasForeignKey(e => e.PriceListId).OnDelete(DeleteBehavior.Cascade);
        entity.HasIndex(e => new { e.CompanyId, e.VendorId, e.ListCode });
    }
}

internal sealed class ProcurementVendorPriceListItemConfiguration : IEntityTypeConfiguration<ProcurementVendorPriceListItem>
{
    public void Configure(EntityTypeBuilder<ProcurementVendorPriceListItem> entity)
    {
        entity.ToTable("ProcurementVendorPriceListItems", "Procurement");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.PartNumber).HasMaxLength(60).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(200).IsRequired();
        entity.Property(e => e.UnitPrice).HasPrecision(18, 4);
        entity.Property(e => e.Currency).HasMaxLength(10).HasDefaultValue("MXN");
        entity.Property(e => e.MinimumOrderQuantity).HasPrecision(18, 4).HasDefaultValue(1.0m);
        entity.HasIndex(e => new { e.PriceListId, e.PartNumber });
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class ProcurementWarrantyProviderConfiguration : IEntityTypeConfiguration<ProcurementWarrantyProvider>
{
    public void Configure(EntityTypeBuilder<ProcurementWarrantyProvider> entity)
    {
        entity.ToTable("ProcurementWarrantyProviders", "Procurement");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.VendorName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.WarrantyPolicyFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CoverageType).HasMaxLength(50).HasDefaultValue("REFACCIONES");
        entity.Property(e => e.MaxCoverageAmount).HasPrecision(18, 2);
        entity.Property(e => e.ContactPhone).HasMaxLength(50);
        entity.Property(e => e.ContactEmail).HasMaxLength(100);
        entity.Property(e => e.Status).HasMaxLength(30).HasDefaultValue("ACTIVE");
        entity.HasIndex(e => new { e.CompanyId, e.VendorId, e.WarrantyPolicyFolio });
    }
}

internal sealed class AccountingAccountConfiguration : IEntityTypeConfiguration<AccountingAccount>
{
    public void Configure(EntityTypeBuilder<AccountingAccount> entity)
    {
        entity.ToTable("AccountingAccounts", "Accounting");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AccountNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AccountName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.AccountType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AccountSubtype).HasMaxLength(50);
        entity.Property(e => e.Nature).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(20).HasDefaultValue("ACTIVA");
        entity.Property(e => e.SatGroupingCode).HasMaxLength(20);
        entity.Property(e => e.Currency).HasMaxLength(10).HasDefaultValue("MXN");
        entity.Property(e => e.CurrentBalance).HasPrecision(18, 2);
        entity.HasMany(e => e.SubAccounts).WithOne(e => e.ParentAccount).HasForeignKey(e => e.ParentAccountId).OnDelete(DeleteBehavior.Restrict);
        entity.HasIndex(e => new { e.CompanyId, e.AccountNumber }).IsUnique();
    }
}

internal sealed class SatGroupingCodeEntityConfiguration : IEntityTypeConfiguration<SatGroupingCodeEntity>
{
    public void Configure(EntityTypeBuilder<SatGroupingCodeEntity> entity)
    {
        entity.ToTable("SatGroupingCodes", "Accounting");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Code).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Name).HasMaxLength(200).IsRequired();
        entity.Property(e => e.AccountType).HasMaxLength(50);
        entity.Property(e => e.AccountSubtype).HasMaxLength(50);
        entity.Property(e => e.Status).HasMaxLength(20).HasDefaultValue("ACTIVO");
        entity.HasIndex(e => e.Code).IsUnique();
    }
}

internal sealed class AccountingPeriodConfiguration : IEntityTypeConfiguration<AccountingPeriod>
{
    public void Configure(EntityTypeBuilder<AccountingPeriod> entity)
    {
        entity.ToTable("AccountingPeriods", "Accounting");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Status).HasMaxLength(20).HasDefaultValue("ABIERTO");
        entity.Property(e => e.ClosedBy).HasMaxLength(50);
        entity.Property(e => e.ReopenedBy).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.FiscalYear, e.PeriodNumber }).IsUnique();
    }
}

internal sealed class JournalVoucherConfiguration : IEntityTypeConfiguration<JournalVoucher>
{
    public void Configure(EntityTypeBuilder<JournalVoucher> entity)
    {
        entity.ToTable("JournalVouchers", "Accounting");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.VoucherType).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Series).HasMaxLength(10).HasDefaultValue("PLZ");
        entity.Property(e => e.Concept).HasMaxLength(500).IsRequired();
        entity.Property(e => e.TotalDebits).HasPrecision(18, 2);
        entity.Property(e => e.TotalCredits).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(30).HasDefaultValue("BORRADOR");
        entity.Property(e => e.Beneficiary).HasMaxLength(200);
        entity.Property(e => e.BeneficiaryType).HasMaxLength(50);
        entity.Property(e => e.SourceModule).HasMaxLength(50).HasDefaultValue("MANUAL");
        entity.Property(e => e.CancelReason).HasMaxLength(300);
        entity.HasMany(e => e.Items).WithOne(e => e.JournalVoucher).HasForeignKey(e => e.JournalVoucherId).OnDelete(DeleteBehavior.Cascade);
        entity.HasIndex(e => new { e.CompanyId, e.FiscalYear, e.PeriodNumber, e.Folio });
    }
}

internal sealed class JournalVoucherItemConfiguration : IEntityTypeConfiguration<JournalVoucherItem>
{
    public void Configure(EntityTypeBuilder<JournalVoucherItem> entity)
    {
        entity.ToTable("JournalVoucherItems", "Accounting");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AccountNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AccountName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.MovementType).HasMaxLength(10).IsRequired();
        entity.Property(e => e.DebitAmount).HasPrecision(18, 2);
        entity.Property(e => e.CreditAmount).HasPrecision(18, 2);
        entity.Property(e => e.Concept).HasMaxLength(500).IsRequired();
        entity.Property(e => e.Reference).HasMaxLength(100);
        entity.Property(e => e.FiscalUuid).HasMaxLength(36);
        entity.Property(e => e.CostCenter).HasMaxLength(50);
        entity.HasIndex(e => new { e.JournalVoucherId, e.LineNumber });
    }
}

internal sealed class ElectronicAccountingXmlBatchConfiguration : IEntityTypeConfiguration<ElectronicAccountingXmlBatch>
{
    public void Configure(EntityTypeBuilder<ElectronicAccountingXmlBatch> entity)
    {
        entity.ToTable("ElectronicAccountingXmlBatches", "Accounting");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.XmlType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Rfc).HasMaxLength(13).IsRequired();
        entity.Property(e => e.Version).HasMaxLength(10).HasDefaultValue("1.3");
        entity.Property(e => e.TotalDebits).HasPrecision(18, 2);
        entity.Property(e => e.TotalCredits).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(30).HasDefaultValue("GENERADO");
        entity.HasIndex(e => new { e.CompanyId, e.FiscalYear, e.PeriodNumber, e.XmlType });
    }
}
