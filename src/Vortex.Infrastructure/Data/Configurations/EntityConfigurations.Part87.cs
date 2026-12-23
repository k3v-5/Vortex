using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class CustomerContraReceiptConfiguration : IEntityTypeConfiguration<CustomerContraReceipt>
{
    public void Configure(EntityTypeBuilder<CustomerContraReceipt> entity)
    {
        entity.ToTable("CustomerContraReceipts", "Billing");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ContraReceiptFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ReceivedByName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.CustomerName).HasMaxLength(250);
        entity.Property(e => e.Comments).HasMaxLength(1000);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasMany(e => e.Invoices)
            .WithOne(i => i.CustomerContraReceipt)
            .HasForeignKey(i => i.CustomerContraReceiptId)
            .OnDelete(DeleteBehavior.Cascade);
        entity.HasIndex(e => new { e.CompanyId, e.ContraReceiptFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.CustomerId });
    }
}

internal sealed class CustomerContraReceiptInvoiceConfiguration : IEntityTypeConfiguration<CustomerContraReceiptInvoice>
{
    public void Configure(EntityTypeBuilder<CustomerContraReceiptInvoice> entity)
    {
        entity.ToTable("CustomerContraReceiptInvoices", "Billing");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.InvoiceSeries).HasMaxLength(20);
        entity.Property(e => e.InvoiceFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DraftToken).HasMaxLength(80);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Subtotal).HasPrecision(18, 2);
        entity.Property(e => e.VatAmount).HasPrecision(18, 2);
        entity.Property(e => e.RetentionVatAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalAmount).HasPrecision(18, 2);
        entity.HasIndex(e => e.CustomerContraReceiptId);
        entity.HasIndex(e => new { e.CompanyId, e.FreightInvoiceId });
    }
}
