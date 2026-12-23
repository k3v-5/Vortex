using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class DollyMaintenanceAlertRecordConfiguration : IEntityTypeConfiguration<DollyMaintenanceAlertRecord>
{
    public void Configure(EntityTypeBuilder<DollyMaintenanceAlertRecord> entity)
    {
        entity.ToTable("DollyMaintenanceAlertRecords", "Workshop");
        entity.HasKey(e => e.Id).HasName("PK_DollyMaintenanceAlertRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.DollyNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DollyType).HasMaxLength(20).IsRequired();
        entity.Property(e => e.FifthWheelSlackMm).HasPrecision(18, 4);
        entity.Property(e => e.DrawbarEyeCondition).HasMaxLength(60).IsRequired();
        entity.Property(e => e.SafetyChainsStatus).HasMaxLength(60).IsRequired();
        entity.Property(e => e.AirBrakeResponseMs).HasPrecision(18, 4);
        entity.Property(e => e.OperationalStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.ResolvedBy).HasMaxLength(80);
        entity.HasIndex(e => new { e.CompanyId, e.OperationalStatus, e.IsResolved }).HasDatabaseName("IX_DollyMaintAlert_Comp_Status");
    }
}

internal sealed class TireWarehouseStockLegacyRecordConfiguration : IEntityTypeConfiguration<TireWarehouseStockLegacyRecord>
{
    public void Configure(EntityTypeBuilder<TireWarehouseStockLegacyRecord> entity)
    {
        entity.ToTable("TireWarehouseStockLegacyRecords", "Workshop");
        entity.HasKey(e => e.Id).HasName("PK_TireWarehouseStockLegacyRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.WarehouseName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.SubWarehouseName).HasMaxLength(120);
        entity.Property(e => e.TireCode).HasMaxLength(60).IsRequired();
        entity.Property(e => e.DotSerialNumber).HasMaxLength(60);
        entity.Property(e => e.TireName).HasMaxLength(160).IsRequired();
        entity.Property(e => e.Brand).HasMaxLength(100);
        entity.Property(e => e.SupplierName).HasMaxLength(160);
        entity.Property(e => e.UnitEconomicNumber).HasMaxLength(50);
        entity.Property(e => e.TreadDepthMm).HasPrecision(18, 4);
        entity.Property(e => e.UnitCost).HasPrecision(18, 4);
        entity.Property(e => e.Status).HasMaxLength(40).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.WarehouseId, e.TireCode }).HasDatabaseName("IX_TireWhStockLegacy_Comp_Wh_Code");
    }
}

internal sealed class WorkerCardAssignmentLegacyRecordConfiguration : IEntityTypeConfiguration<WorkerCardAssignmentLegacyRecord>
{
    public void Configure(EntityTypeBuilder<WorkerCardAssignmentLegacyRecord> entity)
    {
        entity.ToTable("WorkerCardAssignmentLegacyRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_WorkerCardAssignmentLegacyRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.CardNumberMasked).HasMaxLength(40).IsRequired();
        entity.Property(e => e.CardLabel).HasMaxLength(120);
        entity.Property(e => e.WorkerName).HasMaxLength(180).IsRequired();
        entity.Property(e => e.AssignedBy).HasMaxLength(80).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.CardId, e.IsActive }).HasDatabaseName("IX_WorkerCardAssign_Comp_Card");
        entity.HasIndex(e => new { e.CompanyId, e.WorkerId, e.IsActive }).HasDatabaseName("IX_WorkerCardAssign_Comp_Worker");
    }
}

internal sealed class InvoiceFreightOrderLinkRecordConfiguration : IEntityTypeConfiguration<InvoiceFreightOrderLinkRecord>
{
    public void Configure(EntityTypeBuilder<InvoiceFreightOrderLinkRecord> entity)
    {
        entity.ToTable("InvoiceFreightOrderLinkRecords", "Billing");
        entity.HasKey(e => e.Id).HasName("PK_InvoiceFreightOrderLinkRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.RelationType).HasMaxLength(40).IsRequired();
        entity.Property(e => e.SourceComponent).HasMaxLength(160);
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.InvoiceId, e.FreightOrderId }).HasDatabaseName("IX_InvOrderLink_Comp_Inv_Ord");
    }
}

internal sealed class ReceivableAgingBucketRecordConfiguration : IEntityTypeConfiguration<ReceivableAgingBucketRecord>
{
    public void Configure(EntityTypeBuilder<ReceivableAgingBucketRecord> entity)
    {
        entity.ToTable("ReceivableAgingBucketRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_ReceivableAgingBucketRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.BucketName).HasMaxLength(80).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.SortOrder }).HasDatabaseName("IX_ReceivableAgingBucket_Comp_Sort");
    }
}
