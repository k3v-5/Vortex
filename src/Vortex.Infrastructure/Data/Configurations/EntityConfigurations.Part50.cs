using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class EmployeeFonacotCreditRecordConfiguration : IEntityTypeConfiguration<EmployeeFonacotCreditRecord>
{
    public void Configure(EntityTypeBuilder<EmployeeFonacotCreditRecord> entity)
    {
        entity.ToTable("EmployeeFonacotCreditRecords", "SpecializedPayroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.EmployeeNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployeeFullName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.CreditNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Remarks).HasMaxLength(500);

        entity.HasIndex(e => new { e.CompanyId, e.EmployeeId, e.CreditNumber });
    }
}

internal sealed class FonacotLayoutBatchImportRecordConfiguration : IEntityTypeConfiguration<FonacotLayoutBatchImportRecord>
{
    public void Configure(EntityTypeBuilder<FonacotLayoutBatchImportRecord> entity)
    {
        entity.ToTable("FonacotLayoutBatchImportRecords", "SpecializedPayroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.BatchFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DiscrepancyStatus).HasMaxLength(50).IsRequired();
        entity.Property(e => e.FileName).HasMaxLength(200);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.Year, e.Month });
    }
}

internal sealed class PayrollLaborLiabilityProvisionRuleConfiguration : IEntityTypeConfiguration<PayrollLaborLiabilityProvisionRule>
{
    public void Configure(EntityTypeBuilder<PayrollLaborLiabilityProvisionRule> entity)
    {
        entity.ToTable("PayrollLaborLiabilityProvisionRules", "SpecializedPayroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ProvisionCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Name).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(500);
        entity.Property(e => e.AccountingAccountCode).HasMaxLength(50);
        entity.Property(e => e.LiabilityAccountCode).HasMaxLength(50);
        entity.Property(e => e.DepartmentScope).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.ProvisionCode, e.Status });
    }
}

internal sealed class StatePayrollTaxRateConfigurationConfiguration : IEntityTypeConfiguration<StatePayrollTaxRateConfiguration>
{
    public void Configure(EntityTypeBuilder<StatePayrollTaxRateConfiguration> entity)
    {
        entity.ToTable("StatePayrollTaxRateConfigurations", "SpecializedPayroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.StateCode).HasMaxLength(10).IsRequired();
        entity.Property(e => e.StateName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.StateCode });
    }
}

internal sealed class SpecializedPayrollAuditLogConfiguration : IEntityTypeConfiguration<SpecializedPayrollAuditLog>
{
    public void Configure(EntityTypeBuilder<SpecializedPayrollAuditLog> entity)
    {
        entity.ToTable("SpecializedPayrollAuditLogs", "SpecializedPayroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.EventCategory).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ReferenceFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.CryptographicProof).HasMaxLength(128).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(1000).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.EventCategory, e.CreatedAtUtc });
    }
}

internal sealed class TaxWithholdingBracketRecordConfiguration : IEntityTypeConfiguration<TaxWithholdingBracketRecord>
{
    public void Configure(EntityTypeBuilder<TaxWithholdingBracketRecord> entity)
    {
        entity.ToTable("TaxWithholdingBracketRecords", "PayrollFiscal");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.BracketType).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Periodicity).HasMaxLength(30).IsRequired();
        entity.Property(e => e.LowerLimit).HasColumnType("decimal(18,4)");
        entity.Property(e => e.UpperLimit).HasColumnType("decimal(18,4)");
        entity.Property(e => e.FixedFee).HasColumnType("decimal(18,4)");
        entity.Property(e => e.OverLimitPercentage).HasColumnType("decimal(8,4)");
        entity.Property(e => e.EmploymentSubsidyAmount).HasColumnType("decimal(18,4)");
        entity.Property(e => e.Notes).HasMaxLength(250);

        entity.HasIndex(e => new { e.CompanyId, e.FiscalYear, e.BracketType, e.Periodicity });
    }
}

internal sealed class SocialSecurityContributionRateRuleConfiguration : IEntityTypeConfiguration<SocialSecurityContributionRateRule>
{
    public void Configure(EntityTypeBuilder<SocialSecurityContributionRateRule> entity)
    {
        entity.ToTable("SocialSecurityContributionRateRules", "PayrollFiscal");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.InsuranceBranchCode).HasMaxLength(30).IsRequired();
        entity.Property(e => e.InsuranceBranchName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.EmployerRatePercentage).HasColumnType("decimal(8,4)");
        entity.Property(e => e.EmployeeRatePercentage).HasColumnType("decimal(8,4)");
        entity.Property(e => e.ExemptUmasThreshold).HasColumnType("decimal(8,4)");
        entity.Property(e => e.RiskClassLevel).HasMaxLength(10);
        entity.Property(e => e.RiskPremiumRate).HasColumnType("decimal(8,4)");

        entity.HasIndex(e => new { e.CompanyId, e.FiscalYear, e.InsuranceBranchCode });
    }
}

internal sealed class CanacarSbcAgreementTariffConfiguration : IEntityTypeConfiguration<CanacarSbcAgreementTariff>
{
    public void Configure(EntityTypeBuilder<CanacarSbcAgreementTariff> entity)
    {
        entity.ToTable("CanacarSbcAgreementTariffs", "PayrollFiscal");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.OperatorCategoryCode).HasMaxLength(40).IsRequired();
        entity.Property(e => e.OperatorCategoryName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.BaseAgreedSbcDaily).HasColumnType("decimal(18,4)");
        entity.Property(e => e.PerKmCompensationRate).HasColumnType("decimal(18,4)");
        entity.Property(e => e.LocalTripFactorBonus).HasColumnType("decimal(18,4)");
        entity.Property(e => e.UmasCapMultiplier).HasColumnType("decimal(8,2)");
        entity.Property(e => e.AgreementOfficialFolio).HasMaxLength(50);

        entity.HasIndex(e => new { e.CompanyId, e.FiscalYear, e.OperatorCategoryCode });
    }
}

internal sealed class StatutoryReferenceValueConfiguration : IEntityTypeConfiguration<StatutoryReferenceValue>
{
    public void Configure(EntityTypeBuilder<StatutoryReferenceValue> entity)
    {
        entity.ToTable("StatutoryReferenceValues", "PayrollFiscal");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ReferenceTypeCode).HasMaxLength(40).IsRequired();
        entity.Property(e => e.ReferenceName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.DailyAmount).HasColumnType("decimal(18,4)");
        entity.Property(e => e.MonthlyAmount).HasColumnType("decimal(18,4)");
        entity.Property(e => e.AnnualAmount).HasColumnType("decimal(18,4)");
        entity.Property(e => e.PublishedGazetteOfficialSource).HasMaxLength(50);

        entity.HasIndex(e => new { e.CompanyId, e.FiscalYear, e.ReferenceTypeCode });
    }
}

internal sealed class SeniorityIntegrationFactorRuleConfiguration : IEntityTypeConfiguration<SeniorityIntegrationFactorRule>
{
    public void Configure(EntityTypeBuilder<SeniorityIntegrationFactorRule> entity)
    {
        entity.ToTable("SeniorityIntegrationFactorRules", "PayrollFiscal");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.VacationPremiumPercentage).HasColumnType("decimal(8,4)");
        entity.Property(e => e.IntegrationFactor).HasColumnType("decimal(10,6)");

        entity.HasIndex(e => new { e.CompanyId, e.FiscalYear, e.SeniorityYears });
    }
}

internal sealed class BimonthlyVariableSbcRecordConfiguration : IEntityTypeConfiguration<BimonthlyVariableSbcRecord>
{
    public void Configure(EntityTypeBuilder<BimonthlyVariableSbcRecord> entity)
    {
        entity.ToTable("BimonthlyVariableSbcRecords", "PayrollFiscal");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.BimesterName).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployeeNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployeeFullName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.JobTitle).HasMaxLength(100);
        entity.Property(e => e.SocialSecurityNumberNss).HasMaxLength(15).IsRequired();
        entity.Property(e => e.FixedDailyWage).HasColumnType("decimal(18,4)");
        entity.Property(e => e.TotalVariablePerceptionsInBimester).HasColumnType("decimal(18,4)");
        entity.Property(e => e.DailyVariableSbc).HasColumnType("decimal(18,4)");
        entity.Property(e => e.IntegrationFactorApplied).HasColumnType("decimal(10,6)");
        entity.Property(e => e.PreviousIntegratedSbc).HasColumnType("decimal(18,4)");
        entity.Property(e => e.NewIntegratedSbc).HasColumnType("decimal(18,4)");
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Notes).HasMaxLength(500);

        entity.HasIndex(e => new { e.CompanyId, e.FiscalYear, e.BimesterNumber, e.EmployeeId });
    }
}

internal sealed class SuaAffiliationMovementRecordConfiguration : IEntityTypeConfiguration<SuaAffiliationMovementRecord>
{
    public void Configure(EntityTypeBuilder<SuaAffiliationMovementRecord> entity)
    {
        entity.ToTable("SuaAffiliationMovementRecords", "PayrollFiscal");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.MovementBatchFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SocialSecurityNumberNss).HasMaxLength(15).IsRequired();
        entity.Property(e => e.Curp).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Rfc).HasMaxLength(15).IsRequired();
        entity.Property(e => e.EmployeeFullName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.MovementTypeCode).HasMaxLength(5).IsRequired();
        entity.Property(e => e.MovementTypeDescription).HasMaxLength(100).IsRequired();
        entity.Property(e => e.IntegratedDailySalarySbc).HasColumnType("decimal(18,4)");
        entity.Property(e => e.SeparationReasonCode).HasMaxLength(5);
        entity.Property(e => e.ExportStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.ExportedByUser).HasMaxLength(100);
        entity.Property(e => e.IdseAcknowledgementFolio).HasMaxLength(50);
        entity.Property(e => e.FormattedSuaLayoutLine).HasMaxLength(200);

        entity.HasIndex(e => new { e.CompanyId, e.MovementBatchFolio, e.MovementTypeCode });
    }
}

internal sealed class PayrollFiscalAuditLogConfiguration : IEntityTypeConfiguration<PayrollFiscalAuditLog>
{
    public void Configure(EntityTypeBuilder<PayrollFiscalAuditLog> entity)
    {
        entity.ToTable("PayrollFiscalAuditLogs", "PayrollFiscal");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ActionType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EntityAffected).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(1000).IsRequired();
        entity.Property(e => e.PerformedByUser).HasMaxLength(100).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.ActionType, e.TimestampUtc });
    }
}

internal sealed class OperatorSchoolPayrollPeriodConfiguration : IEntityTypeConfiguration<OperatorSchoolPayrollPeriod>
{
    public void Configure(EntityTypeBuilder<OperatorSchoolPayrollPeriod> entity)
    {
        entity.ToTable("OperatorSchoolPayrollPeriods", "SpecializedOperationsPayroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.PeriodFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.PeriodName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.TotalDisbursedPerceptions).HasColumnType("decimal(18,2)");
        entity.Property(e => e.TotalDisbursedDeductions).HasColumnType("decimal(18,2)");
        entity.Property(e => e.TotalNetDisbursed).HasColumnType("decimal(18,2)");
        entity.Property(e => e.AuthorizationToken).HasMaxLength(100);

        entity.HasIndex(e => new { e.CompanyId, e.FiscalYear, e.PeriodNumber });
    }
}

internal sealed class OperatorSchoolPayrollTariffConfiguration : IEntityTypeConfiguration<OperatorSchoolPayrollTariff>
{
    public void Configure(EntityTypeBuilder<OperatorSchoolPayrollTariff> entity)
    {
        entity.ToTable("OperatorSchoolPayrollTariffs", "SpecializedOperationsPayroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TariffCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ProgramLevel).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DailyStipendAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.GuaranteedMinimumDailyWage).HasColumnType("decimal(18,2)");
        entity.Property(e => e.DailyImssWithholding).HasColumnType("decimal(18,2)");
        entity.Property(e => e.DailyUnionFeeWithholding).HasColumnType("decimal(18,2)");
        entity.Property(e => e.DailyIsrBaseSalary).HasColumnType("decimal(18,2)");
        entity.Property(e => e.IsrWithholdingPercentage).HasColumnType("decimal(8,4)");
        entity.Property(e => e.MealAllowanceDaily).HasColumnType("decimal(18,2)");

        entity.HasIndex(e => new { e.CompanyId, e.FiscalYear, e.TariffCode });
    }
}

internal sealed class OperatorSchoolPayrollReceiptConfiguration : IEntityTypeConfiguration<OperatorSchoolPayrollReceipt>
{
    public void Configure(EntityTypeBuilder<OperatorSchoolPayrollReceipt> entity)
    {
        entity.ToTable("OperatorSchoolPayrollReceipts", "SpecializedOperationsPayroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.OperatorName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.OperatorEmployeeNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DaysAttended).HasColumnType("decimal(8,2)");
        entity.Property(e => e.DaysAbsentUnjustified).HasColumnType("decimal(8,2)");
        entity.Property(e => e.DaysSuspended).HasColumnType("decimal(8,2)");
        entity.Property(e => e.DaysMedicalLeave).HasColumnType("decimal(8,2)");
        entity.Property(e => e.DailyRate).HasColumnType("decimal(18,2)");
        entity.Property(e => e.GrossPerceptions).HasColumnType("decimal(18,2)");
        entity.Property(e => e.TotalDeductions).HasColumnType("decimal(18,2)");
        entity.Property(e => e.NetPayment).HasColumnType("decimal(18,2)");
        entity.Property(e => e.SimulatorEvaluationScore).HasColumnType("decimal(8,2)");
        entity.Property(e => e.AttendanceBonus).HasColumnType("decimal(18,2)");
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.BankDepositReference).HasMaxLength(100);
        entity.Property(e => e.BankClabe).HasMaxLength(30);
        entity.Property(e => e.AuthorizationToken).HasMaxLength(100);
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);

        entity.HasOne(e => e.Period)
        .WithMany(p => p.Receipts)
        .HasForeignKey(e => e.PeriodId)
        .OnDelete(DeleteBehavior.Restrict);

        entity.HasIndex(e => new { e.CompanyId, e.PeriodId, e.OperatorId });
    }
}
