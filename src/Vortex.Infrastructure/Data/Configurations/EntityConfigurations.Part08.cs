using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class TrialBalanceItemConfiguration : IEntityTypeConfiguration<TrialBalanceItem>
{
    public void Configure(EntityTypeBuilder<TrialBalanceItem> entity)
    {
        entity.ToTable("TrialBalanceItems", "Accounting");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AccountNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SatGroupingCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AccountName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.InitialDebit).HasPrecision(18, 2);
        entity.Property(e => e.InitialCredit).HasPrecision(18, 2);
        entity.Property(e => e.PeriodDebit).HasPrecision(18, 2);
        entity.Property(e => e.PeriodCredit).HasPrecision(18, 2);
        entity.Property(e => e.EndingDebit).HasPrecision(18, 2);
        entity.Property(e => e.EndingCredit).HasPrecision(18, 2);
    }
}

internal sealed class AccountingVoucherConfiguration : IEntityTypeConfiguration<AccountingVoucher>
{
    public void Configure(EntityTypeBuilder<AccountingVoucher> entity)
    {
        entity.ToTable("AccountingVouchers", "Accounting");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.VoucherType).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Concept).HasMaxLength(500).IsRequired();
        entity.Property(e => e.TotalDebit).HasPrecision(18, 2);
        entity.Property(e => e.TotalCredit).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.ReferenceOrigin).HasMaxLength(50);

        entity.HasMany(e => e.Entries)
        .WithOne(en => en.AccountingVoucher)
        .HasForeignKey(en => en.AccountingVoucherId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class AccountingVoucherEntryConfiguration : IEntityTypeConfiguration<AccountingVoucherEntry>
{
    public void Configure(EntityTypeBuilder<AccountingVoucherEntry> entity)
    {
        entity.ToTable("AccountingVoucherEntries", "Accounting");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AccountNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AccountName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Concept).HasMaxLength(500).IsRequired();
        entity.Property(e => e.Debit).HasPrecision(18, 2);
        entity.Property(e => e.Credit).HasPrecision(18, 2);

        entity.HasMany(e => e.FiscalSupports)
        .WithOne(fs => fs.AccountingVoucherEntry)
        .HasForeignKey(fs => fs.AccountingVoucherEntryId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class VoucherFiscalSupportConfiguration : IEntityTypeConfiguration<VoucherFiscalSupport>
{
    public void Configure(EntityTypeBuilder<VoucherFiscalSupport> entity)
    {
        entity.ToTable("VoucherFiscalSupports", "Accounting");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.SupportType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Uuid).HasMaxLength(100);
        entity.Property(e => e.Rfc).HasMaxLength(20);
        entity.Property(e => e.Amount).HasPrecision(18, 2);
        entity.Property(e => e.Currency).HasMaxLength(10).IsRequired();
        entity.Property(e => e.ExchangeRate).HasPrecision(18, 4);
        entity.Property(e => e.SourceBank).HasMaxLength(100);
        entity.Property(e => e.SourceAccount).HasMaxLength(50);
        entity.Property(e => e.TargetBank).HasMaxLength(100);
        entity.Property(e => e.TargetAccount).HasMaxLength(50);
        entity.Property(e => e.BeneficiaryName).HasMaxLength(200);
    }
}

internal sealed class AccountingFiscalPeriodConfiguration : IEntityTypeConfiguration<AccountingFiscalPeriod>
{
    public void Configure(EntityTypeBuilder<AccountingFiscalPeriod> entity)
    {
        entity.ToTable("AccountingFiscalPeriods", "Accounting");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.PeriodStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.ClosedBy).HasMaxLength(100);
        entity.Property(e => e.ReopenedBy).HasMaxLength(100);
    }
}

internal sealed class SatDownloadRequestConfiguration : IEntityTypeConfiguration<SatDownloadRequest>
{
    public void Configure(EntityTypeBuilder<SatDownloadRequest> entity)
    {
        entity.ToTable("SatDownloadRequests", "FiscalAudit");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.RequestSatId).HasMaxLength(100).IsRequired();
        entity.Property(e => e.RequestType).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Direction).HasMaxLength(20).IsRequired();
        entity.Property(e => e.IssuerRfc).HasMaxLength(20);
        entity.Property(e => e.ReceiverRfc).HasMaxLength(500);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SatStatusMessage).HasMaxLength(500);
        entity.Property(e => e.PackageIds).HasMaxLength(2000);
        entity.Property(e => e.StoragePath).HasMaxLength(1000);

        entity.HasMany(e => e.MetadataRecords)
        .WithOne(e => e.DownloadRequest)
        .HasForeignKey(e => e.DownloadRequestId)
        .OnDelete(DeleteBehavior.SetNull);
    }
}

internal sealed class SatMetadataRecordConfiguration : IEntityTypeConfiguration<SatMetadataRecord>
{
    public void Configure(EntityTypeBuilder<SatMetadataRecord> entity)
    {
        entity.ToTable("SatMetadataRecords", "FiscalAudit");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Uuid).HasMaxLength(50).IsRequired();
        entity.Property(e => e.IssuerRfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.IssuerName).HasMaxLength(300);
        entity.Property(e => e.ReceiverRfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.ReceiverName).HasMaxLength(300);
        entity.Property(e => e.PacRfc).HasMaxLength(20);
        entity.Property(e => e.TotalAmount).HasPrecision(18, 2);
        entity.Property(e => e.VoucherType).HasMaxLength(10).IsRequired();
        entity.Property(e => e.SatStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CancellationStatus).HasMaxLength(100);
        entity.Property(e => e.Currency).HasMaxLength(10).IsRequired();
        entity.Property(e => e.Series).HasMaxLength(50);
        entity.Property(e => e.Folio).HasMaxLength(50);

        entity.HasIndex(e => e.Uuid);
        entity.HasIndex(e => new { e.CompanyId, e.IssueDateUtc });
    }
}

internal sealed class SatBlacklistRecordConfiguration : IEntityTypeConfiguration<SatBlacklistRecord>
{
    public void Configure(EntityTypeBuilder<SatBlacklistRecord> entity)
    {
        entity.ToTable("SatBlacklistRecords", "FiscalAudit");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Rfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.LegalName).HasMaxLength(300).IsRequired();
        entity.Property(e => e.ListType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TaxpayerSituation).HasMaxLength(50).IsRequired();
        entity.Property(e => e.OfficialNoticeNumberPresumed).HasMaxLength(100);
        entity.Property(e => e.OfficialNoticeNumberDefinitive).HasMaxLength(100);
        entity.Property(e => e.DofPublicationUrl).HasMaxLength(500);
        entity.Property(e => e.LegalClearanceFileNumber).HasMaxLength(100);

        entity.HasIndex(e => e.Rfc);

        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class FiscalReconciliationConfiguration : IEntityTypeConfiguration<FiscalReconciliation>
{
    public void Configure(EntityTypeBuilder<FiscalReconciliation> entity)
    {
        entity.ToTable("FiscalReconciliations", "FiscalAudit");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Direction).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.TotalAmountSat).HasPrecision(18, 2);
        entity.Property(e => e.TotalAmountErp).HasPrecision(18, 2);
        entity.Property(e => e.NetDiscrepancyAmount).HasPrecision(18, 2);
        entity.Property(e => e.OverallRiskLevel).HasMaxLength(20).IsRequired();
        entity.Property(e => e.PolicyEvaluationRemarks).HasMaxLength(2000);
        entity.Property(e => e.ExecutedBy).HasMaxLength(100);

        entity.HasMany(e => e.Items)
        .WithOne(e => e.FiscalReconciliation)
        .HasForeignKey(e => e.FiscalReconciliationId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class FiscalReconciliationItemConfiguration : IEntityTypeConfiguration<FiscalReconciliationItem>
{
    public void Configure(EntityTypeBuilder<FiscalReconciliationItem> entity)
    {
        entity.ToTable("FiscalReconciliationItems", "FiscalAudit");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Uuid).HasMaxLength(50).IsRequired();
        entity.Property(e => e.IssuerRfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.IssuerName).HasMaxLength(300);
        entity.Property(e => e.ReceiverRfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.ReceiverName).HasMaxLength(300);
        entity.Property(e => e.VoucherType).HasMaxLength(10).IsRequired();
        entity.Property(e => e.SatAmount).HasPrecision(18, 2);
        entity.Property(e => e.ErpAmount).HasPrecision(18, 2);
        entity.Property(e => e.SatStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.ErpStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.DiscrepancyType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.RiskLevel).HasMaxLength(20).IsRequired();
        entity.Property(e => e.BlacklistSituation).HasMaxLength(50);
        entity.Property(e => e.RemediationRecommendation).HasMaxLength(1000);
        entity.Property(e => e.ResolutionNotes).HasMaxLength(1000);

        entity.HasIndex(e => e.Uuid);

        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class FiscalRiskAuditLogConfiguration : IEntityTypeConfiguration<FiscalRiskAuditLog>
{
    public void Configure(EntityTypeBuilder<FiscalRiskAuditLog> entity)
    {
        entity.ToTable("FiscalRiskAuditLogs", "FiscalAudit");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TaxId).HasMaxLength(20).IsRequired();
        entity.Property(e => e.BusinessName).HasMaxLength(300).IsRequired();
        entity.Property(e => e.RiskScore).HasMaxLength(20).IsRequired();
        entity.Property(e => e.BlockingReason).HasMaxLength(500);
        entity.Property(e => e.FiscalExposureAmount).HasPrecision(18, 2);
        entity.Property(e => e.BlacklistStatus).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AuditorNotes).HasMaxLength(1000);

        entity.HasIndex(e => new { e.CompanyId, e.TaxId });
    }
}

internal sealed class ExecutiveKpiTargetConfiguration : IEntityTypeConfiguration<ExecutiveKpiTarget>
{
    public void Configure(EntityTypeBuilder<ExecutiveKpiTarget> entity)
    {
        entity.ToTable("ExecutiveKpiTargets", "ExecutiveBI");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.KpiCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.KpiName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Category).HasMaxLength(50).IsRequired();
        entity.Property(e => e.UnitOfMeasure).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.Property(e => e.TargetValue).HasPrecision(18, 2);
        entity.Property(e => e.WarningThreshold).HasPrecision(18, 2);
        entity.Property(e => e.CriticalThreshold).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.KpiCode, e.FiscalYear, e.FiscalMonth });
    }
}

internal sealed class ExecutiveKpiSnapshotConfiguration : IEntityTypeConfiguration<ExecutiveKpiSnapshot>
{
    public void Configure(EntityTypeBuilder<ExecutiveKpiSnapshot> entity)
    {
        entity.ToTable("ExecutiveKpiSnapshots", "ExecutiveBI");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.KpiCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.KpiName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Category).HasMaxLength(50).IsRequired();
        entity.Property(e => e.UnitOfMeasure).HasMaxLength(20).IsRequired();
        entity.Property(e => e.HealthStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.TargetValue).HasPrecision(18, 2);
        entity.Property(e => e.ActualValue).HasPrecision(18, 2);
        entity.Property(e => e.VarianceValue).HasPrecision(18, 2);
        entity.Property(e => e.AchievementPercentage).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.KpiCode, e.SnapshotDateUtc });
    }
}

internal sealed class ControlTowerAlertConfiguration : IEntityTypeConfiguration<ControlTowerAlert>
{
    public void Configure(EntityTypeBuilder<ControlTowerAlert> entity)
    {
        entity.ToTable("ControlTowerAlerts", "ExecutiveBI");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AlertCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Title).HasMaxLength(250).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(1000).IsRequired();
        entity.Property(e => e.Category).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Severity).HasMaxLength(30).IsRequired();
        entity.Property(e => e.RelatedEntity).HasMaxLength(100);
        entity.Property(e => e.RelatedEntityId).HasMaxLength(100);
        entity.Property(e => e.ResolutionNotes).HasMaxLength(1000);
        entity.Property(e => e.ActionTaken).HasMaxLength(500);

        entity.HasIndex(e => new { e.CompanyId, e.Severity, e.IsResolved });
    }
}
