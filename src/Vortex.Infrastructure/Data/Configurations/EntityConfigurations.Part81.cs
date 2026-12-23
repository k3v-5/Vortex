using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class FreightInvoicePaymentApplicationConfiguration : IEntityTypeConfiguration<FreightInvoicePaymentApplication>
{
    public void Configure(EntityTypeBuilder<FreightInvoicePaymentApplication> entity)
    {
        entity.ToTable("FreightInvoicePaymentApplications", "Commercial");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.CustomerId, e.ApplicationFolio });
        entity.HasMany(e => e.Details)
        .WithOne(d => d.PaymentApplication)
        .HasForeignKey(d => d.FreightInvoicePaymentApplicationId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class FreightInvoicePaymentApplicationDetailConfiguration : IEntityTypeConfiguration<FreightInvoicePaymentApplicationDetail>
{
    public void Configure(EntityTypeBuilder<FreightInvoicePaymentApplicationDetail> entity)
    {
        entity.ToTable("FreightInvoicePaymentApplicationDetails", "Commercial");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.FreightInvoicePaymentApplicationId, e.FreightInvoiceId });
    }
}

internal sealed class ExtraordinaryExpenseReceiptMasterConfiguration : IEntityTypeConfiguration<ExtraordinaryExpenseReceiptMaster>
{
    public void Configure(EntityTypeBuilder<ExtraordinaryExpenseReceiptMaster> entity)
    {
        entity.ToTable("ExtraordinaryExpenseReceiptMasters", "AuditOperations");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.ReceiptFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.DriverEmployeeId, e.ReceiptDateUtc });
        entity.HasMany(e => e.Details)
        .WithOne(d => d.ReceiptMaster)
        .HasForeignKey(d => d.ReceiptMasterId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class ExtraordinaryExpenseReceiptDetailConfiguration : IEntityTypeConfiguration<ExtraordinaryExpenseReceiptDetail>
{
    public void Configure(EntityTypeBuilder<ExtraordinaryExpenseReceiptDetail> entity)
    {
        entity.ToTable("ExtraordinaryExpenseReceiptDetails", "AuditOperations");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.ReceiptMasterId, e.ExpenseConceptId });
    }
}

internal sealed class TripSettlementAuditLogConfiguration : IEntityTypeConfiguration<TripSettlementAuditLog>
{
    public void Configure(EntityTypeBuilder<TripSettlementAuditLog> entity)
    {
        entity.ToTable("TripSettlementAuditLogs", "AuditOperations");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.AuditFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.TripAssignmentId, e.EventType });
    }
}

internal sealed class TripSettlementCommentConfiguration : IEntityTypeConfiguration<TripSettlementComment>
{
    public void Configure(EntityTypeBuilder<TripSettlementComment> entity)
    {
        entity.ToTable("TripSettlementComments", "AuditOperations");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.TripAssignmentId, e.Category });
    }
}

internal sealed class OperationCancellationReasonConfiguration : IEntityTypeConfiguration<OperationCancellationReason>
{
    public void Configure(EntityTypeBuilder<OperationCancellationReason> entity)
    {
        entity.ToTable("OperationCancellationReasons", "AuditOperations");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.Code }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.ModuleCategory });
    }
}

internal sealed class ReasonToExpenseConceptMappingConfiguration : IEntityTypeConfiguration<ReasonToExpenseConceptMapping>
{
    public void Configure(EntityTypeBuilder<ReasonToExpenseConceptMapping> entity)
    {
        entity.ToTable("ReasonToExpenseConceptMappings", "AuditOperations");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.CancellationReasonId, e.ExpenseConceptId });
    }
}

internal sealed class OperationalStatusAuditLogConfiguration : IEntityTypeConfiguration<OperationalStatusAuditLog>
{
    public void Configure(EntityTypeBuilder<OperationalStatusAuditLog> entity)
    {
        entity.ToTable("OperationalStatusAuditLogs", "AuditOperations");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.EntityType, e.EntityId });
    }
}

internal sealed class OperationalMovementCatalogTypeConfiguration : IEntityTypeConfiguration<OperationalMovementCatalogType>
{
    public void Configure(EntityTypeBuilder<OperationalMovementCatalogType> entity)
    {
        entity.ToTable("OperationalMovementCatalogTypes", "AuditOperations");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.Code }).IsUnique();
    }
}

internal sealed class OperationalAccountMovementConfiguration : IEntityTypeConfiguration<OperationalAccountMovement>
{
    public void Configure(EntityTypeBuilder<OperationalAccountMovement> entity)
    {
        entity.ToTable("OperationalAccountMovements", "AuditOperations");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.MovementFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.MovementDateUtc });
    }
}

internal sealed class AutomaticReplenishmentMovementConfiguration : IEntityTypeConfiguration<AutomaticReplenishmentMovement>
{
    public void Configure(EntityTypeBuilder<AutomaticReplenishmentMovement> entity)
    {
        entity.ToTable("AutomaticReplenishmentMovements", "AuditOperations");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.ReplenishmentFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.CashFundId, e.Status });
    }
}

internal sealed class IndustrialFormulaConfiguration : IEntityTypeConfiguration<IndustrialFormula>
{
    public void Configure(EntityTypeBuilder<IndustrialFormula> entity)
    {
        entity.ToTable("IndustrialFormulas", "IndustrialWarehouse");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.Folio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.Code });
        entity.HasMany(e => e.Details)
        .WithOne(d => d.Formula)
        .HasForeignKey(d => d.FormulaId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class IndustrialFormulaDetailConfiguration : IEntityTypeConfiguration<IndustrialFormulaDetail>
{
    public void Configure(EntityTypeBuilder<IndustrialFormulaDetail> entity)
    {
        entity.ToTable("IndustrialFormulaDetails", "IndustrialWarehouse");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.FormulaId, e.IngredientProductId });
    }
}

internal sealed class ProductionBatchMixConfiguration : IEntityTypeConfiguration<ProductionBatchMix>
{
    public void Configure(EntityTypeBuilder<ProductionBatchMix> entity)
    {
        entity.ToTable("ProductionBatchMixes", "IndustrialWarehouse");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.Folio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.WarehouseId, e.Status });
        entity.HasMany(e => e.Details)
        .WithOne(d => d.Mix)
        .HasForeignKey(d => d.MixId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class ProductionBatchMixDetailConfiguration : IEntityTypeConfiguration<ProductionBatchMixDetail>
{
    public void Configure(EntityTypeBuilder<ProductionBatchMixDetail> entity)
    {
        entity.ToTable("ProductionBatchMixDetails", "IndustrialWarehouse");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.MixId, e.IngredientProductId });
    }
}

internal sealed class ProductKitMasterConfiguration : IEntityTypeConfiguration<ProductKitMaster>
{
    public void Configure(EntityTypeBuilder<ProductKitMaster> entity)
    {
        entity.ToTable("ProductKitMasters", "IndustrialWarehouse");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.KitCode }).IsUnique();
        entity.HasMany(e => e.Items)
        .WithOne(d => d.Kit)
        .HasForeignKey(d => d.KitId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class ProductKitItemConfiguration : IEntityTypeConfiguration<ProductKitItem>
{
    public void Configure(EntityTypeBuilder<ProductKitItem> entity)
    {
        entity.ToTable("ProductKitItems", "IndustrialWarehouse");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.KitId, e.ProductId });
    }
}

internal sealed class WarrantyCardCgiConfiguration : IEntityTypeConfiguration<WarrantyCardCgi>
{
    public void Configure(EntityTypeBuilder<WarrantyCardCgi> entity)
    {
        entity.ToTable("WarrantyCardsCgi", "IndustrialWarehouse");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.CardNumber }).IsUnique();
    }
}

internal sealed class LabelThermalTemplateConfiguration : IEntityTypeConfiguration<LabelThermalTemplate>
{
    public void Configure(EntityTypeBuilder<LabelThermalTemplate> entity)
    {
        entity.ToTable("LabelThermalTemplates", "IndustrialWarehouse");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.TemplateName });
        entity.HasMany(e => e.Fields)
        .WithOne(d => d.Template)
        .HasForeignKey(d => d.TemplateId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class LabelThermalFieldConfiguration : IEntityTypeConfiguration<LabelThermalField>
{
    public void Configure(EntityTypeBuilder<LabelThermalField> entity)
    {
        entity.ToTable("LabelThermalFields", "IndustrialWarehouse");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.TemplateId, e.FieldName });
    }
}

internal sealed class WarehouseReorderReplenishmentConfiguration : IEntityTypeConfiguration<WarehouseReorderReplenishment>
{
    public void Configure(EntityTypeBuilder<WarehouseReorderReplenishment> entity)
    {
        entity.ToTable("WarehouseReorderReplenishments", "IndustrialWarehouse");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.WarehouseId, e.ProductId }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.Status });
    }
}

internal sealed class SpecializedDispatchOrderConfiguration : IEntityTypeConfiguration<SpecializedDispatchOrder>
{
    public void Configure(EntityTypeBuilder<SpecializedDispatchOrder> entity)
    {
        entity.ToTable("SpecializedDispatchOrders", "SpecializedDispatch");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.Folio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.DispatchType, e.Status });
    }
}

internal sealed class ReturnTripOrderConfiguration : IEntityTypeConfiguration<ReturnTripOrder>
{
    public void Configure(EntityTypeBuilder<ReturnTripOrder> entity)
    {
        entity.ToTable("ReturnTripOrders", "SpecializedDispatch");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.Folio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.ReturnStatus });
    }
}

internal sealed class SpecialRouteConfiguration : IEntityTypeConfiguration<SpecialRoute>
{
    public void Configure(EntityTypeBuilder<SpecialRoute> entity)
    {
        entity.ToTable("SpecialRoutes", "SpecializedDispatch");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.RouteCode }).IsUnique();
        entity.HasMany(e => e.Segments)
        .WithOne(d => d.Route)
        .HasForeignKey(d => d.SpecialRouteId)
        .OnDelete(DeleteBehavior.Cascade);
        entity.HasMany(e => e.FuelBenchmarks)
        .WithOne(d => d.Route)
        .HasForeignKey(d => d.SpecialRouteId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class SpecialRouteSegmentConfiguration : IEntityTypeConfiguration<SpecialRouteSegment>
{
    public void Configure(EntityTypeBuilder<SpecialRouteSegment> entity)
    {
        entity.ToTable("SpecialRouteSegments", "SpecializedDispatch");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.SpecialRouteId, e.SegmentOrder });
    }
}

internal sealed class SpecialRouteFuelBenchmarkConfiguration : IEntityTypeConfiguration<SpecialRouteFuelBenchmark>
{
    public void Configure(EntityTypeBuilder<SpecialRouteFuelBenchmark> entity)
    {
        entity.ToTable("SpecialRouteFuelBenchmarks", "SpecializedDispatch");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.SpecialRouteId, e.VehicleFamily });
    }
}

internal sealed class MyScaniaTelemetrySnapshotConfiguration : IEntityTypeConfiguration<MyScaniaTelemetrySnapshot>
{
    public void Configure(EntityTypeBuilder<MyScaniaTelemetrySnapshot> entity)
    {
        entity.ToTable("MyScaniaTelemetrySnapshots", "SpecializedDispatch");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.UnitEconomicNumber });
        entity.HasIndex(e => new { e.CompanyId, e.Vin });
    }
}

internal sealed class UnitBaseReallocationConfiguration : IEntityTypeConfiguration<UnitBaseReallocation>
{
    public void Configure(EntityTypeBuilder<UnitBaseReallocation> entity)
    {
        entity.ToTable("UnitBaseReallocations", "SpecializedDispatch");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.UnitId, e.TargetBaseId });
    }
}
