using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class CommercialSalesAgreementBrowseRecordConfiguration : IEntityTypeConfiguration<CommercialSalesAgreementBrowseRecord>
{
    public void Configure(EntityTypeBuilder<CommercialSalesAgreementBrowseRecord> entity)
    {
        entity.ToTable("CommercialSalesAgreementBrowseRecords", "Commercial");
        entity.HasKey(e => e.Id).HasName("PK_CommercialSalesAgreementBrowseRecords");
        entity.Property(e => e.AgreementCode).HasMaxLength(60).IsRequired();
        entity.Property(e => e.AgreementName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.BusinessUnitName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.ClientName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.OriginName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.PositioningName).HasMaxLength(150);
        entity.Property(e => e.DestinationName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.TripType).HasMaxLength(80).IsRequired();
        entity.Property(e => e.CargoType).HasMaxLength(80).IsRequired();
        entity.Property(e => e.DriverPayType).HasMaxLength(80);
        entity.Property(e => e.FreightCost).HasPrecision(18, 4);
        entity.Property(e => e.BilledPercentage).HasPrecision(18, 4);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.DeletionReason).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.AgreementCode }).HasDatabaseName("IX_CommercialSalesAgreementBrowseRecords_CompanyCode");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class VehicleRouteTariffConfigRecordConfiguration : IEntityTypeConfiguration<VehicleRouteTariffConfigRecord>
{
    public void Configure(EntityTypeBuilder<VehicleRouteTariffConfigRecord> entity)
    {
        entity.ToTable("VehicleRouteTariffConfigRecords", "Commercial");
        entity.HasKey(e => e.Id).HasName("PK_VehicleRouteTariffConfigRecords");
        entity.Property(e => e.VehicleCategory).HasMaxLength(80).IsRequired();
        entity.Property(e => e.TripType).HasMaxLength(80).IsRequired();
        entity.Property(e => e.CargoType).HasMaxLength(80).IsRequired();
        entity.Property(e => e.Modality).HasMaxLength(80).IsRequired();
        entity.Property(e => e.ClientName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.CorridorName).HasMaxLength(120);
        entity.Property(e => e.ZoneName).HasMaxLength(120);
        entity.Property(e => e.PricePerKm).HasPrecision(18, 4);
        entity.Property(e => e.TripRate).HasPrecision(18, 4);
        entity.Property(e => e.VehicleUnitRate).HasPrecision(18, 4);
        entity.Property(e => e.DriverPayPerKm).HasPrecision(18, 4);
        entity.Property(e => e.DriverFixedPay).HasPrecision(18, 4);
        entity.Property(e => e.DriverPercentagePay).HasPrecision(18, 4);
        entity.Property(e => e.OtherCharge).HasPrecision(18, 4);
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.ClientName, e.VehicleCategory }).HasDatabaseName("IX_VehicleRouteTariffConfigRecords_CompanyClient");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class FreightCostQuotationRecordConfiguration : IEntityTypeConfiguration<FreightCostQuotationRecord>
{
    public void Configure(EntityTypeBuilder<FreightCostQuotationRecord> entity)
    {
        entity.ToTable("FreightCostQuotationRecords", "Commercial");
        entity.HasKey(e => e.Id).HasName("PK_FreightCostQuotationRecords");
        entity.Property(e => e.ClientName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.UnitNumber).HasMaxLength(60);
        entity.Property(e => e.Trailer1Number).HasMaxLength(60);
        entity.Property(e => e.Trailer2Number).HasMaxLength(60);
        entity.Property(e => e.RouteSummary).HasMaxLength(500).IsRequired();
        entity.Property(e => e.FreightAmount).HasPrecision(18, 4);
        entity.Property(e => e.SettlementFreightAmount).HasPrecision(18, 4);
        entity.Property(e => e.OperatorPayPercent).HasPrecision(18, 4);
        entity.Property(e => e.Kilometers).HasPrecision(18, 4);
        entity.Property(e => e.TractorYieldKmPerLiter).HasPrecision(18, 4);
        entity.Property(e => e.DieselPricePerLiter).HasPrecision(18, 4);
        entity.Property(e => e.Thermo1Liters).HasPrecision(18, 4);
        entity.Property(e => e.Thermo2Liters).HasPrecision(18, 4);
        entity.Property(e => e.SegmentTollsAmount).HasPrecision(18, 4);
        entity.Property(e => e.CashTollsAmount).HasPrecision(18, 4);
        entity.Property(e => e.OperatorExpensesAmount).HasPrecision(18, 4);
        entity.Property(e => e.UreaAmount).HasPrecision(18, 4);
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.ClientId }).HasDatabaseName("IX_FreightCostQuotationRecords_CompanyClient");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class FreightCostQuotationSegmentRecordConfiguration : IEntityTypeConfiguration<FreightCostQuotationSegmentRecord>
{
    public void Configure(EntityTypeBuilder<FreightCostQuotationSegmentRecord> entity)
    {
        entity.ToTable("FreightCostQuotationSegmentRecords", "Commercial");
        entity.HasKey(e => e.Id).HasName("PK_FreightCostQuotationSegmentRecords");
        entity.Property(e => e.OriginName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.DestinationName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.QuotationId }).HasDatabaseName("IX_FreightCostQuotationSegmentRecords_CompanyQuotation");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class CrmSalesQuotationRecordConfiguration : IEntityTypeConfiguration<CrmSalesQuotationRecord>
{
    public void Configure(EntityTypeBuilder<CrmSalesQuotationRecord> entity)
    {
        entity.ToTable("CrmSalesQuotationRecords", "Commercial");
        entity.HasKey(e => e.Id).HasName("PK_CrmSalesQuotationRecords");
        entity.Property(e => e.ClientName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.ClientRfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.CurrencyCode).HasMaxLength(20).IsRequired();
        entity.Property(e => e.ExchangeRate).HasPrecision(18, 4);
        entity.Property(e => e.Description).HasMaxLength(500).IsRequired();
        entity.Property(e => e.Subtotal).HasPrecision(18, 4);
        entity.Property(e => e.IvaAmount).HasPrecision(18, 4);
        entity.Property(e => e.RetentionAmount).HasPrecision(18, 4);
        entity.Property(e => e.TotalAmount).HasPrecision(18, 4);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.CrmClientId, e.Status }).HasDatabaseName("IX_CrmSalesQuotationRecords_CompanyClient");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class CrmSalesQuotationLineRecordConfiguration : IEntityTypeConfiguration<CrmSalesQuotationLineRecord>
{
    public void Configure(EntityTypeBuilder<CrmSalesQuotationLineRecord> entity)
    {
        entity.ToTable("CrmSalesQuotationLineRecords", "Commercial");
        entity.HasKey(e => e.Id).HasName("PK_CrmSalesQuotationLineRecords");
        entity.Property(e => e.ConceptName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.UnitPrice).HasPrecision(18, 4);
        entity.Property(e => e.IvaRatePercent).HasPrecision(18, 4);
        entity.Property(e => e.IvaAmount).HasPrecision(18, 4);
        entity.Property(e => e.RetentionRatePercent).HasPrecision(18, 4);
        entity.Property(e => e.RetentionAmount).HasPrecision(18, 4);
        entity.Property(e => e.TotalAmount).HasPrecision(18, 4);
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.QuotationId }).HasDatabaseName("IX_CrmSalesQuotationLineRecords_CompanyQuotation");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class WarehouseCriticalStockItemRecordConfiguration : IEntityTypeConfiguration<WarehouseCriticalStockItemRecord>
{
    public void Configure(EntityTypeBuilder<WarehouseCriticalStockItemRecord> entity)
    {
        entity.ToTable("WarehouseCriticalStockItemRecords", "Master");
        entity.HasKey(e => e.Id).HasName("PK_WarehouseCriticalStockItemRecords");
        entity.Property(e => e.WarehouseCode).HasMaxLength(60).IsRequired();
        entity.Property(e => e.WarehouseName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.ManagerName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.BaseName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.ProductFamily).HasMaxLength(120).IsRequired();
        entity.Property(e => e.ProductCode).HasMaxLength(60).IsRequired();
        entity.Property(e => e.ProductName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.CurrentStock).HasPrecision(18, 4);
        entity.Property(e => e.MinStock).HasPrecision(18, 4);
        entity.Property(e => e.MaxStock).HasPrecision(18, 4);
        entity.Property(e => e.LocationCode).HasMaxLength(60);
        entity.Property(e => e.ShelfCode).HasMaxLength(60);
        entity.Property(e => e.BinCode).HasMaxLength(60);
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.WarehouseCode, e.ProductCode }).HasDatabaseName("IX_WarehouseCriticalStockItemRecords_CompanyWarehouseProduct");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class VendorPortalAccountRecordConfiguration : IEntityTypeConfiguration<VendorPortalAccountRecord>
{
    public void Configure(EntityTypeBuilder<VendorPortalAccountRecord> entity)
    {
        entity.ToTable("VendorPortalAccountRecords", "Master");
        entity.HasKey(e => e.Id).HasName("PK_VendorPortalAccountRecords");
        entity.Property(e => e.SupplierName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.PortalUsername).HasMaxLength(100).IsRequired();
        entity.Property(e => e.PasswordHash).HasMaxLength(128).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.PortalUsername }).HasDatabaseName("IX_VendorPortalAccountRecords_CompanyUser");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}
