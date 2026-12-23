using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class PettyCashMovementAuthRecordConfiguration : IEntityTypeConfiguration<PettyCashMovementAuthRecord>
{
    public void Configure(EntityTypeBuilder<PettyCashMovementAuthRecord> entity)
    {
        entity.ToTable("PettyCashMovementAuthRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_PettyCashMovementAuthRecords");
        entity.Property(e => e.MovementFolio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.PettyCashBoxName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.ApplicantName).HasMaxLength(140).IsRequired();
        entity.Property(e => e.ConceptName).HasMaxLength(140);
        entity.Property(e => e.Amount).HasPrecision(18, 4);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Observations).HasMaxLength(250);
        entity.Property(e => e.DecisionBy).HasMaxLength(80);
        entity.HasIndex(e => new { e.CompanyId, e.MovementDateUtc, e.MovementFolio })
            .HasDatabaseName("IX_PettyCashMovementAuthRecords_CompanyFolio");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class PettyCashVoucherClearanceRecordConfiguration : IEntityTypeConfiguration<PettyCashVoucherClearanceRecord>
{
    public void Configure(EntityTypeBuilder<PettyCashVoucherClearanceRecord> entity)
    {
        entity.ToTable("PettyCashVoucherClearanceRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_PettyCashVoucherClearanceRecords");
        entity.Property(e => e.MovementFolio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.PettyCashBoxName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.ApplicantName).HasMaxLength(140).IsRequired();
        entity.Property(e => e.ConceptName).HasMaxLength(140);
        entity.Property(e => e.RequestedAmount).HasPrecision(18, 4);
        entity.Property(e => e.VerifiedAmount).HasPrecision(18, 4);
        entity.Property(e => e.Status).HasMaxLength(40).IsRequired();
        entity.Property(e => e.PayrollAdjustmentType).HasMaxLength(40);
        entity.Property(e => e.PolicyNumber).HasMaxLength(50);
        entity.Property(e => e.ClearanceActionNote).HasMaxLength(250);
        entity.HasIndex(e => new { e.CompanyId, e.PettyCashBoxId, e.MovementFolio })
            .HasDatabaseName("IX_PettyCashVoucherClearanceRecords_CompanyBoxFolio");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class PettyCashDeliveryConfirmationRecordConfiguration : IEntityTypeConfiguration<PettyCashDeliveryConfirmationRecord>
{
    public void Configure(EntityTypeBuilder<PettyCashDeliveryConfirmationRecord> entity)
    {
        entity.ToTable("PettyCashDeliveryConfirmationRecords", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_PettyCashDeliveryConfirmationRecords");
        entity.Property(e => e.MovementFolio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.PettyCashBoxName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.BeneficiaryName).HasMaxLength(140).IsRequired();
        entity.Property(e => e.ConceptName).HasMaxLength(140);
        entity.Property(e => e.Amount).HasPrecision(18, 4);
        entity.Property(e => e.DeliveryStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.ConfirmedBy).HasMaxLength(80);
        entity.HasIndex(e => new { e.CompanyId, e.MovementDateUtc, e.MovementFolio })
            .HasDatabaseName("IX_PettyCashDeliveryConfirmationRecords_CompanyFolio");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class PettyCashReplenishmentHistoryRecordConfiguration : IEntityTypeConfiguration<PettyCashReplenishmentHistoryRecord>
{
    public void Configure(EntityTypeBuilder<PettyCashReplenishmentHistoryRecord> entity)
    {
        entity.ToTable("PettyCashReplenishmentHistoryRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_PettyCashReplenishmentHistoryRecords");
        entity.Property(e => e.MovementFolio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.PettyCashBoxName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.ReplenishmentBatchFolio).HasMaxLength(50);
        entity.Property(e => e.BeneficiaryName).HasMaxLength(140).IsRequired();
        entity.Property(e => e.Amount).HasPrecision(18, 4);
        entity.Property(e => e.ReplenishmentStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.DecisionBy).HasMaxLength(80);
        entity.HasIndex(e => new { e.CompanyId, e.MovementDateUtc, e.MovementFolio })
            .HasDatabaseName("IX_PettyCashReplenishmentHistoryRecords_CompanyFolio");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class PettyCashReplenishmentQueueRecordConfiguration : IEntityTypeConfiguration<PettyCashReplenishmentQueueRecord>
{
    public void Configure(EntityTypeBuilder<PettyCashReplenishmentQueueRecord> entity)
    {
        entity.ToTable("PettyCashReplenishmentQueueRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_PettyCashReplenishmentQueueRecords");
        entity.Property(e => e.MovementFolio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.PettyCashBoxName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.BeneficiaryName).HasMaxLength(140).IsRequired();
        entity.Property(e => e.ConceptName).HasMaxLength(140);
        entity.Property(e => e.Amount).HasPrecision(18, 4);
        entity.Property(e => e.AuthorizationStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.ReplenishmentMode).HasMaxLength(30).IsRequired();
        entity.Property(e => e.ReplenishmentBatchFolio).HasMaxLength(50);
        entity.Property(e => e.ReplenishedBy).HasMaxLength(80);
        entity.HasIndex(e => new { e.CompanyId, e.IsReplenished, e.MovementFolio })
            .HasDatabaseName("IX_PettyCashReplenishmentQueueRecords_CompanyModeFolio");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}
