using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class PettyCashReplenishmentRequestRecordConfiguration : IEntityTypeConfiguration<PettyCashReplenishmentRequestRecord>
{
    public void Configure(EntityTypeBuilder<PettyCashReplenishmentRequestRecord> entity)
    {
        entity.ToTable("PettyCashReplenishmentRequestRecords", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_PettyCashReplenishmentRequestRecords");
        entity.Property(e => e.MovementFolio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.PettyCashBoxName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.ApplicantName).HasMaxLength(140).IsRequired();
        entity.Property(e => e.VerifiedAmount).HasPrecision(18, 4);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.PaymentMethod).HasMaxLength(40).IsRequired();
        entity.Property(e => e.RequestToken).HasMaxLength(60);
        entity.Property(e => e.RequestedBy).HasMaxLength(80);
        entity.HasIndex(e => new { e.CompanyId, e.MovementDateUtc, e.MovementFolio })
            .HasDatabaseName("IX_PettyCashReplenishmentRequestRecords_CompanyFolio");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class PettyCashReplenishmentReleaseRecordConfiguration : IEntityTypeConfiguration<PettyCashReplenishmentReleaseRecord>
{
    public void Configure(EntityTypeBuilder<PettyCashReplenishmentReleaseRecord> entity)
    {
        entity.ToTable("PettyCashReplenishmentReleaseRecords", "Executive");
        entity.HasKey(e => e.Id).HasName("PK_PettyCashReplenishmentReleaseRecords");
        entity.Property(e => e.ReplenishmentFolio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.PettyCashBoxName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.BeneficiaryName).HasMaxLength(140).IsRequired();
        entity.Property(e => e.Amount).HasPrecision(18, 4);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.DecisionBy).HasMaxLength(80);
        entity.HasIndex(e => new { e.CompanyId, e.RequestDateUtc, e.ReplenishmentFolio })
            .HasDatabaseName("IX_PettyCashReplenishmentReleaseRecords_CompanyFolio");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class BankLedgerMovementLegacyRecordConfiguration : IEntityTypeConfiguration<BankLedgerMovementLegacyRecord>
{
    public void Configure(EntityTypeBuilder<BankLedgerMovementLegacyRecord> entity)
    {
        entity.ToTable("BankLedgerMovementLegacyRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_BankLedgerMovementLegacyRecords");
        entity.Property(e => e.AccountCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CounterpartyAccount).HasMaxLength(50);
        entity.Property(e => e.MovementType).HasMaxLength(40).IsRequired();
        entity.Property(e => e.Concept).HasMaxLength(180).IsRequired();
        entity.Property(e => e.BeneficiaryName).HasMaxLength(140);
        entity.Property(e => e.ReferenceCode).HasMaxLength(60);
        entity.Property(e => e.InitialBalance).HasPrecision(18, 4);
        entity.Property(e => e.WithdrawalAmount).HasPrecision(18, 4);
        entity.Property(e => e.DepositAmount).HasPrecision(18, 4);
        entity.Property(e => e.PolicyNumber).HasMaxLength(50);
        entity.Property(e => e.PolicyStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.StatementPdfFileName).HasMaxLength(160);
        entity.HasIndex(e => new { e.CompanyId, e.AccountCode, e.MovementDateUtc })
            .HasDatabaseName("IX_BankLedgerMovementLegacyRecords_CompanyAccountDate");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class InternalYardHostlerMovementRecordConfiguration : IEntityTypeConfiguration<InternalYardHostlerMovementRecord>
{
    public void Configure(EntityTypeBuilder<InternalYardHostlerMovementRecord> entity)
    {
        entity.ToTable("InternalYardHostlerMovementRecords", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_InternalYardHostlerMovementRecords");
        entity.Property(e => e.Folio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.YardName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.TrailerOrContainerCode).HasMaxLength(40).IsRequired();
        entity.Property(e => e.OriginSpot).HasMaxLength(40).IsRequired();
        entity.Property(e => e.DestinationSpot).HasMaxLength(40).IsRequired();
        entity.Property(e => e.HostlerUnitCode).HasMaxLength(40);
        entity.Property(e => e.HostlerDriverName).HasMaxLength(120);
        entity.Property(e => e.MovementType).HasMaxLength(40).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Priority).HasMaxLength(20).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.YardName, e.Folio })
            .HasDatabaseName("IX_InternalYardHostlerMovementRecords_CompanyYardFolio");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class InternationalTransferMovementLegRecordConfiguration : IEntityTypeConfiguration<InternationalTransferMovementLegRecord>
{
    public void Configure(EntityTypeBuilder<InternationalTransferMovementLegRecord> entity)
    {
        entity.ToTable("InternationalTransferMovementLegRecords", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_InternationalTransferMovementLegRecords");
        entity.Property(e => e.Trailer1Code).HasMaxLength(40);
        entity.Property(e => e.Trailer2Code).HasMaxLength(40);
        entity.Property(e => e.OriginLocalityName).HasMaxLength(120);
        entity.Property(e => e.DestinationLocalityName).HasMaxLength(120);
        entity.Property(e => e.SegmentDescription).HasMaxLength(180);
        entity.Property(e => e.SegmentStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CompletedBy).HasMaxLength(80);
        entity.HasIndex(e => new { e.CompanyId, e.OrderId, e.TransferSegmentId })
            .HasDatabaseName("IX_InternationalTransferMovementLegRecords_CompanyOrderSeg");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}
