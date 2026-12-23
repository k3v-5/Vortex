using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class BankReconciliationPeriodConfiguration : IEntityTypeConfiguration<BankReconciliationPeriod>
{
    public void Configure(EntityTypeBuilder<BankReconciliationPeriod> entity)
    {
        entity.ToTable("BankReconciliationPeriods", "BankingTreasury");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.StatementOpeningBalance).HasPrecision(18, 2);
        entity.Property(e => e.StatementClosingBalance).HasPrecision(18, 2);
        entity.Property(e => e.LedgerOpeningBalance).HasPrecision(18, 2);
        entity.Property(e => e.LedgerClosingBalance).HasPrecision(18, 2);
        entity.Property(e => e.TotalDepositsInTransit).HasPrecision(18, 2);
        entity.Property(e => e.TotalOutstandingChecks).HasPrecision(18, 2);
        entity.Property(e => e.TotalBankFees).HasPrecision(18, 2);
        entity.Property(e => e.ReconciliationDiscrepancy).HasPrecision(18, 2);
        entity.Property(e => e.ReconciliationType).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.ClosedBy).HasMaxLength(100);
        entity.Property(e => e.ReopenedBy).HasMaxLength(100);
        entity.Property(e => e.SupervisorApprovalToken).HasMaxLength(128);

        entity.HasOne(e => e.BankAccount)
        .WithMany()
        .HasForeignKey(e => e.BankAccountId)
        .OnDelete(DeleteBehavior.Restrict);

        entity.HasIndex(e => new { e.CompanyId, e.BankAccountId, e.Year, e.Month }).IsUnique();
    }
}

internal sealed class BankStatementImportItemConfiguration : IEntityTypeConfiguration<BankStatementImportItem>
{
    public void Configure(EntityTypeBuilder<BankStatementImportItem> entity)
    {
        entity.ToTable("BankStatementImportItems", "BankingTreasury");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Reference).HasMaxLength(150);
        entity.Property(e => e.TransactionCode).HasMaxLength(50);
        entity.Property(e => e.Description).HasMaxLength(500).IsRequired();
        entity.Property(e => e.DebitAmount).HasPrecision(18, 2);
        entity.Property(e => e.CreditAmount).HasPrecision(18, 2);
        entity.Property(e => e.Balance).HasPrecision(18, 2);
        entity.Property(e => e.MovementType).HasMaxLength(20).IsRequired();
        entity.Property(e => e.MatchScorePercent).HasPrecision(5, 2);
        entity.Property(e => e.MatchToken).HasMaxLength(100);

        entity.HasOne(e => e.ReconciliationPeriod)
        .WithMany()
        .HasForeignKey(e => e.ReconciliationPeriodId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasIndex(e => new { e.CompanyId, e.ReconciliationPeriodId, e.OperationDate });
    }
}

internal sealed class BankingAuditLogConfiguration : IEntityTypeConfiguration<BankingAuditLog>
{
    public void Configure(EntityTypeBuilder<BankingAuditLog> entity)
    {
        entity.ToTable("BankingAuditLogs", "BankingTreasury");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.EventType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EntityName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.ActionDescription).HasMaxLength(500).IsRequired();
        entity.Property(e => e.PreviousState).HasMaxLength(1000);
        entity.Property(e => e.NewState).HasMaxLength(1000);
        entity.Property(e => e.PerformedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.IpAddress).HasMaxLength(50);
        entity.Property(e => e.SecurityHash).HasMaxLength(128).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.EntityName, e.RecordId });
    }
}

internal sealed class FixedAssetTypeClassificationConfiguration : IEntityTypeConfiguration<FixedAssetTypeClassification>
{
    public void Configure(EntityTypeBuilder<FixedAssetTypeClassification> entity)
    {
        entity.ToTable("FixedAssetTypeClassifications", "FixedAssets");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AssetTypeCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Name).HasMaxLength(150).IsRequired();
        entity.Property(e => e.NameEnglish).HasMaxLength(150);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.AnnualDepreciationPercentage).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.AssetTypeCode });
    }
}

internal sealed class FixedAssetInvoiceConceptConfiguration : IEntityTypeConfiguration<FixedAssetInvoiceConcept>
{
    public void Configure(EntityTypeBuilder<FixedAssetInvoiceConcept> entity)
    {
        entity.ToTable("FixedAssetInvoiceConcepts", "FixedAssets");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Code).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Name).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.Code });
    }
}

internal sealed class FixedAssetDisposalInvoiceRecordConfiguration : IEntityTypeConfiguration<FixedAssetDisposalInvoiceRecord>
{
    public void Configure(EntityTypeBuilder<FixedAssetDisposalInvoiceRecord> entity)
    {
        entity.ToTable("FixedAssetDisposalInvoiceRecords", "FixedAssets");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.InvoiceFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Series).HasMaxLength(20);
        entity.Property(e => e.AssetIdentifier).HasMaxLength(50);
        entity.Property(e => e.AssetDescription).HasMaxLength(250);
        entity.Property(e => e.BuyerRfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.BuyerName).HasMaxLength(250).IsRequired();
        entity.Property(e => e.Currency).HasMaxLength(10).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.FiscalUuid).HasMaxLength(64);
        entity.Property(e => e.ExchangeRate).HasPrecision(18, 4);
        entity.Property(e => e.SalePrice).HasPrecision(18, 2);
        entity.Property(e => e.Subtotal).HasPrecision(18, 2);
        entity.Property(e => e.TaxRatePercentage).HasPrecision(18, 2);
        entity.Property(e => e.TaxAmount).HasPrecision(18, 2);
        entity.Property(e => e.RetentionAmount).HasPrecision(18, 2);
        entity.Property(e => e.Total).HasPrecision(18, 2);
        entity.Property(e => e.OriginalCost).HasPrecision(18, 2);
        entity.Property(e => e.AccumulatedDepreciation).HasPrecision(18, 2);
        entity.Property(e => e.NetBookValueAtSale).HasPrecision(18, 2);
        entity.Property(e => e.AccountingGainLoss).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.InvoiceFolio }).IsUnique();
    }
}

internal sealed class FixedAssetAcquisitionInvoiceRecordConfiguration : IEntityTypeConfiguration<FixedAssetAcquisitionInvoiceRecord>
{
    public void Configure(EntityTypeBuilder<FixedAssetAcquisitionInvoiceRecord> entity)
    {
        entity.ToTable("FixedAssetAcquisitionInvoiceRecords", "FixedAssets");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ProviderInvoiceFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ProviderRfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.ProviderName).HasMaxLength(250).IsRequired();
        entity.Property(e => e.Currency).HasMaxLength(10).IsRequired();
        entity.Property(e => e.AssignedAssetIdentifier).HasMaxLength(50);
        entity.Property(e => e.OrderFolio).HasMaxLength(50);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.TotalAmount).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.ProviderInvoiceFolio, e.ProviderRfc });
    }
}

internal sealed class FixedAssetDepreciationLedgerRecordConfiguration : IEntityTypeConfiguration<FixedAssetDepreciationLedgerRecord>
{
    public void Configure(EntityTypeBuilder<FixedAssetDepreciationLedgerRecord> entity)
    {
        entity.ToTable("FixedAssetDepreciationLedgerRecords", "FixedAssets");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AssetIdentifier).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AssetDescription).HasMaxLength(250);
        entity.Property(e => e.AccountingPolicyFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.PolicyStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.GeneratedBy).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AcquisitionCostMoi).HasPrecision(18, 2);
        entity.Property(e => e.PriorAccumulatedDepreciation).HasPrecision(18, 2);
        entity.Property(e => e.MonthlyDepreciationAmount).HasPrecision(18, 2);
        entity.Property(e => e.NewAccumulatedDepreciation).HasPrecision(18, 2);
        entity.Property(e => e.CurrentBookValue).HasPrecision(18, 2);
        entity.Property(e => e.AppliedMonthlyPercentage).HasPrecision(18, 4);

        entity.HasIndex(e => new { e.CompanyId, e.FiscalYear, e.FiscalPeriodMonth, e.AssetId });
    }
}

internal sealed class MobileAssetTelemetryPositionConfiguration : IEntityTypeConfiguration<MobileAssetTelemetryPosition>
{
    public void Configure(EntityTypeBuilder<MobileAssetTelemetryPosition> entity)
    {
        entity.ToTable("MobileAssetTelemetryPositions", "FixedAssets");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.EconomicNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Brand).HasMaxLength(50);
        entity.Property(e => e.Model).HasMaxLength(50);
        entity.Property(e => e.Plates).HasMaxLength(30);
        entity.Property(e => e.SerialNumber).HasMaxLength(50);
        entity.Property(e => e.AssetType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.LocationDescription).HasMaxLength(300);
        entity.Property(e => e.GeofenceName).HasMaxLength(150);
        entity.Property(e => e.OperationalStatus).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ActiveTripFolio).HasMaxLength(50);

        entity.HasIndex(e => new { e.CompanyId, e.EconomicNumber });
    }
}

internal sealed class AssetIdleUnitMonitoringRecordConfiguration : IEntityTypeConfiguration<AssetIdleUnitMonitoringRecord>
{
    public void Configure(EntityTypeBuilder<AssetIdleUnitMonitoringRecord> entity)
    {
        entity.ToTable("AssetIdleUnitMonitoringRecords", "FixedAssets");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.EconomicNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.UnitStatus).HasMaxLength(50).IsRequired();
        entity.Property(e => e.YardName).HasMaxLength(150);
        entity.Property(e => e.IdleReason).HasMaxLength(250);
        entity.Property(e => e.Remarks).HasMaxLength(500);
        entity.Property(e => e.AuthorizedBy).HasMaxLength(50);

        entity.HasIndex(e => new { e.CompanyId, e.UnitOrAssetId, e.UnitStatus });
    }
}

internal sealed class FixedAssetManagementAuditLogConfiguration : IEntityTypeConfiguration<FixedAssetManagementAuditLog>
{
    public void Configure(EntityTypeBuilder<FixedAssetManagementAuditLog> entity)
    {
        entity.ToTable("FixedAssetManagementAuditLogs", "FixedAssets");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ActionType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Details).HasMaxLength(1000).IsRequired();
        entity.Property(e => e.PerformedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.IpAddress).HasMaxLength(50);
        entity.Property(e => e.CryptographicSignature).HasMaxLength(128).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.AssetId, e.PerformedAtUtc });
    }
}

internal sealed class YearEndBonusCalculationRecordConfiguration : IEntityTypeConfiguration<YearEndBonusCalculationRecord>
{
    public void Configure(EntityTypeBuilder<YearEndBonusCalculationRecord> entity)
    {
        entity.ToTable("YearEndBonusCalculationRecords", "SpecializedPayroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.EmployeeNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployeeFullName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Department).HasMaxLength(100);
        entity.Property(e => e.JobPosition).HasMaxLength(100);
        entity.Property(e => e.PaymentStatus).HasMaxLength(50).IsRequired();
        entity.Property(e => e.BankAccountOrClabe).HasMaxLength(50);
        entity.Property(e => e.BankName).HasMaxLength(100);
        entity.Property(e => e.TreasuryDisbursementFolio).HasMaxLength(50);
        entity.Property(e => e.FiscalUuid).HasMaxLength(50);
        entity.Property(e => e.Notes).HasMaxLength(500);

        entity.HasIndex(e => new { e.CompanyId, e.FiscalYear, e.EmployeeId });
    }
}

internal sealed class PtuProfitSharingCalculationRecordConfiguration : IEntityTypeConfiguration<PtuProfitSharingCalculationRecord>
{
    public void Configure(EntityTypeBuilder<PtuProfitSharingCalculationRecord> entity)
    {
        entity.ToTable("PtuProfitSharingCalculationRecords", "SpecializedPayroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.EmployeeNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployeeFullName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Department).HasMaxLength(100);
        entity.Property(e => e.PaymentStatus).HasMaxLength(50).IsRequired();
        entity.Property(e => e.BankAccountOrClabe).HasMaxLength(50);
        entity.Property(e => e.TreasuryDisbursementFolio).HasMaxLength(50);
        entity.Property(e => e.FiscalUuid).HasMaxLength(50);
        entity.Property(e => e.Remarks).HasMaxLength(500);

        entity.HasIndex(e => new { e.CompanyId, e.FiscalYear, e.EmployeeId });
    }
}

internal sealed class EmployeeCourtOrderedAlimonyRecordConfiguration : IEntityTypeConfiguration<EmployeeCourtOrderedAlimonyRecord>
{
    public void Configure(EntityTypeBuilder<EmployeeCourtOrderedAlimonyRecord> entity)
    {
        entity.ToTable("EmployeeCourtOrderedAlimonyRecords", "SpecializedPayroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.EmployeeNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployeeFullName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.CourtOrderNumber).HasMaxLength(100).IsRequired();
        entity.Property(e => e.FamilyCourtName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.BeneficiaryName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.DiscountType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.BeneficiaryBankName).HasMaxLength(100);
        entity.Property(e => e.BeneficiaryAccountNumber).HasMaxLength(50);
        entity.Property(e => e.BeneficiaryClabe).HasMaxLength(50);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Observations).HasMaxLength(500);

        entity.HasIndex(e => new { e.CompanyId, e.EmployeeId, e.Status });
    }
}
