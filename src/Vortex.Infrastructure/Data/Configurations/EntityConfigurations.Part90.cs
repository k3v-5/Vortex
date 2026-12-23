using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class FreightSalesQuotationProfileConfiguration : IEntityTypeConfiguration<FreightSalesQuotationProfile>
{
    public void Configure(EntityTypeBuilder<FreightSalesQuotationProfile> entity)
    {
        entity.ToTable("FreightSalesQuotationProfiles", "Pricing");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.BusinessUnitCode).HasMaxLength(60);
        entity.Property(e => e.Alias).HasMaxLength(120);
        entity.Property(e => e.State).HasMaxLength(120);
        entity.Property(e => e.Municipality).HasMaxLength(120);
        entity.Property(e => e.OriginName).HasMaxLength(250);
        entity.Property(e => e.DestinationName).HasMaxLength(250);
        entity.Property(e => e.WithholdingTaxAmount).HasPrecision(18, 4);
        entity.Property(e => e.DiscountPercent).HasPrecision(18, 4);
        entity.Property(e => e.DiscountAmount).HasPrecision(18, 4);
        entity.Property(e => e.Notes).HasMaxLength(2000);
        entity.Property(e => e.LegendText).HasMaxLength(1000);
        entity.Property(e => e.PaymentTerms).HasMaxLength(120);
        entity.Property(e => e.ServiceType).HasMaxLength(120);
        entity.Property(e => e.SalesRep).HasMaxLength(120);
        entity.Property(e => e.TransitDays).HasMaxLength(30);
        entity.Property(e => e.AuthorizedBy).HasMaxLength(120);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasOne(e => e.FreightPricingQuote).WithOne().HasForeignKey<FreightSalesQuotationProfile>(p => p.FreightPricingQuoteId).OnDelete(DeleteBehavior.Cascade);
        entity.HasMany(e => e.Amounts).WithOne(a => a.Profile).HasForeignKey(a => a.FreightSalesQuotationProfileId).OnDelete(DeleteBehavior.Cascade);
        entity.HasMany(e => e.Routes).WithOne(r => r.Profile).HasForeignKey(r => r.FreightSalesQuotationProfileId).OnDelete(DeleteBehavior.Cascade);
        entity.HasIndex(e => new { e.CompanyId, e.FreightPricingQuoteId }).IsUnique();
    }
}

internal sealed class FreightSalesQuotationAmountConfiguration : IEntityTypeConfiguration<FreightSalesQuotationAmount>
{
    public void Configure(EntityTypeBuilder<FreightSalesQuotationAmount> entity)
    {
        entity.ToTable("FreightSalesQuotationAmounts", "Pricing");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Subtotal).HasPrecision(18, 4);
        entity.Property(e => e.VatAmount).HasPrecision(18, 4);
        entity.Property(e => e.VatPercent).HasPrecision(18, 4);
        entity.Property(e => e.WithholdingAmount).HasPrecision(18, 4);
        entity.Property(e => e.WithholdingPercent).HasPrecision(18, 4);
        entity.Property(e => e.Total).HasPrecision(18, 4);
        entity.Property(e => e.Currency).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Category).HasMaxLength(100);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.FreightPricingQuoteId, e.IsDeleted });
    }
}

internal sealed class FreightSalesQuotationRouteConfiguration : IEntityTypeConfiguration<FreightSalesQuotationRoute>
{
    public void Configure(EntityTypeBuilder<FreightSalesQuotationRoute> entity)
    {
        entity.ToTable("FreightSalesQuotationRoutes", "Pricing");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.OriginName).HasMaxLength(250);
        entity.Property(e => e.DestinationName).HasMaxLength(250);
        entity.Property(e => e.Subtotal).HasPrecision(18, 4);
        entity.Property(e => e.VatAmount).HasPrecision(18, 4);
        entity.Property(e => e.WithholdingTaxAmount).HasPrecision(18, 4);
        entity.Property(e => e.DiscountAmount).HasPrecision(18, 4);
        entity.Property(e => e.DiscountPercent).HasPrecision(18, 4);
        entity.Property(e => e.Total).HasPrecision(18, 4);
        entity.Property(e => e.Currency).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Notes).HasMaxLength(1000);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.FreightPricingQuoteId, e.IsDeleted });
    }
}

internal sealed class ProductSupplierQuotationConfiguration : IEntityTypeConfiguration<ProductSupplierQuotation>
{
    public void Configure(EntityTypeBuilder<ProductSupplierQuotation> entity)
    {
        entity.ToTable("ProductSupplierQuotations", "Procurement");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.UnitPrice).HasPrecision(18, 4);
        entity.Property(e => e.Currency).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(500);
        entity.Property(e => e.Observations).HasMaxLength(1000);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.ItemId, e.SupplierId, e.IsDeleted });
    }
}

internal sealed class VendorQuotationLegacyProfileConfiguration : IEntityTypeConfiguration<VendorQuotationLegacyProfile>
{
    public void Configure(EntityTypeBuilder<VendorQuotationLegacyProfile> entity)
    {
        entity.ToTable("VendorQuotationLegacyProfiles", "Procurement");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Observations).HasMaxLength(1000);
        entity.Property(e => e.LegacyStatus).HasMaxLength(40).IsRequired();
        entity.Property(e => e.ApprovedBy).HasMaxLength(100);
        entity.Property(e => e.RejectedBy).HasMaxLength(100);
        entity.HasOne(e => e.VendorQuotation).WithOne().HasForeignKey<VendorQuotationLegacyProfile>(p => p.VendorQuotationId).OnDelete(DeleteBehavior.Cascade);
        entity.HasIndex(e => new { e.CompanyId, e.VendorQuotationId }).IsUnique();
    }
}

internal sealed class VendorQuotationItemLegacyProfileConfiguration : IEntityTypeConfiguration<VendorQuotationItemLegacyProfile>
{
    public void Configure(EntityTypeBuilder<VendorQuotationItemLegacyProfile> entity)
    {
        entity.ToTable("VendorQuotationItemLegacyProfiles", "Procurement");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Observation).HasMaxLength(1000);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasOne(e => e.VendorQuotationItem).WithOne().HasForeignKey<VendorQuotationItemLegacyProfile>(p => p.VendorQuotationItemId).OnDelete(DeleteBehavior.Cascade);
        entity.HasIndex(e => new { e.CompanyId, e.VendorQuotationItemId }).IsUnique();
    }
}

internal sealed class BankAccountTreasuryProfileConfiguration : IEntityTypeConfiguration<BankAccountTreasuryProfile>
{
    public void Configure(EntityTypeBuilder<BankAccountTreasuryProfile> entity)
    {
        entity.ToTable("BankAccountTreasuryProfiles", "Treasury");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.BankContactName).HasMaxLength(150);
        entity.Property(e => e.ContactPhone).HasMaxLength(50);
        entity.Property(e => e.NextelContact).HasMaxLength(50);
        entity.Property(e => e.Comment).HasMaxLength(500);
        entity.Property(e => e.MobileAlias).HasMaxLength(150);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasOne(e => e.BankAccount).WithOne().HasForeignKey<BankAccountTreasuryProfile>(p => p.BankAccountId).OnDelete(DeleteBehavior.Cascade);
        entity.HasIndex(e => new { e.CompanyId, e.BankAccountId }).IsUnique();
    }
}

internal sealed class BankAccountTreasuryLayoutLinkConfiguration : IEntityTypeConfiguration<BankAccountTreasuryLayoutLink>
{
    public void Configure(EntityTypeBuilder<BankAccountTreasuryLayoutLink> entity)
    {
        entity.ToTable("BankAccountTreasuryLayoutLinks", "Treasury");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.LayoutType).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasOne(e => e.BankAccount).WithMany().HasForeignKey(l => l.BankAccountId).OnDelete(DeleteBehavior.Cascade);
        entity.HasIndex(e => new { e.CompanyId, e.BankAccountId, e.LayoutType, e.LayoutId });
    }
}
