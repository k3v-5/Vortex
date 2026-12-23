using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class PendingTaskNotificationSummaryRecordConfiguration : IEntityTypeConfiguration<PendingTaskNotificationSummaryRecord>
{
    public void Configure(EntityTypeBuilder<PendingTaskNotificationSummaryRecord> entity)
    {
        entity.ToTable("PendingTaskNotificationSummaryRecords", "Governance");
        entity.HasKey(e => e.Id).HasName("PK_PendingTaskNotificationSummaryRecords");
        entity.Property(e => e.UserLogin).HasMaxLength(80).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(240).IsRequired();
        entity.Property(e => e.LinkUrl).HasMaxLength(180).IsRequired();
        entity.Property(e => e.ScreenCode).HasMaxLength(80).IsRequired();
        entity.Property(e => e.PriorityLevel).HasMaxLength(20).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.UserLogin, e.ScreenCode }).HasDatabaseName("IX_PendingTaskNotification_Company_User_Screen");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class MyScaniaInfoFetchQueueRecordConfiguration : IEntityTypeConfiguration<MyScaniaInfoFetchQueueRecord>
{
    public void Configure(EntityTypeBuilder<MyScaniaInfoFetchQueueRecord> entity)
    {
        entity.ToTable("MyScaniaInfoFetchQueueRecords", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_MyScaniaInfoFetchQueueRecords");
        entity.Property(e => e.ScaniaUnitId).HasMaxLength(30).IsRequired();
        entity.Property(e => e.UnitEconomicNumber).HasMaxLength(40).IsRequired();
        entity.Property(e => e.Vin).HasMaxLength(40).IsRequired();
        entity.Property(e => e.QueueStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.RequestedByUser).HasMaxLength(80).IsRequired();
        entity.Property(e => e.BatchToken).HasMaxLength(60);
        entity.Property(e => e.LastSyncResult).HasMaxLength(200);
        entity.Property(e => e.RejectionReason).HasMaxLength(200);
        entity.HasIndex(e => new { e.CompanyId, e.Vin }).HasDatabaseName("IX_MyScaniaInfoFetchQueueRecords_Company_Vin");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class PurchaseOrderStaggeredApprovalRecordConfiguration : IEntityTypeConfiguration<PurchaseOrderStaggeredApprovalRecord>
{
    public void Configure(EntityTypeBuilder<PurchaseOrderStaggeredApprovalRecord> entity)
    {
        entity.ToTable("PurchaseOrderStaggeredApprovalRecords", "Governance");
        entity.HasKey(e => e.Id).HasName("PK_PurchaseOrderStaggeredApprovalRecords");
        entity.Property(e => e.OrderFolio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.BaseCode).HasMaxLength(40).IsRequired();
        entity.Property(e => e.ProductCode).HasMaxLength(40).IsRequired();
        entity.Property(e => e.ProductName).HasMaxLength(180).IsRequired();
        entity.Property(e => e.SupplierName).HasMaxLength(160).IsRequired();
        entity.Property(e => e.RequesterName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.GeneratedByUser).HasMaxLength(80).IsRequired();
        entity.Property(e => e.AssignedAuthorizerUser).HasMaxLength(80).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.UnitImportAmount).HasPrecision(18, 4);
        entity.Property(e => e.TotalAmount).HasPrecision(18, 4);
        entity.HasIndex(e => new { e.CompanyId, e.OrderFolio, e.ProductCode }).HasDatabaseName("IX_PurchaseOrderStaggeredApproval_Company_Folio_Prod");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class PurchaseOrderPartidaMonitorLegacyRecordConfiguration : IEntityTypeConfiguration<PurchaseOrderPartidaMonitorLegacyRecord>
{
    public void Configure(EntityTypeBuilder<PurchaseOrderPartidaMonitorLegacyRecord> entity)
    {
        entity.ToTable("PurchaseOrderPartidaMonitorLegacyRecords", "Governance");
        entity.HasKey(e => e.Id).HasName("PK_PurchaseOrderPartidaMonitorLegacyRecords");
        entity.Property(e => e.OrderFolio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.ProductCode).HasMaxLength(40).IsRequired();
        entity.Property(e => e.ProductName).HasMaxLength(180).IsRequired();
        entity.Property(e => e.SupplierName).HasMaxLength(160).IsRequired();
        entity.Property(e => e.SupplierEmail).HasMaxLength(160).IsRequired();
        entity.Property(e => e.AdditionalEmail).HasMaxLength(160);
        entity.Property(e => e.RequesterName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.AssignedUser).HasMaxLength(80).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.OrderedQuantity).HasPrecision(18, 4);
        entity.Property(e => e.DeliveredQuantity).HasPrecision(18, 4);
        entity.Property(e => e.TotalAmount).HasPrecision(18, 4);
        entity.HasIndex(e => new { e.CompanyId, e.OrderFolio, e.LineNumber }).HasDatabaseName("IX_PurchaseOrderPartidaMonitor_Company_Folio_Line");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}
