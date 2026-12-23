using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class TrailerInterchangeAuditLogConfiguration : IEntityTypeConfiguration<TrailerInterchangeAuditLog>
{
    public void Configure(EntityTypeBuilder<TrailerInterchangeAuditLog> entity)
    {
        entity.ToTable("TrailerInterchangeAuditLogs", "TrailerInterchange");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.InterchangeFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Action).HasMaxLength(50).IsRequired();
        entity.Property(e => e.PerformedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Details).HasMaxLength(500).IsRequired();
        entity.Property(e => e.ChecksumSha256).HasMaxLength(128).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.InterchangeFolio });
    }
}

internal sealed class AccountingAnnualBudgetConfiguration : IEntityTypeConfiguration<AccountingAnnualBudget>
{
    public void Configure(EntityTypeBuilder<AccountingAnnualBudget> entity)
    {
        entity.ToTable("AccountingAnnualBudgets", "AccountingLedger");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AccountCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AccountName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.CostCenterCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.TotalAnnualBudget).HasPrecision(18, 2);
        entity.Property(e => e.ExecutedAmountYtd).HasPrecision(18, 2);
        entity.Property(e => e.RemainingBudgetAmount).HasPrecision(18, 2);
        entity.Property(e => e.ExecutionPercentage).HasPrecision(18, 4);

        entity.HasIndex(e => new { e.CompanyId, e.FiscalYear, e.AccountCode, e.CostCenterCode }).IsUnique();
    }
}

internal sealed class AccountingPeriodBalanceRecordConfiguration : IEntityTypeConfiguration<AccountingPeriodBalanceRecord>
{
    public void Configure(EntityTypeBuilder<AccountingPeriodBalanceRecord> entity)
    {
        entity.ToTable("AccountingPeriodBalanceRecords", "AccountingLedger");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AccountCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AccountName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.SatGroupCode).HasMaxLength(30).IsRequired();
        entity.Property(e => e.PeriodLockStatus).HasMaxLength(50).IsRequired();
        entity.Property(e => e.LockedModulesList).HasMaxLength(300);
        entity.Property(e => e.OpeningBalance).HasPrecision(18, 2);
        entity.Property(e => e.TotalDebits).HasPrecision(18, 2);
        entity.Property(e => e.TotalCredits).HasPrecision(18, 2);
        entity.Property(e => e.ClosingBalance).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.FiscalYear, e.FiscalMonth, e.AccountCode });
    }
}

internal sealed class CompanyAccountingParameterRecordConfiguration : IEntityTypeConfiguration<CompanyAccountingParameterRecord>
{
    public void Configure(EntityTypeBuilder<CompanyAccountingParameterRecord> entity)
    {
        entity.ToTable("CompanyAccountingParameterRecords", "AccountingLedger");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ParameterGroup).HasMaxLength(100).IsRequired();
        entity.Property(e => e.ParameterKey).HasMaxLength(100).IsRequired();
        entity.Property(e => e.ParameterValue).HasMaxLength(200).IsRequired();
        entity.Property(e => e.LinkedAccountCode).HasMaxLength(50);
        entity.Property(e => e.Description).HasMaxLength(500).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.ParameterKey }).IsUnique();
    }
}

internal sealed class EmployerContributionAccountMappingConfiguration : IEntityTypeConfiguration<EmployerContributionAccountMapping>
{
    public void Configure(EntityTypeBuilder<EmployerContributionAccountMapping> entity)
    {
        entity.ToTable("EmployerContributionAccountMappings", "AccountingLedger");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.PayrollConceptCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ContributionName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.DebitAccountCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CreditAccountCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ContributionRatePercentage).HasPrecision(18, 4);

        entity.HasIndex(e => new { e.CompanyId, e.PayrollConceptCode }).IsUnique();
    }
}

internal sealed class SatElectronicAccountingXmlSubmissionConfiguration : IEntityTypeConfiguration<SatElectronicAccountingXmlSubmission>
{
    public void Configure(EntityTypeBuilder<SatElectronicAccountingXmlSubmission> entity)
    {
        entity.ToTable("SatElectronicAccountingXmlSubmissions", "AccountingLedger");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.SubmissionFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Rfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.DocumentType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SendType).HasMaxLength(10).IsRequired();
        entity.Property(e => e.RequestType).HasMaxLength(20).IsRequired();
        entity.Property(e => e.SchemaVersion).HasMaxLength(10).IsRequired();
        entity.Property(e => e.XmlPayloadHashSha256).HasMaxLength(128).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.SubmissionFolio }).IsUnique();
    }
}

internal sealed class JournalPolicyRegenerationBatchConfiguration : IEntityTypeConfiguration<JournalPolicyRegenerationBatch>
{
    public void Configure(EntityTypeBuilder<JournalPolicyRegenerationBatch> entity)
    {
        entity.ToTable("JournalPolicyRegenerationBatches", "AccountingLedger");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.BatchFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.OperationType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SourceModule).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TotalDebitsAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalCreditsAmount).HasPrecision(18, 2);
        entity.Property(e => e.IntegritySignatureSha256).HasMaxLength(128).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.BatchFolio }).IsUnique();
    }
}

internal sealed class AccountingBudgetAndLedgerAuditLogConfiguration : IEntityTypeConfiguration<AccountingBudgetAndLedgerAuditLog>
{
    public void Configure(EntityTypeBuilder<AccountingBudgetAndLedgerAuditLog> entity)
    {
        entity.ToTable("AccountingBudgetAndLedgerAuditLogs", "AccountingLedger");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.EntityName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.ActionType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.PerformedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Details).HasMaxLength(500).IsRequired();
        entity.Property(e => e.DigitalSignatureHash).HasMaxLength(128).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.EntityName, e.EntityId });
    }
}

internal sealed class BankingInstitutionConfiguration : IEntityTypeConfiguration<BankingInstitution>
{
    public void Configure(EntityTypeBuilder<BankingInstitution> entity)
    {
        entity.ToTable("BankingInstitutions", "BankingTreasury");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.BankCode).HasMaxLength(10).IsRequired();
        entity.Property(e => e.Name).HasMaxLength(100).IsRequired();
        entity.Property(e => e.BusinessName).HasMaxLength(250).IsRequired();
        entity.Property(e => e.Rfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.TaxName).HasMaxLength(150);
        entity.Property(e => e.FiscalCodeXml).HasMaxLength(10);
        entity.Property(e => e.Status).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Comments).HasMaxLength(500);

        entity.HasIndex(e => new { e.CompanyId, e.BankCode });
    }
}

internal sealed class CompanyBankAccountConfiguration : IEntityTypeConfiguration<CompanyBankAccount>
{
    public void Configure(EntityTypeBuilder<CompanyBankAccount> entity)
    {
        entity.ToTable("CompanyBankAccounts", "BankingTreasury");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AccountNumber).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Clabe).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Currency).HasMaxLength(10).IsRequired();
        entity.Property(e => e.Alias).HasMaxLength(100).IsRequired();
        entity.Property(e => e.AccountType).HasMaxLength(30).IsRequired();
        entity.Property(e => e.AccountingAccount).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ComplementaryAccountingAccount).HasMaxLength(50);
        entity.Property(e => e.InitialBalance).HasPrecision(18, 2);
        entity.Property(e => e.CurrentBalance).HasPrecision(18, 2);
        entity.Property(e => e.LedgerBalance).HasPrecision(18, 2);
        entity.Property(e => e.ContactName).HasMaxLength(100);
        entity.Property(e => e.ContactPhone).HasMaxLength(50);
        entity.Property(e => e.AffinityGroup).HasMaxLength(50);
        entity.Property(e => e.Status).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Comments).HasMaxLength(500);

        entity.HasOne(e => e.Bank)
        .WithMany()
        .HasForeignKey(e => e.BankId)
        .OnDelete(DeleteBehavior.Restrict);

        entity.HasIndex(e => new { e.CompanyId, e.AccountNumber }).IsUnique();
    }
}

internal sealed class BeneficiaryBankAccountConfiguration : IEntityTypeConfiguration<BeneficiaryBankAccount>
{
    public void Configure(EntityTypeBuilder<BeneficiaryBankAccount> entity)
    {
        entity.ToTable("BeneficiaryBankAccounts", "BankingTreasury");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.BeneficiaryType).HasMaxLength(30).IsRequired();
        entity.Property(e => e.BeneficiaryName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.AccountNumber).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Clabe).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Currency).HasMaxLength(10).IsRequired();
        entity.Property(e => e.Branch).HasMaxLength(100);
        entity.Property(e => e.Contact).HasMaxLength(100);
        entity.Property(e => e.Phone).HasMaxLength(50);
        entity.Property(e => e.Email).HasMaxLength(150);
        entity.Property(e => e.Reference).HasMaxLength(100);
        entity.Property(e => e.Concept).HasMaxLength(250);
        entity.Property(e => e.Alias).HasMaxLength(100);
        entity.Property(e => e.Status).HasMaxLength(20).IsRequired();

        entity.HasOne(e => e.Bank)
        .WithMany()
        .HasForeignKey(e => e.BankId)
        .OnDelete(DeleteBehavior.Restrict);

        entity.HasIndex(e => new { e.CompanyId, e.BeneficiaryType, e.BeneficiaryId });
    }
}

internal sealed class TreasuryMovementRecordConfiguration : IEntityTypeConfiguration<TreasuryMovementRecord>
{
    public void Configure(EntityTypeBuilder<TreasuryMovementRecord> entity)
    {
        entity.ToTable("TreasuryMovementRecords", "BankingTreasury");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.MovementType).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Amount).HasPrecision(18, 2);
        entity.Property(e => e.Currency).HasMaxLength(10).IsRequired();
        entity.Property(e => e.ExchangeRate).HasPrecision(18, 4);
        entity.Property(e => e.AmountInPesos).HasPrecision(18, 2);
        entity.Property(e => e.Reference).HasMaxLength(150);
        entity.Property(e => e.Concept).HasMaxLength(500).IsRequired();
        entity.Property(e => e.BeneficiaryRfc).HasMaxLength(20);
        entity.Property(e => e.BeneficiaryName).HasMaxLength(200);
        entity.Property(e => e.ReconciledBy).HasMaxLength(100);
        entity.Property(e => e.ReconciliationNotes).HasMaxLength(500);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.PolicyToken).HasMaxLength(100);
        entity.Property(e => e.UuidCfdi).HasMaxLength(50);
        entity.Property(e => e.SatStatus).HasMaxLength(50);
        entity.Property(e => e.SystemComments).HasMaxLength(500);

        entity.HasOne(e => e.BankAccount)
        .WithMany()
        .HasForeignKey(e => e.BankAccountId)
        .OnDelete(DeleteBehavior.Restrict);

        entity.HasIndex(e => new { e.CompanyId, e.Folio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.BankAccountId, e.MovementDate });
    }
}

internal sealed class InterbankTransferRecordConfiguration : IEntityTypeConfiguration<InterbankTransferRecord>
{
    public void Configure(EntityTypeBuilder<InterbankTransferRecord> entity)
    {
        entity.ToTable("InterbankTransferRecords", "BankingTreasury");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TransferFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SourceAmount).HasPrecision(18, 2);
        entity.Property(e => e.SourceCurrency).HasMaxLength(10).IsRequired();
        entity.Property(e => e.TargetAmount).HasPrecision(18, 2);
        entity.Property(e => e.TargetCurrency).HasMaxLength(10).IsRequired();
        entity.Property(e => e.ExchangeRate).HasPrecision(18, 4);
        entity.Property(e => e.BankFee).HasPrecision(18, 2);
        entity.Property(e => e.BankFeeVat).HasPrecision(18, 2);
        entity.Property(e => e.Reference).HasMaxLength(100);
        entity.Property(e => e.Concept).HasMaxLength(500).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.ConfirmedBy).HasMaxLength(100);

        entity.HasOne(e => e.SourceBankAccount)
        .WithMany()
        .HasForeignKey(e => e.SourceBankAccountId)
        .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(e => e.TargetBankAccount)
        .WithMany()
        .HasForeignKey(e => e.TargetBankAccountId)
        .OnDelete(DeleteBehavior.Restrict);

        entity.HasIndex(e => new { e.CompanyId, e.TransferFolio }).IsUnique();
    }
}
