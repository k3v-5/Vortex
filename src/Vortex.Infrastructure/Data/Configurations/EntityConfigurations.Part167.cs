using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class ReeferDieselLogRecordConfiguration : IEntityTypeConfiguration<ReeferDieselLogRecord>
{
    public void Configure(EntityTypeBuilder<ReeferDieselLogRecord> entity)
    {
        entity.ToTable("ReeferDieselLogs", "Fuel");
        entity.HasKey(e => e.Id).HasName("PK_ReeferDieselLogs");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(e => e.AssignmentOrder).WithMany().HasForeignKey(e => e.AssignmentOrderId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(e => e.ReeferUnitAsset).WithMany().HasForeignKey(e => e.ReeferUnitAssetId).OnDelete(DeleteBehavior.SetNull);
        entity.Property(e => e.TrailerEconomicNumber).HasMaxLength(40).IsRequired();
        entity.Property(e => e.TripStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.InitialEngineHours).HasPrecision(18, 2);
        entity.Property(e => e.FinalEngineHours).HasPrecision(18, 2);
        entity.Property(e => e.LastSettlementEngineHours).HasPrecision(18, 2);
        entity.Property(e => e.LoadedLiters).HasPrecision(18, 4);
        entity.Property(e => e.HoursDelta).HasPrecision(18, 2);
        entity.Property(e => e.LitersPerHourRate).HasPrecision(10, 4);
        entity.Property(e => e.FuelUnitPrice).HasPrecision(18, 4);
        entity.Property(e => e.TotalFuelAmount).HasPrecision(18, 2);
        entity.Property(e => e.ActualTemperatureCelsius).HasPrecision(8, 2);
        entity.Property(e => e.Notes).HasMaxLength(400);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.AssignmentOrderId, e.TrailerId })
            .HasDatabaseName("IX_ReeferDieselLogs_Company_Order_Trailer");
        entity.HasIndex(e => new { e.CompanyId, e.IsSettled, e.TripStatus })
            .HasDatabaseName("IX_ReeferDieselLogs_Company_Settled_Status");
    }
}

internal sealed class InternalSalePaymentMethodCatalogConfiguration : IEntityTypeConfiguration<InternalSalePaymentMethodCatalog>
{
    public void Configure(EntityTypeBuilder<InternalSalePaymentMethodCatalog> entity)
    {
        entity.ToTable("InternalSalePaymentMethods", "Workshop");
        entity.HasKey(e => e.Id).HasName("PK_InternalSalePaymentMethods");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.MethodKind).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Code).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(160).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.MethodKind, e.Code }).IsUnique()
            .HasDatabaseName("IX_InternalSalePaymentMethods_Company_Kind_Code");
    }
}

internal sealed class InternalSparePartsSaleConfiguration : IEntityTypeConfiguration<InternalSparePartsSale>
{
    public void Configure(EntityTypeBuilder<InternalSparePartsSale> entity)
    {
        entity.ToTable("InternalSparePartsSales", "Workshop");
        entity.HasKey(e => e.Id).HasName("PK_InternalSparePartsSales");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(e => e.Warehouse).WithMany().HasForeignKey(e => e.WarehouseId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.Folio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.RequisitionStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.PaymentMethod).HasMaxLength(60);
        entity.Property(e => e.PaymentForm).HasMaxLength(60);
        entity.Property(e => e.Observations).HasMaxLength(500);
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.Property(e => e.SubtotalAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalNetAmount).HasPrecision(18, 2);
        entity.Property(e => e.ClosedBy).HasMaxLength(100);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.Folio }).IsUnique()
            .HasDatabaseName("IX_InternalSparePartsSales_Company_Folio");
        entity.HasIndex(e => new { e.CompanyId, e.RequisitionStatus, e.SaleDateUtc })
            .HasDatabaseName("IX_InternalSparePartsSales_Company_Status_Date");
    }
}

internal sealed class InternalSparePartsSaleDetailConfiguration : IEntityTypeConfiguration<InternalSparePartsSaleDetail>
{
    public void Configure(EntityTypeBuilder<InternalSparePartsSaleDetail> entity)
    {
        entity.ToTable("InternalSparePartsSaleDetails", "Workshop");
        entity.HasKey(e => e.Id).HasName("PK_InternalSparePartsSaleDetails");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(e => e.Sale).WithMany().HasForeignKey(e => e.InternalSparePartsSaleId).OnDelete(DeleteBehavior.Cascade);
        entity.HasOne(e => e.PartItem).WithMany().HasForeignKey(e => e.PartItemId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.PartCode).HasMaxLength(60).IsRequired();
        entity.Property(e => e.PartDescription).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Quantity).HasPrecision(18, 4);
        entity.Property(e => e.UnitPrice).HasPrecision(18, 4);
        entity.Property(e => e.MarkupPercentage).HasPrecision(8, 2);
        entity.Property(e => e.NetAmount).HasPrecision(18, 2);
        entity.Property(e => e.SerialNumbersCsv).HasMaxLength(500);
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.InternalSparePartsSaleId, e.PartItemId })
            .HasDatabaseName("IX_InternalSparePartsSaleDetails_Sale_Part");
    }
}

internal sealed class InternalSparePartsSaleDocumentConfiguration : IEntityTypeConfiguration<InternalSparePartsSaleDocument>
{
    public void Configure(EntityTypeBuilder<InternalSparePartsSaleDocument> entity)
    {
        entity.ToTable("InternalSparePartsSaleDocuments", "Workshop");
        entity.HasKey(e => e.Id).HasName("PK_InternalSparePartsSaleDocuments");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(e => e.Sale).WithMany().HasForeignKey(e => e.InternalSparePartsSaleId).OnDelete(DeleteBehavior.Cascade);
        entity.Property(e => e.FileName).HasMaxLength(240).IsRequired();
        entity.Property(e => e.ContentType).HasMaxLength(80).IsRequired();
        entity.Property(e => e.Sha256Hash).HasMaxLength(64).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.InternalSparePartsSaleId })
            .HasDatabaseName("IX_InternalSparePartsSaleDocuments_Company_Sale");
    }
}
