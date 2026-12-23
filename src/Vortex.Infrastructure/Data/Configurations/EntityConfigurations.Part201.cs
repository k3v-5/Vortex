using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class WarehouseItemReceiptConfirmationRecordConfiguration : IEntityTypeConfiguration<WarehouseItemReceiptConfirmationRecord>
{
    public void Configure(EntityTypeBuilder<WarehouseItemReceiptConfirmationRecord> entity)
    {
        entity.ToTable("WarehouseItemReceiptConfirmationRecords", "Warehouse");
        entity.HasKey(e => e.Id).HasName("PK_WarehouseItemReceiptConfirmationRecords");
        entity.Property(e => e.ItemCode).IsRequired().HasMaxLength(60);
        entity.Property(e => e.ProductName).IsRequired().HasMaxLength(200);
        entity.Property(e => e.WarehouseName).IsRequired().HasMaxLength(150);
        entity.Property(e => e.Quantity).HasPrecision(18, 4);
        entity.Property(e => e.UnitCost).HasPrecision(18, 4);
        entity.Property(e => e.TaxAmount).HasPrecision(18, 4);
        entity.Property(e => e.TotalCost).HasPrecision(18, 4);
        entity.Property(e => e.RequesterName).IsRequired().HasMaxLength(150);
        entity.Property(e => e.RequesterEmail).HasMaxLength(200);
        entity.Property(e => e.Destination).HasMaxLength(150);
        entity.Property(e => e.Status).IsRequired().HasMaxLength(30);
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.Property(e => e.ConfirmedReceiverType).HasMaxLength(50);
        entity.Property(e => e.CreatedBy).IsRequired().HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.Status, e.ItemCode })
            .HasDatabaseName("IX_WarehouseItemReceiptConfirmationRecords_CompanyStatusItem");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class WorkshopPartReceiptConfirmationRecordConfiguration : IEntityTypeConfiguration<WorkshopPartReceiptConfirmationRecord>
{
    public void Configure(EntityTypeBuilder<WorkshopPartReceiptConfirmationRecord> entity)
    {
        entity.ToTable("WorkshopPartReceiptConfirmationRecords", "Workshop");
        entity.HasKey(e => e.Id).HasName("PK_WorkshopPartReceiptConfirmationRecords");
        entity.Property(e => e.ItemCode).IsRequired().HasMaxLength(60);
        entity.Property(e => e.ProductName).IsRequired().HasMaxLength(200);
        entity.Property(e => e.WarehouseName).IsRequired().HasMaxLength(150);
        entity.Property(e => e.Quantity).HasPrecision(18, 4);
        entity.Property(e => e.UnitCost).HasPrecision(18, 4);
        entity.Property(e => e.DofExchangeRateApplied).HasPrecision(18, 4);
        entity.Property(e => e.Status).IsRequired().HasMaxLength(30);
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.Property(e => e.ConfirmedReceiverType).HasMaxLength(50);
        entity.Property(e => e.CreatedBy).IsRequired().HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.MaintenanceOrderId, e.Status })
            .HasDatabaseName("IX_WorkshopPartReceiptConfirmationRecords_CompanyOrderStatus");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class CafeteriaTicketConfirmationRecordConfiguration : IEntityTypeConfiguration<CafeteriaTicketConfirmationRecord>
{
    public void Configure(EntityTypeBuilder<CafeteriaTicketConfirmationRecord> entity)
    {
        entity.ToTable("CafeteriaTicketConfirmationRecords", "Payroll");
        entity.HasKey(e => e.Id).HasName("PK_CafeteriaTicketConfirmationRecords");
        entity.Property(e => e.TicketFolio).IsRequired().HasMaxLength(60);
        entity.Property(e => e.WorkerName).IsRequired().HasMaxLength(150);
        entity.Property(e => e.MealAmount).HasPrecision(18, 4);
        entity.Property(e => e.ConfirmedBy).HasMaxLength(100);
        entity.Property(e => e.CreatedBy).IsRequired().HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.IsConfirmed, e.TicketDateUtc })
            .HasDatabaseName("IX_CafeteriaTicketConfirmationRecords_CompanyConfirmedDate");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class InterWarehouseTransferConfirmationRecordConfiguration : IEntityTypeConfiguration<InterWarehouseTransferConfirmationRecord>
{
    public void Configure(EntityTypeBuilder<InterWarehouseTransferConfirmationRecord> entity)
    {
        entity.ToTable("InterWarehouseTransferConfirmationRecords", "Warehouse");
        entity.HasKey(e => e.Id).HasName("PK_InterWarehouseTransferConfirmationRecords");
        entity.Property(e => e.TransferFolio).IsRequired().HasMaxLength(60);
        entity.Property(e => e.DestinationWarehouseName).IsRequired().HasMaxLength(150);
        entity.Property(e => e.ProductName).IsRequired().HasMaxLength(200);
        entity.Property(e => e.SentQuantity).HasPrecision(18, 4);
        entity.Property(e => e.ConfirmedQuantity).HasPrecision(18, 4);
        entity.Property(e => e.Status).IsRequired().HasMaxLength(30);
        entity.Property(e => e.CreatedBy).IsRequired().HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.DestinationWarehouseId, e.Status })
            .HasDatabaseName("IX_InterWarehouseTransferConfirmationRecords_CompanyDestStatus");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class SelfConsumptionFuelTransferRequestRecordConfiguration : IEntityTypeConfiguration<SelfConsumptionFuelTransferRequestRecord>
{
    public void Configure(EntityTypeBuilder<SelfConsumptionFuelTransferRequestRecord> entity)
    {
        entity.ToTable("SelfConsumptionFuelTransferRequestRecords", "FuelManagement");
        entity.HasKey(e => e.Id).HasName("PK_SelfConsumptionFuelTransferRequestRecords");
        entity.Property(e => e.RequestFolio).IsRequired().HasMaxLength(60);
        entity.Property(e => e.DestinationWarehouseName).IsRequired().HasMaxLength(150);
        entity.Property(e => e.RequestedLiters).HasPrecision(18, 4);
        entity.Property(e => e.ConfirmedLiters).HasPrecision(18, 4);
        entity.Property(e => e.Status).IsRequired().HasMaxLength(30);
        entity.Property(e => e.ProcessedBy).HasMaxLength(100);
        entity.Property(e => e.CreatedBy).IsRequired().HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.DestinationWarehouseId, e.Status })
            .HasDatabaseName("IX_SelfConsumptionFuelTransferRequestRecords_CompanyDestStatus");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class ElectronicAccountingTrialBalanceLineRecordConfiguration : IEntityTypeConfiguration<ElectronicAccountingTrialBalanceLineRecord>
{
    public void Configure(EntityTypeBuilder<ElectronicAccountingTrialBalanceLineRecord> entity)
    {
        entity.ToTable("ElectronicAccountingTrialBalanceLineRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_ElectronicAccountingTrialBalanceLineRecords");
        entity.Property(e => e.CompanyRfc).IsRequired().HasMaxLength(20);
        entity.Property(e => e.SendType).IsRequired().HasMaxLength(5);
        entity.Property(e => e.AccountNumber).IsRequired().HasMaxLength(60);
        entity.Property(e => e.AccountName).IsRequired().HasMaxLength(200);
        entity.Property(e => e.SatGroupingCode).HasMaxLength(30);
        entity.Property(e => e.InitialBalance).HasPrecision(18, 4);
        entity.Property(e => e.DebitAmount).HasPrecision(18, 4);
        entity.Property(e => e.CreditAmount).HasPrecision(18, 4);
        entity.Property(e => e.FinalBalance).HasPrecision(18, 4);
        entity.Property(e => e.CreatedBy).IsRequired().HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.PeriodId, e.AccountLevel })
            .HasDatabaseName("IX_ElectronicAccountingTrialBalanceLineRecords_CompanyPeriodLevel");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}
