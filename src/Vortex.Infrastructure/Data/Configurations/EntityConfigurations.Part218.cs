using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class InvoiceStartDateReleaseRecordConfiguration : IEntityTypeConfiguration<InvoiceStartDateReleaseRecord>
{
    public void Configure(EntityTypeBuilder<InvoiceStartDateReleaseRecord> entity)
    {
        entity.ToTable("InvoiceStartDateReleaseRecords", "Billing");
        entity.HasKey(e => e.Id).HasName("PK_InvoiceStartDateReleaseRecords");
        entity.Property(e => e.Serie).HasMaxLength(20).IsRequired();
        entity.Property(e => e.CustomerName).HasMaxLength(180).IsRequired();
        entity.Property(e => e.Currency).HasMaxLength(20).IsRequired();
        entity.Property(e => e.TotalAmount).HasPrecision(18, 4);
        entity.Property(e => e.LastActionBy).HasMaxLength(80);
        entity.HasIndex(e => new { e.CompanyId, e.IsReleased, e.RouteStartDateUtc })
            .HasDatabaseName("IX_InvoiceStartDateReleaseRecords_CompanyReleasedDate");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class GeneralLedgerMayorEntryRecordConfiguration : IEntityTypeConfiguration<GeneralLedgerMayorEntryRecord>
{
    public void Configure(EntityTypeBuilder<GeneralLedgerMayorEntryRecord> entity)
    {
        entity.ToTable("GeneralLedgerMayorEntryRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_GeneralLedgerMayorEntryRecords");
        entity.Property(e => e.AccountCode).HasMaxLength(40).IsRequired();
        entity.Property(e => e.AccountDescription).HasMaxLength(180).IsRequired();
        entity.Property(e => e.VoucherNumber).HasMaxLength(40).IsRequired();
        entity.Property(e => e.VoucherType).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CostCenterCode).HasMaxLength(40);
        entity.Property(e => e.OpeningBalance).HasPrecision(18, 4);
        entity.Property(e => e.DebitAmount).HasPrecision(18, 4);
        entity.Property(e => e.CreditAmount).HasPrecision(18, 4);
        entity.HasIndex(e => new { e.CompanyId, e.AccountCode, e.VoucherDateUtc })
            .HasDatabaseName("IX_GeneralLedgerMayorEntryRecords_CompanyAcctDate");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class CarrierRigVinBitacoraLinkRecordConfiguration : IEntityTypeConfiguration<CarrierRigVinBitacoraLinkRecord>
{
    public void Configure(EntityTypeBuilder<CarrierRigVinBitacoraLinkRecord> entity)
    {
        entity.ToTable("CarrierRigVinBitacoraLinkRecords", "Master");
        entity.HasKey(e => e.Id).HasName("PK_CarrierRigVinBitacoraLinkRecords");
        entity.Property(e => e.CustomerName).HasMaxLength(160).IsRequired();
        entity.Property(e => e.VinCode).HasMaxLength(40).IsRequired();
        entity.Property(e => e.ReferenceCode).HasMaxLength(60);
        entity.Property(e => e.LinkReason).HasMaxLength(250);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CanceledBy).HasMaxLength(80);
        entity.HasIndex(e => new { e.CompanyId, e.VinCode, e.Status })
            .HasDatabaseName("IX_CarrierRigVinBitacoraLinkRecords_CompanyVinStatus");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class DriverTripSettlementControlRecordConfiguration : IEntityTypeConfiguration<DriverTripSettlementControlRecord>
{
    public void Configure(EntityTypeBuilder<DriverTripSettlementControlRecord> entity)
    {
        entity.ToTable("DriverTripSettlementControlRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_DriverTripSettlementControlRecords");
        entity.Property(e => e.OperatorName).HasMaxLength(160).IsRequired();
        entity.Property(e => e.BitacoraFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CalculatedSalaryAmount).HasPrecision(18, 4);
        entity.Property(e => e.EstimatedKm).HasPrecision(18, 4);
        entity.Property(e => e.RealKm).HasPrecision(18, 4);
        entity.HasIndex(e => new { e.CompanyId, e.OperatorId, e.BitacoraId })
            .HasDatabaseName("IX_DriverTripSettlementControlRecords_CompanyOpBit");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class PriorSettlementAgreementBalanceRecordConfiguration : IEntityTypeConfiguration<PriorSettlementAgreementBalanceRecord>
{
    public void Configure(EntityTypeBuilder<PriorSettlementAgreementBalanceRecord> entity)
    {
        entity.ToTable("PriorSettlementAgreementBalanceRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_PriorSettlementAgreementBalanceRecords");
        entity.Property(e => e.WorkerName).HasMaxLength(160).IsRequired();
        entity.Property(e => e.SettlementFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.PendingBalanceAmount).HasPrecision(18, 4);
        entity.Property(e => e.AgreementConcept).HasMaxLength(120);
        entity.Property(e => e.PaymentFrequency).HasMaxLength(30).IsRequired();
        entity.Property(e => e.GroupedAgreementFolio).HasMaxLength(50);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.WorkerId, e.Status })
            .HasDatabaseName("IX_PriorSettlementAgreementBalanceRecords_CompanyWorkerStatus");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class SettlementFuelBonusAuditRecordConfiguration : IEntityTypeConfiguration<SettlementFuelBonusAuditRecord>
{
    public void Configure(EntityTypeBuilder<SettlementFuelBonusAuditRecord> entity)
    {
        entity.ToTable("SettlementFuelBonusAuditRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_SettlementFuelBonusAuditRecords");
        entity.Property(e => e.SettlementFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.OperatorName).HasMaxLength(160).IsRequired();
        entity.Property(e => e.TotalDistanceKm).HasPrecision(18, 4);
        entity.Property(e => e.TotalDieselLitersReal).HasPrecision(18, 4);
        entity.Property(e => e.TotalDieselLitersExpected).HasPrecision(18, 4);
        entity.Property(e => e.TargetKmPerLiter).HasPrecision(18, 4);
        entity.Property(e => e.UnitBonusRatePerLiter).HasPrecision(18, 4);
        entity.HasIndex(e => new { e.CompanyId, e.SettlementFolio })
            .HasDatabaseName("IX_SettlementFuelBonusAuditRecords_CompanyFolio");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}
