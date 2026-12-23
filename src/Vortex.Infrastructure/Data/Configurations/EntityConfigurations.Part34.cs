using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class TripTrackingGpsPositionConfiguration : IEntityTypeConfiguration<TripTrackingGpsPosition>
{
    public void Configure(EntityTypeBuilder<TripTrackingGpsPosition> entity)
    {
        entity.ToTable("TripTrackingGpsPositions", "Tracking");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.GeofenceName).HasMaxLength(100);
        entity.Property(e => e.AddressReverseGeocoded).HasMaxLength(250);
        entity.Property(e => e.Latitude).HasColumnType("decimal(11,8)");
        entity.Property(e => e.Longitude).HasColumnType("decimal(11,8)");
        entity.Property(e => e.SpeedKph).HasColumnType("decimal(8,2)");
        entity.Property(e => e.HeadingDegrees).HasColumnType("decimal(6,2)");
        entity.Property(e => e.OdometerKm).HasColumnType("decimal(18,2)");
        entity.Property(e => e.FuelLevelPercentage).HasColumnType("decimal(5,2)");
        entity.Property(e => e.BatteryVoltage).HasColumnType("decimal(6,2)");
    }
}

internal sealed class PodTripMasterConfiguration : IEntityTypeConfiguration<PodTripMaster>
{
    public void Configure(EntityTypeBuilder<PodTripMaster> entity)
    {
        entity.ToTable("PodTripMasters", "Documents");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.AssignmentOrderFolio).HasMaxLength(40);
        entity.Property(e => e.TripTrackingFolio).HasMaxLength(40);
        entity.Property(e => e.CustomerCode).HasMaxLength(40);
        entity.Property(e => e.CustomerName).HasMaxLength(150);
        entity.Property(e => e.DeliveryDestinationCity).HasMaxLength(100);
        entity.Property(e => e.DeliveryAddress).HasMaxLength(250);
        entity.Property(e => e.LiberatedByUsername).HasMaxLength(80);
        entity.Property(e => e.DualSupervisorApprover).HasMaxLength(80);
        entity.Property(e => e.RejectionReason).HasMaxLength(500);
        entity.Property(e => e.DigitalSealSha256).HasMaxLength(128);

        entity.HasMany(e => e.Files)
        .WithOne(f => f.PodTripMaster)
        .HasForeignKey(f => f.PodTripMasterId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasMany(e => e.Discrepancies)
        .WithOne(d => d.PodTripMaster)
        .HasForeignKey(d => d.PodTripMasterId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class PodDocumentFileConfiguration : IEntityTypeConfiguration<PodDocumentFile>
{
    public void Configure(EntityTypeBuilder<PodDocumentFile> entity)
    {
        entity.ToTable("PodDocumentFiles", "Documents");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.DocumentTypeName).HasMaxLength(80);
        entity.Property(e => e.FileName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.FileExtension).HasMaxLength(10);
        entity.Property(e => e.FileStorageUri).HasMaxLength(500).IsRequired();
        entity.Property(e => e.FileHashSha256).HasMaxLength(128);
        entity.Property(e => e.RecipientFullName).HasMaxLength(150);
        entity.Property(e => e.RecipientIdNumber).HasMaxLength(50);
        entity.Property(e => e.AuditNotes).HasMaxLength(500);
        entity.Property(e => e.AuditedByUsername).HasMaxLength(80);
    }
}

internal sealed class PodDeliveryDiscrepancyConfiguration : IEntityTypeConfiguration<PodDeliveryDiscrepancy>
{
    public void Configure(EntityTypeBuilder<PodDeliveryDiscrepancy> entity)
    {
        entity.ToTable("PodDeliveryDiscrepancies", "Documents");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ProductSku).HasMaxLength(50);
        entity.Property(e => e.ProductDescription).HasMaxLength(200);
        entity.Property(e => e.UnitOfMeasure).HasMaxLength(20);
        entity.Property(e => e.DiscrepancyNotes).HasMaxLength(500);
        entity.Property(e => e.ResolutionNotes).HasMaxLength(500);
        entity.Property(e => e.ResolvedByUsername).HasMaxLength(80);

        entity.Property(e => e.ExpectedQuantity).HasColumnType("decimal(18,2)");
        entity.Property(e => e.DeliveredQuantity).HasColumnType("decimal(18,2)");
        entity.Property(e => e.ShortageQuantity).HasColumnType("decimal(18,2)");
        entity.Property(e => e.EstimatedLossAmount).HasColumnType("decimal(18,2)");
    }
}

internal sealed class AccountsReceivableInvoiceConfiguration : IEntityTypeConfiguration<AccountsReceivableInvoice>
{
    public void Configure(EntityTypeBuilder<AccountsReceivableInvoice> entity)
    {
        entity.ToTable("AccountsReceivableInvoices", "Billing");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.InvoiceFolio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.FiscalUuid).HasMaxLength(50);
        entity.Property(e => e.CustomerCode).HasMaxLength(40);
        entity.Property(e => e.CustomerName).HasMaxLength(150);
        entity.Property(e => e.AssignmentOrderFolio).HasMaxLength(40);
        entity.Property(e => e.PodFolio).HasMaxLength(40);
        entity.Property(e => e.CurrencyCode).HasMaxLength(10);
        entity.Property(e => e.TotalAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.PaidAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.OutstandingBalance).HasColumnType("decimal(18,2)");

        entity.HasMany(e => e.Addendas)
        .WithOne(a => a.Invoice)
        .HasForeignKey(a => a.AccountsReceivableInvoiceId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasMany(e => e.ForecastDetails)
        .WithOne(f => f.Invoice)
        .HasForeignKey(f => f.AccountsReceivableInvoiceId)
        .OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class CashFlowCollectionForecastConfiguration : IEntityTypeConfiguration<CashFlowCollectionForecast>
{
    public void Configure(EntityTypeBuilder<CashFlowCollectionForecast> entity)
    {
        entity.ToTable("CashFlowCollectionForecasts", "Billing");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ForecastFolio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.PeriodDescription).HasMaxLength(150);
        entity.Property(e => e.ClosedByUsername).HasMaxLength(80);
        entity.Property(e => e.DigitalSealSha256).HasMaxLength(128);
        entity.Property(e => e.TotalProjectedAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.TotalCollectedAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.VarianceAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.ComplianceRatePercentage).HasColumnType("decimal(18,2)");

        entity.HasMany(e => e.Details)
        .WithOne(d => d.Forecast)
        .HasForeignKey(d => d.CashFlowCollectionForecastId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class CashFlowForecastDetailConfiguration : IEntityTypeConfiguration<CashFlowForecastDetail>
{
    public void Configure(EntityTypeBuilder<CashFlowForecastDetail> entity)
    {
        entity.ToTable("CashFlowForecastDetails", "Billing");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.InvoiceFolio).HasMaxLength(40);
        entity.Property(e => e.CustomerName).HasMaxLength(150);
        entity.Property(e => e.BankReferenceTrackingKey).HasMaxLength(80);
        entity.Property(e => e.ReconciledByUsername).HasMaxLength(80);
        entity.Property(e => e.ProjectedAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.ActualCollectedAmount).HasColumnType("decimal(18,2)");
    }
}

internal sealed class RetailInvoiceAddendaConfiguration : IEntityTypeConfiguration<RetailInvoiceAddenda>
{
    public void Configure(EntityTypeBuilder<RetailInvoiceAddenda> entity)
    {
        entity.ToTable("RetailInvoiceAddendas", "Billing");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.InvoiceFolio).HasMaxLength(40);
        entity.Property(e => e.CustomerCode).HasMaxLength(40);
        entity.Property(e => e.CustomerName).HasMaxLength(150);
        entity.Property(e => e.PurchaseOrderNumber).HasMaxLength(80);
        entity.Property(e => e.VendorGlnNumber).HasMaxLength(50);
        entity.Property(e => e.DeliveryStoreOrCedisCode).HasMaxLength(50);
        entity.Property(e => e.DockAppointmentNumber).HasMaxLength(50);

        entity.HasMany(e => e.Fields)
        .WithOne(f => f.Addenda)
        .HasForeignKey(f => f.RetailInvoiceAddendaId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class RetailInvoiceAddendaFieldConfiguration : IEntityTypeConfiguration<RetailInvoiceAddendaField>
{
    public void Configure(EntityTypeBuilder<RetailInvoiceAddendaField> entity)
    {
        entity.ToTable("RetailInvoiceAddendaFields", "Billing");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.FieldKey).HasMaxLength(80).IsRequired();
        entity.Property(e => e.FieldValue).HasMaxLength(500);
        entity.Property(e => e.DataType).HasMaxLength(30);
        entity.Property(e => e.FieldDescription).HasMaxLength(200);
    }
}

internal sealed class BillingFrequencyRuleConfiguration : IEntityTypeConfiguration<BillingFrequencyRule>
{
    public void Configure(EntityTypeBuilder<BillingFrequencyRule> entity)
    {
        entity.ToTable("BillingFrequencyRules", "Billing");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CustomerCode).HasMaxLength(40);
        entity.Property(e => e.CustomerName).HasMaxLength(150);
        entity.Property(e => e.MaxConsolidatedAmountPerInvoice).HasColumnType("decimal(18,2)");
    }
}

internal sealed class VendorTaxInvoiceConfiguration : IEntityTypeConfiguration<VendorTaxInvoice>
{
    public void Configure(EntityTypeBuilder<VendorTaxInvoice> entity)
    {
        entity.ToTable("VendorTaxInvoices", "Purchasing");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.InternalFolio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.Series).HasMaxLength(20);
        entity.Property(e => e.InvoiceFolio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.FiscalUuid).HasMaxLength(50).IsRequired();
        entity.Property(e => e.VendorRfc).HasMaxLength(15).IsRequired();
        entity.Property(e => e.VendorLegalName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.VendorTaxRegime).HasMaxLength(10);
        entity.Property(e => e.VendorPostalCode).HasMaxLength(10);
        entity.Property(e => e.ReceiverRfc).HasMaxLength(15);
        entity.Property(e => e.ReceiverLegalName).HasMaxLength(200);
        entity.Property(e => e.CfdiUse).HasMaxLength(10);
        entity.Property(e => e.CurrencyCode).HasMaxLength(5);
        entity.Property(e => e.PaymentFormCode).HasMaxLength(5);
        entity.Property(e => e.PurchaseOrderFolio).HasMaxLength(50);
        entity.Property(e => e.AccountingJournalEntryFolio).HasMaxLength(50);
        entity.Property(e => e.DigitalSealSha256).HasMaxLength(64);

        entity.Property(e => e.SubtotalAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.DiscountAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.IvaAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.IvaWithholdingAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.IsrWithholdingAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.OtherTaxesAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.TotalAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.OutstandingBalance).HasColumnType("decimal(18,2)");
        entity.Property(e => e.PaidAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.ExchangeRate).HasColumnType("decimal(18,4)");

        entity.HasMany(e => e.Items)
        .WithOne(i => i.VendorTaxInvoice)
        .HasForeignKey(i => i.VendorTaxInvoiceId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasMany(e => e.Addendas)
        .WithOne(a => a.VendorTaxInvoice)
        .HasForeignKey(a => a.VendorTaxInvoiceId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasMany(e => e.CarrierComplements)
        .WithOne(c => c.VendorTaxInvoice)
        .HasForeignKey(c => c.VendorTaxInvoiceId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasMany(e => e.CancellationLogs)
        .WithOne(l => l.VendorTaxInvoice)
        .HasForeignKey(l => l.VendorTaxInvoiceId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class VendorBillPurchaseItemConfiguration : IEntityTypeConfiguration<VendorBillPurchaseItem>
{
    public void Configure(EntityTypeBuilder<VendorBillPurchaseItem> entity)
    {
        entity.ToTable("VendorBillPurchaseItems", "Purchasing");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ProductServiceSatCode).HasMaxLength(20);
        entity.Property(e => e.UnitOfMeasureSatCode).HasMaxLength(10);
        entity.Property(e => e.InternalSku).HasMaxLength(50);
        entity.Property(e => e.Description).HasMaxLength(300).IsRequired();

        entity.Property(e => e.Quantity).HasColumnType("decimal(18,4)");
        entity.Property(e => e.UnitPrice).HasColumnType("decimal(18,4)");
        entity.Property(e => e.Subtotal).HasColumnType("decimal(18,2)");
        entity.Property(e => e.Discount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.IvaRatePercentage).HasColumnType("decimal(5,2)");
        entity.Property(e => e.IvaAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.Total).HasColumnType("decimal(18,2)");
    }
}
