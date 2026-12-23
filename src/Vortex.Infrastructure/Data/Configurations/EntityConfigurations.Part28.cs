using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class DriverSettlementBankBatchConfiguration : IEntityTypeConfiguration<DriverSettlementBankBatch>
{
    public void Configure(EntityTypeBuilder<DriverSettlementBankBatch> entity)
    {
        entity.ToTable("DriverSettlementBankBatches", "DriverSettlementPayroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.BatchFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SourceAccount).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TotalAmountDisbursed).HasPrecision(18, 2);
        entity.Property(e => e.LayoutFileName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.BatchFolio }).IsUnique();
    }
}

internal sealed class CommercialPricingQuotationConfiguration : IEntityTypeConfiguration<CommercialPricingQuotation>
{
    public void Configure(EntityTypeBuilder<CommercialPricingQuotation> entity)
    {
        entity.ToTable("CommercialPricingQuotations", "CommercialPricing");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.QuotationFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CustomerCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CustomerName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.OriginLocationName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.DestinationLocationName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Currency).HasMaxLength(10).IsRequired();

        entity.Property(e => e.DistanceKm).HasPrecision(18, 2);
        entity.Property(e => e.WeightTons).HasPrecision(18, 2);
        entity.Property(e => e.BaseFreightPrice).HasPrecision(18, 2);
        entity.Property(e => e.FuelSurchargeAmount).HasPrecision(18, 2);
        entity.Property(e => e.TollEstimateAmount).HasPrecision(18, 2);
        entity.Property(e => e.ManeuversAmount).HasPrecision(18, 2);
        entity.Property(e => e.AdditionalServicesAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalFreightOffered).HasPrecision(18, 2);
        entity.Property(e => e.EstimatedTotalCost).HasPrecision(18, 2);
        entity.Property(e => e.TargetMarginPercent).HasPrecision(18, 2);
        entity.Property(e => e.QuotedMarginPercent).HasPrecision(18, 2);
        entity.Property(e => e.ExchangeRate).HasPrecision(18, 4);

        entity.HasIndex(e => new { e.CompanyId, e.QuotationFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.CustomerCode });
    }
}

internal sealed class QuotationRouteStretchItemConfiguration : IEntityTypeConfiguration<QuotationRouteStretchItem>
{
    public void Configure(EntityTypeBuilder<QuotationRouteStretchItem> entity)
    {
        entity.ToTable("QuotationRouteStretchItems", "CommercialPricing");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.OriginCity).HasMaxLength(100).IsRequired();
        entity.Property(e => e.DestinationCity).HasMaxLength(100).IsRequired();
        entity.Property(e => e.StretchDistanceKm).HasPrecision(18, 2);
        entity.Property(e => e.TollEstimatedCost).HasPrecision(18, 2);
        entity.Property(e => e.FuelEstimatedCost).HasPrecision(18, 2);
        entity.Property(e => e.DriverEstimatedCost).HasPrecision(18, 2);
        entity.Property(e => e.StretchPrice).HasPrecision(18, 2);

        entity.HasIndex(e => e.CommercialPricingQuotationId);
    }
}

internal sealed class PricingRatePerKilometerConfigConfiguration : IEntityTypeConfiguration<PricingRatePerKilometerConfig>
{
    public void Configure(EntityTypeBuilder<PricingRatePerKilometerConfig> entity)
    {
        entity.ToTable("PricingRatePerKilometerConfigs", "CommercialPricing");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.RateMatrixCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.MinDistanceKm).HasPrecision(18, 2);
        entity.Property(e => e.MaxDistanceKm).HasPrecision(18, 2);
        entity.Property(e => e.BaseRatePerKm).HasPrecision(18, 2);
        entity.Property(e => e.LoadedRatePerKm).HasPrecision(18, 2);
        entity.Property(e => e.EmptyRatePerKm).HasPrecision(18, 2);
        entity.Property(e => e.MinChargeFlatRate).HasPrecision(18, 2);
        entity.Property(e => e.FuelIndexBasePrice).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.RateMatrixCode }).IsUnique();
    }
}

internal sealed class CommercialManeuverRateConfiguration : IEntityTypeConfiguration<CommercialManeuverRate>
{
    public void Configure(EntityTypeBuilder<CommercialManeuverRate> entity)
    {
        entity.ToTable("CommercialManeuverRates", "CommercialPricing");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ConceptCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ConceptName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.DefaultChargeAmount).HasPrecision(18, 2);
        entity.Property(e => e.UnitOfMeasurement).HasMaxLength(50);

        entity.HasIndex(e => new { e.CompanyId, e.ConceptCode }).IsUnique();
    }
}

internal sealed class CommercialQuotationTemplateClauseConfiguration : IEntityTypeConfiguration<CommercialQuotationTemplateClause>
{
    public void Configure(EntityTypeBuilder<CommercialQuotationTemplateClause> entity)
    {
        entity.ToTable("CommercialQuotationTemplateClauses", "CommercialPricing");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ClauseCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Title).HasMaxLength(200).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.ClauseCode }).IsUnique();
    }
}

internal sealed class FreightInvoiceConfiguration : IEntityTypeConfiguration<FreightInvoice>
{
    public void Configure(EntityTypeBuilder<FreightInvoice> entity)
    {
        entity.ToTable("FreightInvoices", "Billing");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Serie).HasMaxLength(10).IsRequired();
        entity.Property(e => e.CustomerName).HasMaxLength(250).IsRequired();
        entity.Property(e => e.CustomerRfc).HasMaxLength(13).IsRequired();
        entity.Property(e => e.CustomerTaxRegime).HasMaxLength(10);
        entity.Property(e => e.CustomerZipCode).HasMaxLength(10);
        entity.Property(e => e.CfdiUse).HasMaxLength(10);
        entity.Property(e => e.PaymentMethod).HasMaxLength(10);
        entity.Property(e => e.PaymentForm).HasMaxLength(10);
        entity.Property(e => e.Currency).HasMaxLength(10);
        entity.Property(e => e.ExchangeRate).HasPrecision(18, 4);
        entity.Property(e => e.Subtotal).HasPrecision(18, 2);
        entity.Property(e => e.VatRate).HasPrecision(18, 4);
        entity.Property(e => e.VatAmount).HasPrecision(18, 2);
        entity.Property(e => e.RetentionVatRate).HasPrecision(18, 4);
        entity.Property(e => e.RetentionVatAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalAmount).HasPrecision(18, 2);
        entity.Property(e => e.FiscalUuid).HasMaxLength(50);
        entity.Property(e => e.SubstituteUuid).HasMaxLength(50);
        entity.Property(e => e.SecurityHashSha256).HasMaxLength(100);

        entity.HasMany(e => e.Items)
        .WithOne(e => e.FreightInvoice)
        .HasForeignKey(e => e.FreightInvoiceId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasMany(e => e.AddendaPayloads)
        .WithOne(e => e.FreightInvoice)
        .HasForeignKey(e => e.FreightInvoiceId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasMany(e => e.CancellationLogs)
        .WithOne(e => e.FreightInvoice)
        .HasForeignKey(e => e.FreightInvoiceId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasIndex(e => new { e.CompanyId, e.Serie, e.Folio }).IsUnique();
        entity.HasIndex(e => e.FiscalUuid);
    }
}

internal sealed class FreightInvoiceItemConfiguration : IEntityTypeConfiguration<FreightInvoiceItem>
{
    public void Configure(EntityTypeBuilder<FreightInvoiceItem> entity)
    {
        entity.ToTable("FreightInvoiceItems", "Billing");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.SatProductCode).HasMaxLength(20).IsRequired();
        entity.Property(e => e.SatUnitCode).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(500).IsRequired();
        entity.Property(e => e.Quantity).HasPrecision(18, 4);
        entity.Property(e => e.UnitPrice).HasPrecision(18, 2);
        entity.Property(e => e.Subtotal).HasPrecision(18, 2);
        entity.Property(e => e.VatAmount).HasPrecision(18, 2);
        entity.Property(e => e.RetentionVatAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalAmount).HasPrecision(18, 2);
        entity.Property(e => e.DistanceKm).HasPrecision(18, 2);
        entity.Property(e => e.StretchOrigin).HasMaxLength(150);
        entity.Property(e => e.StretchDestination).HasMaxLength(150);

        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class CustomerAddendaDefinitionConfiguration : IEntityTypeConfiguration<CustomerAddendaDefinition>
{
    public void Configure(EntityTypeBuilder<CustomerAddendaDefinition> entity)
    {
        entity.ToTable("CustomerAddendaDefinitions", "Billing");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CustomerName).HasMaxLength(250).IsRequired();
        entity.Property(e => e.VendorCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CustomerGln).HasMaxLength(50);
        entity.Property(e => e.StoreCedisCode).HasMaxLength(50);

        entity.HasIndex(e => new { e.CompanyId, e.CustomerId, e.AddendaType }).IsUnique();
    }
}

internal sealed class FreightInvoiceAddendaPayloadConfiguration : IEntityTypeConfiguration<FreightInvoiceAddendaPayload>
{
    public void Configure(EntityTypeBuilder<FreightInvoiceAddendaPayload> entity)
    {
        entity.ToTable("FreightInvoiceAddendaPayloads", "Billing");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.PurchaseOrderNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DeliveryNoteNumber).HasMaxLength(50);
        entity.Property(e => e.CedisStoreCode).HasMaxLength(50);
        entity.Property(e => e.Status).HasMaxLength(30);

        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class FreightBillingConfigurationConfiguration : IEntityTypeConfiguration<FreightBillingConfiguration>
{
    public void Configure(EntityTypeBuilder<FreightBillingConfiguration> entity)
    {
        entity.ToTable("FreightBillingConfigurations", "Billing");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.DefaultSeries).HasMaxLength(10).IsRequired();
        entity.Property(e => e.PrimaryPacUrl).HasMaxLength(250).IsRequired();
        entity.Property(e => e.SecondaryPacUrl).HasMaxLength(250);
        entity.Property(e => e.CertificateNumber).HasMaxLength(50);

        entity.HasIndex(e => e.CompanyId).IsUnique();
    }
}

internal sealed class FreightInvoiceCancellationLogConfiguration : IEntityTypeConfiguration<FreightInvoiceCancellationLog>
{
    public void Configure(EntityTypeBuilder<FreightInvoiceCancellationLog> entity)
    {
        entity.ToTable("FreightInvoiceCancellationLogs", "Billing");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.FiscalUuid).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SubstituteUuid).HasMaxLength(50);
        entity.Property(e => e.AcuseXmlSha256).HasMaxLength(100);
        entity.Property(e => e.RequestedByUser).HasMaxLength(100);
        entity.Property(e => e.AuthorizedByUser).HasMaxLength(100);
        entity.Property(e => e.SatResponseCode).HasMaxLength(10);
        entity.Property(e => e.SatResponseMessage).HasMaxLength(250);
        entity.Property(e => e.Status).HasMaxLength(30);

        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class CreditNoteConfiguration : IEntityTypeConfiguration<CreditNote>
{
    public void Configure(EntityTypeBuilder<CreditNote> entity)
    {
        entity.ToTable("CreditNotes", "Billing");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Serie).HasMaxLength(10).IsRequired();
        entity.Property(e => e.CustomerName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.CustomerRfc).HasMaxLength(13).IsRequired();
        entity.Property(e => e.FiscalUuid).HasMaxLength(50);
        entity.Property(e => e.SecurityHashSha256).HasMaxLength(100);

        entity.HasMany(e => e.Items)
        .WithOne(e => e.CreditNote)
        .HasForeignKey(e => e.CreditNoteId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasMany(e => e.Applications)
        .WithOne(e => e.CreditNote)
        .HasForeignKey(e => e.CreditNoteId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class CreditNoteItemConfiguration : IEntityTypeConfiguration<CreditNoteItem>
{
    public void Configure(EntityTypeBuilder<CreditNoteItem> entity)
    {
        entity.ToTable("CreditNoteItems", "Billing");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Description).HasMaxLength(250).IsRequired();
        entity.Property(e => e.SatProductCode).HasMaxLength(20);
        entity.Property(e => e.SatUnitCode).HasMaxLength(10);
        entity.Property(e => e.RelatedInvoiceFolio).HasMaxLength(30);

        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class CreditNoteApplicationConfiguration : IEntityTypeConfiguration<CreditNoteApplication>
{
    public void Configure(EntityTypeBuilder<CreditNoteApplication> entity)
    {
        entity.ToTable("CreditNoteApplications", "Billing");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.InvoiceFolio).HasMaxLength(30).IsRequired();
        entity.Property(e => e.InvoiceFiscalUuid).HasMaxLength(50);
        entity.Property(e => e.SecurityTokenSha256).HasMaxLength(100);
    }
}
