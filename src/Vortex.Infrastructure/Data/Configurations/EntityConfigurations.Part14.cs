using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class CarrierFreightSettlementConfiguration : IEntityTypeConfiguration<CarrierFreightSettlement>
{
    public void Configure(EntityTypeBuilder<CarrierFreightSettlement> entity)
    {
        entity.ToTable("CarrierFreightSettlements", "ThirdPartyCarrier");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.SettlementFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Currency).HasMaxLength(10).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.Property(e => e.PaymentReferenceSpei).HasMaxLength(100);

        entity.Property(e => e.GrossFreightAmount).HasPrecision(18, 2);
        entity.Property(e => e.ManeuversAndAccessorials).HasPrecision(18, 2);
        entity.Property(e => e.TaxableAmount).HasPrecision(18, 2);
        entity.Property(e => e.IvaRate).HasPrecision(18, 4);
        entity.Property(e => e.IvaAmount).HasPrecision(18, 2);
        entity.Property(e => e.IvaWithholdingRate).HasPrecision(18, 4);
        entity.Property(e => e.IvaWithholdingAmount).HasPrecision(18, 2);
        entity.Property(e => e.ResicoWithholdingRate).HasPrecision(18, 4);
        entity.Property(e => e.ResicoWithholdingAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalAdvancesDeduction).HasPrecision(18, 2);
        entity.Property(e => e.CargoDamageDeduction).HasPrecision(18, 2);
        entity.Property(e => e.NetPayableAmount).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.SettlementFolio }).IsUnique();
    }
}

internal sealed class CarrierInvoiceReconciliationConfiguration : IEntityTypeConfiguration<CarrierInvoiceReconciliation>
{
    public void Configure(EntityTypeBuilder<CarrierInvoiceReconciliation> entity)
    {
        entity.ToTable("CarrierInvoiceReconciliations", "ThirdPartyCarrier");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CfdiUuid).HasMaxLength(50).IsRequired();
        entity.Property(e => e.InvoiceSeries).HasMaxLength(20);
        entity.Property(e => e.InvoiceFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ReconciliationStatus).HasMaxLength(50).IsRequired();

        entity.Property(e => e.InvoiceTotalAmount).HasPrecision(18, 2);
        entity.Property(e => e.InvoiceIvaWithheld).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.CfdiUuid }).IsUnique();
    }
}

internal sealed class CartaPorteDocumentConfiguration : IEntityTypeConfiguration<CartaPorteDocument>
{
    public void Configure(EntityTypeBuilder<CartaPorteDocument> entity)
    {
        entity.ToTable("CartaPorteDocuments", "CartaPorteAddenda");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Series).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.VersionCpp).HasMaxLength(10).IsRequired();
        entity.Property(e => e.IdCCP).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SatUuid).HasMaxLength(50);
        entity.Property(e => e.PacProvider).HasMaxLength(100);
        entity.Property(e => e.CustomerBusinessName).HasMaxLength(250).IsRequired();
        entity.Property(e => e.CustomerRfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.VehicleLicensePlate).HasMaxLength(20).IsRequired();
        entity.Property(e => e.DriverFullName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.DriverRfc).HasMaxLength(20).IsRequired();

        entity.Property(e => e.TotalDistanceCoveredKm).HasPrecision(18, 2);
        entity.Property(e => e.GrossWeightTotalKg).HasPrecision(18, 2);
        entity.Property(e => e.TotalFreightAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalVatAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalRetentionAmount).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.Series, e.Folio }).IsUnique();
        entity.HasIndex(e => e.IdCCP);
        entity.HasIndex(e => e.SatUuid);
    }
}

internal sealed class CartaPorteCargoItemConfiguration : IEntityTypeConfiguration<CartaPorteCargoItem>
{
    public void Configure(EntityTypeBuilder<CartaPorteCargoItem> entity)
    {
        entity.ToTable("CartaPorteCargoItems", "CartaPorteAddenda");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.SatProductServiceCode).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(500).IsRequired();
        entity.Property(e => e.SatUnitCode).HasMaxLength(10).IsRequired();
        entity.Property(e => e.HazardousMaterialKey).HasMaxLength(20);
        entity.Property(e => e.PackagingTypeKey).HasMaxLength(20);

        entity.Property(e => e.Quantity).HasPrecision(18, 4);
        entity.Property(e => e.WeightInKg).HasPrecision(18, 4);
        entity.Property(e => e.EstimatedCommercialValue).HasPrecision(18, 2);

        entity.HasIndex(e => e.CartaPorteDocumentId);
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class CartaPorteLocationStopConfiguration : IEntityTypeConfiguration<CartaPorteLocationStop>
{
    public void Configure(EntityTypeBuilder<CartaPorteLocationStop> entity)
    {
        entity.ToTable("CartaPorteLocationStops", "CartaPorteAddenda");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.LocationType).HasMaxLength(20).IsRequired();
        entity.Property(e => e.LocationIdSat).HasMaxLength(20).IsRequired();
        entity.Property(e => e.SenderReceiverRfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.PostalCode).HasMaxLength(10).IsRequired();
        entity.Property(e => e.StateCodeSat).HasMaxLength(10).IsRequired();
        entity.Property(e => e.CountryCodeSat).HasMaxLength(10).IsRequired();

        entity.Property(e => e.DistanceCoveredKm).HasPrecision(18, 2);

        entity.HasIndex(e => e.CartaPorteDocumentId);
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class CustomerCorporateAddendaConfiguration : IEntityTypeConfiguration<CustomerCorporateAddenda>
{
    public void Configure(EntityTypeBuilder<CustomerCorporateAddenda> entity)
    {
        entity.ToTable("CustomerCorporateAddendas", "CartaPorteAddenda");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CustomerIdentifier).HasMaxLength(100).IsRequired();
        entity.Property(e => e.VendorNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.PurchaseOrderNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DeliveryRemisionNumber).HasMaxLength(50);
        entity.Property(e => e.DistributionCenterCedis).HasMaxLength(50);

        entity.HasIndex(e => new { e.CompanyId, e.CartaPorteDocumentId }).IsUnique();
    }
}

internal sealed class CorporateAddendaLayoutConfigConfiguration : IEntityTypeConfiguration<CorporateAddendaLayoutConfig>
{
    public void Configure(EntityTypeBuilder<CorporateAddendaLayoutConfig> entity)
    {
        entity.ToTable("CorporateAddendaLayoutConfigs", "CartaPorteAddenda");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CustomerRfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.CustomerName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.XmlSchemaNamespace).HasMaxLength(200);

        entity.HasIndex(e => new { e.CompanyId, e.CustomerRfc }).IsUnique();
    }
}

internal sealed class ThirdPartyCartaPorteValidationConfiguration : IEntityTypeConfiguration<ThirdPartyCartaPorteValidation>
{
    public void Configure(EntityTypeBuilder<ThirdPartyCartaPorteValidation> entity)
    {
        entity.ToTable("ThirdPartyCartaPorteValidations", "CartaPorteAddenda");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ProviderRfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.ProviderBusinessName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.SatUuid).HasMaxLength(50).IsRequired();
        entity.Property(e => e.IdCCP).HasMaxLength(50);
        entity.Property(e => e.SatStatus).HasMaxLength(50).IsRequired();

        entity.Property(e => e.SubtotalFreight).HasPrecision(18, 2);
        entity.Property(e => e.VatTransferred16).HasPrecision(18, 2);
        entity.Property(e => e.VatRetained4).HasPrecision(18, 2);
        entity.Property(e => e.TotalAmount).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.SatUuid }).IsUnique();
    }
}

internal sealed class WarehouseStoreConfiguration : IEntityTypeConfiguration<WarehouseStore>
{
    public void Configure(EntityTypeBuilder<WarehouseStore> entity)
    {
        entity.ToTable("WarehouseStores", "WarehouseInventory");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Code).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Name).HasMaxLength(150).IsRequired();
        entity.Property(e => e.StreetAddress).HasMaxLength(200);
        entity.Property(e => e.City).HasMaxLength(100);
        entity.Property(e => e.State).HasMaxLength(100);
        entity.Property(e => e.Telephone).HasMaxLength(20);
        entity.Property(e => e.ManagerName).HasMaxLength(150);
        entity.Property(e => e.AccountingAccountCode).HasMaxLength(50);

        entity.Property(e => e.StorageCapacityM3).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.Code }).IsUnique();
    }
}

internal sealed class WarehouseStockItemConfiguration : IEntityTypeConfiguration<WarehouseStockItem>
{
    public void Configure(EntityTypeBuilder<WarehouseStockItem> entity)
    {
        entity.ToTable("WarehouseStockItems", "WarehouseInventory");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ProductCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(200).IsRequired();
        entity.Property(e => e.ProductCategory).HasMaxLength(100);
        entity.Property(e => e.UnitOfMeasure).HasMaxLength(20);
        entity.Property(e => e.Aisle).HasMaxLength(20);
        entity.Property(e => e.Rack).HasMaxLength(20);
        entity.Property(e => e.Shelf).HasMaxLength(20);
        entity.Property(e => e.BinLocation).HasMaxLength(20);

        entity.Property(e => e.CurrentPhysicalStock).HasPrecision(18, 4);
        entity.Property(e => e.ReservedStock).HasPrecision(18, 4);
        entity.Property(e => e.AvailableStock).HasPrecision(18, 4);
        entity.Property(e => e.MinimumStock).HasPrecision(18, 4);
        entity.Property(e => e.MaximumStock).HasPrecision(18, 4);
        entity.Property(e => e.ReorderPoint).HasPrecision(18, 4);
        entity.Property(e => e.AverageUnitCost).HasPrecision(18, 4);
        entity.Property(e => e.LastPurchaseCost).HasPrecision(18, 4);
        entity.Property(e => e.WarehouseCode).HasMaxLength(50);
        entity.Ignore(e => e.WarehouseId);
        entity.Ignore(e => e.ProductName);
        entity.Ignore(e => e.FamilyCategory);
        entity.Ignore(e => e.CurrentStock);
        entity.Ignore(e => e.AllocatedStock);
        entity.Ignore(e => e.MinStock);
        entity.Ignore(e => e.MaxStock);
        entity.Ignore(e => e.AverageCostMxn);
        entity.Ignore(e => e.LastCostMxn);
        entity.Ignore(e => e.StorageBinLocation);

        entity.HasIndex(e => new { e.CompanyId, e.WarehouseStoreId, e.ProductCode }).IsUnique();
    }
}

internal sealed class WarehouseInboundReceiptConfiguration : IEntityTypeConfiguration<WarehouseInboundReceipt>
{
    public void Configure(EntityTypeBuilder<WarehouseInboundReceipt> entity)
    {
        entity.ToTable("WarehouseInboundReceipts", "WarehouseInventory");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ReceiptFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.PurchaseOrderFolio).HasMaxLength(50);
        entity.Property(e => e.SupplierRfc).HasMaxLength(20);
        entity.Property(e => e.SupplierName).HasMaxLength(200);
        entity.Property(e => e.SupplierInvoiceOrRemision).HasMaxLength(100);
        entity.Property(e => e.ReceivedByEmployeeName).HasMaxLength(150);
        entity.Property(e => e.Currency).HasMaxLength(10);

        entity.Property(e => e.ExchangeRate).HasPrecision(18, 4);
        entity.Property(e => e.SubtotalAmount).HasPrecision(18, 2);
        entity.Property(e => e.VatAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalAmount).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.ReceiptFolio }).IsUnique();
    }
}

internal sealed class WarehouseInboundItemConfiguration : IEntityTypeConfiguration<WarehouseInboundItem>
{
    public void Configure(EntityTypeBuilder<WarehouseInboundItem> entity)
    {
        entity.ToTable("WarehouseInboundItems", "WarehouseInventory");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ProductCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(200).IsRequired();
        entity.Property(e => e.UnitOfMeasure).HasMaxLength(20);
        entity.Property(e => e.BatchNumber).HasMaxLength(50);
        entity.Property(e => e.SerialNumber).HasMaxLength(50);
        entity.Property(e => e.TargetShelfLocation).HasMaxLength(50);

        entity.Property(e => e.QuantityReceived).HasPrecision(18, 4);
        entity.Property(e => e.UnitCost).HasPrecision(18, 4);
        entity.Property(e => e.TotalCost).HasPrecision(18, 2);

        entity.HasIndex(e => e.WarehouseInboundReceiptId);
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class WarehouseOutboundDispatchConfiguration : IEntityTypeConfiguration<WarehouseOutboundDispatch>
{
    public void Configure(EntityTypeBuilder<WarehouseOutboundDispatch> entity)
    {
        entity.ToTable("WarehouseOutboundDispatches", "WarehouseInventory");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.DispatchFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.VehicleEconomicNumber).HasMaxLength(50);
        entity.Property(e => e.TransferTrackingToken).HasMaxLength(50);
        entity.Property(e => e.RequestedByEmployeeName).HasMaxLength(150);
        entity.Property(e => e.DispatchedByEmployeeName).HasMaxLength(150);

        entity.Property(e => e.TotalCostValue).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.DispatchFolio }).IsUnique();
    }
}
