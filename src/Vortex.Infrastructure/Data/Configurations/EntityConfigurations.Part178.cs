using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class CargoLashingAssignmentRecordConfiguration : IEntityTypeConfiguration<CargoLashingAssignmentRecord>
{
    public void Configure(EntityTypeBuilder<CargoLashingAssignmentRecord> entity)
    {
        entity.ToTable("CargoLashingAssignmentRecords", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_CargoLashingAssignmentRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.LashingType).HasMaxLength(40).IsRequired();
        entity.Property(e => e.DiurnoFactor).HasPrecision(18, 4);
        entity.Property(e => e.NocturnoFactor).HasPrecision(18, 4);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.AssignmentOrderId, e.WorkerId, e.IsDeleted })
            .HasDatabaseName("IX_CargoLashingAssignmentRecords_Company_Assignment_Worker");
    }
}

internal sealed class TripTollBoothAssignmentRecordConfiguration : IEntityTypeConfiguration<TripTollBoothAssignmentRecord>
{
    public void Configure(EntityTypeBuilder<TripTollBoothAssignmentRecord> entity)
    {
        entity.ToTable("TripTollBoothAssignmentRecords", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_TripTollBoothAssignmentRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.RouteLegName).HasMaxLength(150);
        entity.Property(e => e.TollBoothName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.CrossingType).HasMaxLength(60);
        entity.Property(e => e.Amount).HasPrecision(18, 4);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.ValidatedBy).HasMaxLength(100);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.AssignmentOrderId, e.IsDeleted })
            .HasDatabaseName("IX_TripTollBoothAssignmentRecords_Company_Assignment");
    }
}

internal sealed class FleetUnitGroupLinkRecordConfiguration : IEntityTypeConfiguration<FleetUnitGroupLinkRecord>
{
    public void Configure(EntityTypeBuilder<FleetUnitGroupLinkRecord> entity)
    {
        entity.ToTable("FleetUnitGroupLinkRecords", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_FleetUnitGroupLinkRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.UnitEconomicNumber).HasMaxLength(60);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.GroupId, e.UnitId, e.IsDeleted })
            .HasDatabaseName("IX_FleetUnitGroupLinkRecords_Company_Group_Unit");
    }
}

internal sealed class FuelTripAuditRecordConfiguration : IEntityTypeConfiguration<FuelTripAuditRecord>
{
    public void Configure(EntityTypeBuilder<FuelTripAuditRecord> entity)
    {
        entity.ToTable("FuelTripAuditRecords", "Fuel");
        entity.HasKey(e => e.Id).HasName("PK_FuelTripAuditRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.SettlementFolio).HasMaxLength(60).IsRequired();
        entity.Property(e => e.UnitEconomicNumber).HasMaxLength(60).IsRequired();
        entity.Property(e => e.OperatorName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.TotalKmTraveled).HasPrecision(18, 4);
        entity.Property(e => e.TotalLitersLoaded).HasPrecision(18, 4);
        entity.Property(e => e.ActualEfficiencyKmPerLiter).HasPrecision(18, 4);
        entity.Property(e => e.TargetEfficiencyKmPerLiter).HasPrecision(18, 4);
        entity.Property(e => e.EfficiencyVariancePercent).HasPrecision(18, 4);
        entity.Property(e => e.FuelDeductionAmount).HasPrecision(18, 4);
        entity.Property(e => e.FuelBonusAmount).HasPrecision(18, 4);
        entity.Property(e => e.AuditStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.AuditedBy).HasMaxLength(100);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.SettlementId, e.IsDeleted })
            .HasDatabaseName("IX_FuelTripAuditRecords_Company_Settlement");
    }
}
