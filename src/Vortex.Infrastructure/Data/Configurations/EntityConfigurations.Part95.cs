using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class FuelDieselCostPriceRecordConfiguration : IEntityTypeConfiguration<FuelDieselCostPriceRecord>
{
    public void Configure(EntityTypeBuilder<FuelDieselCostPriceRecord> entity)
    {
        entity.ToTable("FuelDieselCostPriceRecords", "Operations");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.FuelType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.InteriorCost).HasPrecision(18, 4);
        entity.Property(e => e.BorderCost).HasPrecision(18, 4);
        entity.Property(e => e.SupplierName).HasMaxLength(500);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.PriceDate });
    }
}

internal sealed class MeasurementDeviceCatalogRecordConfiguration : IEntityTypeConfiguration<MeasurementDeviceCatalogRecord>
{
    public void Configure(EntityTypeBuilder<MeasurementDeviceCatalogRecord> entity)
    {
        entity.ToTable("MeasurementDeviceCatalogRecords", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Name).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(200).IsRequired();
        entity.Property(e => e.UnitOfMeasure).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.Name });
    }
}

internal sealed class EcmTelematicsDownloadRecordConfiguration : IEntityTypeConfiguration<EcmTelematicsDownloadRecord>
{
    public void Configure(EntityTypeBuilder<EcmTelematicsDownloadRecord> entity)
    {
        entity.ToTable("EcmTelematicsDownloadRecords", "VehicleTelematics");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TotalPercentage).HasPrecision(18, 4);
        entity.Property(e => e.Tolerance).HasPrecision(18, 4);
        entity.Property(e => e.ConsumptionLitersLow).HasPrecision(18, 4);
        entity.Property(e => e.LitersToChargeLow).HasPrecision(18, 4);
        entity.Property(e => e.TotalLow).HasPrecision(18, 2);
        entity.Property(e => e.DieselTracking).HasPrecision(18, 4);
        entity.Property(e => e.DieselPump).HasPrecision(18, 4);
        entity.Property(e => e.LitersToChargeContra).HasPrecision(18, 4);
        entity.Property(e => e.TotalContra).HasPrecision(18, 2);
        entity.Property(e => e.KmsTracking).HasPrecision(18, 2);
        entity.Property(e => e.DieselLiters).HasPrecision(18, 4);
        entity.Property(e => e.FuelEfficiency).HasPrecision(18, 4);
        entity.Property(e => e.DieselPrice).HasPrecision(18, 4);
        entity.Property(e => e.UreaLiters).HasPrecision(18, 4);
        entity.Property(e => e.UreaEfficiency).HasPrecision(18, 4);
        entity.Property(e => e.FormulatedBonus).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.UnitId, e.EcmDateTime });
    }
}

internal sealed class EcmFuelChargeLinkRecordConfiguration : IEntityTypeConfiguration<EcmFuelChargeLinkRecord>
{
    public void Configure(EntityTypeBuilder<EcmFuelChargeLinkRecord> entity)
    {
        entity.ToTable("EcmFuelChargeLinkRecords", "VehicleTelematics");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.EcmDownloadId, e.DieselChargeId });
    }
}

internal sealed class CustomerDocumentCatalogItemConfiguration : IEntityTypeConfiguration<CustomerDocumentCatalogItem>
{
    public void Configure(EntityTypeBuilder<CustomerDocumentCatalogItem> entity)
    {
        entity.ToTable("CustomerDocumentCatalogItems", "Commercial");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Codigo).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Descripcion).HasMaxLength(300).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.Codigo });
    }
}

internal sealed class IsoDocumentFinalDispositionCatalogConfiguration : IEntityTypeConfiguration<IsoDocumentFinalDispositionCatalog>
{
    public void Configure(EntityTypeBuilder<IsoDocumentFinalDispositionCatalog> entity)
    {
        entity.ToTable("IsoDocumentFinalDispositionCatalogs", "QualityAndCompliance");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Nombre).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Descripcion).HasMaxLength(300).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.Nombre });
    }
}

internal sealed class IsoDocumentUncontrolledCopyControlCatalogConfiguration : IEntityTypeConfiguration<IsoDocumentUncontrolledCopyControlCatalog>
{
    public void Configure(EntityTypeBuilder<IsoDocumentUncontrolledCopyControlCatalog> entity)
    {
        entity.ToTable("IsoDocumentUncontrolledCopyControlCatalogs", "QualityAndCompliance");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Nombre).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Descripcion).HasMaxLength(300).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.Nombre });
    }
}

internal sealed class TripDocumentCatalogItemConfiguration : IEntityTypeConfiguration<TripDocumentCatalogItem>
{
    public void Configure(EntityTypeBuilder<TripDocumentCatalogItem> entity)
    {
        entity.ToTable("TripDocumentCatalogItems", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Codigo).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Descripcion).HasMaxLength(300).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.Codigo });
    }
}

internal sealed class UnpoweredTrailerDollyRecordConfiguration : IEntityTypeConfiguration<UnpoweredTrailerDollyRecord>
{
    public void Configure(EntityTypeBuilder<UnpoweredTrailerDollyRecord> entity)
    {
        entity.ToTable("UnpoweredTrailerDollyRecords", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.NoEconomico).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Marca).HasMaxLength(100);
        entity.Property(e => e.Placas).HasMaxLength(50);
        entity.Property(e => e.ValorFactura).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.NoEconomico });
    }
}

internal sealed class CashFlowDisbursementCategoryRecordConfiguration : IEntityTypeConfiguration<CashFlowDisbursementCategoryRecord>
{
    public void Configure(EntityTypeBuilder<CashFlowDisbursementCategoryRecord> entity)
    {
        entity.ToTable("CashFlowDisbursementCategoryRecords", "Treasury");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Nombre).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Estatus).HasMaxLength(50).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.Nombre });
    }
}

internal sealed class WarehouseReceiptAdjustmentRecordConfiguration : IEntityTypeConfiguration<WarehouseReceiptAdjustmentRecord>
{
    public void Configure(EntityTypeBuilder<WarehouseReceiptAdjustmentRecord> entity)
    {
        entity.ToTable("WarehouseReceiptAdjustmentRecords", "Procurement");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ReceiptFolio).HasMaxLength(100).IsRequired();
        entity.Property(e => e.InvoiceSubtotal).HasPrecision(18, 4);
        entity.Property(e => e.InvoiceTaxAmount).HasPrecision(18, 4);
        entity.Property(e => e.InvoiceTotal).HasPrecision(18, 4);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.ReceiptFolio });
    }
}

internal sealed class YardVehicleMovementRecordConfiguration : IEntityTypeConfiguration<YardVehicleMovementRecord>
{
    public void Configure(EntityTypeBuilder<YardVehicleMovementRecord> entity)
    {
        entity.ToTable("YardVehicleMovementRecords", "Operations");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Vin).HasMaxLength(100).IsRequired();
        entity.Property(e => e.TruckEconomicNumber).HasMaxLength(50);
        entity.Property(e => e.OperationType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.Vin });
    }
}

internal sealed class TraineeSchoolPayrollConceptRecordConfiguration : IEntityTypeConfiguration<TraineeSchoolPayrollConceptRecord>
{
    public void Configure(EntityTypeBuilder<TraineeSchoolPayrollConceptRecord> entity)
    {
        entity.ToTable("TraineeSchoolPayrollConceptRecords", "Payroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ConceptName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.IsrPercentage).HasPrecision(18, 4);
        entity.Property(e => e.RetIvaPercentage).HasPrecision(18, 4);
        entity.HasIndex(e => new { e.CompanyId, e.ConceptName });
    }
}

internal sealed class DieselDispensingStationRecordConfiguration : IEntityTypeConfiguration<DieselDispensingStationRecord>
{
    public void Configure(EntityTypeBuilder<DieselDispensingStationRecord> entity)
    {
        entity.ToTable("DieselDispensingStationRecords", "Fuel");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.StationName).HasMaxLength(150).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.StationName });
    }
}

internal sealed class IncomeStatementMajorCategoryCatalogItemConfiguration : IEntityTypeConfiguration<IncomeStatementMajorCategoryCatalogItem>
{
    public void Configure(EntityTypeBuilder<IncomeStatementMajorCategoryCatalogItem> entity)
    {
        entity.ToTable("IncomeStatementMajorCategoryCatalogItems", "Accounting");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CategoryName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.CategoryType).HasMaxLength(50).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.CategoryName });
    }
}

internal sealed class IncomeStatementLayoutConfigurationConfiguration : IEntityTypeConfiguration<IncomeStatementLayoutConfiguration>
{
    public void Configure(EntityTypeBuilder<IncomeStatementLayoutConfiguration> entity)
    {
        entity.ToTable("IncomeStatementLayoutConfigurations", "Accounting");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ConfigurationName).HasMaxLength(150).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.ConfigurationName });
    }
}

internal sealed class WarehouseStockAdjustmentRecordConfiguration : IEntityTypeConfiguration<WarehouseStockAdjustmentRecord>
{
    public void Configure(EntityTypeBuilder<WarehouseStockAdjustmentRecord> entity)
    {
        entity.ToTable("WarehouseStockAdjustmentRecords", "Procurement");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ProductCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ProductName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.UnitOfMeasureCode).HasMaxLength(20).IsRequired();
        entity.Property(e => e.CurrencyCode).HasMaxLength(10).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.WarehouseStoreId, e.ProductId });
    }
}
