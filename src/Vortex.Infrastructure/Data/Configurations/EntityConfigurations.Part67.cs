using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class SupplierPriceListItemConfiguration : IEntityTypeConfiguration<SupplierPriceListItem>
{
    public void Configure(EntityTypeBuilder<SupplierPriceListItem> entity)
    {
        entity.ToTable("SupplierPriceListItems", "Procurement");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.SupplyItemCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SupplyItemName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.ManufacturerPartNumber).HasMaxLength(100);
        entity.Property(e => e.BaseListPrice).HasPrecision(18, 2);
        entity.Property(e => e.DiscountPercent).HasPrecision(5, 2);
        entity.Property(e => e.AgreedNetPrice).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasOne(e => e.PriceList).WithMany(p => p.Items).HasForeignKey(e => e.PriceListId).OnDelete(DeleteBehavior.Cascade);
        entity.HasIndex(e => new { e.CompanyId, e.PriceListId, e.SupplyItemCode });
    }
}

internal sealed class OperationalSupplyItemConfiguration : IEntityTypeConfiguration<OperationalSupplyItem>
{
    public void Configure(EntityTypeBuilder<OperationalSupplyItem> entity)
    {
        entity.ToTable("OperationalSupplyItems", "Procurement");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ItemCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Name).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Category).HasMaxLength(50).IsRequired();
        entity.Property(e => e.UnitOfMeasure).HasMaxLength(20).IsRequired();
        entity.Property(e => e.AverageCost).HasPrecision(18, 2);
        entity.Property(e => e.LastPurchasePrice).HasPrecision(18, 2);
        entity.Property(e => e.MinStock).HasPrecision(18, 2);
        entity.Property(e => e.MaxStock).HasPrecision(18, 2);
        entity.Property(e => e.CurrentStock).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.Category, e.ItemCode });
    }
}

internal sealed class SupplyRequisitionConfiguration : IEntityTypeConfiguration<SupplyRequisition>
{
    public void Configure(EntityTypeBuilder<SupplyRequisition> entity)
    {
        entity.ToTable("SupplyRequisitions", "Procurement");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.RequisitionFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.RequestedByWorkerName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Department).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Priority).HasMaxLength(30).IsRequired();
        entity.Property(e => e.TargetUnitEconomicNumber).HasMaxLength(50);
        entity.Property(e => e.EstimatedTotalCost).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.Property(e => e.Justification).HasMaxLength(500);
        entity.HasIndex(e => new { e.CompanyId, e.RequisitionFolio });
    }
}

internal sealed class SupplyRequisitionItemConfiguration : IEntityTypeConfiguration<SupplyRequisitionItem>
{
    public void Configure(EntityTypeBuilder<SupplyRequisitionItem> entity)
    {
        entity.ToTable("SupplyRequisitionItems", "Procurement");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.SupplyItemCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SupplyItemName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.QuantityRequested).HasPrecision(18, 2);
        entity.Property(e => e.QuantityDispensed).HasPrecision(18, 2);
        entity.Property(e => e.EstimatedUnitPrice).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Notes).HasMaxLength(300);
        entity.HasOne(e => e.Requisition).WithMany(r => r.Items).HasForeignKey(e => e.RequisitionId).OnDelete(DeleteBehavior.Cascade);
        entity.HasIndex(e => new { e.CompanyId, e.RequisitionId });
    }
}

internal sealed class DirectWarehouseReceiptConfiguration : IEntityTypeConfiguration<DirectWarehouseReceipt>
{
    public void Configure(EntityTypeBuilder<DirectWarehouseReceipt> entity)
    {
        entity.ToTable("DirectWarehouseReceipts", "Procurement");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ReceiptFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SupplierName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.WarehouseName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.ReferenceDocumentNumber).HasMaxLength(100).IsRequired();
        entity.Property(e => e.TotalAmount).HasPrecision(18, 2);
        entity.Property(e => e.ReasonForDirectEntry).HasMaxLength(200).IsRequired();
        entity.Property(e => e.VehicleEconomicNumber).HasMaxLength(50);
        entity.Property(e => e.ReceivedByWorkerName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.HasIndex(e => new { e.CompanyId, e.ReceiptFolio });
    }
}

internal sealed class SupplierInvoiceMatchRecordConfiguration : IEntityTypeConfiguration<SupplierInvoiceMatchRecord>
{
    public void Configure(EntityTypeBuilder<SupplierInvoiceMatchRecord> entity)
    {
        entity.ToTable("SupplierInvoiceMatchRecords", "Procurement");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.FiscalUuid).HasMaxLength(60).IsRequired();
        entity.Property(e => e.InvoiceSeriesFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SupplierRfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.SupplierName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.PurchaseOrderFolio).HasMaxLength(50);
        entity.Property(e => e.Subtotal).HasPrecision(18, 2);
        entity.Property(e => e.TaxAmount).HasPrecision(18, 2);
        entity.Property(e => e.Total).HasPrecision(18, 2);
        entity.Property(e => e.Currency).HasMaxLength(10).IsRequired();
        entity.Property(e => e.TreasuryPaymentStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.ProofAttachmentFileName).HasMaxLength(200);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.FiscalUuid });
    }
}
internal sealed class TripMasterLogConfiguration : IEntityTypeConfiguration<TripMasterLog>
{
    public void Configure(EntityTypeBuilder<TripMasterLog> entity)
    {
        entity.ToTable("TripMasterLogs", "Logistics");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Series).HasMaxLength(20).IsRequired();
        entity.Property(e => e.UnitEconomicNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.PrimaryOperatorName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.TripType).HasMaxLength(30).IsRequired();
        entity.Property(e => e.MovementType).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Corridor).HasMaxLength(150);
        entity.Property(e => e.OriginTerminal).HasMaxLength(100).IsRequired();
        entity.Property(e => e.DestinationTerminal).HasMaxLength(100).IsRequired();
        entity.Property(e => e.EstimatedTotalKm).HasPrecision(18, 2);
        entity.Property(e => e.EstimatedFuelLiters).HasPrecision(18, 2);
        entity.Property(e => e.OperatorAdvanceAmount).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.HasIndex(e => new { e.CompanyId, e.Folio });
    }
}

internal sealed class TripLogisticsTrackingRecordConfiguration : IEntityTypeConfiguration<TripLogisticsTrackingRecord>
{
    public void Configure(EntityTypeBuilder<TripLogisticsTrackingRecord> entity)
    {
        entity.ToTable("TripLogisticsTrackingRecords", "Logistics");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.FolioBitacora).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CurrentLocation).HasMaxLength(200).IsRequired();
        entity.Property(e => e.OdometerKm).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.SubStatus).HasMaxLength(50);
        entity.Property(e => e.DelayCauseDescription).HasMaxLength(200);
        entity.Property(e => e.Observations).HasMaxLength(1000);
        entity.HasIndex(e => new { e.CompanyId, e.TripMasterLogId });
    }
}

internal sealed class CargoLashingAssignmentConfiguration : IEntityTypeConfiguration<CargoLashingAssignment>
{
    public void Configure(EntityTypeBuilder<CargoLashingAssignment> entity)
    {
        entity.ToTable("CargoLashingAssignments", "Logistics");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.WorkerName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.ShiftType).HasMaxLength(30).IsRequired();
        entity.Property(e => e.DaytimeHours).HasPrecision(18, 2);
        entity.Property(e => e.NighttimeHours).HasPrecision(18, 2);
        entity.Property(e => e.LaborCost).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.HasIndex(e => new { e.CompanyId, e.TripMasterLogId });
    }
}

internal sealed class TripEmptyLegRecordConfiguration : IEntityTypeConfiguration<TripEmptyLegRecord>
{
    public void Configure(EntityTypeBuilder<TripEmptyLegRecord> entity)
    {
        entity.ToTable("TripEmptyLegRecords", "Logistics");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ReasonConcept).HasMaxLength(100).IsRequired();
        entity.Property(e => e.OriginCity).HasMaxLength(100).IsRequired();
        entity.Property(e => e.DestinationCity).HasMaxLength(100).IsRequired();
        entity.Property(e => e.AuthorizedKm).HasPrecision(18, 2);
        entity.Property(e => e.ActualKm).HasPrecision(18, 2);
        entity.Property(e => e.AuthorizedFuelLiters).HasPrecision(18, 2);
        entity.Property(e => e.AuthorizerUser).HasMaxLength(100);
        entity.Property(e => e.JustificationNotes).HasMaxLength(500);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.TripMasterLogId });
    }
}

internal sealed class TripLogCancellationRecordConfiguration : IEntityTypeConfiguration<TripLogCancellationRecord>
{
    public void Configure(EntityTypeBuilder<TripLogCancellationRecord> entity)
    {
        entity.ToTable("TripLogCancellationRecords", "Logistics");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CancellationReason).HasMaxLength(100).IsRequired();
        entity.Property(e => e.DetailedComments).HasMaxLength(1000).IsRequired();
        entity.Property(e => e.PenaltyAmount).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.DictamenNotes).HasMaxLength(500);
        entity.Property(e => e.DictaminedByUser).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.TripMasterLogId });
    }
}

internal sealed class TripFuelConciliationRecordConfiguration : IEntityTypeConfiguration<TripFuelConciliationRecord>
{
    public void Configure(EntityTypeBuilder<TripFuelConciliationRecord> entity)
    {
        entity.ToTable("TripFuelConciliationRecords", "Logistics");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.FuelVoucherFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.GasStationName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Liters).HasPrecision(18, 2);
        entity.Property(e => e.PricePerLiter).HasPrecision(18, 2);
        entity.Property(e => e.TotalAmount).HasPrecision(18, 2);
        entity.Property(e => e.OdometerAtRefuel).HasPrecision(18, 2);
        entity.Property(e => e.ConciliatedBy).HasMaxLength(100);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.HasIndex(e => new { e.CompanyId, e.TripMasterLogId });
    }
}

internal sealed class TripCustomerOrderLinkConfiguration : IEntityTypeConfiguration<TripCustomerOrderLink>
{
    public void Configure(EntityTypeBuilder<TripCustomerOrderLink> entity)
    {
        entity.ToTable("TripCustomerOrderLinks", "Logistics");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CustomerName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.DistributorCode).HasMaxLength(50);
        entity.Property(e => e.GrossWeightKg).HasPrecision(18, 2);
        entity.Property(e => e.DeliveryStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.HasIndex(e => new { e.CompanyId, e.TripMasterLogId });
    }
}

internal sealed class TripEventObservationRecordConfiguration : IEntityTypeConfiguration<TripEventObservationRecord>
{
    public void Configure(EntityTypeBuilder<TripEventObservationRecord> entity)
    {
        entity.ToTable("TripEventObservationRecords", "Logistics");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.EventType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DelayChargedTo).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Notes).HasMaxLength(1000);
        entity.Property(e => e.AttachmentUrl).HasMaxLength(500);
        entity.Property(e => e.CreatedByUser).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.TripMasterLogId });
    }
}
internal sealed class EmptyTripDispatchLogConfiguration : IEntityTypeConfiguration<EmptyTripDispatchLog>
{
    public void Configure(EntityTypeBuilder<EmptyTripDispatchLog> entity)
    {
        entity.ToTable("EmptyTripDispatchLogs", "Logistics");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TripReference).HasMaxLength(50);
        entity.Property(e => e.UnitEconomicNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.PrimaryOperatorName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.HelperOperatorName).HasMaxLength(150);
        entity.Property(e => e.OriginLocalityName).HasMaxLength(150);
        entity.Property(e => e.DestinationLocalityName).HasMaxLength(150);
        entity.Property(e => e.RouteName).HasMaxLength(200);
        entity.Property(e => e.DieselLiters).HasPrecision(18, 2);
        entity.Property(e => e.TotalKm).HasPrecision(18, 2);
        entity.Property(e => e.OperatorAdvance).HasPrecision(18, 2);
        entity.Property(e => e.HelperAdvance).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Observations).HasMaxLength(500);
        entity.HasIndex(e => new { e.CompanyId, e.UnitId, e.ScheduledDepartureUtc });
    }
}
