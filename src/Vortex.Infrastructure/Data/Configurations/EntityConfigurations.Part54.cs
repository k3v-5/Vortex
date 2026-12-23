using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class CfdiAutoKeywordRuleConfiguration : IEntityTypeConfiguration<CfdiAutoKeywordRule>
{
    public void Configure(EntityTypeBuilder<CfdiAutoKeywordRule> entity)
    {
        entity.ToTable("CfdiAutoKeywordRules", "ExpenseVerification");
        entity.HasKey(e => e.Id);

        entity.Property(e => e.RuleCode).HasMaxLength(40).IsRequired();
        entity.Property(e => e.KeywordPattern).HasMaxLength(120).IsRequired();
        entity.Property(e => e.ExpenseTypeClassification).HasMaxLength(80).IsRequired();
        entity.Property(e => e.LedgerAccountCode).HasMaxLength(40).IsRequired();
        entity.Property(e => e.LedgerAccountName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.SystemComments).HasMaxLength(500);

        entity.Property(e => e.DefaultVatRatePercent).HasPrecision(9, 2);
        entity.Property(e => e.MaxAutoApproveAmountMxn).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.RuleCode }).IsUnique();
    }
}

internal sealed class YardMovementExpenseTypeConfiguration : IEntityTypeConfiguration<YardMovementExpenseType>
{
    public void Configure(EntityTypeBuilder<YardMovementExpenseType> entity)
    {
        entity.ToTable("YardMovementExpenseTypes", "ExpenseVerification");
        entity.HasKey(e => e.Id);

        entity.Property(e => e.YardExpenseCode).HasMaxLength(30).IsRequired();
        entity.Property(e => e.ExpenseName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.YardLocationName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.LedgerAccountCode).HasMaxLength(40).IsRequired();
        entity.Property(e => e.AccountTypeClassification).HasMaxLength(60).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.SystemComments).HasMaxLength(500);

        entity.Property(e => e.DefaultTariffAmount).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.YardExpenseCode }).IsUnique();
    }
}

internal sealed class EmployeeExpenseBalanceAgreementConfiguration : IEntityTypeConfiguration<EmployeeExpenseBalanceAgreement>
{
    public void Configure(EntityTypeBuilder<EmployeeExpenseBalanceAgreement> entity)
    {
        entity.ToTable("EmployeeExpenseBalanceAgreements", "ExpenseVerification");
        entity.HasKey(e => e.Id);

        entity.Property(e => e.AgreementFolio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.VoucherFolio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.EmployeeCode).HasMaxLength(30).IsRequired();
        entity.Property(e => e.EmployeeName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.DeductionFrequency).HasMaxLength(40).IsRequired();
        entity.Property(e => e.AuthorizedByUser).HasMaxLength(100).IsRequired();
        entity.Property(e => e.AuthorizationTokenHmac).HasMaxLength(128);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Comments).HasMaxLength(500);

        entity.Property(e => e.OriginalUnverifiedBalance).HasPrecision(18, 2);
        entity.Property(e => e.AgreedPrincipalAmount).HasPrecision(18, 2);
        entity.Property(e => e.VatAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalAgreementAmount).HasPrecision(18, 2);
        entity.Property(e => e.RemainingBalanceAmount).HasPrecision(18, 2);
        entity.Property(e => e.InstallmentAmount).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.AgreementFolio }).IsUnique();
    }
}

internal sealed class ExpenseVerificationAuditLogConfiguration : IEntityTypeConfiguration<ExpenseVerificationAuditLog>
{
    public void Configure(EntityTypeBuilder<ExpenseVerificationAuditLog> entity)
    {
        entity.ToTable("ExpenseVerificationAuditLogs", "ExpenseVerification");
        entity.HasKey(e => e.Id);

        entity.Property(e => e.EntityName).HasMaxLength(60).IsRequired();
        entity.Property(e => e.ActionType).HasMaxLength(60).IsRequired();
        entity.Property(e => e.PerformedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Details).HasMaxLength(600).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.EntityName, e.EntityId });
    }
}

internal sealed class FinancialStatementConfigurationConfiguration : IEntityTypeConfiguration<FinancialStatementConfiguration>
{
    public void Configure(EntityTypeBuilder<FinancialStatementConfiguration> entity)
    {
        entity.ToTable("FinancialStatementConfigurations", "Accounting");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Name).HasMaxLength(150);
        entity.Property(e => e.AccountantName).HasMaxLength(150);
        entity.Property(e => e.AuthorizerName).HasMaxLength(150);
        entity.HasIndex(e => new { e.CompanyId, e.Name });
    }
}

internal sealed class FinancialStatementSectionConfiguration : IEntityTypeConfiguration<FinancialStatementSection>
{
    public void Configure(EntityTypeBuilder<FinancialStatementSection> entity)
    {
        entity.ToTable("FinancialStatementSections", "Accounting");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Title).HasMaxLength(200);
        entity.Property(e => e.OrderIndex).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.ConfigurationId, e.OrderIndex });
    }
}

internal sealed class FinancialStatementAccountMappingConfiguration : IEntityTypeConfiguration<FinancialStatementAccountMapping>
{
    public void Configure(EntityTypeBuilder<FinancialStatementAccountMapping> entity)
    {
        entity.ToTable("FinancialStatementAccountMappings", "Accounting");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AccountCode).HasMaxLength(50);
        entity.Property(e => e.AccountName).HasMaxLength(200);
        entity.HasIndex(e => new { e.ConfigurationId, e.SectionId, e.AccountCode });
    }
}

internal sealed class GeneralBalanceAccountItemConfiguration : IEntityTypeConfiguration<GeneralBalanceAccountItem>
{
    public void Configure(EntityTypeBuilder<GeneralBalanceAccountItem> entity)
    {
        entity.ToTable("GeneralBalanceAccountItems", "Accounting");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Name).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Group1).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Group2).HasMaxLength(100);
        entity.Property(e => e.Group3).HasMaxLength(100);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.Group1, e.Group2 });
    }
}

internal sealed class CompanyAccountingParameterConfiguration : IEntityTypeConfiguration<CompanyAccountingParameter>
{
    public void Configure(EntityTypeBuilder<CompanyAccountingParameter> entity)
    {
        entity.ToTable("CompanyAccountingParameters", "Accounting");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ParameterKey).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.ParameterKey }).IsUnique();
    }
}

internal sealed class AccountingPeriodControlConfiguration : IEntityTypeConfiguration<AccountingPeriodControl>
{
    public void Configure(EntityTypeBuilder<AccountingPeriodControl> entity)
    {
        entity.ToTable("AccountingPeriodControls", "Accounting");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TotalDebitsMxn).HasPrecision(18, 2);
        entity.Property(e => e.TotalCreditsMxn).HasPrecision(18, 2);
        entity.Property(e => e.NetIncomeMxn).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.FiscalYear, e.FiscalMonth }).IsUnique();
    }
}

internal sealed class AccountingAuxiliaryLedgerEntryConfiguration : IEntityTypeConfiguration<AccountingAuxiliaryLedgerEntry>
{
    public void Configure(EntityTypeBuilder<AccountingAuxiliaryLedgerEntry> entity)
    {
        entity.ToTable("AccountingAuxiliaryLedgerEntries", "Accounting");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.DebitMxn).HasPrecision(18, 2);
        entity.Property(e => e.CreditMxn).HasPrecision(18, 2);
        entity.Property(e => e.RunningBalanceMxn).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.AccountCode, e.EntryDateUtc });
    }
}

internal sealed class OperatorTripSettlementConfiguration : IEntityTypeConfiguration<OperatorTripSettlement>
{
    public void Configure(EntityTypeBuilder<OperatorTripSettlement> entity)
    {
        entity.ToTable("OperatorTripSettlements", "Settlements");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TotalFreightAmount).HasPrecision(18, 2);
        entity.Property(e => e.GrossPayAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalBonusesAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalAdvancesDeduction).HasPrecision(18, 2);
        entity.Property(e => e.TotalExpensesDeduction).HasPrecision(18, 2);
        entity.Property(e => e.TotalFuelExcessDeduction).HasPrecision(18, 2);
        entity.Property(e => e.TotalOtherDeductions).HasPrecision(18, 2);
        entity.Property(e => e.NetPayableAmount).HasPrecision(18, 2);
        entity.Property(e => e.ExchangeRate).HasPrecision(18, 4);
        entity.HasIndex(e => new { e.CompanyId, e.SettlementFolio }).IsUnique();
    }
}

internal sealed class OperatorTripSettlementLineConfiguration : IEntityTypeConfiguration<OperatorTripSettlementLine>
{
    public void Configure(EntityTypeBuilder<OperatorTripSettlementLine> entity)
    {
        entity.ToTable("OperatorTripSettlementLines", "Settlements");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.LoadedKm).HasPrecision(18, 2);
        entity.Property(e => e.EmptyKm).HasPrecision(18, 2);
        entity.Property(e => e.BaseFreightAmount).HasPrecision(18, 2);
        entity.Property(e => e.DriverCommissionRate).HasPrecision(18, 2);
        entity.Property(e => e.DriverTripPayAmount).HasPrecision(18, 2);
        entity.Property(e => e.SafetyBonusAmount).HasPrecision(18, 2);
        entity.Property(e => e.ManeuverBonusAmount).HasPrecision(18, 2);
        entity.Property(e => e.B1CrossBorderBonusUsd).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.OperatorTripSettlementId, e.TripFolio });
    }
}

internal sealed class OperatorTripSettlementExpenseConfiguration : IEntityTypeConfiguration<OperatorTripSettlementExpense>
{
    public void Configure(EntityTypeBuilder<OperatorTripSettlementExpense> entity)
    {
        entity.ToTable("OperatorTripSettlementExpenses", "Settlements");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Amount).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.OperatorTripSettlementId, e.ConceptCode });
    }
}

internal sealed class OperatorTripSettlementPeriodConfiguration : IEntityTypeConfiguration<OperatorTripSettlementPeriod>
{
    public void Configure(EntityTypeBuilder<OperatorTripSettlementPeriod> entity)
    {
        entity.ToTable("OperatorTripSettlementPeriods", "Settlements");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TotalDispersedAmount).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.FiscalYear, e.PeriodNumber }).IsUnique();
    }
}

internal sealed class OperatorTripSettlementAuditCommentConfiguration : IEntityTypeConfiguration<OperatorTripSettlementAuditComment>
{
    public void Configure(EntityTypeBuilder<OperatorTripSettlementAuditComment> entity)
    {
        entity.ToTable("OperatorTripSettlementAuditComments", "Settlements");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.OperatorTripSettlementId, e.CreatedAtUtc });
    }
}

internal sealed class OperatorTripSettlementDocumentHoldConfiguration : IEntityTypeConfiguration<OperatorTripSettlementDocumentHold>
{
    public void Configure(EntityTypeBuilder<OperatorTripSettlementDocumentHold> entity)
    {
        entity.ToTable("OperatorTripSettlementDocumentHolds", "Settlements");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.RetentionAmount).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.OperatorTripSettlementId, e.DocumentType });
    }
}

internal sealed class OperatorTripSettlementNonFiscalLayoutConfiguration : IEntityTypeConfiguration<OperatorTripSettlementNonFiscalLayout>
{
    public void Configure(EntityTypeBuilder<OperatorTripSettlementNonFiscalLayout> entity)
    {
        entity.ToTable("OperatorTripSettlementNonFiscalLayouts", "Settlements");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TotalDispersedAmount).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.BatchFolio }).IsUnique();
    }
}

internal sealed class ProfitSharingReceiptConfiguration : IEntityTypeConfiguration<ProfitSharingReceipt>
{
    public void Configure(EntityTypeBuilder<ProfitSharingReceipt> entity)
    {
        entity.ToTable("ProfitSharingReceipts", "Payroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.DailyWage).HasPrecision(18, 2);
        entity.Property(e => e.MonthlyWage).HasPrecision(18, 2);
        entity.Property(e => e.DaysWorkedInYear).HasPrecision(18, 2);
        entity.Property(e => e.SalariesEarnedInYear).HasPrecision(18, 2);
        entity.Property(e => e.PtuByDaysFactor).HasPrecision(18, 6);
        entity.Property(e => e.PtuBySalariesFactor).HasPrecision(18, 6);
        entity.Property(e => e.PtuAmountByDays).HasPrecision(18, 2);
        entity.Property(e => e.PtuAmountBySalaries).HasPrecision(18, 2);
        entity.Property(e => e.ThreeMonthsSalaryCap).HasPrecision(18, 2);
        entity.Property(e => e.ThreeYearsAveragePtuCap).HasPrecision(18, 2);
        entity.Property(e => e.AppliedPtuCap).HasPrecision(18, 2);
        entity.Property(e => e.GrossPtuPayable).HasPrecision(18, 2);
        entity.Property(e => e.UmaValueApplied).HasPrecision(18, 2);
        entity.Property(e => e.ExemptAmount).HasPrecision(18, 2);
        entity.Property(e => e.TaxableAmount).HasPrecision(18, 2);
        entity.Property(e => e.WithheldIncomeTax).HasPrecision(18, 2);
        entity.Property(e => e.OtherDeductions).HasPrecision(18, 2);
        entity.Property(e => e.NetPtuToPay).HasPrecision(18, 2);
        entity.Property(e => e.FiscalPaymentAmount).HasPrecision(18, 2);
        entity.Property(e => e.NonFiscalPaymentAmount).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.FiscalYear, e.EmployeeId }).IsUnique();
    }
}

internal sealed class ProfitSharingReceiptItemConfiguration : IEntityTypeConfiguration<ProfitSharingReceiptItem>
{
    public void Configure(EntityTypeBuilder<ProfitSharingReceiptItem> entity)
    {
        entity.ToTable("ProfitSharingReceiptItems", "Payroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Amount).HasPrecision(18, 2);
        entity.Property(e => e.TaxableAmount).HasPrecision(18, 2);
        entity.Property(e => e.ExemptAmount).HasPrecision(18, 2);
        entity.HasOne(e => e.Receipt).WithMany(r => r.Items).HasForeignKey(e => e.ReceiptId).OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class ProfitSharingMarbeteRecordConfiguration : IEntityTypeConfiguration<ProfitSharingMarbeteRecord>
{
    public void Configure(EntityTypeBuilder<ProfitSharingMarbeteRecord> entity)
    {
        entity.ToTable("ProfitSharingMarbetes", "Payroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AmountPaid).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.FiscalYear, e.MarbeteFolio }).IsUnique();
    }
}
