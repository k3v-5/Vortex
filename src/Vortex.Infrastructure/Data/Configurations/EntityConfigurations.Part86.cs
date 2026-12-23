using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class AllyAgreementPaymentConfigurationConfiguration : IEntityTypeConfiguration<AllyAgreementPaymentConfiguration>
{
    public void Configure(EntityTypeBuilder<AllyAgreementPaymentConfiguration> entity)
    {
        entity.ToTable("AllyAgreementPaymentConfigurations", "Commercial");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.AgreementId, e.AllyId });
        entity.Property(e => e.AgreementName).HasMaxLength(200);
        entity.Property(e => e.AllyName).HasMaxLength(200);
        entity.Property(e => e.Status).HasMaxLength(30);
        entity.Property(e => e.PaymentAmount).HasPrecision(18, 2);
        entity.Property(e => e.DieselLiters).HasPrecision(18, 2);
        entity.Property(e => e.TollsAmount).HasPrecision(18, 2);
        entity.Property(e => e.PickupsAmount).HasPrecision(18, 2);
        entity.Property(e => e.PricePerPickup).HasPrecision(18, 2);
    }
}

internal sealed class CustomerDefaultInvoiceConfigurationConfiguration : IEntityTypeConfiguration<CustomerDefaultInvoiceConfiguration>
{
    public void Configure(EntityTypeBuilder<CustomerDefaultInvoiceConfiguration> entity)
    {
        entity.ToTable("CustomerDefaultInvoiceConfigurations", "Billing");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.CustomerId });
        entity.Property(e => e.CustomerName).HasMaxLength(250);
        entity.Property(e => e.PaymentMethodCode).HasMaxLength(20);
        entity.Property(e => e.PaymentFormCode).HasMaxLength(20);
        entity.Property(e => e.CfdiUseCode).HasMaxLength(20);
        entity.Property(e => e.CurrencyCode).HasMaxLength(15);
        entity.Property(e => e.TaxObjectCode).HasMaxLength(20);
        entity.Property(e => e.PaymentTerms).HasMaxLength(300);
        entity.Property(e => e.Status).HasMaxLength(30);
    }
}

internal sealed class InvoiceDynamicConceptConfigConfiguration : IEntityTypeConfiguration<InvoiceDynamicConceptConfig>
{
    public void Configure(EntityTypeBuilder<InvoiceDynamicConceptConfig> entity)
    {
        entity.ToTable("InvoiceDynamicConceptConfigs", "Billing");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.CustomerInvoiceConfigId, e.BillingConceptId });
        entity.Property(e => e.Description).HasMaxLength(500);
        entity.Property(e => e.Status).HasMaxLength(30);
    }
}

internal sealed class InvoiceDynamicObservationConfigConfiguration : IEntityTypeConfiguration<InvoiceDynamicObservationConfig>
{
    public void Configure(EntityTypeBuilder<InvoiceDynamicObservationConfig> entity)
    {
        entity.ToTable("InvoiceDynamicObservationConfigs", "Billing");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.CustomerInvoiceConfigId });
        entity.Property(e => e.Status).HasMaxLength(30);
    }
}

internal sealed class QuotationPdfTemplateConfigurationConfiguration : IEntityTypeConfiguration<QuotationPdfTemplateConfiguration>
{
    public void Configure(EntityTypeBuilder<QuotationPdfTemplateConfiguration> entity)
    {
        entity.ToTable("QuotationPdfTemplateConfigurations", "CommercialPricing");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => e.CompanyId);
        entity.Property(e => e.Status).HasMaxLength(30);
    }
}

internal sealed class QuotationPdfTrailerCostConfigConfiguration : IEntityTypeConfiguration<QuotationPdfTrailerCostConfig>
{
    public void Configure(EntityTypeBuilder<QuotationPdfTrailerCostConfig> entity)
    {
        entity.ToTable("QuotationPdfTrailerCostConfigs", "CommercialPricing");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => e.CompanyId);
        entity.Property(e => e.ApplicableAccessorials).HasMaxLength(300);
        entity.Property(e => e.Description).HasMaxLength(500);
        entity.Property(e => e.ThreePointFiveTonRate).HasPrecision(18, 2);
        entity.Property(e => e.RabonRate).HasPrecision(18, 2);
        entity.Property(e => e.Platform53Rate).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(30);
    }
}
