using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class FactoringContractLegacyExtensionConfiguration : IEntityTypeConfiguration<FactoringContractLegacyExtension>
{
    public void Configure(EntityTypeBuilder<FactoringContractLegacyExtension> entity)
    {
        entity.ToTable("FactoringContractLegacyExtensions", "FinancialFactoring");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.FactoristaName).HasMaxLength(200);
        entity.Property(e => e.FactoristaRfc).HasMaxLength(20);
        entity.Property(e => e.ThirdPartyTaxRfc).HasMaxLength(20);
        entity.HasIndex(e => new { e.CompanyId, e.FinancialFactoringContractId });
    }
}

internal sealed class FreightInvoiceLegacyExtensionConfiguration : IEntityTypeConfiguration<FreightInvoiceLegacyExtension>
{
    public void Configure(EntityTypeBuilder<FreightInvoiceLegacyExtension> entity)
    {
        entity.ToTable("FreightInvoiceLegacyExtensions", "Billing");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.VariantCode).HasMaxLength(10).IsRequired();
        entity.Property(e => e.Exportacion).HasMaxLength(10).IsRequired();
        entity.Property(e => e.TipoCambioCce).HasPrecision(18, 6);
        entity.Property(e => e.TotalCce).HasPrecision(18, 4);
        entity.HasIndex(e => new { e.CompanyId, e.FreightInvoiceId });
    }
}

internal sealed class FreightInvoiceLocalTaxConfiguration : IEntityTypeConfiguration<FreightInvoiceLocalTax>
{
    public void Configure(EntityTypeBuilder<FreightInvoiceLocalTax> entity)
    {
        entity.ToTable("FreightInvoiceLocalTaxes", "Billing");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TaxName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.TaxType).HasMaxLength(20).IsRequired();
        entity.Property(e => e.RatePercentage).HasPrecision(9, 4);
        entity.Property(e => e.BaseAmount).HasPrecision(18, 4);
        entity.Property(e => e.TaxAmount).HasPrecision(18, 4);
        entity.HasIndex(e => new { e.CompanyId, e.FreightInvoiceId });
    }
}

internal sealed class FreightInvoiceCceMerchandiseConfiguration : IEntityTypeConfiguration<FreightInvoiceCceMerchandise>
{
    public void Configure(EntityTypeBuilder<FreightInvoiceCceMerchandise> entity)
    {
        entity.ToTable("FreightInvoiceCceMerchandises", "Billing");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TariffFraction).HasMaxLength(30).IsRequired();
        entity.Property(e => e.ProductDescription).HasMaxLength(300).IsRequired();
        entity.Property(e => e.CustomsUnit).HasMaxLength(20).IsRequired();
        entity.Property(e => e.CustomsQuantity).HasPrecision(18, 4);
        entity.Property(e => e.CustomsUnitPrice).HasPrecision(18, 4);
        entity.Property(e => e.UsdTotalValue).HasPrecision(18, 4);
        entity.HasIndex(e => new { e.CompanyId, e.FreightInvoiceId });
    }
}

internal sealed class VendorInvoiceLocalTaxConfiguration : IEntityTypeConfiguration<VendorInvoiceLocalTax>
{
    public void Configure(EntityTypeBuilder<VendorInvoiceLocalTax> entity)
    {
        entity.ToTable("VendorInvoiceLocalTaxes", "Purchasing");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TaxName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.TaxType).HasMaxLength(20).IsRequired();
        entity.Property(e => e.RatePercentage).HasPrecision(9, 4);
        entity.Property(e => e.BaseAmount).HasPrecision(18, 4);
        entity.Property(e => e.TaxAmount).HasPrecision(18, 4);
        entity.HasIndex(e => new { e.CompanyId, e.VendorTaxInvoiceId });
    }
}
