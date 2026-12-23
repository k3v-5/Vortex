using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class CommercialFreightQuotationConfiguration : IEntityTypeConfiguration<CommercialFreightQuotation>
{
    public void Configure(EntityTypeBuilder<CommercialFreightQuotation> entity)
    {
        entity.ToTable("CommercialFreightQuotations", "CommercialCrm");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.DistanceKm).HasPrecision(12, 2);
        entity.Property(e => e.BaseFreightCharge).HasPrecision(18, 2);
        entity.Property(e => e.EstimatedDieselCost).HasPrecision(18, 2);
        entity.Property(e => e.EstimatedTollsCost).HasPrecision(18, 2);
        entity.Property(e => e.SpecialChargesAmount).HasPrecision(18, 2);
        entity.Property(e => e.MarginPercentage).HasPrecision(6, 2);
        entity.Property(e => e.SubtotalAmount).HasPrecision(18, 2);
        entity.Property(e => e.VatTaxRate).HasPrecision(6, 4);
        entity.Property(e => e.VatTaxAmount).HasPrecision(18, 2);
        entity.Property(e => e.VatRetentionRate).HasPrecision(6, 4);
        entity.Property(e => e.VatRetentionAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalAmount).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.FolioNumber }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.QuotationStatus });
    }
}

internal sealed class CommercialQuotationItemConfiguration : IEntityTypeConfiguration<CommercialQuotationItem>
{
    public void Configure(EntityTypeBuilder<CommercialQuotationItem> entity)
    {
        entity.ToTable("CommercialQuotationItems", "CommercialCrm");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Quantity).HasPrecision(12, 4);
        entity.Property(e => e.UnitPrice).HasPrecision(18, 2);
        entity.Property(e => e.TotalLineAmount).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.CommercialFreightQuotationId });
    }
}

internal sealed class CommercialSalesAgreementConfiguration : IEntityTypeConfiguration<CommercialSalesAgreement>
{
    public void Configure(EntityTypeBuilder<CommercialSalesAgreement> entity)
    {
        entity.ToTable("CommercialSalesAgreements", "CommercialCrm");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AgreedFreightRate).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.AgreementFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.AgreementStatus });
    }
}

internal sealed class CrmActivityScheduleConfiguration : IEntityTypeConfiguration<CrmActivitySchedule>
{
    public void Configure(EntityTypeBuilder<CrmActivitySchedule> entity)
    {
        entity.ToTable("CrmActivitySchedules", "CommercialCrm");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.ScheduledStartUtc });
        entity.HasIndex(e => new { e.CompanyId, e.ActivityStatus });
    }
}

internal sealed class AdvancedInventoryPhysicalAuditConfiguration : IEntityTypeConfiguration<AdvancedInventoryPhysicalAudit>
{
    public void Configure(EntityTypeBuilder<AdvancedInventoryPhysicalAudit> entity)
    {
        entity.ToTable("AdvancedInventoryPhysicalAudits", "WarehouseInventory");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TotalTheoreticalCost).HasPrecision(18, 2);
        entity.Property(e => e.TotalPhysicalCost).HasPrecision(18, 2);
        entity.Property(e => e.TotalCostVariance).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.AuditFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.WarehouseId, e.Status });
    }
}

internal sealed class AdvancedInventoryPhysicalDetailConfiguration : IEntityTypeConfiguration<AdvancedInventoryPhysicalDetail>
{
    public void Configure(EntityTypeBuilder<AdvancedInventoryPhysicalDetail> entity)
    {
        entity.ToTable("AdvancedInventoryPhysicalDetails", "WarehouseInventory");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TheoreticalQuantity).HasPrecision(18, 3);
        entity.Property(e => e.PhysicalCountQuantity).HasPrecision(18, 3);
        entity.Property(e => e.VarianceQuantity).HasPrecision(18, 3);
        entity.Property(e => e.UnitCost).HasPrecision(18, 2);
        entity.Property(e => e.VarianceAmount).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.PhysicalInventoryAuditId });
        entity.HasIndex(e => new { e.CompanyId, e.ProductId });
        entity.HasIndex(e => new { e.CompanyId, e.TagNumber });
    }
}

internal sealed class WarehouseStockTransferConfiguration : IEntityTypeConfiguration<WarehouseStockTransfer>
{
    public void Configure(EntityTypeBuilder<WarehouseStockTransfer> entity)
    {
        entity.ToTable("WarehouseStockTransfers", "WarehouseInventory");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TotalItemsCount).HasPrecision(18, 3);
        entity.Property(e => e.TotalEstimatedCost).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.TransferFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.TransferStatus });
    }
}

internal sealed class WarehouseStockTransferItemConfiguration : IEntityTypeConfiguration<WarehouseStockTransferItem>
{
    public void Configure(EntityTypeBuilder<WarehouseStockTransferItem> entity)
    {
        entity.ToTable("WarehouseStockTransferItems", "WarehouseInventory");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.QuantityShipped).HasPrecision(18, 3);
        entity.Property(e => e.QuantityReceived).HasPrecision(18, 3);
        entity.Property(e => e.VarianceShrinkage).HasPrecision(18, 3);
        entity.Property(e => e.UnitCost).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.WarehouseStockTransferId });
    }
}

internal sealed class UreaTransferDispersionConfiguration : IEntityTypeConfiguration<UreaTransferDispersion>
{
    public void Configure(EntityTypeBuilder<UreaTransferDispersion> entity)
    {
        entity.ToTable("UreaTransferDispersions", "WarehouseInventory");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.LitersDispatched).HasPrecision(18, 2);
        entity.Property(e => e.LiquidDensityGramsCm3).HasPrecision(18, 4);
        entity.Property(e => e.UnitPricePerLiter).HasPrecision(18, 2);
        entity.Property(e => e.TotalCostAmount).HasPrecision(18, 2);
        entity.Property(e => e.VehicleOdometerReading).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.DispersionFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.Status });
    }
}

internal sealed class InventoryValuationBatchConfiguration : IEntityTypeConfiguration<InventoryValuationBatch>
{
    public void Configure(EntityTypeBuilder<InventoryValuationBatch> entity)
    {
        entity.ToTable("InventoryValuationBatches", "WarehouseInventory");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TotalInventoryCostValue).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.BatchFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.WarehouseId, e.ValuationDateUtc });
    }
}

internal sealed class WarehouseProductKitConfiguration : IEntityTypeConfiguration<WarehouseProductKit>
{
    public void Configure(EntityTypeBuilder<WarehouseProductKit> entity)
    {
        entity.ToTable("WarehouseProductKits", "WarehouseInventory");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.EstimatedTotalCost).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.KitCode }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.MaintenanceCategory });
    }
}

internal sealed class WarehouseKitComponentConfiguration : IEntityTypeConfiguration<WarehouseKitComponent>
{
    public void Configure(EntityTypeBuilder<WarehouseKitComponent> entity)
    {
        entity.ToTable("WarehouseKitComponents", "WarehouseInventory");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.RequiredQuantity).HasPrecision(18, 3);
        entity.Property(e => e.UnitCost).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.WarehouseProductKitId });
    }
}

internal sealed class WarehouseAdjustmentReceiptConfiguration : IEntityTypeConfiguration<WarehouseAdjustmentReceipt>
{
    public void Configure(EntityTypeBuilder<WarehouseAdjustmentReceipt> entity)
    {
        entity.ToTable("WarehouseAdjustmentReceipts", "WarehouseInventory");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TotalAmount).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.AdjustmentFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.AdjustmentType, e.Status });
    }
}

internal sealed class WarehouseEvidenceDocumentConfiguration : IEntityTypeConfiguration<WarehouseEvidenceDocument>
{
    public void Configure(EntityTypeBuilder<WarehouseEvidenceDocument> entity)
    {
        entity.ToTable("WarehouseEvidenceDocuments", "WarehouseInventory");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.EntityType, e.EntityId });
        entity.HasIndex(e => new { e.CompanyId, e.DocumentHashSha256 });
    }
}

internal sealed class YardTerminalConfiguration : IEntityTypeConfiguration<YardTerminal>
{
    public void Configure(EntityTypeBuilder<YardTerminal> entity)
    {
        entity.ToTable("YardTerminals", "YardManagement");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Latitude).HasPrecision(18, 6);
        entity.Property(e => e.Longitude).HasPrecision(18, 6);
        entity.Property(e => e.SurfaceSquareMeters).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.TerminalCode }).IsUnique();
    }
}

internal sealed class YardZoneBlockConfiguration : IEntityTypeConfiguration<YardZoneBlock>
{
    public void Configure(EntityTypeBuilder<YardZoneBlock> entity)
    {
        entity.ToTable("YardZoneBlocks", "YardManagement");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.TerminalId, e.BlockCode }).IsUnique();
    }
}

internal sealed class YardParkingBaySlotConfiguration : IEntityTypeConfiguration<YardParkingBaySlot>
{
    public void Configure(EntityTypeBuilder<YardParkingBaySlot> entity)
    {
        entity.ToTable("YardParkingBaySlots", "YardManagement");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.ZoneBlockId, e.SlotNumber }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.OccupancyStatus });
    }
}

internal sealed class YardVehicleStayRecordConfiguration : IEntityTypeConfiguration<YardVehicleStayRecord>
{
    public void Configure(EntityTypeBuilder<YardVehicleStayRecord> entity)
    {
        entity.ToTable("YardVehicleStayRecords", "YardManagement");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.FuelLevelPercentageIn).HasPrecision(18, 2);
        entity.Property(e => e.FuelLevelPercentageOut).HasPrecision(18, 2);
        entity.Property(e => e.OdometerReadingIn).HasPrecision(18, 2);
        entity.Property(e => e.OdometerReadingOut).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.StayFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.TerminalId, e.Status });
        entity.HasIndex(e => new { e.CompanyId, e.EconomicNumber });
    }
}

internal sealed class YardInternalMoveOrderConfiguration : IEntityTypeConfiguration<YardInternalMoveOrder>
{
    public void Configure(EntityTypeBuilder<YardInternalMoveOrder> entity)
    {
        entity.ToTable("YardInternalMoveOrders", "YardManagement");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.MoveFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.StayRecordId, e.MoveStatus });
    }
}

internal sealed class YardManeuverVoucherConfiguration : IEntityTypeConfiguration<YardManeuverVoucher>
{
    public void Configure(EntityTypeBuilder<YardManeuverVoucher> entity)
    {
        entity.ToTable("YardManeuverVouchers", "YardManagement");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AgreedAmount).HasPrecision(18, 2);
        entity.Property(e => e.VatAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalAmount).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.VoucherFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.TerminalId, e.VoucherStatus });
    }
}

internal sealed class YardServiceCatalogConfiguration : IEntityTypeConfiguration<YardServiceCatalog>
{
    public void Configure(EntityTypeBuilder<YardServiceCatalog> entity)
    {
        entity.ToTable("YardServiceCatalogs", "YardManagement");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.BasePrice).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.ServiceCode }).IsUnique();
    }
}

internal sealed class YardServiceExecutionConfiguration : IEntityTypeConfiguration<YardServiceExecution>
{
    public void Configure(EntityTypeBuilder<YardServiceExecution> entity)
    {
        entity.ToTable("YardServiceExecutions", "YardManagement");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Quantity).HasPrecision(18, 2);
        entity.Property(e => e.UnitPrice).HasPrecision(18, 2);
        entity.Property(e => e.TotalCost).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.TerminalId, e.Status });
    }
}

internal sealed class YardInventoryCheckRecordConfiguration : IEntityTypeConfiguration<YardInventoryCheckRecord>
{
    public void Configure(EntityTypeBuilder<YardInventoryCheckRecord> entity)
    {
        entity.ToTable("YardInventoryCheckRecords", "YardManagement");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.StayRecordId });
        entity.HasIndex(e => new { e.CompanyId, e.CheckFolio }).IsUnique();
    }
}

internal sealed class YardManeuverInvoiceReconciliationConfiguration : IEntityTypeConfiguration<YardManeuverInvoiceReconciliation>
{
    public void Configure(EntityTypeBuilder<YardManeuverInvoiceReconciliation> entity)
    {
        entity.ToTable("YardManeuverInvoiceReconciliations", "YardManagement");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.VoucherAmount).HasPrecision(18, 2);
        entity.Property(e => e.InvoicedAmount).HasPrecision(18, 2);
        entity.Property(e => e.VarianceAmount).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.ManeuverVoucherId });
        entity.HasIndex(e => new { e.CompanyId, e.InvoiceUuid });
    }
}
