using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class GeneralBalanceSheetAccountRecordConfiguration : IEntityTypeConfiguration<GeneralBalanceSheetAccountRecord>
{
    public void Configure(EntityTypeBuilder<GeneralBalanceSheetAccountRecord> entity)
    {
        entity.ToTable("GeneralBalanceSheetAccountRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_GeneralBalanceSheetAccountRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.AccountNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AccountName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.PreviousMonthBalance).HasPrecision(18, 4);
        entity.Property(e => e.CurrentMonthBalance).HasPrecision(18, 4);
        entity.Property(e => e.DifferenceAmount).HasPrecision(18, 4);
        entity.Property(e => e.PreviousMonthName).HasMaxLength(50);
        entity.Property(e => e.CurrentMonthName).HasMaxLength(50);
        entity.Property(e => e.Group1).HasMaxLength(100);
        entity.Property(e => e.Group2).HasMaxLength(100);
        entity.Property(e => e.Group3).HasMaxLength(100);
        entity.Property(e => e.Status).HasMaxLength(20).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.FiscalYear, e.AccountNumber }).HasDatabaseName("IX_GeneralBalanceSheetAccountRecords_Company_Year_Account");
    }
}

internal sealed class GeneralBalanceSheetPeriodRecordConfiguration : IEntityTypeConfiguration<GeneralBalanceSheetPeriodRecord>
{
    public void Configure(EntityTypeBuilder<GeneralBalanceSheetPeriodRecord> entity)
    {
        entity.ToTable("GeneralBalanceSheetPeriodRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_GeneralBalanceSheetPeriodRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.PeriodName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.TotalAssets).HasPrecision(18, 4);
        entity.Property(e => e.TotalLiabilities).HasPrecision(18, 4);
        entity.Property(e => e.TotalEquity).HasPrecision(18, 4);
        entity.Property(e => e.CalculatedResult).HasPrecision(18, 4);
        entity.Property(e => e.Status).HasMaxLength(20).IsRequired();
        entity.Property(e => e.ClosedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.FiscalYear, e.PeriodNumber }).HasDatabaseName("IX_GeneralBalanceSheetPeriodRecords_Company_Year_Period");
    }
}

internal sealed class SatTrialBalanceAccountRecordConfiguration : IEntityTypeConfiguration<SatTrialBalanceAccountRecord>
{
    public void Configure(EntityTypeBuilder<SatTrialBalanceAccountRecord> entity)
    {
        entity.ToTable("SatTrialBalanceAccountRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_SatTrialBalanceAccountRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.AccountType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AccountSubType).HasMaxLength(50);
        entity.Property(e => e.SatGroupingCode).HasMaxLength(30).IsRequired();
        entity.Property(e => e.AccountName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.InitialBalance).HasPrecision(18, 4);
        entity.Property(e => e.DebitAmount).HasPrecision(18, 4);
        entity.Property(e => e.CreditAmount).HasPrecision(18, 4);
        entity.Property(e => e.FinalBalance).HasPrecision(18, 4);
        entity.Property(e => e.Status).HasMaxLength(20).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.FiscalYear, e.MonthNumber, e.SatGroupingCode }).HasDatabaseName("IX_SatTrialBalanceAccountRecords_Company_Year_Month_Code");
    }
}

internal sealed class TreasuryBankAccountCatalogRecordConfiguration : IEntityTypeConfiguration<TreasuryBankAccountCatalogRecord>
{
    public void Configure(EntityTypeBuilder<TreasuryBankAccountCatalogRecord> entity)
    {
        entity.ToTable("TreasuryBankAccountCatalogRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_TreasuryBankAccountCatalogRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.AccountNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Clabe).HasMaxLength(20);
        entity.Property(e => e.Currency).HasMaxLength(10).IsRequired();
        entity.Property(e => e.BankContactName).HasMaxLength(150);
        entity.Property(e => e.ContactPhone).HasMaxLength(50);
        entity.Property(e => e.Comments).HasMaxLength(250);
        entity.Property(e => e.Status).HasMaxLength(20).IsRequired();
        entity.Property(e => e.AccountAlias).HasMaxLength(100);
        entity.Property(e => e.AccountType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.GeneralLedgerAccount).HasMaxLength(50);
        entity.Property(e => e.ComplementaryLedgerAccount).HasMaxLength(50);
        entity.Property(e => e.InitialBalance).HasPrecision(18, 4);
        entity.Property(e => e.CurrentBalance).HasPrecision(18, 4);
        entity.Property(e => e.AssignedBankClientNumber).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.AccountNumber }).HasDatabaseName("IX_TreasuryBankAccountCatalogRecords_Company_AccountNumber");
    }
}

internal sealed class TreasuryBankStatementItemRecordConfiguration : IEntityTypeConfiguration<TreasuryBankStatementItemRecord>
{
    public void Configure(EntityTypeBuilder<TreasuryBankStatementItemRecord> entity)
    {
        entity.ToTable("TreasuryBankStatementItemRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_TreasuryBankStatementItemRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.BankAccountNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Reference).HasMaxLength(100);
        entity.Property(e => e.Amount).HasPrecision(18, 4);
        entity.Property(e => e.Comments).HasMaxLength(250);
        entity.Property(e => e.Token).HasMaxLength(100);
        entity.Property(e => e.ConciliationToken).HasMaxLength(100);
        entity.Property(e => e.OperationDescription).HasMaxLength(200);
        entity.Property(e => e.DetailedDescription).HasMaxLength(500);
        entity.Property(e => e.TransactionCode).HasMaxLength(50);
        entity.Property(e => e.BranchCode).HasMaxLength(50);
        entity.Property(e => e.StatementBalance).HasPrecision(18, 4);
        entity.Property(e => e.MovementName).HasMaxLength(100);
        entity.Property(e => e.CheckNumber).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.BankAccountNumber, e.StatementDate }).HasDatabaseName("IX_TreasuryBankStatementItemRecords_Company_Account_Date");
    }
}

internal sealed class TreasuryBankTransactionRecordConfiguration : IEntityTypeConfiguration<TreasuryBankTransactionRecord>
{
    public void Configure(EntityTypeBuilder<TreasuryBankTransactionRecord> entity)
    {
        entity.ToTable("TreasuryBankTransactionRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_TreasuryBankTransactionRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.Amount).HasPrecision(18, 4);
        entity.Property(e => e.Concept).HasMaxLength(250).IsRequired();
        entity.Property(e => e.BeneficiaryName).HasMaxLength(200);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.MovementReason).HasMaxLength(200);
        entity.Property(e => e.OwnBankAccount).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ThirdPartyAccount).HasMaxLength(50);
        entity.Property(e => e.Reference).HasMaxLength(100);
        entity.Property(e => e.RunningBalance).HasPrecision(18, 4);
        entity.Property(e => e.CommissionAmount).HasPrecision(18, 4);
        entity.Property(e => e.ExchangeRate).HasPrecision(18, 4);
        entity.HasIndex(e => new { e.CompanyId, e.OwnBankAccount, e.TransactionDate }).HasDatabaseName("IX_TreasuryBankTransactionRecords_Company_Account_Date");
    }
}
