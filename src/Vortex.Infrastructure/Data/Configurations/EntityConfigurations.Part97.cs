using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class FreightInvoiceUsaExtensionConfiguration : IEntityTypeConfiguration<FreightInvoiceUsaExtension>
{
    public void Configure(EntityTypeBuilder<FreightInvoiceUsaExtension> entity)
    {
        entity.ToTable("FreightInvoiceUsaExtensions", "Billing");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.InternalControlUuid).HasMaxLength(64);
        entity.Property(e => e.PdfDocumentTokenSha256).HasMaxLength(128);
        entity.Property(e => e.PurchaseOrderFolio).HasMaxLength(80);
        entity.HasIndex(e => new { e.CompanyId, e.FreightInvoiceId });
    }
}

internal sealed class VendorPayableLegacyExtensionConfiguration : IEntityTypeConfiguration<VendorPayableLegacyExtension>
{
    public void Configure(EntityTypeBuilder<VendorPayableLegacyExtension> entity)
    {
        entity.ToTable("VendorPayableLegacyExtensions", "AccountsPayable");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.SubtotalModified).HasPrecision(18, 4);
        entity.Property(e => e.CfdiAdjustmentAmount).HasPrecision(18, 4);
        entity.Property(e => e.XmlReadMode).HasMaxLength(40).IsRequired();
        entity.Property(e => e.AccountingStatus).HasMaxLength(40).IsRequired();
        entity.Property(e => e.VendorPortalValidationStatus).HasMaxLength(40).IsRequired();
        entity.Property(e => e.PolicyFolio).HasMaxLength(60);
        entity.HasIndex(e => new { e.CompanyId, e.VendorPayableInvoiceId });
    }
}

internal sealed class VendorPayableCostCenterAllocationConfiguration : IEntityTypeConfiguration<VendorPayableCostCenterAllocation>
{
    public void Configure(EntityTypeBuilder<VendorPayableCostCenterAllocation> entity)
    {
        entity.ToTable("VendorPayableCostCenterAllocations", "AccountsPayable");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CostCenterCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CostCenterName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Percentage).HasPrecision(9, 4);
        entity.Property(e => e.Amount).HasPrecision(18, 4);
        entity.HasIndex(e => new { e.CompanyId, e.VendorPayableInvoiceId });
    }
}
