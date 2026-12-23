using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class WorkshopMasterBitacoraReportRecordConfiguration : IEntityTypeConfiguration<WorkshopMasterBitacoraReportRecord>
{
    public void Configure(EntityTypeBuilder<WorkshopMasterBitacoraReportRecord> entity)
    {
        entity.ToTable("WorkshopMasterBitacoraReportRecords", "Workshop");
        entity.HasKey(e => e.Id).HasName("PK_WorkshopMasterBitacoraReportRecords");
        entity.Property(e => e.WorkOrderFolio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.WorkshopName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UnitEconomicNumber).HasMaxLength(40).IsRequired();
        entity.Property(e => e.TaskName).HasMaxLength(140);
        entity.Property(e => e.MaintenanceType).HasMaxLength(30).IsRequired();
        entity.Property(e => e.TimeBucket).HasMaxLength(30);
        entity.Property(e => e.QuantityCount).HasPrecision(18, 4);
        entity.Property(e => e.TotalCostAmount).HasPrecision(18, 4);
        entity.HasIndex(e => new { e.CompanyId, e.ExecutionDateUtc, e.WorkOrderFolio })
            .HasDatabaseName("IX_WorkshopMasterBitacoraReportRecords_CompanyDateFolio");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class OpenMaintenanceOrderMonitorRecordConfiguration : IEntityTypeConfiguration<OpenMaintenanceOrderMonitorRecord>
{
    public void Configure(EntityTypeBuilder<OpenMaintenanceOrderMonitorRecord> entity)
    {
        entity.ToTable("OpenMaintenanceOrderMonitorRecords", "Workshop");
        entity.HasKey(e => e.Id).HasName("PK_OpenMaintenanceOrderMonitorRecords");
        entity.Property(e => e.UnitEconomicNumber).HasMaxLength(40).IsRequired();
        entity.Property(e => e.WorkshopName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.FailureSummary).HasMaxLength(200);
        entity.Property(e => e.RowBackColorName).HasMaxLength(30).IsRequired();
        entity.Property(e => e.RowForeColorName).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.WorkOrderId })
            .HasDatabaseName("IX_OpenMaintenanceOrderMonitorRecords_CompanyOrder");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class VinTripConsolidationMonitorRecordConfiguration : IEntityTypeConfiguration<VinTripConsolidationMonitorRecord>
{
    public void Configure(EntityTypeBuilder<VinTripConsolidationMonitorRecord> entity)
    {
        entity.ToTable("VinTripConsolidationMonitorRecords", "Master");
        entity.HasKey(e => e.Id).HasName("PK_VinTripConsolidationMonitorRecords");
        entity.Property(e => e.BitacoraFolio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.AssignmentFolio).HasMaxLength(40);
        entity.Property(e => e.CustomerName).HasMaxLength(160);
        entity.Property(e => e.OriginName).HasMaxLength(120);
        entity.Property(e => e.DestinationName).HasMaxLength(120);
        entity.Property(e => e.FreightAmount).HasPrecision(18, 4);
        entity.Property(e => e.ConsolidationStatus).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.VinId, e.VinSeriesNumber, e.BitacoraFolio })
            .HasDatabaseName("IX_VinTripConsolidationMonitorRecords_CompanyVin");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class ClientVendorNettingHeaderRecordConfiguration : IEntityTypeConfiguration<ClientVendorNettingHeaderRecord>
{
    public void Configure(EntityTypeBuilder<ClientVendorNettingHeaderRecord> entity)
    {
        entity.ToTable("ClientVendorNettingHeaderRecords", "Master");
        entity.HasKey(e => e.Id).HasName("PK_ClientVendorNettingHeaderRecords");
        entity.Property(e => e.NettingToken).HasMaxLength(60).IsRequired();
        entity.Property(e => e.ClientName).HasMaxLength(180).IsRequired();
        entity.Property(e => e.SatPaymentForm).HasMaxLength(10).IsRequired();
        entity.Property(e => e.ExchangeRate).HasPrecision(18, 4);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.TotalCustomerApplied).HasPrecision(18, 4);
        entity.Property(e => e.TotalVendorApplied).HasPrecision(18, 4);
        entity.Property(e => e.CfdiUuid).HasMaxLength(64);
        entity.Property(e => e.CancellationMotivo).HasMaxLength(10);
        entity.HasIndex(e => new { e.CompanyId, e.NettingToken })
            .HasDatabaseName("IX_ClientVendorNettingHeaderRecords_CompanyToken");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class ClientVendorNettingDocumentLineRecordConfiguration : IEntityTypeConfiguration<ClientVendorNettingDocumentLineRecord>
{
    public void Configure(EntityTypeBuilder<ClientVendorNettingDocumentLineRecord> entity)
    {
        entity.ToTable("ClientVendorNettingDocumentLineRecords", "Master");
        entity.HasKey(e => e.Id).HasName("PK_ClientVendorNettingDocumentLineRecords");
        entity.Property(e => e.DocumentSide).HasMaxLength(30).IsRequired();
        entity.Property(e => e.DocumentFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.RemainingBalanceBefore).HasPrecision(18, 4);
        entity.Property(e => e.AppliedAmount).HasPrecision(18, 4);
        entity.HasOne(e => e.NettingHeader)
            .WithMany(h => h.Lines)
            .HasForeignKey(e => e.NettingHeaderId)
            .HasConstraintName("FK_ClientVendorNettingDocumentLineRecords_Header")
            .OnDelete(DeleteBehavior.Cascade);
        entity.HasIndex(e => new { e.CompanyId, e.NettingHeaderId, e.DocumentSide })
            .HasDatabaseName("IX_ClientVendorNettingDocumentLineRecords_CompanyHeader");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class PayrollSalarySimulationLegacyRecordConfiguration : IEntityTypeConfiguration<PayrollSalarySimulationLegacyRecord>
{
    public void Configure(EntityTypeBuilder<PayrollSalarySimulationLegacyRecord> entity)
    {
        entity.ToTable("PayrollSalarySimulationLegacyRecords", "Payroll");
        entity.HasKey(e => e.Id).HasName("PK_PayrollSalarySimulationLegacyRecords");
        entity.Property(e => e.WorkerName).HasMaxLength(140).IsRequired();
        entity.Property(e => e.PeriodType).HasMaxLength(30).IsRequired();
        entity.Property(e => e.UmaValue).HasPrecision(18, 4);
        entity.Property(e => e.AguinaldoDays).HasPrecision(18, 4);
        entity.Property(e => e.VacationDays).HasPrecision(18, 4);
        entity.Property(e => e.VacationBonusPercent).HasPrecision(18, 4);
        entity.Property(e => e.DailySalary).HasPrecision(18, 4);
        entity.Property(e => e.IntegrationFactor).HasPrecision(18, 4);
        entity.Property(e => e.IntegratedDailySalary).HasPrecision(18, 4);
        entity.Property(e => e.GrossPeriodIncome).HasPrecision(18, 4);
        entity.Property(e => e.WithheldIsrAmount).HasPrecision(18, 4);
        entity.Property(e => e.ImssWorkerQuota).HasPrecision(18, 4);
        entity.Property(e => e.NetPeriodIncome).HasPrecision(18, 4);
        entity.HasIndex(e => new { e.CompanyId, e.WorkerName, e.PeriodType })
            .HasDatabaseName("IX_PayrollSalarySimulationLegacyRecords_CompanyWorker");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class PayrollReceiptCostCenterAssignmentRecordConfiguration : IEntityTypeConfiguration<PayrollReceiptCostCenterAssignmentRecord>
{
    public void Configure(EntityTypeBuilder<PayrollReceiptCostCenterAssignmentRecord> entity)
    {
        entity.ToTable("PayrollReceiptCostCenterAssignmentRecords", "Payroll");
        entity.HasKey(e => e.Id).HasName("PK_PayrollReceiptCostCenterAssignmentRecords");
        entity.Property(e => e.PayrollNumber).HasMaxLength(40).IsRequired();
        entity.Property(e => e.OperatorName).HasMaxLength(140).IsRequired();
        entity.Property(e => e.ReceiptNetAmount).HasPrecision(18, 4);
        entity.Property(e => e.CostCenterCode).HasMaxLength(40);
        entity.Property(e => e.CostCenterName).HasMaxLength(140);
        entity.HasIndex(e => new { e.CompanyId, e.ReceiptId, e.PayrollNumber })
            .HasDatabaseName("IX_PayrollReceiptCostCenterAssignmentRecords_CompanyReceipt");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}
