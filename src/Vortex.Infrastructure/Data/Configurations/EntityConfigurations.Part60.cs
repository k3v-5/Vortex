using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class ShippingOrderPricingItemConfiguration : IEntityTypeConfiguration<ShippingOrderPricingItem>
{
    public void Configure(EntityTypeBuilder<ShippingOrderPricingItem> entity)
    {
        entity.ToTable("ShippingOrderPricingItems", "ShippingOrders");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.OrderFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ChargeConceptCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ChargeConceptDescription).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Subtotal).HasPrecision(18, 2);
        entity.Property(e => e.TaxIva).HasPrecision(18, 2);
        entity.Property(e => e.TaxIvaPercentage).HasPrecision(5, 2).HasDefaultValue(16.0m);
        entity.Property(e => e.TaxRetIva).HasPrecision(18, 2);
        entity.Property(e => e.TaxRetIvaPercentage).HasPrecision(5, 2).HasDefaultValue(4.0m);
        entity.Property(e => e.TotalAmount).HasPrecision(18, 2);
        entity.Property(e => e.Currency).HasMaxLength(10).HasDefaultValue("MXN");
        entity.Property(e => e.ExchangeRate).HasPrecision(18, 4).HasDefaultValue(1.0m);
        entity.Property(e => e.PricingStatus).HasMaxLength(30).HasDefaultValue("ACTIVE");
        entity.Property(e => e.ModificationReason).HasMaxLength(500);
        entity.HasIndex(e => new { e.CompanyId, e.ShippingOrderId });
    }
}

internal sealed class ShippingOrderPricingHistoryConfiguration : IEntityTypeConfiguration<ShippingOrderPricingHistory>
{
    public void Configure(EntityTypeBuilder<ShippingOrderPricingHistory> entity)
    {
        entity.ToTable("ShippingOrderPricingHistories", "ShippingOrders");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.PreviousSubtotal).HasPrecision(18, 2);
        entity.Property(e => e.NewSubtotal).HasPrecision(18, 2);
        entity.Property(e => e.PreviousTotal).HasPrecision(18, 2);
        entity.Property(e => e.NewTotal).HasPrecision(18, 2);
        entity.Property(e => e.DeltaAmount).HasPrecision(18, 2);
        entity.Property(e => e.ChangeReason).HasMaxLength(500).IsRequired();
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.Property(e => e.AuthorizationStatus).HasMaxLength(30).HasDefaultValue("APPROVED");
        entity.HasIndex(e => new { e.CompanyId, e.ShippingOrderId });
    }
}

internal sealed class ShippingOrderSpecializedProductConfiguration : IEntityTypeConfiguration<ShippingOrderSpecializedProduct>
{
    public void Configure(EntityTypeBuilder<ShippingOrderSpecializedProduct> entity)
    {
        entity.ToTable("ShippingOrderSpecializedProducts", "ShippingOrders");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ProductName).HasMaxLength(250).IsRequired();
        entity.Property(e => e.SatProductCode).HasMaxLength(50);
        entity.Property(e => e.TariffFraction).HasMaxLength(50);
        entity.Property(e => e.Quantity).HasPrecision(18, 4);
        entity.Property(e => e.UnitOfMeasure).HasMaxLength(20).HasDefaultValue("H87");
        entity.Property(e => e.GrossWeightKg).HasPrecision(18, 2);
        entity.Property(e => e.NetWeightKg).HasPrecision(18, 2);
        entity.Property(e => e.PackagingType).HasMaxLength(50).HasDefaultValue("PALLET");
        entity.Property(e => e.HazardousMaterialCode).HasMaxLength(50);
        entity.Property(e => e.CargoSector).HasMaxLength(50).HasDefaultValue("GENERAL");
        entity.HasIndex(e => new { e.CompanyId, e.ShippingOrderId });
    }
}

internal sealed class CofeprisSanitarySectorDetailConfiguration : IEntityTypeConfiguration<CofeprisSanitarySectorDetail>
{
    public void Configure(EntityTypeBuilder<CofeprisSanitarySectorDetail> entity)
    {
        entity.ToTable("CofeprisSanitarySectorDetails", "ShippingOrders");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.SanitaryRegistrationNumber).HasMaxLength(100).IsRequired();
        entity.Property(e => e.BatchNumber).HasMaxLength(100).IsRequired();
        entity.Property(e => e.RequiredTemperatureMinC).HasPrecision(6, 2);
        entity.Property(e => e.RequiredTemperatureMaxC).HasPrecision(6, 2);
        entity.Property(e => e.PharmaceuticalForm).HasMaxLength(100);
        entity.Property(e => e.IssuingLaboratory).HasMaxLength(200);
        entity.HasIndex(e => new { e.CompanyId, e.ShippingOrderId, e.ProductId });
    }
}

internal sealed class InternationalBondedCargoDetailConfiguration : IEntityTypeConfiguration<InternationalBondedCargoDetail>
{
    public void Configure(EntityTypeBuilder<InternationalBondedCargoDetail> entity)
    {
        entity.ToTable("InternationalBondedCargoDetails", "ShippingOrders");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CustomsDeclarationNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CustomsOfficeCode).HasMaxLength(10).HasDefaultValue("240");
        entity.Property(e => e.CustomsBrokerPatent).HasMaxLength(20);
        entity.Property(e => e.CustomsRegimeCode).HasMaxLength(10).HasDefaultValue("A1");
        entity.Property(e => e.CountryOfOrigin).HasMaxLength(50).HasDefaultValue("USA");
        entity.Property(e => e.DeclaredCustomsValueUsd).HasPrecision(18, 2);
        entity.Property(e => e.UsCustomsManifestUuid).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.ShippingOrderId, e.ProductId });
    }
}

internal sealed class SpecializedTankerCargoDetailConfiguration : IEntityTypeConfiguration<SpecializedTankerCargoDetail>
{
    public void Configure(EntityTypeBuilder<SpecializedTankerCargoDetail> entity)
    {
        entity.ToTable("SpecializedTankerCargoDetails", "ShippingOrders");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TankerType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.VaporPressurePsi).HasPrecision(8, 2);
        entity.Property(e => e.WashCertificateFolio).HasMaxLength(100).IsRequired();
        entity.Property(e => e.WashingStationName).HasMaxLength(200);
        entity.Property(e => e.DomeSecuritySeal1).HasMaxLength(50);
        entity.Property(e => e.DischargeValveSecuritySeal).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.ShippingOrderId, e.ProductId });
    }
}

internal sealed class OrderPickupStopConfiguration : IEntityTypeConfiguration<OrderPickupStop>
{
    public void Configure(EntityTypeBuilder<OrderPickupStop> entity)
    {
        entity.ToTable("OrderPickupStops", "ShippingOrders");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.FacilityName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Address).HasMaxLength(300).IsRequired();
        entity.Property(e => e.PostalCode).HasMaxLength(10);
        entity.Property(e => e.City).HasMaxLength(100);
        entity.Property(e => e.State).HasMaxLength(100);
        entity.Property(e => e.ContactPerson).HasMaxLength(150);
        entity.Property(e => e.ContactPhone).HasMaxLength(50);
        entity.Property(e => e.StopStatus).HasMaxLength(30).HasDefaultValue("PENDING");
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.HasIndex(e => new { e.CompanyId, e.ShippingOrderId });
    }
}

internal sealed class OrderPickupProductItemConfiguration : IEntityTypeConfiguration<OrderPickupProductItem>
{
    public void Configure(EntityTypeBuilder<OrderPickupProductItem> entity)
    {
        entity.ToTable("OrderPickupProductItems", "ShippingOrders");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.PickedUpQuantity).HasPrecision(18, 4);
        entity.Property(e => e.PickedUpWeightKg).HasPrecision(18, 2);
        entity.Property(e => e.SealNumber).HasMaxLength(50);
        entity.Property(e => e.ReceptionEvidenceFolio).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.PickupStopId });
    }
}

internal sealed class WarehouseLocationConfiguration : IEntityTypeConfiguration<WarehouseLocation>
{
    public void Configure(EntityTypeBuilder<WarehouseLocation> entity)
    {
        entity.ToTable("WarehouseLocations", "Inventory");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.WarehouseCode).HasMaxLength(30).IsRequired();
        entity.Property(e => e.WarehouseName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.WarehouseType).HasMaxLength(50).HasDefaultValue("CENTRAL");
        entity.Property(e => e.Address).HasMaxLength(250);
        entity.Property(e => e.City).HasMaxLength(100);
        entity.Property(e => e.State).HasMaxLength(100);
        entity.Property(e => e.Status).HasMaxLength(30).HasDefaultValue("ACTIVE");
        entity.HasIndex(e => new { e.CompanyId, e.WarehouseCode });
    }
}

internal sealed class WarehousePartItemConfiguration : IEntityTypeConfiguration<WarehousePartItem>
{
    public void Configure(EntityTypeBuilder<WarehousePartItem> entity)
    {
        entity.ToTable("WarehousePartItems", "Inventory");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.WarehouseCode).HasMaxLength(30);
        entity.Property(e => e.PartNumber).HasMaxLength(60).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Category).HasMaxLength(50).HasDefaultValue("GENERAL");
        entity.Property(e => e.CurrentStock).HasPrecision(18, 4);
        entity.Property(e => e.MinimumStock).HasPrecision(18, 4);
        entity.Property(e => e.MaximumStock).HasPrecision(18, 4);
        entity.Property(e => e.ReorderPoint).HasPrecision(18, 4);
        entity.Property(e => e.AverageUnitCost).HasPrecision(18, 4);
        entity.Property(e => e.LastPurchasePrice).HasPrecision(18, 4);
        entity.Property(e => e.Currency).HasMaxLength(10).HasDefaultValue("MXN");
        entity.Property(e => e.BinLocation).HasMaxLength(50);
        entity.Property(e => e.UnitOfMeasure).HasMaxLength(20).HasDefaultValue("PZA");
        entity.Property(e => e.ConsignmentVendorName).HasMaxLength(150);
        entity.HasIndex(e => new { e.CompanyId, e.WarehouseId, e.PartNumber });
    }
}

internal sealed class WarehouseRequisitionConfiguration : IEntityTypeConfiguration<WarehouseRequisition>
{
    public void Configure(EntityTypeBuilder<WarehouseRequisition> entity)
    {
        entity.ToTable("WarehouseRequisitions", "Inventory");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.RequisitionFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.WorkOrderFolio).HasMaxLength(50);
        entity.Property(e => e.UnitEconomicNumber).HasMaxLength(30);
        entity.Property(e => e.RequestedBy).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Priority).HasMaxLength(30).HasDefaultValue("NORMAL");
        entity.Property(e => e.RequisitionStatus).HasMaxLength(30).HasDefaultValue("PENDING_APPROVAL");
        entity.Property(e => e.TotalEstimatedCost).HasPrecision(18, 2);
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.Property(e => e.AuthorizedBy).HasMaxLength(150);
        entity.HasIndex(e => new { e.CompanyId, e.WarehouseId });
    }
}

internal sealed class WarehouseRequisitionItemConfiguration : IEntityTypeConfiguration<WarehouseRequisitionItem>
{
    public void Configure(EntityTypeBuilder<WarehouseRequisitionItem> entity)
    {
        entity.ToTable("WarehouseRequisitionItems", "Inventory");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.PartNumber).HasMaxLength(60).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(200);
        entity.Property(e => e.RequestedQuantity).HasPrecision(18, 4);
        entity.Property(e => e.DispatchedQuantity).HasPrecision(18, 4);
        entity.Property(e => e.UnitCost).HasPrecision(18, 4);
        entity.Property(e => e.LineTotal).HasPrecision(18, 2);
        entity.Property(e => e.ItemStatus).HasMaxLength(30).HasDefaultValue("PENDING");
        entity.HasIndex(e => new { e.CompanyId, e.RequisitionId });
    }
}

internal sealed class WarehouseStockMovementConfiguration : IEntityTypeConfiguration<WarehouseStockMovement>
{
    public void Configure(EntityTypeBuilder<WarehouseStockMovement> entity)
    {
        entity.ToTable("WarehouseStockMovements", "Inventory");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.MovementFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.MovementType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.PartNumber).HasMaxLength(60).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(200);
        entity.Property(e => e.Quantity).HasPrecision(18, 4);
        entity.Property(e => e.UnitCost).HasPrecision(18, 4);
        entity.Property(e => e.TotalAmount).HasPrecision(18, 2);
        entity.Property(e => e.ReferenceFolio).HasMaxLength(60);
        entity.Property(e => e.SerialNumber).HasMaxLength(100);
        entity.Property(e => e.RecipientPerson).HasMaxLength(150);
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.HasIndex(e => new { e.CompanyId, e.WarehouseId, e.MovementDateUtc });
    }
}

internal sealed class WarehouseMaterialRecoveryConfiguration : IEntityTypeConfiguration<WarehouseMaterialRecovery>
{
    public void Configure(EntityTypeBuilder<WarehouseMaterialRecovery> entity)
    {
        entity.ToTable("WarehouseMaterialRecoveries", "Inventory");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.RecoveryFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.OriginalPartNumber).HasMaxLength(60);
        entity.Property(e => e.RecoveredDescription).HasMaxLength(200);
        entity.Property(e => e.OriginUnitEconomicNumber).HasMaxLength(30);
        entity.Property(e => e.RecoveryCondition).HasMaxLength(40).HasDefaultValue("REMANUFACTURABLE");
        entity.Property(e => e.AssignedValuationAmount).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(30).HasDefaultValue("REGISTERED");
        entity.Property(e => e.InspectionTechnician).HasMaxLength(150);
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.HasIndex(e => new { e.CompanyId, e.WarehouseId });
    }
}

internal sealed class WarehouseInterTransferConfiguration : IEntityTypeConfiguration<WarehouseInterTransfer>
{
    public void Configure(EntityTypeBuilder<WarehouseInterTransfer> entity)
    {
        entity.ToTable("WarehouseInterTransfers", "Inventory");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TransferFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SourceWarehouseName).HasMaxLength(150);
        entity.Property(e => e.DestinationWarehouseName).HasMaxLength(150);
        entity.Property(e => e.TransferStatus).HasMaxLength(30).HasDefaultValue("REQUESTED");
        entity.Property(e => e.CarrierPersonOrUnit).HasMaxLength(100);
        entity.Property(e => e.TotalTransferCost).HasPrecision(18, 2);
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.HasIndex(e => new { e.CompanyId, e.SourceWarehouseId, e.DestinationWarehouseId });
    }
}

internal sealed class WarehouseConsignmentReconciliationConfiguration : IEntityTypeConfiguration<WarehouseConsignmentReconciliation>
{
    public void Configure(EntityTypeBuilder<WarehouseConsignmentReconciliation> entity)
    {
        entity.ToTable("WarehouseConsignmentReconciliations", "Inventory");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ReconciliationFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.VendorName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.VendorInvoiceFolio).HasMaxLength(50);
        entity.Property(e => e.TotalPartsConsumed).HasPrecision(18, 4);
        entity.Property(e => e.TotalAmountPayable).HasPrecision(18, 2);
        entity.Property(e => e.ReconciliationStatus).HasMaxLength(30).HasDefaultValue("DRAFT");
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.HasIndex(e => new { e.CompanyId, e.WarehouseId, e.VendorId });
    }
}
