using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class VendorCreditNoteLegacyRecordConfiguration : IEntityTypeConfiguration<VendorCreditNoteLegacyRecord>
{
    public void Configure(EntityTypeBuilder<VendorCreditNoteLegacyRecord> entity)
    {
        entity.ToTable("VendorCreditNoteLegacies", "BillingAndSat");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SupplierName).HasMaxLength(200);
        entity.Property(e => e.InvoiceFolio).HasMaxLength(50);
        entity.Property(e => e.InvoiceUuid).HasMaxLength(100);
        entity.Property(e => e.Currency).HasMaxLength(10);
        entity.Property(e => e.ExchangeRate).HasPrecision(18, 4);
        entity.Property(e => e.Subtotal).HasPrecision(18, 2);
        entity.Property(e => e.VatAmount).HasPrecision(18, 2);
        entity.Property(e => e.VatRetentionAmount).HasPrecision(18, 2);
        entity.Property(e => e.IsrRetentionAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalAmount).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(30);
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.Folio });
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class PurchaseOrderRequisitionLinkLegacyRecordConfiguration : IEntityTypeConfiguration<PurchaseOrderRequisitionLinkLegacyRecord>
{
    public void Configure(EntityTypeBuilder<PurchaseOrderRequisitionLinkLegacyRecord> entity)
    {
        entity.ToTable("PurchaseOrderRequisitionLinkLegacies", "Master");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.PurchaseOrderId });
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class CreditNoteAutomaticConceptLegacyRecordConfiguration : IEntityTypeConfiguration<CreditNoteAutomaticConceptLegacyRecord>
{
    public void Configure(EntityTypeBuilder<CreditNoteAutomaticConceptLegacyRecord> entity)
    {
        entity.ToTable("CreditNoteAutomaticConceptLegacies", "BillingAndSat");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.SatProductServiceCode).HasMaxLength(20).IsRequired();
        entity.Property(e => e.ConceptCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ConceptName).HasMaxLength(250).IsRequired();
        entity.Property(e => e.SatUnitCode).HasMaxLength(20);
        entity.Property(e => e.DefaultVatRate).HasPrecision(18, 4);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.SatProductServiceCode });
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}
