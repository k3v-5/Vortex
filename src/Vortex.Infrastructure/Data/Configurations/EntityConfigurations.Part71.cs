using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class FreightOrderPlanItemConfiguration : IEntityTypeConfiguration<FreightOrderPlanItem>
{
    public void Configure(EntityTypeBuilder<FreightOrderPlanItem> entity)
    {
        entity.ToTable("FreightOrderPlanItems", "FreightOrders");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ProductDescription).HasMaxLength(200).IsRequired();
        entity.Property(e => e.ProductSkuCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.PackagingType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CargoWeightKg).HasPrecision(18, 2);
        entity.Property(e => e.CustomerPurchaseOrderNumber).HasMaxLength(50);
        entity.Property(e => e.GeneratedFreightOrderFolio).HasMaxLength(50);
    }
}

internal sealed class FreightOrderAdditionalChargeRequestConfiguration : IEntityTypeConfiguration<FreightOrderAdditionalChargeRequest>
{
    public void Configure(EntityTypeBuilder<FreightOrderAdditionalChargeRequest> entity)
    {
        entity.ToTable("FreightOrderAdditionalChargeRequests", "FreightOrders");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.FreightOrderFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CommercialAccountName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.ChargeConceptCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ChargeConceptName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.RequestedAmount).HasPrecision(18, 2);
        entity.Property(e => e.Currency).HasMaxLength(10).IsRequired();
        entity.Property(e => e.JustificationReason).HasMaxLength(1000).IsRequired();
        entity.Property(e => e.RequestedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.Property(e => e.ManagerComments).HasMaxLength(1000);
        entity.Property(e => e.GeneratedInvoiceFolio).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.Folio }).IsUnique();
    }
}

internal sealed class FreightOrderDispatchAuditItemConfiguration : IEntityTypeConfiguration<FreightOrderDispatchAuditItem>
{
    public void Configure(EntityTypeBuilder<FreightOrderDispatchAuditItem> entity)
    {
        entity.ToTable("FreightOrderDispatchAuditItems", "FreightOrders");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.FreightOrderFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AuditCategory).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CommercialAccountName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.DispatchTractorUnitNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.OperatorFullName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.FreightTotalAmount).HasPrecision(18, 2);
        entity.Property(e => e.Currency).HasMaxLength(10).IsRequired();
        entity.Property(e => e.RiskLevel).HasMaxLength(20).IsRequired();
        entity.Property(e => e.DetectionFindings).HasMaxLength(1000).IsRequired();
        entity.Property(e => e.RegularizationNotes).HasMaxLength(1000);
        entity.HasIndex(e => new { e.CompanyId, e.FreightOrderFolio, e.AuditCategory });
    }
}

internal sealed class AnnualBonusBatchConfiguration : IEntityTypeConfiguration<AnnualBonusBatch>
{
    public void Configure(EntityTypeBuilder<AnnualBonusBatch> entity)
    {
        entity.ToTable("AnnualBonusBatches", "PayrollCompensation");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.BatchFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.Property(e => e.CfdiTimbreUuid).HasMaxLength(100);
        entity.Property(e => e.ProvisionAccountingVoucher).HasMaxLength(50);
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.Property(e => e.TotalGrossAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalExemptAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalTaxableAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalIsrWithheld).HasPrecision(18, 2);
        entity.Property(e => e.TotalNetAmount).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.FiscalYear, e.BatchFolio });
        entity.HasMany(e => e.Receipts)
        .WithOne(e => e.Batch)
        .HasForeignKey(e => e.BatchId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class AnnualBonusEmployeeReceiptConfiguration : IEntityTypeConfiguration<AnnualBonusEmployeeReceipt>
{
    public void Configure(EntityTypeBuilder<AnnualBonusEmployeeReceipt> entity)
    {
        entity.ToTable("AnnualBonusEmployeeReceipts", "PayrollCompensation");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.EmployeeNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployeeName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Rfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Curp).HasMaxLength(25).IsRequired();
        entity.Property(e => e.SeniorityYears).HasPrecision(8, 2);
        entity.Property(e => e.EligibleDays).HasPrecision(8, 2);
        entity.Property(e => e.DailyBaseSalary).HasPrecision(18, 2);
        entity.Property(e => e.IntegratedDailySalary).HasPrecision(18, 2);
        entity.Property(e => e.GrossBonusAmount).HasPrecision(18, 2);
        entity.Property(e => e.ExemptBonusAmount).HasPrecision(18, 2);
        entity.Property(e => e.TaxableBonusAmount).HasPrecision(18, 2);
        entity.Property(e => e.CalculatedIsr).HasPrecision(18, 2);
        entity.Property(e => e.AdjustmentAmount).HasPrecision(18, 2);
        entity.Property(e => e.AdjustmentReason).HasMaxLength(250);
        entity.Property(e => e.NetBonusAmount).HasPrecision(18, 2);
        entity.Property(e => e.CfdiReceiptUuid).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.BatchId, e.EmployeeId });
    }
}

internal sealed class EmploymentSeveranceSettlementConfiguration : IEntityTypeConfiguration<EmploymentSeveranceSettlement>
{
    public void Configure(EntityTypeBuilder<EmploymentSeveranceSettlement> entity)
    {
        entity.ToTable("EmploymentSeveranceSettlements", "PayrollCompensation");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.SettlementFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployeeNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployeeName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Department).HasMaxLength(100);
        entity.Property(e => e.JobTitle).HasMaxLength(100);
        entity.Property(e => e.BaseDailySalary).HasPrecision(18, 2);
        entity.Property(e => e.IntegratedDailySalary).HasPrecision(18, 2);
        entity.Property(e => e.SeniorityYears).HasPrecision(8, 2);
        entity.Property(e => e.ProportionalBonusAmount).HasPrecision(18, 2);
        entity.Property(e => e.ProportionalVacationAmount).HasPrecision(18, 2);
        entity.Property(e => e.ProportionalVacationPremiumAmount).HasPrecision(18, 2);
        entity.Property(e => e.ConstitutionalIndemnityAmount).HasPrecision(18, 2);
        entity.Property(e => e.SeniorityPremiumAmount).HasPrecision(18, 2);
        entity.Property(e => e.TwentyDaysPerYearAmount).HasPrecision(18, 2);
        entity.Property(e => e.OtherPerceptionsAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalGrossAmount).HasPrecision(18, 2);
        entity.Property(e => e.TaxableAmount).HasPrecision(18, 2);
        entity.Property(e => e.ExemptAmount).HasPrecision(18, 2);
        entity.Property(e => e.IsrSettlementWithheld).HasPrecision(18, 2);
        entity.Property(e => e.LoansOrDamagesDeduction).HasPrecision(18, 2);
        entity.Property(e => e.TotalDeductionsAmount).HasPrecision(18, 2);
        entity.Property(e => e.NetPayableAmount).HasPrecision(18, 2);
        entity.Property(e => e.BankDispersalReference).HasMaxLength(100);
        entity.Property(e => e.LegalRatificationAuthority).HasMaxLength(150);
        entity.Property(e => e.RatificationActNumber).HasMaxLength(100);
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.HasIndex(e => new { e.CompanyId, e.SettlementFolio });
    }
}

internal sealed class PayrollScheduledDeductionConfiguration : IEntityTypeConfiguration<PayrollScheduledDeduction>
{
    public void Configure(EntityTypeBuilder<PayrollScheduledDeduction> entity)
    {
        entity.ToTable("PayrollScheduledDeductions", "PayrollCompensation");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.DeductionCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployeeNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployeeName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(250).IsRequired();
        entity.Property(e => e.Frequency).HasMaxLength(50);
        entity.Property(e => e.TotalDebtAmount).HasPrecision(18, 2);
        entity.Property(e => e.BalanceRemaining).HasPrecision(18, 2);
        entity.Property(e => e.ScheduledPeriodAmount).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.EmployeeId, e.IsActive });
    }
}

internal sealed class ChildSupportAlimonyRetentionConfiguration : IEntityTypeConfiguration<ChildSupportAlimonyRetention>
{
    public void Configure(EntityTypeBuilder<ChildSupportAlimonyRetention> entity)
    {
        entity.ToTable("ChildSupportAlimonyRetentions", "PayrollCompensation");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.RetentionFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployeeNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployeeName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.JudicialCourtNumber).HasMaxLength(100).IsRequired();
        entity.Property(e => e.CourtCaseNumber).HasMaxLength(100).IsRequired();
        entity.Property(e => e.BeneficiaryName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.BeneficiaryRfc).HasMaxLength(20);
        entity.Property(e => e.BeneficiaryBankName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.BeneficiaryClabe).HasMaxLength(30).IsRequired();
        entity.Property(e => e.PercentageOrAmount).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.EmployeeId, e.IsActive });
    }
}

internal sealed class PayrollFonacotCreditConfiguration : IEntityTypeConfiguration<PayrollFonacotCredit>
{
    public void Configure(EntityTypeBuilder<PayrollFonacotCredit> entity)
    {
        entity.ToTable("PayrollFonacotCredits", "PayrollCompensation");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.LayoutBatchNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CreditNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.FonacotWorkerId).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Rfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.EmployeeName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.MonthlyRetentionFee).HasPrecision(18, 2);
        entity.Property(e => e.RealWithheldFee).HasPrecision(18, 2);
        entity.Property(e => e.TotalDebt).HasPrecision(18, 2);
        entity.Property(e => e.TotalPaid).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.CreditNumber });
    }
}

internal sealed class SeniorityBenefitMatrixConfiguration : IEntityTypeConfiguration<SeniorityBenefitMatrix>
{
    public void Configure(EntityTypeBuilder<SeniorityBenefitMatrix> entity)
    {
        entity.ToTable("SeniorityBenefitMatrices", "PayrollCompensation");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.VacationPremiumPercentage).HasPrecision(18, 2);
        entity.Property(e => e.IntegrationFactor).HasPrecision(18, 6);
        entity.HasIndex(e => new { e.CompanyId, e.SeniorityYears });
    }
}

internal sealed class PayrollRunHeaderConfiguration : IEntityTypeConfiguration<PayrollRunHeader>
{
    public void Configure(EntityTypeBuilder<PayrollRunHeader> entity)
    {
        entity.ToTable("PayrollRunHeaders", "Payroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(250);
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.Property(e => e.BankingDispersalReference).HasMaxLength(100);
        entity.Property(e => e.TotalGrossSalary).HasPrecision(18, 2);
        entity.Property(e => e.TotalTaxablePerceptions).HasPrecision(18, 2);
        entity.Property(e => e.TotalExemptPerceptions).HasPrecision(18, 2);
        entity.Property(e => e.TotalOtherPayments).HasPrecision(18, 2);
        entity.Property(e => e.TotalIsrWithheld).HasPrecision(18, 2);
        entity.Property(e => e.TotalImssWorkerWithheld).HasPrecision(18, 2);
        entity.Property(e => e.TotalOtherDeductions).HasPrecision(18, 2);
        entity.Property(e => e.TotalNetPayable).HasPrecision(18, 2);
        entity.Property(e => e.TotalStatePayrollTax).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.FiscalYear, e.PeriodNumber, e.PeriodType });
    }
}

internal sealed class PayrollRunReceiptConfiguration : IEntityTypeConfiguration<PayrollRunReceipt>
{
    public void Configure(EntityTypeBuilder<PayrollRunReceipt> entity)
    {
        entity.ToTable("PayrollRunReceipts", "Payroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.EmployeeNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployeeName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Rfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Curp).HasMaxLength(25);
        entity.Property(e => e.Nss).HasMaxLength(20);
        entity.Property(e => e.JobPosition).HasMaxLength(100);
        entity.Property(e => e.Department).HasMaxLength(100);
        entity.Property(e => e.BaseDailySalary).HasPrecision(18, 2);
        entity.Property(e => e.IntegratedDailySalary).HasPrecision(18, 4);
        entity.Property(e => e.DaysWorked).HasPrecision(8, 2);
        entity.Property(e => e.DaysAbsence).HasPrecision(8, 2);
        entity.Property(e => e.DaysIncapacity).HasPrecision(8, 2);
        entity.Property(e => e.GrossPerceptionsTotal).HasPrecision(18, 2);
        entity.Property(e => e.IsrWithheld).HasPrecision(18, 2);
        entity.Property(e => e.ImssWorkerQuota).HasPrecision(18, 2);
        entity.Property(e => e.InfonavitAmortization).HasPrecision(18, 2);
        entity.Property(e => e.FonacotWithheld).HasPrecision(18, 2);
        entity.Property(e => e.AlimonyWithheld).HasPrecision(18, 2);
        entity.Property(e => e.ScheduledDeductionsWithheld).HasPrecision(18, 2);
        entity.Property(e => e.TotalDeductions).HasPrecision(18, 2);
        entity.Property(e => e.EmploymentSubsidy).HasPrecision(18, 2);
        entity.Property(e => e.NetPayableAmount).HasPrecision(18, 2);
        entity.Property(e => e.CfdiUuid).HasMaxLength(50);
        entity.Property(e => e.SatSign).HasMaxLength(1000);
        entity.Property(e => e.BankName).HasMaxLength(100);
        entity.Property(e => e.BankClabe).HasMaxLength(30);
        entity.HasIndex(e => new { e.CompanyId, e.PayrollRunHeaderId, e.EmployeeId });
    }
}
