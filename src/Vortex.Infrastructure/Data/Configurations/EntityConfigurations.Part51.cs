using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class CargoLashingPayrollPeriodConfiguration : IEntityTypeConfiguration<CargoLashingPayrollPeriod>
{
    public void Configure(EntityTypeBuilder<CargoLashingPayrollPeriod> entity)
    {
        entity.ToTable("CargoLashingPayrollPeriods", "SpecializedOperationsPayroll");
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

internal sealed class CargoLashingTariffRuleConfiguration : IEntityTypeConfiguration<CargoLashingTariffRule>
{
    public void Configure(EntityTypeBuilder<CargoLashingTariffRule> entity)
    {
        entity.ToTable("CargoLashingTariffRules", "SpecializedOperationsPayroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TariffCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.PlatformType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DayShiftRate).HasColumnType("decimal(18,2)");
        entity.Property(e => e.NightShiftRate).HasColumnType("decimal(18,2)");
        entity.Property(e => e.DinnerAllowanceRate).HasColumnType("decimal(18,2)");
        entity.Property(e => e.HolidayShiftRate).HasColumnType("decimal(18,2)");
        entity.Property(e => e.OutOfTownDayRate).HasColumnType("decimal(18,2)");
        entity.Property(e => e.OutOfTownNightRate).HasColumnType("decimal(18,2)");
        entity.Property(e => e.OutOfTownHolidayRate).HasColumnType("decimal(18,2)");
        entity.Property(e => e.HazmatRiskSurchargeRate).HasColumnType("decimal(8,4)");
        entity.Property(e => e.MinimumDailyGuaranteedWage).HasColumnType("decimal(18,2)");
        entity.Property(e => e.MinimumWeeklyGuaranteedWage).HasColumnType("decimal(18,2)");
        entity.Property(e => e.UnionFeePercentage).HasColumnType("decimal(8,4)");

        entity.HasIndex(e => new { e.CompanyId, e.FiscalYear, e.TariffCode });
    }
}

internal sealed class CargoLashingPayrollReceiptConfiguration : IEntityTypeConfiguration<CargoLashingPayrollReceipt>
{
    public void Configure(EntityTypeBuilder<CargoLashingPayrollReceipt> entity)
    {
        entity.ToTable("CargoLashingPayrollReceipts", "SpecializedOperationsPayroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.WorkerName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.EmployeeNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.GrossPerceptions).HasColumnType("decimal(18,2)");
        entity.Property(e => e.GuaranteedMinimumAdjustment).HasColumnType("decimal(18,2)");
        entity.Property(e => e.TotalDeductions).HasColumnType("decimal(18,2)");
        entity.Property(e => e.NetPayment).HasColumnType("decimal(18,2)");
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.BankDepositReference).HasMaxLength(100);
        entity.Property(e => e.BankClabe).HasMaxLength(30);
        entity.Property(e => e.AuthorizationToken).HasMaxLength(100);
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);

        entity.HasOne(e => e.Period)
        .WithMany(p => p.Receipts)
        .HasForeignKey(e => e.PeriodId)
        .OnDelete(DeleteBehavior.Restrict);

        entity.HasIndex(e => new { e.CompanyId, e.PeriodId, e.WorkerId });
    }
}

internal sealed class SpecializedProductivityBonusRuleConfiguration : IEntityTypeConfiguration<SpecializedProductivityBonusRule>
{
    public void Configure(EntityTypeBuilder<SpecializedProductivityBonusRule> entity)
    {
        entity.ToTable("SpecializedProductivityBonusRules", "SpecializedOperationsPayroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.BonusCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.BonusName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.PositionCategory).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CalculationMetric).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TargetThreshold).HasColumnType("decimal(18,2)");
        entity.Property(e => e.BaseBonusAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.OverachievementBonusAmount).HasColumnType("decimal(18,2)");

        entity.HasIndex(e => new { e.CompanyId, e.BonusCode, e.PositionCategory });
    }
}

internal sealed class CorporateBenefitPackageRuleConfiguration : IEntityTypeConfiguration<CorporateBenefitPackageRule>
{
    public void Configure(EntityTypeBuilder<CorporateBenefitPackageRule> entity)
    {
        entity.ToTable("CorporateBenefitPackageRules", "SpecializedOperationsPayroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.PackageCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.PackageName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.ApplicableCategory).HasMaxLength(50).IsRequired();
        entity.Property(e => e.GroceryVoucherMonthlyAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.SavingsFundEmployerMatchPercentage).HasColumnType("decimal(8,4)");
        entity.Property(e => e.LifeInsuranceCoverageAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.TransportationStipendDailyAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.MajorMedicalInsuranceCoverage).HasColumnType("decimal(18,2)");

        entity.HasIndex(e => new { e.CompanyId, e.PackageCode });
    }
}

internal sealed class FleetGroupDeductionRuleConfiguration : IEntityTypeConfiguration<FleetGroupDeductionRule>
{
    public void Configure(EntityTypeBuilder<FleetGroupDeductionRule> entity)
    {
        entity.ToTable("FleetGroupDeductionRules", "SpecializedOperationsPayroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.DeductionCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DeductionName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.TargetGroup).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DeductionType).HasMaxLength(30).IsRequired();
        entity.Property(e => e.AmountOrPercentage).HasColumnType("decimal(18,4)");
        entity.Property(e => e.Frequency).HasMaxLength(30).IsRequired();
        entity.Property(e => e.SatDeductionKey).HasMaxLength(10).IsRequired();
        entity.Property(e => e.AccountingAccountCode).HasMaxLength(50).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.DeductionCode });
    }
}

internal sealed class ExtraordinaryPayrollReceiptRecordConfiguration : IEntityTypeConfiguration<ExtraordinaryPayrollReceiptRecord>
{
    public void Configure(EntityTypeBuilder<ExtraordinaryPayrollReceiptRecord> entity)
    {
        entity.ToTable("ExtraordinaryPayrollReceiptRecords", "SpecializedOperationsPayroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ReceiptFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployeeName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.EmployeeNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ReceiptType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TotalPerceptions).HasColumnType("decimal(18,2)");
        entity.Property(e => e.TotalDeductions).HasColumnType("decimal(18,2)");
        entity.Property(e => e.NetAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.ReasonDescription).HasMaxLength(500).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CfdiUuid).HasMaxLength(50);
        entity.Property(e => e.AuthorizationToken).HasMaxLength(100);
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);

        entity.HasIndex(e => new { e.CompanyId, e.ReceiptFolio, e.EmployeeId });
    }
}

internal sealed class SpecializedOperationsPayrollAuditLogConfiguration : IEntityTypeConfiguration<SpecializedOperationsPayrollAuditLog>
{
    public void Configure(EntityTypeBuilder<SpecializedOperationsPayrollAuditLog> entity)
    {
        entity.ToTable("SpecializedOperationsPayrollAuditLogs", "SpecializedOperationsPayroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.OperationType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EntityName).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(1000).IsRequired();
        entity.Property(e => e.SecurityTokenUsed).HasMaxLength(100);
        entity.Property(e => e.PerformedBy).HasMaxLength(100).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.OperationType, e.PerformedAtUtc });
    }
}

internal sealed class PayrollIncidentTypeRecordConfiguration : IEntityTypeConfiguration<PayrollIncidentTypeRecord>
{
    public void Configure(EntityTypeBuilder<PayrollIncidentTypeRecord> entity)
    {
        entity.ToTable("PayrollIncidentTypes", "PayrollIncidents");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Code).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Name).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Category).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(500);

        entity.HasIndex(e => new { e.CompanyId, e.Code }).IsUnique();
    }
}

internal sealed class ClientOperationalIncidentTypeRecordConfiguration : IEntityTypeConfiguration<ClientOperationalIncidentTypeRecord>
{
    public void Configure(EntityTypeBuilder<ClientOperationalIncidentTypeRecord> entity)
    {
        entity.ToTable("ClientOperationalIncidentTypes", "PayrollIncidents");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Code).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(150).IsRequired();
        entity.Property(e => e.ClientName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.OperationType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(20).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.Code });
    }
}

internal sealed class IncidentAuthorizationEmailRuleConfiguration : IEntityTypeConfiguration<IncidentAuthorizationEmailRule>
{
    public void Configure(EntityTypeBuilder<IncidentAuthorizationEmailRule> entity)
    {
        entity.ToTable("IncidentAuthorizationEmailRules", "PayrollIncidents");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.PositionOrRole).HasMaxLength(80).IsRequired();
        entity.Property(e => e.RecipientEmails).HasMaxLength(300).IsRequired();
        entity.Property(e => e.AdditionalCcEmails).HasMaxLength(300);
        entity.Property(e => e.Status).HasMaxLength(20).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.PositionOrRole });
    }
}

internal sealed class AguinaldoIncidentImpactConfigConfiguration : IEntityTypeConfiguration<AguinaldoIncidentImpactConfig>
{
    public void Configure(EntityTypeBuilder<AguinaldoIncidentImpactConfig> entity)
    {
        entity.ToTable("AguinaldoIncidentImpactConfigs", "PayrollIncidents");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.IncidentTypeCode).HasMaxLength(20).IsRequired();
        entity.Property(e => e.IncidentTypeName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(20).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.IncidentTypeId });
    }
}

internal sealed class IndividualScheduledBonusDeductionConfiguration : IEntityTypeConfiguration<IndividualScheduledBonusDeduction>
{
    public void Configure(EntityTypeBuilder<IndividualScheduledBonusDeduction> entity)
    {
        entity.ToTable("IndividualScheduledBonusDeductions", "PayrollIncidents");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.EmployeeCode).HasMaxLength(30).IsRequired();
        entity.Property(e => e.EmployeeFullName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.ConceptName).HasMaxLength(80).IsRequired();
        entity.Property(e => e.ConceptType).HasMaxLength(30).IsRequired();
        entity.Property(e => e.TotalOriginalAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.CurrentBalance).HasColumnType("decimal(18,2)");
        entity.Property(e => e.InstallmentAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.Frequency).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Comments).HasMaxLength(500);

        entity.HasIndex(e => new { e.CompanyId, e.EmployeeId, e.Status });
    }
}

internal sealed class IndividualBonusDeductionAdjustmentRecordConfiguration : IEntityTypeConfiguration<IndividualBonusDeductionAdjustmentRecord>
{
    public void Configure(EntityTypeBuilder<IndividualBonusDeductionAdjustmentRecord> entity)
    {
        entity.ToTable("IndividualBonusDeductionAdjustments", "PayrollIncidents");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.EmployeeCode).HasMaxLength(30).IsRequired();
        entity.Property(e => e.EmployeeFullName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.AdjustmentType).HasMaxLength(30).IsRequired();
        entity.Property(e => e.AdjustmentAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.PreviousBalance).HasColumnType("decimal(18,2)");
        entity.Property(e => e.NewBalance).HasColumnType("decimal(18,2)");
        entity.Property(e => e.PeriodCode).HasMaxLength(40).IsRequired();
        entity.Property(e => e.Reason).HasMaxLength(250).IsRequired();
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(20).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.ScheduledBonusDeductionId });
    }
}

internal sealed class PayrollConceptLayoutBatchConfiguration : IEntityTypeConfiguration<PayrollConceptLayoutBatch>
{
    public void Configure(EntityTypeBuilder<PayrollConceptLayoutBatch> entity)
    {
        entity.ToTable("PayrollConceptLayoutBatches", "PayrollIncidents");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.BatchFolio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.PeriodCode).HasMaxLength(40).IsRequired();
        entity.Property(e => e.FileName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.LayoutType).HasMaxLength(40).IsRequired();
        entity.Property(e => e.TotalAmountPerceptions).HasColumnType("decimal(18,2)");
        entity.Property(e => e.TotalAmountDeductions).HasColumnType("decimal(18,2)");
        entity.Property(e => e.Status).HasMaxLength(20).IsRequired();
        entity.Property(e => e.ValidationNotes).HasMaxLength(500);

        entity.HasIndex(e => new { e.CompanyId, e.BatchFolio }).IsUnique();
    }
}
