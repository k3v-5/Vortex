using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class PayrollImssVariabilityRecordConfiguration : IEntityTypeConfiguration<PayrollImssVariabilityRecord>
{
    public void Configure(EntityTypeBuilder<PayrollImssVariabilityRecord> entity)
    {
        entity.ToTable("PayrollImssVariabilityRecords", "Payroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.EmployeeNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployeeName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Nss).HasMaxLength(20);
        entity.Property(e => e.FixedBaseDailySalary).HasPrecision(18, 2);
        entity.Property(e => e.SeniorityFactor).HasPrecision(18, 6);
        entity.Property(e => e.FixedSbc).HasPrecision(18, 4);
        entity.Property(e => e.VariablePerceptionsTotal).HasPrecision(18, 2);
        entity.Property(e => e.AverageDailyVariableAmount).HasPrecision(18, 4);
        entity.Property(e => e.CalculatedTotalSbc).HasPrecision(18, 4);
        entity.Property(e => e.CappedSbcApplied).HasPrecision(18, 4);
        entity.Property(e => e.PreviousSbc).HasPrecision(18, 4);
        entity.Property(e => e.SbcVarianceDelta).HasPrecision(18, 4);
        entity.Property(e => e.ApprovedBy).HasMaxLength(100);
        entity.Property(e => e.IdseFolioLote).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.FiscalYear, e.BiMonth, e.EmployeeId });
    }
}

internal sealed class PayrollSuaInfonavitConfrontaConfiguration : IEntityTypeConfiguration<PayrollSuaInfonavitConfronta>
{
    public void Configure(EntityTypeBuilder<PayrollSuaInfonavitConfronta> entity)
    {
        entity.ToTable("PayrollSuaInfonavitConfrontas", "Payroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.EmployerRegistrationNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployeeNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployeeName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Nss).HasMaxLength(20);
        entity.Property(e => e.InfonavitCreditNumber).HasMaxLength(50);
        entity.Property(e => e.InternalPayrollAmount).HasPrecision(18, 2);
        entity.Property(e => e.SuaEmittedAmount).HasPrecision(18, 2);
        entity.Property(e => e.ImssCedulaAmount).HasPrecision(18, 2);
        entity.Property(e => e.InfonavitEbaAmount).HasPrecision(18, 2);
        entity.Property(e => e.NetDifferenceAmount).HasPrecision(18, 2);
        entity.Property(e => e.ExplanationNotes).HasMaxLength(500);
        entity.Property(e => e.ResolvedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.FiscalYear, e.MonthNumber, e.DifferenceType });
    }
}

internal sealed class StatePayrollTaxConfigConfiguration : IEntityTypeConfiguration<StatePayrollTaxConfig>
{
    public void Configure(EntityTypeBuilder<StatePayrollTaxConfig> entity)
    {
        entity.ToTable("StatePayrollTaxConfigs", "Payroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.StateCode).HasMaxLength(10).IsRequired();
        entity.Property(e => e.StateName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.TaxRatePercentage).HasPrecision(8, 4);
        entity.Property(e => e.SurchargeOrEcologicalRatePercentage).HasPrecision(8, 4);
        entity.Property(e => e.TotalEffectiveRate).HasPrecision(8, 4);
        entity.Property(e => e.LegalTreasuryKey).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.StateCode });
    }
}

internal sealed class CrossBorderPayrollBatchConfiguration : IEntityTypeConfiguration<CrossBorderPayrollBatch>
{
    public void Configure(EntityTypeBuilder<CrossBorderPayrollBatch> entity)
    {
        entity.ToTable("CrossBorderPayrollBatches", "Payroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.BatchFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(250);
        entity.Property(e => e.ExchangeRateUsdMxn).HasPrecision(18, 4);
        entity.Property(e => e.TotalGrossUsd).HasPrecision(18, 2);
        entity.Property(e => e.TotalGrossMxnEquivalent).HasPrecision(18, 2);
        entity.Property(e => e.TotalWithholdingUsd).HasPrecision(18, 2);
        entity.Property(e => e.TotalNetPayableUsd).HasPrecision(18, 2);
        entity.Property(e => e.AchPaymentBatchReference).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.BatchFolio });
    }
}

internal sealed class OperatorSalaryBandCategoryConfiguration : IEntityTypeConfiguration<OperatorSalaryBandCategory>
{
    public void Configure(EntityTypeBuilder<OperatorSalaryBandCategory> entity)
    {
        entity.ToTable("OperatorSalaryBandCategories", "Payroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CategoryCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CategoryName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.OperationType).HasMaxLength(50);
        entity.Property(e => e.BaseSalaryWeekly).HasPrecision(18, 2);
        entity.Property(e => e.GuaranteedDailyRate).HasPrecision(18, 2);
        entity.Property(e => e.RatePerKilometer).HasPrecision(18, 4);
        entity.Property(e => e.PerformanceFuelBonusTarget).HasPrecision(8, 2);
        entity.Property(e => e.FuelBonusAmountPerTarget).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.CategoryCode });
    }
}

internal sealed class OperatorSalaryClassificationTierConfiguration : IEntityTypeConfiguration<OperatorSalaryClassificationTier>
{
    public void Configure(EntityTypeBuilder<OperatorSalaryClassificationTier> entity)
    {
        entity.ToTable("OperatorSalaryClassificationTiers", "Payroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TabulatorName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.CategoryName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.StartKm).HasPrecision(18, 2);
        entity.Property(e => e.EndKm).HasPrecision(18, 2);
        entity.Property(e => e.OperatorLoadedKmRate).HasPrecision(18, 4);
        entity.Property(e => e.OperatorEmptyKmRate).HasPrecision(18, 4);
        entity.Property(e => e.HelperLoadedKmRate).HasPrecision(18, 4);
        entity.Property(e => e.HelperEmptyKmRate).HasPrecision(18, 4);
        entity.HasIndex(e => new { e.CompanyId, e.TabulatorId, e.CategoryName });
    }
}

internal sealed class PayrollCostCenterItemConfiguration : IEntityTypeConfiguration<PayrollCostCenterItem>
{
    public void Configure(EntityTypeBuilder<PayrollCostCenterItem> entity)
    {
        entity.ToTable("PayrollCostCenterItems", "Payroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CostCenterCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CostCenterName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.DepartmentCode).HasMaxLength(50);
        entity.Property(e => e.TotalPerceptionsAllocated).HasPrecision(18, 2);
        entity.Property(e => e.TotalDeductionsAllocated).HasPrecision(18, 2);
        entity.Property(e => e.TotalNetAllocated).HasPrecision(18, 2);
        entity.Property(e => e.AccountingLedgerAccount).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.CostCenterCode });
    }
}
internal sealed class CorporateBankAccountConfiguration : IEntityTypeConfiguration<CorporateBankAccount>
{
    public void Configure(EntityTypeBuilder<CorporateBankAccount> entity)
    {
        entity.ToTable("CorporateBankAccounts", "Treasury");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AccountNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ClabeNumber).HasMaxLength(18).IsRequired();
        entity.Property(e => e.BankKey).HasMaxLength(50).IsRequired();
        entity.Property(e => e.BankName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.BranchName).HasMaxLength(100);
        entity.Property(e => e.Currency).HasMaxLength(10).IsRequired();
        entity.Property(e => e.InitialBalance).HasPrecision(18, 2);
        entity.Property(e => e.CurrentBalance).HasPrecision(18, 2);
        entity.Property(e => e.AccountingLedgerCode).HasMaxLength(50);
        entity.Property(e => e.SatBankCode).HasMaxLength(10);
        entity.HasIndex(e => new { e.CompanyId, e.AccountNumber });
        entity.HasMany(e => e.Movements)
        .WithOne(m => m.CorporateBankAccount)
        .HasForeignKey(m => m.CorporateBankAccountId)
        .OnDelete(DeleteBehavior.Restrict);
        entity.HasMany(e => e.ReconciliationBatches)
        .WithOne(r => r.CorporateBankAccount)
        .HasForeignKey(r => r.CorporateBankAccountId)
        .OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class BankMovementTransactionConfiguration : IEntityTypeConfiguration<BankMovementTransaction>
{
    public void Configure(EntityTypeBuilder<BankMovementTransaction> entity)
    {
        entity.ToTable("BankMovementTransactions", "Treasury");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.MovementFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Amount).HasPrecision(18, 2);
        entity.Property(e => e.Currency).HasMaxLength(10).IsRequired();
        entity.Property(e => e.ExchangeRate).HasPrecision(18, 4);
        entity.Property(e => e.ReferenceNumber).HasMaxLength(100);
        entity.Property(e => e.BeneficiaryOrPayerName).HasMaxLength(200);
        entity.Property(e => e.BeneficiaryRfc).HasMaxLength(20);
        entity.Property(e => e.Description).HasMaxLength(500);
        entity.Property(e => e.ReconciledBy).HasMaxLength(100);
        entity.Property(e => e.AccountingVoucherFolio).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.MovementFolio });
        entity.HasIndex(e => new { e.CorporateBankAccountId, e.ValueDate });
        entity.HasOne(e => e.ReconciliationBatch)
        .WithMany(b => b.Movements)
        .HasForeignKey(e => e.ManualBankReconciliationBatchId)
        .IsRequired(false)
        .OnDelete(DeleteBehavior.SetNull);
    }
}

internal sealed class ManualBankReconciliationBatchConfiguration : IEntityTypeConfiguration<ManualBankReconciliationBatch>
{
    public void Configure(EntityTypeBuilder<ManualBankReconciliationBatch> entity)
    {
        entity.ToTable("ManualBankReconciliationBatches", "Treasury");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.BatchFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.BankStatementClosingBalance).HasPrecision(18, 2);
        entity.Property(e => e.BookLedgerClosingBalance).HasPrecision(18, 2);
        entity.Property(e => e.InTransitDepositsTotal).HasPrecision(18, 2);
        entity.Property(e => e.OutstandingChecksAndChargesTotal).HasPrecision(18, 2);
        entity.Property(e => e.NetReconciliationDifference).HasPrecision(18, 2);
        entity.Property(e => e.ReconciliationNotes).HasMaxLength(500);
        entity.Property(e => e.ApprovedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.BatchFolio });
        entity.HasIndex(e => new { e.CorporateBankAccountId, e.FiscalYear, e.MonthNumber });
    }
}

internal sealed class CashFlowCategoryBudgetConfiguration : IEntityTypeConfiguration<CashFlowCategoryBudget>
{
    public void Configure(EntityTypeBuilder<CashFlowCategoryBudget> entity)
    {
        entity.ToTable("CashFlowCategoryBudgets", "Treasury");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ConceptCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ConceptName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.ProjectedMonthlyBudget).HasPrecision(18, 2);
        entity.Property(e => e.RealAccruedAmount).HasPrecision(18, 2);
        entity.Property(e => e.AccountingLedgerGroup).HasMaxLength(50);
        entity.Property(e => e.SatGroupCode).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.ConceptCode });
    }
}

internal sealed class TreasuryLayOutBatchConfiguration : IEntityTypeConfiguration<TreasuryLayOutBatch>
{
    public void Configure(EntityTypeBuilder<TreasuryLayOutBatch> entity)
    {
        entity.ToTable("TreasuryLayOutBatches", "Treasury");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.LayoutFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.BankDestinationProtocol).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TotalBatchAmount).HasPrecision(18, 2);
        entity.Property(e => e.PayloadSha256Hash).HasMaxLength(100);
        entity.Property(e => e.DispersedBy).HasMaxLength(100);
        entity.Property(e => e.BankDispersalTrackingCode).HasMaxLength(100);
        entity.Property(e => e.Status).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.LayoutFolio });
    }
}

internal sealed class WorkerMedicalDisabilityConfiguration : IEntityTypeConfiguration<WorkerMedicalDisability>
{
    public void Configure(EntityTypeBuilder<WorkerMedicalDisability> entity)
    {
        entity.ToTable("WorkerMedicalDisabilities", "Treasury");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CertificateFolioImss).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployeeNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployeeName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Nss).HasMaxLength(20).IsRequired();
        entity.Property(e => e.SubsidyPercentage).HasPrecision(8, 2);
        entity.Property(e => e.BaseDailySalary).HasPrecision(18, 2);
        entity.Property(e => e.TotalEstimatedSubsidyAmount).HasPrecision(18, 2);
        entity.Property(e => e.DiagnosisCodeCie10).HasMaxLength(20);
        entity.Property(e => e.DiagnosisDescription).HasMaxLength(250);
        entity.Property(e => e.MedicalUnitClinicNumber).HasMaxLength(50);
        entity.Property(e => e.AttendingPhysicianName).HasMaxLength(150);
        entity.Property(e => e.EvidenceDocumentUrl).HasMaxLength(500);
        entity.Property(e => e.EvidenceSha256).HasMaxLength(100);
        entity.Property(e => e.SuaIncidentRegistrationFolio).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.CertificateFolioImss });
        entity.HasIndex(e => new { e.EmployeeId, e.StartDate });
    }
}
