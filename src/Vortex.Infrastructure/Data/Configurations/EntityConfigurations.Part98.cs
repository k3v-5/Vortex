using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class PurchaseInvoiceV2LinkExtensionConfiguration : IEntityTypeConfiguration<PurchaseInvoiceV2LinkExtension>
{
    public void Configure(EntityTypeBuilder<PurchaseInvoiceV2LinkExtension> entity)
    {
        entity.ToTable("PurchaseInvoiceV2LinkExtensions", "AccountsPayable");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.PolicyStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.PolicyFolio).HasMaxLength(60);
        entity.HasIndex(e => new { e.CompanyId, e.VendorPayableInvoiceId });
    }
}

internal sealed class ExternalMaintenanceInvoiceExtensionConfiguration : IEntityTypeConfiguration<ExternalMaintenanceInvoiceExtension>
{
    public void Configure(EntityTypeBuilder<ExternalMaintenanceInvoiceExtension> entity)
    {
        entity.ToTable("ExternalMaintenanceInvoiceExtensions", "Workshop");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.UnitEconomicNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.WorkOrderType).HasMaxLength(60).IsRequired();
        entity.Property(e => e.WorkOrderVendorName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.PolicyStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.PolicyFolio).HasMaxLength(60);
        entity.HasIndex(e => new { e.CompanyId, e.ExternalRepairWorkOrderId });
        entity.HasIndex(e => new { e.CompanyId, e.VendorPayableInvoiceId });
    }
}

internal sealed class BillingConceptEquipmentAccountsExtensionConfiguration : IEntityTypeConfiguration<BillingConceptEquipmentAccountsExtension>
{
    public void Configure(EntityTypeBuilder<BillingConceptEquipmentAccountsExtension> entity)
    {
        entity.ToTable("BillingConceptEquipmentAccountsExtensions", "Billing");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Currency).HasMaxLength(10).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.BillingConceptCatalogItemId });
    }
}

internal sealed class ProductFamilyLegacyExtensionConfiguration : IEntityTypeConfiguration<ProductFamilyLegacyExtension>
{
    public void Configure(EntityTypeBuilder<ProductFamilyLegacyExtension> entity)
    {
        entity.ToTable("ProductFamilyLegacyExtensions", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.FamilyType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CategoryCode).HasMaxLength(50).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.ProductFamilyId });
    }
}

internal sealed class SeveranceReceiptLegacyExtensionConfiguration : IEntityTypeConfiguration<SeveranceReceiptLegacyExtension>
{
    public void Configure(EntityTypeBuilder<SeveranceReceiptLegacyExtension> entity)
    {
        entity.ToTable("SeveranceReceiptLegacyExtensions", "HumanResources");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.SubStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.PendingPaymentDays).HasPrecision(10, 4);
        entity.Property(e => e.IsrCalculationType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AuthorizationPolicyFolio).HasMaxLength(60);
        entity.Property(e => e.PaymentPolicyFolio).HasMaxLength(60);
        entity.HasIndex(e => new { e.CompanyId, e.EmployeeSeveranceSettlementId });
    }
}
