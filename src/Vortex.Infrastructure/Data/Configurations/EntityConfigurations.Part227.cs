using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class PayrollSeveranceRayaLineRecordConfiguration : IEntityTypeConfiguration<PayrollSeveranceRayaLineRecord>
{
    public void Configure(EntityTypeBuilder<PayrollSeveranceRayaLineRecord> entity)
    {
        entity.ToTable("PayrollSeveranceRayaLineRecords", "Payroll");
        entity.HasKey(e => e.Id).HasName("PK_PayrollSeveranceRayaLineRecords");
        entity.Property(e => e.PayrollNumber).HasMaxLength(40).IsRequired();
        entity.Property(e => e.CategoryName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.CompanyName).HasMaxLength(160).IsRequired();
        entity.Property(e => e.EmployeeName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Rfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.ReceiptReportCode).HasMaxLength(80).IsRequired();
        entity.Property(e => e.OrdinaryPerceptions).HasPrecision(18, 4);
        entity.Property(e => e.IndemnityPerceptions).HasPrecision(18, 4);
        entity.Property(e => e.TotalPerceptions).HasPrecision(18, 4);
        entity.Property(e => e.OrdinaryIsrRetained).HasPrecision(18, 4);
        entity.Property(e => e.IndemnityIsrRetained).HasPrecision(18, 4);
        entity.Property(e => e.OtherDeductions).HasPrecision(18, 4);
        entity.Property(e => e.TotalDeductions).HasPrecision(18, 4);
        entity.Property(e => e.NetSettlementAmount).HasPrecision(18, 4);
        entity.HasIndex(e => new { e.CompanyId, e.PayrollNumber, e.Rfc }).HasDatabaseName("IX_PayrollSeveranceRayaLineRecords_Company_Payroll_Rfc");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class PayrollSeveranceEmployerObligationRecordConfiguration : IEntityTypeConfiguration<PayrollSeveranceEmployerObligationRecord>
{
    public void Configure(EntityTypeBuilder<PayrollSeveranceEmployerObligationRecord> entity)
    {
        entity.ToTable("PayrollSeveranceEmployerObligationRecords", "Payroll");
        entity.HasKey(e => e.Id).HasName("PK_PayrollSeveranceEmployerObligationRecords");
        entity.Property(e => e.PayrollNumber).HasMaxLength(40).IsRequired();
        entity.Property(e => e.CategoryName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.CompanyName).HasMaxLength(160).IsRequired();
        entity.Property(e => e.EmployeeName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Rfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.ImssEmployerAmount).HasPrecision(18, 4);
        entity.Property(e => e.InfonavitEmployerAmount).HasPrecision(18, 4);
        entity.Property(e => e.StatePayrollTaxAmount).HasPrecision(18, 4);
        entity.Property(e => e.SarRetirementAmount).HasPrecision(18, 4);
        entity.Property(e => e.OtherEmployerObligations).HasPrecision(18, 4);
        entity.Property(e => e.TotalEmployerObligation).HasPrecision(18, 4);
        entity.HasIndex(e => new { e.CompanyId, e.PayrollNumber, e.Rfc }).HasDatabaseName("IX_PayrollSeveranceEmployerObligationRecords_Company_Payroll");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class PayrollSeveranceConceptSummaryByDeptPeriodRecordConfiguration : IEntityTypeConfiguration<PayrollSeveranceConceptSummaryByDeptPeriodRecord>
{
    public void Configure(EntityTypeBuilder<PayrollSeveranceConceptSummaryByDeptPeriodRecord> entity)
    {
        entity.ToTable("PayrollSeveranceConceptSummaryByDeptPeriodRecords", "Payroll");
        entity.HasKey(e => e.Id).HasName("PK_PayrollSeveranceConceptSummaryByDeptPeriodRecords");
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
        entity.HasIndex(e => new { e.CompanyId, e.PeriodTypeId, e.PeriodId, e.DepartmentName }).HasDatabaseName("IX_PayrollSevConceptDeptPeriod_Company_Period_Dept");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class PayrollSeveranceConceptSummaryByDateRecordConfiguration : IEntityTypeConfiguration<PayrollSeveranceConceptSummaryByDateRecord>
{
    public void Configure(EntityTypeBuilder<PayrollSeveranceConceptSummaryByDateRecord> entity)
    {
        entity.ToTable("PayrollSeveranceConceptSummaryByDateRecords", "Payroll");
        entity.HasKey(e => e.Id).HasName("PK_PayrollSeveranceConceptSummaryByDateRecords");
        entity.Property(e => e.DepartmentName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.EmployeeName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.ConceptCode).HasMaxLength(40).IsRequired();
        entity.Property(e => e.ConceptName).HasMaxLength(160).IsRequired();
        entity.Property(e => e.PerceptionsAmount).HasPrecision(18, 4);
        entity.Property(e => e.TaxablePerceptionsAmount).HasPrecision(18, 4);
        entity.Property(e => e.ExemptPerceptionsAmount).HasPrecision(18, 4);
        entity.Property(e => e.DeductionsAmount).HasPrecision(18, 4);
        entity.Property(e => e.ObligationsAmount).HasPrecision(18, 4);
        entity.HasIndex(e => new { e.CompanyId, e.FiscalYear, e.MonthNumber, e.DepartmentName }).HasDatabaseName("IX_PayrollSevConceptDate_Company_Year_Month");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class PayrollRegularListaRayaLineRecordConfiguration : IEntityTypeConfiguration<PayrollRegularListaRayaLineRecord>
{
    public void Configure(EntityTypeBuilder<PayrollRegularListaRayaLineRecord> entity)
    {
        entity.ToTable("PayrollRegularListaRayaLineRecords", "Payroll");
        entity.HasKey(e => e.Id).HasName("PK_PayrollRegularListaRayaLineRecords");
        entity.Property(e => e.PayrollNumber).HasMaxLength(40).IsRequired();
        entity.Property(e => e.CategoryName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.DepartmentName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.CompanyName).HasMaxLength(160).IsRequired();
        entity.Property(e => e.EmployeeName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Rfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.RegularSalaryPerceptions).HasPrecision(18, 4);
        entity.Property(e => e.OtherPerceptions).HasPrecision(18, 4);
        entity.Property(e => e.TotalPerceptions).HasPrecision(18, 4);
        entity.Property(e => e.WithheldIsrAmount).HasPrecision(18, 4);
        entity.Property(e => e.ImssEmployeeAmount).HasPrecision(18, 4);
        entity.Property(e => e.TotalDeductions).HasPrecision(18, 4);
        entity.Property(e => e.NetPayAmount).HasPrecision(18, 4);
        entity.HasIndex(e => new { e.CompanyId, e.PeriodId, e.PayrollNumber }).HasDatabaseName("IX_PayrollRegularListaRayaLineRecords_Company_Period");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class PayrollProvisionReportLineRecordConfiguration : IEntityTypeConfiguration<PayrollProvisionReportLineRecord>
{
    public void Configure(EntityTypeBuilder<PayrollProvisionReportLineRecord> entity)
    {
        entity.ToTable("PayrollProvisionReportLineRecords", "Payroll");
        entity.HasKey(e => e.Id).HasName("PK_PayrollProvisionReportLineRecords");
        entity.Property(e => e.PayrollNumber).HasMaxLength(40).IsRequired();
        entity.Property(e => e.CategoryName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.CompanyName).HasMaxLength(160).IsRequired();
        entity.Property(e => e.EmployeeName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Rfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.ProvisionStatus).HasMaxLength(40).IsRequired();
        entity.Property(e => e.ChristmasBonusProvision).HasPrecision(18, 4);
        entity.Property(e => e.VacationProvision).HasPrecision(18, 4);
        entity.Property(e => e.VacationBonusProvision).HasPrecision(18, 4);
        entity.Property(e => e.SeniorityPremiumProvision).HasPrecision(18, 4);
        entity.Property(e => e.EmployerImssProvision).HasPrecision(18, 4);
        entity.Property(e => e.InfonavitAndIsnProvision).HasPrecision(18, 4);
        entity.Property(e => e.TotalProvisionAmount).HasPrecision(18, 4);
        entity.HasIndex(e => new { e.CompanyId, e.PeriodId, e.PayrollNumber }).HasDatabaseName("IX_PayrollProvisionReportLineRecords_Company_Period");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}
