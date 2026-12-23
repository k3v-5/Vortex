using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class WarehouseCyclicAuditLineCountHistoryConfiguration : IEntityTypeConfiguration<WarehouseCyclicAuditLineCountHistory>
{
    public void Configure(EntityTypeBuilder<WarehouseCyclicAuditLineCountHistory> entity)
    {
        entity.ToTable("WarehouseCyclicAuditLineCountHistories", "WarehouseInventory");
        entity.HasKey(e => e.Id).HasName("PK_WarehouseCyclicAuditLineCountHistories");
        entity.Property(e => e.Count1).HasPrecision(18, 4);
        entity.Property(e => e.Count2).HasPrecision(18, 4);
        entity.Property(e => e.CountedQuantity).HasPrecision(18, 4);
        entity.Property(e => e.CountedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.CyclicAuditId, e.CyclicAuditLineId })
            .HasDatabaseName("IX_WarehouseCyclicAuditLineCountHistories_Comp_Audit_Line");
    }
}

internal sealed class TrafficExpenseAuthorizationRecordConfiguration : IEntityTypeConfiguration<TrafficExpenseAuthorizationRecord>
{
    public void Configure(EntityTypeBuilder<TrafficExpenseAuthorizationRecord> entity)
    {
        entity.ToTable("TrafficExpenseAuthorizationRecords", "TripAdvances");
        entity.HasKey(e => e.Id).HasName("PK_TrafficExpenseAuthorizationRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.OriginCode).HasMaxLength(10).IsRequired();
        entity.Property(e => e.OperatorName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Amount).HasPrecision(18, 2);
        entity.Property(e => e.VoucherCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ConceptName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.TripBitacoraFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.UnitCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CoordinatorName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Observations).HasMaxLength(500).IsRequired();
        entity.Property(e => e.DetailedObservations).HasMaxLength(500).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.OriginCode, e.Status })
            .HasDatabaseName("IX_TrafficExpenseAuthorizationRecords_Comp_Origin_Status");
    }
}
