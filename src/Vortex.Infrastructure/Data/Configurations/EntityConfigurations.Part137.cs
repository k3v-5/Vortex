using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class TirePositionSchemeLegacyOrderConfiguration : IEntityTypeConfiguration<TirePositionSchemeLegacyOrder>
{
    public void Configure(EntityTypeBuilder<TirePositionSchemeLegacyOrder> entity)
    {
        entity.ToTable("TirePositionSchemeLegacyOrders", "TireWarehouse");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.PositionSchemeId })
            .IsUnique()
            .HasDatabaseName("IX_TirePositionSchemeLegacyOrders_CompanyId_PositionSchemeId");
        entity.HasOne(e => e.PositionScheme)
            .WithMany()
            .HasForeignKey(e => e.PositionSchemeId)
            .OnDelete(DeleteBehavior.Cascade);
        entity.HasOne<Company>()
            .WithMany()
            .HasForeignKey(e => e.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class PurchasePreOrderConfiguration : IEntityTypeConfiguration<PurchasePreOrder>
{
    public void Configure(EntityTypeBuilder<PurchasePreOrder> entity)
    {
        entity.ToTable("PurchasePreOrders", "Procurement");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(60).IsRequired();
        entity.Property(e => e.SupplierName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.WarehouseName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Currency).HasMaxLength(10).IsRequired();
        entity.Property(e => e.ExchangeRate).HasPrecision(18, 6);
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.Property(e => e.Status).HasMaxLength(40).IsRequired();
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.Property(e => e.ConvertedPurchaseOrderFolio).HasMaxLength(60);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.Folio })
            .IsUnique()
            .HasDatabaseName("IX_PurchasePreOrders_CompanyId_Folio");
        entity.HasOne<Company>()
            .WithMany()
            .HasForeignKey(e => e.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class PurchasePreOrderItemConfiguration : IEntityTypeConfiguration<PurchasePreOrderItem>
{
    public void Configure(EntityTypeBuilder<PurchasePreOrderItem> entity)
    {
        entity.ToTable("PurchasePreOrderItems", "Procurement");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ProductCode).HasMaxLength(80).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(300).IsRequired();
        entity.Property(e => e.PurchaseUnitName).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Quantity).HasPrecision(18, 4);
        entity.Property(e => e.UnitPrice).HasPrecision(18, 4);
        entity.Property(e => e.TaxPercentage).HasPrecision(18, 4);
        entity.Property(e => e.Subtotal).HasPrecision(18, 2);
        entity.Property(e => e.Tax).HasPrecision(18, 2);
        entity.Property(e => e.Total).HasPrecision(18, 2);
        entity.Property(e => e.WarehouseEntryQuantity).HasPrecision(18, 4);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.PurchasePreOrderId })
            .HasDatabaseName("IX_PurchasePreOrderItems_CompanyId_PurchasePreOrderId");
        entity.HasOne(e => e.PurchasePreOrder)
            .WithMany(p => p.Items)
            .HasForeignKey(e => e.PurchasePreOrderId)
            .OnDelete(DeleteBehavior.Cascade);
        entity.HasOne<Company>()
            .WithMany()
            .HasForeignKey(e => e.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class FreightPreOrderImportItemConfiguration : IEntityTypeConfiguration<FreightPreOrderImportItem>
{
    public void Configure(EntityTypeBuilder<FreightPreOrderImportItem> entity)
    {
        entity.ToTable("FreightPreOrderImportItems", "Dispatch");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.UploadToken).HasMaxLength(80).IsRequired();
        entity.Property(e => e.OperationCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AgreementCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.OracleCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.OriginName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.DestinationName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Folio).HasMaxLength(60).IsRequired();
        entity.Property(e => e.SupplierName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.DeliveryFolio).HasMaxLength(60).IsRequired();
        entity.Property(e => e.PurchaseOrderRef).HasMaxLength(60).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.UploadToken })
            .HasDatabaseName("IX_FreightPreOrderImportItems_CompanyId_UploadToken");
        entity.HasIndex(e => new { e.CompanyId, e.Folio })
            .HasDatabaseName("IX_FreightPreOrderImportItems_CompanyId_Folio");
        entity.HasOne<Company>()
            .WithMany()
            .HasForeignKey(e => e.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
