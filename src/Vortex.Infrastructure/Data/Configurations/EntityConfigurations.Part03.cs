using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class WorkOrderConfiguration : IEntityTypeConfiguration<WorkOrder>
{
    public void Configure(EntityTypeBuilder<WorkOrder> entity)
    {
        entity.ToTable("WorkOrders", "Workshop");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.OrderType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.Property(e => e.UnitEconomicNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.WorkshopName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.FailureReported).HasMaxLength(300);
        entity.Property(e => e.Comments).HasMaxLength(500);

        entity.HasOne(e => e.Costs)
        .WithOne()
        .HasForeignKey<WorkOrderCosts>(c => c.WorkOrderId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasOne(e => e.Schedule)
        .WithOne()
        .HasForeignKey<WorkOrderSchedule>(s => s.WorkOrderId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasMany(e => e.Tasks)
        .WithOne()
        .HasForeignKey(t => t.WorkOrderId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasMany(e => e.Parts)
        .WithOne()
        .HasForeignKey(p => p.WorkOrderId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class WorkOrderCostsConfiguration : IEntityTypeConfiguration<WorkOrderCosts>
{
    public void Configure(EntityTypeBuilder<WorkOrderCosts> entity)
    {
        entity.ToTable("WorkOrderCosts", "Workshop");
        entity.HasKey(e => e.WorkOrderId);
        entity.Property(e => e.LaborCost).HasColumnType("decimal(18,2)");
        entity.Property(e => e.PartsCost).HasColumnType("decimal(18,2)");
        entity.Property(e => e.EstimatedCost).HasColumnType("decimal(18,2)");
        entity.Property(e => e.ApprovedBy).HasMaxLength(100);
    }
}

internal sealed class WorkOrderScheduleConfiguration : IEntityTypeConfiguration<WorkOrderSchedule>
{
    public void Configure(EntityTypeBuilder<WorkOrderSchedule> entity)
    {
        entity.ToTable("WorkOrderSchedules", "Workshop");
        entity.HasKey(e => e.WorkOrderId);
    }
}

internal sealed class WorkOrderTaskConfiguration : IEntityTypeConfiguration<WorkOrderTask>
{
    public void Configure(EntityTypeBuilder<WorkOrderTask> entity)
    {
        entity.ToTable("WorkOrderTasks", "Workshop");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TaskName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.MechanicName).HasMaxLength(150);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EstimatedHours).HasColumnType("decimal(8,2)");
        entity.Property(e => e.ActualHours).HasColumnType("decimal(8,2)");
    }
}

internal sealed class WorkOrderPartConfiguration : IEntityTypeConfiguration<WorkOrderPart>
{
    public void Configure(EntityTypeBuilder<WorkOrderPart> entity)
    {
        entity.ToTable("WorkOrderParts", "Workshop");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.PartCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Quantity).HasColumnType("decimal(12,2)");
        entity.Property(e => e.UnitPrice).HasColumnType("decimal(18,2)");
    }
}

internal sealed class PurchaseOrderConfiguration : IEntityTypeConfiguration<PurchaseOrder>
{
    public void Configure(EntityTypeBuilder<PurchaseOrder> entity)
    {
        entity.ToTable("PurchaseOrders", "Master");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SupplierName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.RequesterName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.WarehouseName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Destination).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Currency).HasMaxLength(10).IsRequired();
        entity.Property(e => e.ExchangeRate).HasColumnType("decimal(18,4)");

        entity.HasOne(e => e.Totals)
        .WithOne(e => e.PurchaseOrder)
        .HasForeignKey<PurchaseOrderTotals>(e => e.PurchaseOrderId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasMany(e => e.Items)
        .WithOne(e => e.PurchaseOrder)
        .HasForeignKey(e => e.PurchaseOrderId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class PurchaseOrderTotalsConfiguration : IEntityTypeConfiguration<PurchaseOrderTotals>
{
    public void Configure(EntityTypeBuilder<PurchaseOrderTotals> entity)
    {
        entity.ToTable("PurchaseOrderTotals", "Master");
        entity.HasKey(e => e.PurchaseOrderId);
        entity.Property(e => e.Subtotal).HasColumnType("decimal(18,2)");
        entity.Property(e => e.Tax).HasColumnType("decimal(18,2)");
        entity.Property(e => e.Total).HasColumnType("decimal(18,2)");
        entity.Property(e => e.ApprovedBy).HasMaxLength(100);
        entity.Property(e => e.ApprovalReason).HasMaxLength(250);
    }
}

internal sealed class PurchaseOrderItemConfiguration : IEntityTypeConfiguration<PurchaseOrderItem>
{
    public void Configure(EntityTypeBuilder<PurchaseOrderItem> entity)
    {
        entity.ToTable("PurchaseOrderItems", "Master");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ProductCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(250).IsRequired();
        entity.Property(e => e.Quantity).HasColumnType("decimal(12,2)");
        entity.Property(e => e.UnitPrice).HasColumnType("decimal(18,4)");
        entity.Property(e => e.TaxPercentage).HasColumnType("decimal(5,2)");
        entity.Property(e => e.Subtotal).HasColumnType("decimal(18,2)");
        entity.Property(e => e.Tax).HasColumnType("decimal(18,2)");
        entity.Property(e => e.Total).HasColumnType("decimal(18,2)");
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
    }
}

internal sealed class InvoiceConfiguration : IEntityTypeConfiguration<Invoice>
{
    public void Configure(EntityTypeBuilder<Invoice> entity)
    {
        entity.ToTable("Invoices", "Billing");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Serie).HasMaxLength(10).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.Property(e => e.InvoiceType).HasMaxLength(20).IsRequired();
        entity.Property(e => e.ClientRfc).HasMaxLength(13).IsRequired();
        entity.Property(e => e.ClientBusinessName).HasMaxLength(250).IsRequired();
        entity.Property(e => e.ClientPostalCode).HasMaxLength(10).IsRequired();
        entity.Property(e => e.ClientTaxRegime).HasMaxLength(10).IsRequired();
        entity.Property(e => e.CfdiUse).HasMaxLength(10).IsRequired();
        entity.Property(e => e.PaymentForm).HasMaxLength(10).IsRequired();
        entity.Property(e => e.PaymentMethod).HasMaxLength(10).IsRequired();
        entity.Property(e => e.Currency).HasMaxLength(10).IsRequired();
        entity.Property(e => e.ExchangeRate).HasColumnType("decimal(18,4)");
        entity.Property(e => e.ExpeditionPlace).HasMaxLength(10).IsRequired();

        entity.HasOne(e => e.Totals)
        .WithOne(t => t.Invoice)
        .HasForeignKey<InvoiceTotals>(t => t.InvoiceId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasMany(e => e.Items)
        .WithOne(i => i.Invoice)
        .HasForeignKey(i => i.InvoiceId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasOne(e => e.CartaPorte)
        .WithOne(c => c.Invoice)
        .HasForeignKey<InvoiceCartaPorte>(c => c.InvoiceId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasOne(e => e.Timbre)
        .WithOne(t => t.Invoice)
        .HasForeignKey<InvoiceTimbre>(t => t.InvoiceId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class InvoiceTotalsConfiguration : IEntityTypeConfiguration<InvoiceTotals>
{
    public void Configure(EntityTypeBuilder<InvoiceTotals> entity)
    {
        entity.ToTable("InvoiceTotals", "Billing");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Subtotal).HasColumnType("decimal(18,2)");
        entity.Property(e => e.Discount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.TaxIvaRate).HasColumnType("decimal(5,4)");
        entity.Property(e => e.TaxIvaAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.RetentionIvaRate).HasColumnType("decimal(5,4)");
        entity.Property(e => e.RetentionIvaAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.Total).HasColumnType("decimal(18,2)");
    }
}

internal sealed class InvoiceItemConfiguration : IEntityTypeConfiguration<InvoiceItem>
{
    public void Configure(EntityTypeBuilder<InvoiceItem> entity)
    {
        entity.ToTable("InvoiceItems", "Billing");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ProductServiceCode).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(250).IsRequired();
        entity.Property(e => e.UnitCode).HasMaxLength(10).IsRequired();
        entity.Property(e => e.Unit).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Quantity).HasColumnType("decimal(12,2)");
        entity.Property(e => e.UnitPrice).HasColumnType("decimal(18,4)");
        entity.Property(e => e.Subtotal).HasColumnType("decimal(18,2)");
        entity.Property(e => e.TaxRate).HasColumnType("decimal(5,4)");
        entity.Property(e => e.TaxAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.RetentionRate).HasColumnType("decimal(5,4)");
        entity.Property(e => e.RetentionAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.Total).HasColumnType("decimal(18,2)");
    }
}

internal sealed class InvoiceCartaPorteConfiguration : IEntityTypeConfiguration<InvoiceCartaPorte>
{
    public void Configure(EntityTypeBuilder<InvoiceCartaPorte> entity)
    {
        entity.ToTable("InvoiceCartaPortes", "Billing");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Version).HasMaxLength(10).IsRequired();
        entity.Property(e => e.IdCcp).HasMaxLength(36).IsRequired();
        entity.Property(e => e.TotalDistanceKm).HasColumnType("decimal(10,2)");
        entity.Property(e => e.OriginLocation).HasMaxLength(200).IsRequired();
        entity.Property(e => e.OriginRfc).HasMaxLength(13).IsRequired();
        entity.Property(e => e.OriginPostalCode).HasMaxLength(10).IsRequired();
        entity.Property(e => e.DestinationLocation).HasMaxLength(200).IsRequired();
        entity.Property(e => e.DestinationRfc).HasMaxLength(13).IsRequired();
        entity.Property(e => e.DestinationPostalCode).HasMaxLength(10).IsRequired();
        entity.Property(e => e.VehiclePlate).HasMaxLength(20).IsRequired();
        entity.Property(e => e.VehicleConfig).HasMaxLength(20).IsRequired();
        entity.Property(e => e.SctPermitType).HasMaxLength(20).IsRequired();
        entity.Property(e => e.SctPermitNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.OperatorName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.OperatorRfc).HasMaxLength(13).IsRequired();
        entity.Property(e => e.OperatorLicense).HasMaxLength(50).IsRequired();
        entity.Property(e => e.GoodsDescription).HasMaxLength(250).IsRequired();
        entity.Property(e => e.WeightInKg).HasColumnType("decimal(12,2)");
    }
}

internal sealed class InvoiceTimbreConfiguration : IEntityTypeConfiguration<InvoiceTimbre>
{
    public void Configure(EntityTypeBuilder<InvoiceTimbre> entity)
    {
        entity.ToTable("InvoiceTimbres", "Billing");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Uuid).HasMaxLength(36).IsRequired();
        entity.Property(e => e.SatCertificateNumber).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CancellationMotive).HasMaxLength(5);
        entity.Property(e => e.CancellationStatus).HasMaxLength(50);
    }
}

internal sealed class SystemCutoverConfiguration : IEntityTypeConfiguration<SystemCutover>
{
    public void Configure(EntityTypeBuilder<SystemCutover> entity)
    {
        entity.ToTable("SystemCutovers", "Master");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ActiveArchitecture).HasMaxLength(150).IsRequired();
        entity.Property(e => e.ExecutedBy).HasMaxLength(100);
        entity.Property(e => e.Notes).HasMaxLength(1000);
        entity.Property(e => e.CreatedBy).HasMaxLength(50).IsRequired();
    }
}
