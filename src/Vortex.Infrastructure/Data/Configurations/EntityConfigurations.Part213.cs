using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class GcExtraordinaryExpenseApprovalRecordConfiguration : IEntityTypeConfiguration<GcExtraordinaryExpenseApprovalRecord>
{
    public void Configure(EntityTypeBuilder<GcExtraordinaryExpenseApprovalRecord> entity)
    {
        entity.ToTable("GcExtraordinaryExpenseApprovalRecords", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_GcExtraordinaryExpenseApprovalRecords");
        entity.Property(e => e.ExpenseConceptName).HasMaxLength(140).IsRequired();
        entity.Property(e => e.OriginCode).HasMaxLength(20).IsRequired();
        entity.Property(e => e.OperatorName).HasMaxLength(160).IsRequired();
        entity.Property(e => e.TripFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.UnitNumber).HasMaxLength(40).IsRequired();
        entity.Property(e => e.RequestedAmount).HasPrecision(18, 4);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.Status, e.ExpenseDateUtc }).HasDatabaseName("IX_GcExtraordinaryExpenseApprovalRecords_CompanyStatusDate");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class WarehouseRecoveryEntryHistoryRecordConfiguration : IEntityTypeConfiguration<WarehouseRecoveryEntryHistoryRecord>
{
    public void Configure(EntityTypeBuilder<WarehouseRecoveryEntryHistoryRecord> entity)
    {
        entity.ToTable("WarehouseRecoveryEntryHistoryRecords", "Master");
        entity.HasKey(e => e.Id).HasName("PK_WarehouseRecoveryEntryHistoryRecords");
        entity.Property(e => e.WarehouseName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.ProductCode).HasMaxLength(60).IsRequired();
        entity.Property(e => e.ArticleDescription).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Quantity).HasPrecision(18, 4);
        entity.Property(e => e.UnitPrice).HasPrecision(18, 4);
        entity.Property(e => e.TotalCost).HasPrecision(18, 4);
        entity.Property(e => e.AuthorizationStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.WarehouseId, e.AuthorizationStatus }).HasDatabaseName("IX_WarehouseRecoveryEntryHistoryRecords_CompanyWhStatus");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class ExtraordinaryExpenseReceiptMasterRecordConfiguration : IEntityTypeConfiguration<ExtraordinaryExpenseReceiptMasterRecord>
{
    public void Configure(EntityTypeBuilder<ExtraordinaryExpenseReceiptMasterRecord> entity)
    {
        entity.ToTable("ExtraordinaryExpenseReceiptMasterRecords", "Executive");
        entity.HasKey(e => e.Id).HasName("PK_ExtraordinaryExpenseReceiptMasterRecords");
        entity.Property(e => e.ExpenseTypeName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.WorkerName).HasMaxLength(160).IsRequired();
        entity.Property(e => e.LoadTag).HasMaxLength(80);
        entity.Property(e => e.Amount).HasPrecision(18, 4);
        entity.Property(e => e.ReceiptFolio).HasMaxLength(60);
        entity.Property(e => e.GeneratedBy).HasMaxLength(100);
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.ExpenseTypeId, e.ReceiptFolio }).HasDatabaseName("IX_ExtraordinaryExpenseReceiptMasterRecords_CompanyTypeReceipt");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class DynamicReportChartConfigRecordConfiguration : IEntityTypeConfiguration<DynamicReportChartConfigRecord>
{
    public void Configure(EntityTypeBuilder<DynamicReportChartConfigRecord> entity)
    {
        entity.ToTable("DynamicReportChartConfigRecords", "Master");
        entity.HasKey(e => e.Id).HasName("PK_DynamicReportChartConfigRecords");
        entity.Property(e => e.ChartTitle).HasMaxLength(160).IsRequired();
        entity.Property(e => e.ChartType).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Dimension).HasMaxLength(20).IsRequired();
        entity.Property(e => e.XAxisColumns).HasMaxLength(200).IsRequired();
        entity.Property(e => e.YAxisColumns).HasMaxLength(200).IsRequired();
        entity.Property(e => e.JsonData).HasMaxLength(4000).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.ReportGeneratorId }).HasDatabaseName("IX_DynamicReportChartConfigRecords_CompanyReport");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class ExecutiveKpiChartSeriesRecordConfiguration : IEntityTypeConfiguration<ExecutiveKpiChartSeriesRecord>
{
    public void Configure(EntityTypeBuilder<ExecutiveKpiChartSeriesRecord> entity)
    {
        entity.ToTable("ExecutiveKpiChartSeriesRecords", "Executive");
        entity.HasKey(e => e.Id).HasName("PK_ExecutiveKpiChartSeriesRecords");
        entity.Property(e => e.StoredProcedureKey).HasMaxLength(100).IsRequired();
        entity.Property(e => e.ChartTitle).HasMaxLength(160).IsRequired();
        entity.Property(e => e.CategoryLabel).HasMaxLength(120).IsRequired();
        entity.Property(e => e.SeriesName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.MetricValue).HasPrecision(18, 4);
        entity.Property(e => e.CurrencyCode).HasMaxLength(10).IsRequired();
        entity.Property(e => e.PeriodLabel).HasMaxLength(40).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.StoredProcedureKey, e.DisplayOrder }).HasDatabaseName("IX_ExecutiveKpiChartSeriesRecords_CompanySpOrder");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class UserKpiChartAssignmentRecordConfiguration : IEntityTypeConfiguration<UserKpiChartAssignmentRecord>
{
    public void Configure(EntityTypeBuilder<UserKpiChartAssignmentRecord> entity)
    {
        entity.ToTable("UserKpiChartAssignmentRecords", "Payroll");
        entity.HasKey(e => e.Id).HasName("PK_UserKpiChartAssignmentRecords");
        entity.Property(e => e.TargetUserName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.ProfileName).HasMaxLength(80).IsRequired();
        entity.Property(e => e.KpiChartCode).HasMaxLength(100).IsRequired();
        entity.Property(e => e.KpiChartName).HasMaxLength(160).IsRequired();
        entity.Property(e => e.AssignedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.TargetUserId, e.KpiChartId }).HasDatabaseName("IX_UserKpiChartAssignmentRecords_CompanyUserKpi");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}
