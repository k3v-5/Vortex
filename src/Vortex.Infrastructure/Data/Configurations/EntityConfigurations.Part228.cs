using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class PayrollAnnualProvisionReportRecordConfiguration : IEntityTypeConfiguration<PayrollAnnualProvisionReportRecord>
{
    public void Configure(EntityTypeBuilder<PayrollAnnualProvisionReportRecord> entity)
    {
        entity.ToTable("PayrollAnnualProvisionReportRecords", "Payroll");
        entity.HasKey(e => e.Id).HasName("PK_PayrollAnnualProvisionReportRecords");
        entity.Property(e => e.PayrollNumber).HasMaxLength(40).IsRequired();
        entity.Property(e => e.CategoryName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.CompanyName).HasMaxLength(160).IsRequired();
        entity.Property(e => e.EmployeeName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Rfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.ChristmasBonusAnnualTotal).HasPrecision(18, 4);
        entity.Property(e => e.VacationAnnualTotal).HasPrecision(18, 4);
        entity.Property(e => e.VacationBonusAnnualTotal).HasPrecision(18, 4);
        entity.Property(e => e.SeniorityPremiumAnnualTotal).HasPrecision(18, 4);
        entity.Property(e => e.EmployerImssAnnualTotal).HasPrecision(18, 4);
        entity.Property(e => e.InfonavitIsnAnnualTotal).HasPrecision(18, 4);
        entity.Property(e => e.GrandTotalProvision).HasPrecision(18, 4);
        entity.HasIndex(e => new { e.CompanyId, e.FiscalYear, e.PayrollNumber, e.Rfc }).HasDatabaseName("IX_PayrollAnnualProvisionReportRecords_Company_Year_Payroll");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class PayrollOrdinaryStampReportRecordConfiguration : IEntityTypeConfiguration<PayrollOrdinaryStampReportRecord>
{
    public void Configure(EntityTypeBuilder<PayrollOrdinaryStampReportRecord> entity)
    {
        entity.ToTable("PayrollOrdinaryStampReportRecords", "Payroll");
        entity.HasKey(e => e.Id).HasName("PK_PayrollOrdinaryStampReportRecords");
        entity.Property(e => e.PayrollNumber).HasMaxLength(40).IsRequired();
        entity.Property(e => e.Folio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.Serie).HasMaxLength(20).IsRequired();
        entity.Property(e => e.EmployeeName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.EmployeeEmail).HasMaxLength(160).IsRequired();
        entity.Property(e => e.StampStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.BankReference).HasMaxLength(80).IsRequired();
        entity.Property(e => e.CfdiUuid).HasMaxLength(80);
        entity.Property(e => e.LastErrorMessage).HasMaxLength(400);
        entity.Property(e => e.NetTotalAmount).HasPrecision(18, 4);
        entity.HasIndex(e => new { e.CompanyId, e.LiquidationId }).HasDatabaseName("IX_PayrollOrdinaryStampReportRecords_Company_Liquidation");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class PayrollAguinaldoStampReportRecordConfiguration : IEntityTypeConfiguration<PayrollAguinaldoStampReportRecord>
{
    public void Configure(EntityTypeBuilder<PayrollAguinaldoStampReportRecord> entity)
    {
        entity.ToTable("PayrollAguinaldoStampReportRecords", "Payroll");
        entity.HasKey(e => e.Id).HasName("PK_PayrollAguinaldoStampReportRecords");
        entity.Property(e => e.PayrollNumber).HasMaxLength(40).IsRequired();
        entity.Property(e => e.Folio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.Serie).HasMaxLength(20).IsRequired();
        entity.Property(e => e.EmployeeName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.StampStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.BankReference).HasMaxLength(80).IsRequired();
        entity.Property(e => e.CfdiUuid).HasMaxLength(80);
        entity.Property(e => e.LastErrorMessage).HasMaxLength(400);
        entity.Property(e => e.AguinaldoAmount).HasPrecision(18, 4);
        entity.HasIndex(e => new { e.CompanyId, e.LiquidationId }).HasDatabaseName("IX_PayrollAguinaldoStampReportRecords_Company_Liquidation");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class PayrollConceptTotalByDepartmentRecordConfiguration : IEntityTypeConfiguration<PayrollConceptTotalByDepartmentRecord>
{
    public void Configure(EntityTypeBuilder<PayrollConceptTotalByDepartmentRecord> entity)
    {
        entity.ToTable("PayrollConceptTotalByDepartmentRecords", "Payroll");
        entity.HasKey(e => e.Id).HasName("PK_PayrollConceptTotalByDepartmentRecords");
        entity.Property(e => e.PeriodTypeName).HasMaxLength(80).IsRequired();
        entity.Property(e => e.PeriodLabel).HasMaxLength(80).IsRequired();
        entity.Property(e => e.DepartmentName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.PayrollConceptCode).HasMaxLength(40).IsRequired();
        entity.Property(e => e.PayrollConceptName).HasMaxLength(160).IsRequired();
        entity.Property(e => e.Amount).HasPrecision(18, 4);
        entity.HasIndex(e => new { e.CompanyId, e.PeriodTypeId, e.PeriodId, e.CategoryId }).HasDatabaseName("IX_PayrollConceptTotalByDept_Company_Period_Cat");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class PayrollConceptTotalByWorkerDeptRecordConfiguration : IEntityTypeConfiguration<PayrollConceptTotalByWorkerDeptRecord>
{
    public void Configure(EntityTypeBuilder<PayrollConceptTotalByWorkerDeptRecord> entity)
    {
        entity.ToTable("PayrollConceptTotalByWorkerDeptRecords", "Payroll");
        entity.HasKey(e => e.Id).HasName("PK_PayrollConceptTotalByWorkerDeptRecords");
        entity.Property(e => e.PeriodTypeName).HasMaxLength(80).IsRequired();
        entity.Property(e => e.PeriodLabel).HasMaxLength(80).IsRequired();
        entity.Property(e => e.DepartmentName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.EmployeeName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.ConceptCode).HasMaxLength(40).IsRequired();
        entity.Property(e => e.ConceptName).HasMaxLength(160).IsRequired();
        entity.Property(e => e.PerceptionsAmount).HasPrecision(18, 4);
        entity.Property(e => e.TaxablePerceptionsAmount).HasPrecision(18, 4);
        entity.Property(e => e.ExemptPerceptionsAmount).HasPrecision(18, 4);
        entity.Property(e => e.DeductionsAmount).HasPrecision(18, 4);
        entity.Property(e => e.ObligationsAmount).HasPrecision(18, 4);
        entity.HasIndex(e => new { e.CompanyId, e.PeriodTypeId, e.PeriodId, e.DepartmentName }).HasDatabaseName("IX_PayrollConceptTotalByWorkerDept_Company_Period");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class PayrollVariabilityImssRecordConfiguration : IEntityTypeConfiguration<PayrollVariabilityImssRecord>
{
    public void Configure(EntityTypeBuilder<PayrollVariabilityImssRecord> entity)
    {
        entity.ToTable("PayrollVariabilityImssRecords", "Payroll");
        entity.HasKey(e => e.Id).HasName("PK_PayrollVariabilityImssRecords");
        entity.Property(e => e.PayrollNumber).HasMaxLength(40).IsRequired();
        entity.Property(e => e.EmployeeName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.SocialSecurityNumberNss).HasMaxLength(20).IsRequired();
        entity.Property(e => e.LayoutToken).HasMaxLength(60);
        entity.Property(e => e.GeneratedImssLayoutText).HasMaxLength(500);
        entity.Property(e => e.CurrentSbc).HasPrecision(18, 4);
        entity.Property(e => e.VariableAmount).HasPrecision(18, 4);
        entity.Property(e => e.AdjustedSbc).HasPrecision(18, 4);
        entity.HasIndex(e => new { e.CompanyId, e.BimesterNumber, e.OperatorId }).HasDatabaseName("IX_PayrollVariabilityImssRecords_Company_Bimester_Op");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}
