using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class PayrollProvisionConfiguration : IEntityTypeConfiguration<PayrollProvision>
{
    public void Configure(EntityTypeBuilder<PayrollProvision> entity)
    {
        entity.ToTable("PayrollProvisions", "Payroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.PercentageRate).HasPrecision(8, 4);
        entity.Property(e => e.FixedMonthlyAmount).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.ProvisionCode }).IsUnique();
    }
}

internal sealed class PayrollProvisionEntryConfiguration : IEntityTypeConfiguration<PayrollProvisionEntry>
{
    public void Configure(EntityTypeBuilder<PayrollProvisionEntry> entity)
    {
        entity.ToTable("PayrollProvisionEntries", "Payroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.BasePayrollAmount).HasPrecision(18, 2);
        entity.Property(e => e.ProvisionRateApplied).HasPrecision(8, 4);
        entity.Property(e => e.ProvisionAmountCalculated).HasPrecision(18, 2);
        entity.Property(e => e.AccumulatedYearToDateAmount).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.FiscalYear, e.Month, e.ProvisionCode, e.CostCenterCode });
    }
}

internal sealed class PayrollEmployerLiabilityConfiguration : IEntityTypeConfiguration<PayrollEmployerLiability>
{
    public void Configure(EntityTypeBuilder<PayrollEmployerLiability> entity)
    {
        entity.ToTable("PayrollEmployerLiabilities", "Payroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.RatePercentage).HasPrecision(8, 4);
        entity.HasIndex(e => new { e.CompanyId, e.LiabilityCode }).IsUnique();
    }
}

internal sealed class PayrollProvisionAccountMappingConfiguration : IEntityTypeConfiguration<PayrollProvisionAccountMapping>
{
    public void Configure(EntityTypeBuilder<PayrollProvisionAccountMapping> entity)
    {
        entity.ToTable("PayrollProvisionAccountMappings", "Payroll");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.ProvisionOrLiabilityCode, e.CostCenterCode });
    }
}

internal sealed class EmployeeMasterConfiguration : IEntityTypeConfiguration<EmployeeMaster>
{
    public void Configure(EntityTypeBuilder<EmployeeMaster> entity)
    {
        entity.ToTable("EmployeeMasters", "Workforce");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.EmployeeNumber }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.Rfc });
        entity.HasIndex(e => new { e.CompanyId, e.Curp });
        entity.HasIndex(e => new { e.CompanyId, e.WorkerType, e.EmploymentStatus });
        entity.HasOne(e => e.Address).WithOne().HasForeignKey<EmployeeAddress>(a => a.EmployeeId).OnDelete(DeleteBehavior.Cascade);
        entity.HasOne(e => e.EmploymentRecord).WithOne().HasForeignKey<EmployeeEmploymentRecord>(r => r.EmployeeId).OnDelete(DeleteBehavior.Cascade);
        entity.HasOne(e => e.SocialSecurity).WithOne().HasForeignKey<EmployeeSocialSecurityRecord>(s => s.EmployeeId).OnDelete(DeleteBehavior.Cascade);
        entity.HasMany(e => e.DriverLicenses).WithOne().HasForeignKey(l => l.EmployeeId).OnDelete(DeleteBehavior.Cascade);
        entity.HasMany(e => e.BankAccounts).WithOne().HasForeignKey(b => b.EmployeeId).OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class EmployeeAddressConfiguration : IEntityTypeConfiguration<EmployeeAddress>
{
    public void Configure(EntityTypeBuilder<EmployeeAddress> entity)
    {
        entity.ToTable("EmployeeAddresses", "Workforce");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.EmployeeId });
    }
}

internal sealed class EmployeeEmploymentRecordConfiguration : IEntityTypeConfiguration<EmployeeEmploymentRecord>
{
    public void Configure(EntityTypeBuilder<EmployeeEmploymentRecord> entity)
    {
        entity.ToTable("EmployeeEmploymentRecords", "Workforce");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.DailyWage).HasPrecision(18, 4);
        entity.Property(e => e.IntegratedDailyWage).HasPrecision(18, 4);
        entity.Property(e => e.MonthlyWage).HasPrecision(18, 4);
        entity.HasIndex(e => new { e.CompanyId, e.EmployeeId });
    }
}

internal sealed class EmployeeSocialSecurityRecordConfiguration : IEntityTypeConfiguration<EmployeeSocialSecurityRecord>
{
    public void Configure(EntityTypeBuilder<EmployeeSocialSecurityRecord> entity)
    {
        entity.ToTable("EmployeeSocialSecurities", "Workforce");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.BaseContributionSalarySbc).HasPrecision(18, 4);
        entity.Property(e => e.InfonavitDiscountFactor).HasPrecision(18, 4);
        entity.HasIndex(e => new { e.CompanyId, e.SocialSecurityNumber });
    }
}

internal sealed class EmployeeDriverLicenseConfiguration : IEntityTypeConfiguration<EmployeeDriverLicense>
{
    public void Configure(EntityTypeBuilder<EmployeeDriverLicense> entity)
    {
        entity.ToTable("EmployeeDriverLicenses", "Workforce");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.LicenseNumber });
        entity.HasIndex(e => new { e.CompanyId, e.EmployeeId, e.ExpirationDate });
    }
}

internal sealed class EmployeeBankAccountConfiguration : IEntityTypeConfiguration<EmployeeBankAccount>
{
    public void Configure(EntityTypeBuilder<EmployeeBankAccount> entity)
    {
        entity.ToTable("EmployeeBankAccounts", "Workforce");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.ClabeNumber });
        entity.HasIndex(e => new { e.CompanyId, e.EmployeeId });
    }
}

internal sealed class StaffRequisitionConfiguration : IEntityTypeConfiguration<StaffRequisition>
{
    public void Configure(EntityTypeBuilder<StaffRequisition> entity)
    {
        entity.ToTable("StaffRequisitions", "Workforce");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.SalaryRangeMin).HasPrecision(18, 2);
        entity.Property(e => e.SalaryRangeMax).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.RequisitionNumber }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.DepartmentId, e.Status });
        entity.HasMany(e => e.Candidates).WithOne().HasForeignKey(c => c.StaffRequisitionId).OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class StaffRequisitionCandidateConfiguration : IEntityTypeConfiguration<StaffRequisitionCandidate>
{
    public void Configure(EntityTypeBuilder<StaffRequisitionCandidate> entity)
    {
        entity.ToTable("StaffRequisitionCandidates", "Workforce");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.EvaluationScore).HasPrecision(5, 2);
        entity.HasIndex(e => new { e.CompanyId, e.StaffRequisitionId });
    }
}

internal sealed class OperatorWageCategoryConfiguration : IEntityTypeConfiguration<OperatorWageCategory>
{
    public void Configure(EntityTypeBuilder<OperatorWageCategory> entity)
    {
        entity.ToTable("OperatorWageCategories", "OperatorCompensation");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.CategoryCode }).IsUnique();
    }
}

internal sealed class OperatorWageScaleConfiguration : IEntityTypeConfiguration<OperatorWageScale>
{
    public void Configure(EntityTypeBuilder<OperatorWageScale> entity)
    {
        entity.ToTable("OperatorWageScales", "OperatorCompensation");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.Code }).IsUnique();
    }
}

internal sealed class OperatorWageMatrixRuleConfiguration : IEntityTypeConfiguration<OperatorWageMatrixRule>
{
    public void Configure(EntityTypeBuilder<OperatorWageMatrixRule> entity)
    {
        entity.ToTable("OperatorWageMatrixRules", "OperatorCompensation");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.MinKilometers).HasPrecision(18, 2);
        entity.Property(e => e.MaxKilometers).HasPrecision(18, 2);
        entity.Property(e => e.LoadedRatePerKmPrimaryOperator).HasPrecision(18, 4);
        entity.Property(e => e.EmptyRatePerKmPrimaryOperator).HasPrecision(18, 4);
        entity.Property(e => e.LoadedRatePerKmSecondaryOperator).HasPrecision(18, 4);
        entity.Property(e => e.EmptyRatePerKmSecondaryOperator).HasPrecision(18, 4);
        entity.Property(e => e.HazMatLoadedSurchargePerKm).HasPrecision(18, 4);
        entity.Property(e => e.FullDoubleTrailerSurchargePerKm).HasPrecision(18, 4);
        entity.Property(e => e.BorderTransferFixedBonus).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.WageScaleId, e.MinKilometers, e.MaxKilometers });
    }
}

internal sealed class OperatorAgreementCompensationRuleConfiguration : IEntityTypeConfiguration<OperatorAgreementCompensationRule>
{
    public void Configure(EntityTypeBuilder<OperatorAgreementCompensationRule> entity)
    {
        entity.ToTable("OperatorAgreementCompensationRules", "OperatorCompensation");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.PrimaryPaymentValue).HasPrecision(18, 4);
        entity.Property(e => e.PrimaryReferenceAmount).HasPrecision(18, 2);
        entity.Property(e => e.SecondaryPaymentValue).HasPrecision(18, 4);
        entity.Property(e => e.SecondaryReferenceAmount).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.AgreementId, e.OrderClassificationId });
    }
}

internal sealed class OperatorBaseSalaryConfigurationConfiguration : IEntityTypeConfiguration<OperatorBaseSalaryConfiguration>
{
    public void Configure(EntityTypeBuilder<OperatorBaseSalaryConfiguration> entity)
    {
        entity.ToTable("OperatorBaseSalaryConfigurations", "OperatorCompensation");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.GuaranteedWeeklySalary).HasPrecision(18, 2);
        entity.Property(e => e.MinimumDailyWage).HasPrecision(18, 2);
        entity.Property(e => e.PunctualityBonusWeekly).HasPrecision(18, 2);
        entity.Property(e => e.SafetyFuelPerformanceBonusPerKm).HasPrecision(18, 4);
        entity.HasIndex(e => new { e.CompanyId, e.WorkerType, e.TripType });
    }
}

internal sealed class OperatorSuaAffiliationMovementConfiguration : IEntityTypeConfiguration<OperatorSuaAffiliationMovement>
{
    public void Configure(EntityTypeBuilder<OperatorSuaAffiliationMovement> entity)
    {
        entity.ToTable("OperatorSuaAffiliationMovements", "OperatorCompensation");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.PreviousContributionWageSbc).HasPrecision(18, 2);
        entity.Property(e => e.NewContributionWageSbc).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.EmployeeId, e.MovementDate });
        entity.HasIndex(e => new { e.CompanyId, e.Status });
    }
}

internal sealed class OperatorDebtBalanceConfiguration : IEntityTypeConfiguration<OperatorDebtBalance>
{
    public void Configure(EntityTypeBuilder<OperatorDebtBalance> entity)
    {
        entity.ToTable("OperatorDebtBalances", "OperatorCompensation");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.OriginalAmount).HasPrecision(18, 2);
        entity.Property(e => e.BalanceRemaining).HasPrecision(18, 2);
        entity.Property(e => e.MaxDeductionPerSettlement).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.EmployeeId, e.Status });
    }
}

internal sealed class OperatorTaxRetentionTierConfiguration : IEntityTypeConfiguration<OperatorTaxRetentionTier>
{
    public void Configure(EntityTypeBuilder<OperatorTaxRetentionTier> entity)
    {
        entity.ToTable("OperatorTaxRetentionTiers", "OperatorCompensation");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.LowerLimit).HasPrecision(18, 2);
        entity.Property(e => e.UpperLimit).HasPrecision(18, 2);
        entity.Property(e => e.FixedQuota).HasPrecision(18, 2);
        entity.Property(e => e.ExcedanceRatePercentage).HasPrecision(6, 4);
        entity.Property(e => e.EmploymentSubsidyAmount).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.FiscalYear, e.Periodicity });
    }
}

internal sealed class CrmCompanyAccountConfiguration : IEntityTypeConfiguration<CrmCompanyAccount>
{
    public void Configure(EntityTypeBuilder<CrmCompanyAccount> entity)
    {
        entity.ToTable("CrmCompanyAccounts", "CommercialCrm");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CreditLimitAmount).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.AccountCode });
        entity.HasIndex(e => new { e.CompanyId, e.TaxIdRfc });
        entity.HasIndex(e => new { e.CompanyId, e.AccountStatus });
    }
}

internal sealed class CrmCompanyAddressConfiguration : IEntityTypeConfiguration<CrmCompanyAddress>
{
    public void Configure(EntityTypeBuilder<CrmCompanyAddress> entity)
    {
        entity.ToTable("CrmCompanyAddresses", "CommercialCrm");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Latitude).HasPrecision(10, 6);
        entity.Property(e => e.Longitude).HasPrecision(10, 6);
        entity.HasIndex(e => new { e.CompanyId, e.CrmCompanyAccountId });
    }
}

internal sealed class CrmContactPersonConfiguration : IEntityTypeConfiguration<CrmContactPerson>
{
    public void Configure(EntityTypeBuilder<CrmContactPerson> entity)
    {
        entity.ToTable("CrmContactPersons", "CommercialCrm");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.CrmCompanyAccountId });
    }
}

internal sealed class CrmExecutiveAccountConfiguration : IEntityTypeConfiguration<CrmExecutiveAccount>
{
    public void Configure(EntityTypeBuilder<CrmExecutiveAccount> entity)
    {
        entity.ToTable("CrmExecutiveAccounts", "CommercialCrm");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.MonthlySalesQuota).HasPrecision(18, 2);
        entity.Property(e => e.CommissionPercentage).HasPrecision(5, 2);
        entity.HasIndex(e => new { e.CompanyId, e.EmployeeNumber });
    }
}
