using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class PaymentReceiptComplementConfiguration : IEntityTypeConfiguration<PaymentReceiptComplement>
{
    public void Configure(EntityTypeBuilder<PaymentReceiptComplement> entity)
    {
        entity.ToTable("PaymentReceiptComplements", "Billing");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Serie).HasMaxLength(10).IsRequired();
        entity.Property(e => e.CustomerName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.CustomerRfc).HasMaxLength(13).IsRequired();
        entity.Property(e => e.FiscalUuid).HasMaxLength(50);
        entity.Property(e => e.OperationReference).HasMaxLength(100);
        entity.Property(e => e.SecurityHashSha256).HasMaxLength(100);

        entity.HasMany(e => e.RelatedDocuments)
        .WithOne(e => e.PaymentReceiptComplement)
        .HasForeignKey(e => e.PaymentReceiptComplementId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class PaymentReceiptDocRelatedConfiguration : IEntityTypeConfiguration<PaymentReceiptDocRelated>
{
    public void Configure(EntityTypeBuilder<PaymentReceiptDocRelated> entity)
    {
        entity.ToTable("PaymentReceiptDocRelateds", "Billing");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.InvoiceFiscalUuid).HasMaxLength(50).IsRequired();
        entity.Property(e => e.InvoiceFolio).HasMaxLength(30).IsRequired();
        entity.Property(e => e.InvoiceSerie).HasMaxLength(10);

        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class CollectionForecastRecordConfiguration : IEntityTypeConfiguration<CollectionForecastRecord>
{
    public void Configure(EntityTypeBuilder<CollectionForecastRecord> entity)
    {
        entity.ToTable("CollectionForecastRecords", "Billing");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CustomerName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.InvoiceFolio).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CollectorNotes).HasMaxLength(300);
    }
}

internal sealed class VendorFiscalInvoiceConfiguration : IEntityTypeConfiguration<VendorFiscalInvoice>
{
    public void Configure(EntityTypeBuilder<VendorFiscalInvoice> entity)
    {
        entity.ToTable("VendorFiscalInvoices", "Purchasing");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.VendorName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.VendorRfc).HasMaxLength(13).IsRequired();
        entity.Property(e => e.FiscalUuid).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SecurityHashSha256).HasMaxLength(64).IsRequired();
    }
}

internal sealed class VendorFiscalInvoiceItemConfiguration : IEntityTypeConfiguration<VendorFiscalInvoiceItem>
{
    public void Configure(EntityTypeBuilder<VendorFiscalInvoiceItem> entity)
    {
        entity.ToTable("VendorFiscalInvoiceItems", "Purchasing");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.SatProductCode).HasMaxLength(20).IsRequired();
        entity.Property(e => e.SatUnitCode).HasMaxLength(10).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(300).IsRequired();

        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class CustomerVendorNeteoConfiguration : IEntityTypeConfiguration<CustomerVendorNeteo>
{
    public void Configure(EntityTypeBuilder<CustomerVendorNeteo> entity)
    {
        entity.ToTable("CustomerVendorNeteos", "Purchasing");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CustomerName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.VendorName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.CustomerInvoiceFolio).HasMaxLength(30).IsRequired();
        entity.Property(e => e.VendorInvoiceFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AgreementReference).HasMaxLength(100);
        entity.Property(e => e.AuditTokenSha256).HasMaxLength(64).IsRequired();
    }
}

internal sealed class VendorAdvancePaymentConfiguration : IEntityTypeConfiguration<VendorAdvancePayment>
{
    public void Configure(EntityTypeBuilder<VendorAdvancePayment> entity)
    {
        entity.ToTable("VendorAdvancePayments", "Purchasing");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.VendorName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.VendorRfc).HasMaxLength(13).IsRequired();
        entity.Property(e => e.BankName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.AccountOrClabe).HasMaxLength(30).IsRequired();
    }
}

internal sealed class AccountingJournalEntryConfiguration : IEntityTypeConfiguration<AccountingJournalEntry>
{
    public void Configure(EntityTypeBuilder<AccountingJournalEntry> entity)
    {
        entity.ToTable("AccountingJournalEntries", "Accounting");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Series).HasMaxLength(10);
        entity.Property(e => e.Concept).HasMaxLength(500).IsRequired();
        entity.Property(e => e.CryptographicHash).HasMaxLength(64).IsRequired();

            entity.Property(e => e.BeneficiaryType).HasMaxLength(30);
            entity.Property(e => e.OriginSource).HasMaxLength(100);
    }
}

internal sealed class AccountingJournalEntryItemConfiguration : IEntityTypeConfiguration<AccountingJournalEntryItem>
{
    public void Configure(EntityTypeBuilder<AccountingJournalEntryItem> entity)
    {
        entity.ToTable("AccountingJournalEntryItems", "Accounting");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AccountCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AccountName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Reference).HasMaxLength(100);
        entity.Property(e => e.LineConcept).HasMaxLength(300);

        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class AccountingJournalEntryVoucherConfiguration : IEntityTypeConfiguration<AccountingJournalEntryVoucher>
{
    public void Configure(EntityTypeBuilder<AccountingJournalEntryVoucher> entity)
    {
        entity.ToTable("AccountingJournalEntryVouchers", "Accounting");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.FiscalUuid).HasMaxLength(50).IsRequired();
        entity.Property(e => e.IssuerRfc).HasMaxLength(13).IsRequired();
        entity.Property(e => e.ReceiverRfc).HasMaxLength(13).IsRequired();

        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class GeneralLedgerAccountConfiguration : IEntityTypeConfiguration<GeneralLedgerAccount>
{
    public void Configure(EntityTypeBuilder<GeneralLedgerAccount> entity)
    {
        entity.ToTable("GeneralLedgerAccounts", "Accounting");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AccountCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AccountName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.SatGroupCode).HasMaxLength(20).IsRequired();
    }
}

internal sealed class GeneralLedgerPeriodConfiguration : IEntityTypeConfiguration<GeneralLedgerPeriod>
{
    public void Configure(EntityTypeBuilder<GeneralLedgerPeriod> entity)
    {
        entity.ToTable("GeneralLedgerPeriods", "Accounting");
        entity.HasKey(e => e.Id);
    }
}

internal sealed class DiotVendorOperationRecordConfiguration : IEntityTypeConfiguration<DiotVendorOperationRecord>
{
    public void Configure(EntityTypeBuilder<DiotVendorOperationRecord> entity)
    {
        entity.ToTable("DiotVendorOperationRecords", "Accounting");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.VendorName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.VendorRfc).HasMaxLength(13).IsRequired();
        entity.Property(e => e.FiscalUuid).HasMaxLength(50);
        entity.Property(e => e.CryptographicHash).HasMaxLength(64).IsRequired();
    }
}

internal sealed class SubcontractorCarrierConfiguration : IEntityTypeConfiguration<SubcontractorCarrier>
{
    public void Configure(EntityTypeBuilder<SubcontractorCarrier> entity)
    {
        entity.ToTable("SubcontractorCarriers", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Code).HasMaxLength(30).IsRequired();
        entity.Property(e => e.LegalName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.TradeName).HasMaxLength(200);
        entity.Property(e => e.Rfc).HasMaxLength(13).IsRequired();
        entity.Property(e => e.SecurityHashSha256).HasMaxLength(64);

        entity.HasMany(e => e.BankAccounts)
        .WithOne(b => b.Carrier)
        .HasForeignKey(b => b.SubcontractorCarrierId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasMany(e => e.TripAgreements)
        .WithOne(a => a.Carrier)
        .HasForeignKey(a => a.SubcontractorCarrierId)
        .OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class SubcontractorBankAccountConfiguration : IEntityTypeConfiguration<SubcontractorBankAccount>
{
    public void Configure(EntityTypeBuilder<SubcontractorBankAccount> entity)
    {
        entity.ToTable("SubcontractorBankAccounts", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.BankName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Clabe).HasMaxLength(18).IsRequired();
        entity.Property(e => e.AccountNumber).HasMaxLength(50);
        entity.Property(e => e.BeneficiaryName).HasMaxLength(200).IsRequired();

        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class SubcontractorVehicleAssignmentConfiguration : IEntityTypeConfiguration<SubcontractorVehicleAssignment>
{
    public void Configure(EntityTypeBuilder<SubcontractorVehicleAssignment> entity)
    {
        entity.ToTable("SubcontractorVehicleAssignments", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.UnitEconomicNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.UnitPlate).HasMaxLength(20).IsRequired();
        entity.Property(e => e.OperatorFullName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.OperatorLicenseNumber).HasMaxLength(50);

        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class SubcontractorTripAgreementConfiguration : IEntityTypeConfiguration<SubcontractorTripAgreement>
{
    public void Configure(EntityTypeBuilder<SubcontractorTripAgreement> entity)
    {
        entity.ToTable("SubcontractorTripAgreements", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.OrderFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.RouteDescription).HasMaxLength(300);
        entity.Property(e => e.FreightSubtotal).HasColumnType("decimal(18,2)");
        entity.Property(e => e.VatAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.VatRetentionAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.TotalAgreedAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.AdvancesPaidAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.ProviderInvoiceUuid).HasMaxLength(50);
        entity.Property(e => e.SecurityHashSha256).HasMaxLength(64);

        entity.HasMany(e => e.Advances)
        .WithOne(a => a.Agreement)
        .HasForeignKey(a => a.SubcontractorTripAgreementId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class SubcontractorTripAdvanceConfiguration : IEntityTypeConfiguration<SubcontractorTripAdvance>
{
    public void Configure(EntityTypeBuilder<SubcontractorTripAdvance> entity)
    {
        entity.ToTable("SubcontractorTripAdvances", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Amount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.Concept).HasMaxLength(200);
        entity.Property(e => e.DisbursementMethod).HasMaxLength(50);
        entity.Property(e => e.BankReference).HasMaxLength(100);
        entity.Property(e => e.SecurityHashSha256).HasMaxLength(64);

        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class SubcontractorLogisticsTrackingConfiguration : IEntityTypeConfiguration<SubcontractorLogisticsTracking>
{
    public void Configure(EntityTypeBuilder<SubcontractorLogisticsTracking> entity)
    {
        entity.ToTable("SubcontractorLogisticsTrackings", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CheckpointLocation).HasMaxLength(200).IsRequired();
        entity.Property(e => e.EventDescription).HasMaxLength(300).IsRequired();

        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}
