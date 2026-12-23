using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class ProductBarcodeRecordConfiguration : IEntityTypeConfiguration<ProductBarcodeRecord>
{
    public void Configure(EntityTypeBuilder<ProductBarcodeRecord> entity)
    {
        entity.ToTable("ProductBarcodeRecords", "Warehouse");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Barcode).HasMaxLength(100).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.ProductId, e.Barcode })
            .HasDatabaseName("IX_ProductBarcodeRecords_Company_Product_Barcode");
        entity.HasOne(e => e.Product)
            .WithMany(p => p.Barcodes)
            .HasForeignKey(e => e.ProductId)
            .OnDelete(DeleteBehavior.Cascade);
        entity.HasOne<Company>()
            .WithMany()
            .HasForeignKey(e => e.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class ProductTaxAssignmentRecordConfiguration : IEntityTypeConfiguration<ProductTaxAssignmentRecord>
{
    public void Configure(EntityTypeBuilder<ProductTaxAssignmentRecord> entity)
    {
        entity.ToTable("ProductTaxAssignmentRecords", "Warehouse");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TaxType).HasMaxLength(30).IsRequired();
        entity.Property(e => e.TaxRate).HasPrecision(18, 4);
        entity.Property(e => e.TaxName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.ProductId, e.TaxType, e.TaxCatalogId })
            .HasDatabaseName("IX_ProductTaxAssignmentRecords_Company_Product_Tax");
        entity.HasOne(e => e.Product)
            .WithMany(p => p.TaxAssignments)
            .HasForeignKey(e => e.ProductId)
            .OnDelete(DeleteBehavior.Cascade);
        entity.HasOne<Company>()
            .WithMany()
            .HasForeignKey(e => e.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class ProductSerialRecordConfiguration : IEntityTypeConfiguration<ProductSerialRecord>
{
    public void Configure(EntityTypeBuilder<ProductSerialRecord> entity)
    {
        entity.ToTable("ProductSerialRecords", "Warehouse");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.SerialNumber).HasMaxLength(120).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.ProductId, e.SerialNumber })
            .HasDatabaseName("IX_ProductSerialRecords_Company_Product_Serial");
        entity.HasOne(e => e.Product)
            .WithMany(p => p.SerialRecords)
            .HasForeignKey(e => e.ProductId)
            .OnDelete(DeleteBehavior.Cascade);
        entity.HasOne<Company>()
            .WithMany()
            .HasForeignKey(e => e.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class CargoProductProfileConfiguration : IEntityTypeConfiguration<CargoProductProfile>
{
    public void Configure(EntityTypeBuilder<CargoProductProfile> entity)
    {
        entity.ToTable("CargoProductProfiles", "Billing");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ProductCode).HasMaxLength(80).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(300).IsRequired();
        entity.Property(e => e.SatProductKey).HasMaxLength(30).IsRequired();
        entity.Property(e => e.SatProductDescription).HasMaxLength(200);
        entity.Property(e => e.SatUnitKey).HasMaxLength(30).IsRequired();
        entity.Property(e => e.SatUnitDescription).HasMaxLength(200);
        entity.Property(e => e.UnitWeightKg).HasPrecision(18, 4);
        entity.Property(e => e.UnitValue).HasPrecision(18, 4);
        entity.Property(e => e.CurrencyCode).HasMaxLength(10).IsRequired();
        entity.Property(e => e.SatHazmatKey).HasMaxLength(30);
        entity.Property(e => e.PackagingKey).HasMaxLength(30);
        entity.Property(e => e.Density).HasPrecision(18, 4);
        entity.Property(e => e.FraccionArancelaria).HasMaxLength(30);
        entity.Property(e => e.ForeignTradeUuid).HasMaxLength(80);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.ProductCode })
            .HasDatabaseName("IX_CargoProductProfiles_Company_Code");
        entity.HasOne<Company>()
            .WithMany()
            .HasForeignKey(e => e.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class CargoProductTariffFractionConfiguration : IEntityTypeConfiguration<CargoProductTariffFraction>
{
    public void Configure(EntityTypeBuilder<CargoProductTariffFraction> entity)
    {
        entity.ToTable("CargoProductTariffFractions", "Billing");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TariffFractionCode).HasMaxLength(40).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(250).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.CargoProductProfileId, e.TariffFractionCode })
            .HasDatabaseName("IX_CargoProductTariffFractions_Company_Profile_Code");
        entity.HasOne(e => e.CargoProductProfile)
            .WithMany(p => p.TariffFractions)
            .HasForeignKey(e => e.CargoProductProfileId)
            .OnDelete(DeleteBehavior.Cascade);
        entity.HasOne<Company>()
            .WithMany()
            .HasForeignKey(e => e.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class CargoProductPedimentoConfiguration : IEntityTypeConfiguration<CargoProductPedimento>
{
    public void Configure(EntityTypeBuilder<CargoProductPedimento> entity)
    {
        entity.ToTable("CargoProductPedimentos", "Billing");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.PedimentoNumber).HasMaxLength(60).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.CargoProductProfileId, e.PedimentoNumber })
            .HasDatabaseName("IX_CargoProductPedimentos_Company_Profile_Pedimento");
        entity.HasOne(e => e.CargoProductProfile)
            .WithMany(p => p.Pedimentos)
            .HasForeignKey(e => e.CargoProductProfileId)
            .OnDelete(DeleteBehavior.Cascade);
        entity.HasOne<Company>()
            .WithMany()
            .HasForeignKey(e => e.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
