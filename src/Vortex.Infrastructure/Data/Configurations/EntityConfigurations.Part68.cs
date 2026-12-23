using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class ImssAffiliationMovementConfiguration : IEntityTypeConfiguration<ImssAffiliationMovement>
{
    public void Configure(EntityTypeBuilder<ImssAffiliationMovement> entity)
    {
        entity.ToTable("ImssAffiliationMovements", "Labor");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.EmployeeCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployeeFullName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Nss).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Curp).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Rfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.MovementType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DailyIntegratedSalary).HasPrecision(18, 2);
        entity.Property(e => e.BaseSalary).HasPrecision(18, 2);
        entity.Property(e => e.EmployerRegistration).HasMaxLength(50).IsRequired();
        entity.Property(e => e.IdseBatchFolio).HasMaxLength(50);
        entity.Property(e => e.SeparationReason).HasMaxLength(200);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AcknowledgmentNumber).HasMaxLength(100);
        entity.Property(e => e.Notes).HasMaxLength(1000);
        entity.HasIndex(e => new { e.CompanyId, e.EmployeeId, e.MovementType });
        entity.HasIndex(e => new { e.CompanyId, e.Nss });
    }
}

internal sealed class ImssDisabilityCertificateConfiguration : IEntityTypeConfiguration<ImssDisabilityCertificate>
{
    public void Configure(EntityTypeBuilder<ImssDisabilityCertificate> entity)
    {
        entity.ToTable("ImssDisabilityCertificates", "Labor");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.EmployeeCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployeeFullName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.CertificateFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DisabilityBranch).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DisabilityType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DisabilityPercentage).HasPrecision(18, 2);
        entity.Property(e => e.MedicalUnit).HasMaxLength(150).IsRequired();
        entity.Property(e => e.DoctorLicense).HasMaxLength(50);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Observations).HasMaxLength(1000);
        entity.HasIndex(e => new { e.CompanyId, e.EmployeeId });
        entity.HasIndex(e => new { e.CompanyId, e.CertificateFolio });
    }
}

internal sealed class OperatorSalaryCategoryConfiguration : IEntityTypeConfiguration<OperatorSalaryCategory>
{
    public void Configure(EntityTypeBuilder<OperatorSalaryCategory> entity)
    {
        entity.ToTable("OperatorSalaryCategories", "Labor");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CategoryCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CategoryName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.TripType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.BaseDailySalary).HasPrecision(18, 2);
        entity.Property(e => e.PerformanceBonusPercentage).HasPrecision(18, 2);
        entity.Property(e => e.AccountingAccountName).HasMaxLength(200);
        entity.Property(e => e.Observations).HasMaxLength(500);
        entity.HasIndex(e => new { e.CompanyId, e.CategoryCode }).IsUnique();
    }
}

internal sealed class PayrollDeductionConceptConfiguration : IEntityTypeConfiguration<PayrollDeductionConcept>
{
    public void Configure(EntityTypeBuilder<PayrollDeductionConcept> entity)
    {
        entity.ToTable("PayrollDeductionConcepts", "Labor");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.DeductionCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ConceptName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.DeductionCategory).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SatDeductionCode).HasMaxLength(20);
        entity.Property(e => e.DefaultPercentage).HasPrecision(18, 2);
        entity.Property(e => e.DefaultAmount).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.DeductionCode }).IsUnique();
    }
}

internal sealed class GroupDeductionRuleConfiguration : IEntityTypeConfiguration<GroupDeductionRule>
{
    public void Configure(EntityTypeBuilder<GroupDeductionRule> entity)
    {
        entity.ToTable("GroupDeductionRules", "Labor");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.DeductionCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TargetGroup).HasMaxLength(50).IsRequired();
        entity.Property(e => e.RuleType).HasMaxLength(30).IsRequired();
        entity.Property(e => e.RateValue).HasPrecision(18, 2);
        entity.Property(e => e.MaxCapAmount).HasPrecision(18, 2);
        entity.Property(e => e.Periodicity).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.DeductionConceptId, e.TargetGroup });
    }
}

internal sealed class MinimumWageRateConfiguration : IEntityTypeConfiguration<MinimumWageRate>
{
    public void Configure(EntityTypeBuilder<MinimumWageRate> entity)
    {
        entity.ToTable("MinimumWageRates", "Labor");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ZoneType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DailyWage).HasPrecision(18, 2);
        entity.Property(e => e.UmaDailyValue).HasPrecision(18, 2);
        entity.Property(e => e.UmiDailyValue).HasPrecision(18, 2);
        entity.Property(e => e.ImssUpperCapSalary).HasPrecision(18, 2);
        entity.Property(e => e.LegalDecreeReference).HasMaxLength(200);
        entity.HasIndex(e => new { e.CompanyId, e.EffectiveYear, e.ZoneType }).IsUnique();
    }
}

internal sealed class AlimonyPensionOrderConfiguration : IEntityTypeConfiguration<AlimonyPensionOrder>
{
    public void Configure(EntityTypeBuilder<AlimonyPensionOrder> entity)
    {
        entity.ToTable("AlimonyPensionOrders", "Labor");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.EmployeeCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployeeFullName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.CourtFileNumber).HasMaxLength(100).IsRequired();
        entity.Property(e => e.JudicialAuthority).HasMaxLength(150).IsRequired();
        entity.Property(e => e.BeneficiaryName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.BeneficiaryRfc).HasMaxLength(20);
        entity.Property(e => e.BeneficiaryBank).HasMaxLength(100);
        entity.Property(e => e.BeneficiaryClabe).HasMaxLength(30);
        entity.Property(e => e.PensionCalculationType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.PercentageOrAmount).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Observations).HasMaxLength(1000);
        entity.HasIndex(e => new { e.CompanyId, e.EmployeeId, e.Status });
    }
}
internal sealed class ExpenseVoucherAuditHeaderConfiguration : IEntityTypeConfiguration<ExpenseVoucherAuditHeader>
{
    public void Configure(EntityTypeBuilder<ExpenseVoucherAuditHeader> entity)
    {
        entity.ToTable("ExpenseVoucherAuditHeaders", "Finance");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployeeCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployeeFullName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.AuthorizedByName).HasMaxLength(200);
        entity.Property(e => e.Purpose).HasMaxLength(500);
        entity.Property(e => e.Destination).HasMaxLength(200);
        entity.Property(e => e.VehicleCode).HasMaxLength(50);
        entity.Property(e => e.TripFolio).HasMaxLength(50);
        entity.Property(e => e.RequestedAmount).HasPrecision(18, 2);
        entity.Property(e => e.DisbursedAmount).HasPrecision(18, 2);
        entity.Property(e => e.VerifiedAmount).HasPrecision(18, 2);
        entity.Property(e => e.BalanceRefundAmount).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Comments).HasMaxLength(1000);
        entity.Property(e => e.CancellationReason).HasMaxLength(500);
        entity.HasIndex(e => new { e.CompanyId, e.Folio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.EmployeeId, e.Status });
        entity.HasMany(e => e.VoucherDetails)
        .WithOne(d => d.ExpenseHeader)
        .HasForeignKey(d => d.ExpenseHeaderId)
        .OnDelete(DeleteBehavior.Cascade);
        entity.HasMany(e => e.Attachments)
        .WithOne(a => a.ExpenseHeader)
        .HasForeignKey(a => a.ExpenseHeaderId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class ExpenseVoucherAuditDetailConfiguration : IEntityTypeConfiguration<ExpenseVoucherAuditDetail>
{
    public void Configure(EntityTypeBuilder<ExpenseVoucherAuditDetail> entity)
    {
        entity.ToTable("ExpenseVoucherAuditDetails", "Finance");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.DocumentType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DocumentFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DocumentSeries).HasMaxLength(50);
        entity.Property(e => e.FiscalUuid).HasMaxLength(50);
        entity.Property(e => e.SupplierRfc).HasMaxLength(20);
        entity.Property(e => e.SupplierName).HasMaxLength(200);
        entity.Property(e => e.ExpenseCategory).HasMaxLength(100).IsRequired();
        entity.Property(e => e.SubtotalAmount).HasPrecision(18, 2);
        entity.Property(e => e.VatPercentage).HasPrecision(18, 2);
        entity.Property(e => e.VatAmount).HasPrecision(18, 2);
        entity.Property(e => e.VatRetainedAmount).HasPrecision(18, 2);
        entity.Property(e => e.OtherTaxesAmount).HasPrecision(18, 2);
        entity.Property(e => e.NetTotalAmount).HasPrecision(18, 2);
        entity.Property(e => e.AuthorizedAmount).HasPrecision(18, 2);
        entity.Property(e => e.ImmediateBossAuditor).HasMaxLength(150);
        entity.Property(e => e.AccountingAuditor).HasMaxLength(150);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Notes).HasMaxLength(1000);
        entity.HasIndex(e => new { e.CompanyId, e.ExpenseHeaderId, e.Status });
    }
}

internal sealed class ExpenseDigitalAttachmentConfiguration : IEntityTypeConfiguration<ExpenseDigitalAttachment>
{
    public void Configure(EntityTypeBuilder<ExpenseDigitalAttachment> entity)
    {
        entity.ToTable("ExpenseDigitalAttachments", "Finance");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.FileName).HasMaxLength(255).IsRequired();
        entity.Property(e => e.FileExtension).HasMaxLength(20).IsRequired();
        entity.Property(e => e.ContentType).HasMaxLength(100).IsRequired();
        entity.Property(e => e.StoragePath).HasMaxLength(500).IsRequired();
        entity.Property(e => e.HashSha256).HasMaxLength(100);
        entity.Property(e => e.AttachmentCategory).HasMaxLength(50).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.ExpenseHeaderId });
    }
}

internal sealed class ExpenseConsolidatedBatchConfiguration : IEntityTypeConfiguration<ExpenseConsolidatedBatch>
{
    public void Configure(EntityTypeBuilder<ExpenseConsolidatedBatch> entity)
    {
        entity.ToTable("ExpenseConsolidatedBatches", "Finance");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.BatchFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployeeFullName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.TotalRequestedAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalVerifiedAmount).HasPrecision(18, 2);
        entity.Property(e => e.ConsolidatedNetBalance).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ConsolidationReason).HasMaxLength(500);
        entity.Property(e => e.ProcessedBy).HasMaxLength(150);
        entity.HasIndex(e => new { e.CompanyId, e.BatchFolio }).IsUnique();
    }
}

internal sealed class ExtraordinaryExpenseAuthorizationConfiguration : IEntityTypeConfiguration<ExtraordinaryExpenseAuthorization>
{
    public void Configure(EntityTypeBuilder<ExtraordinaryExpenseAuthorization> entity)
    {
        entity.ToTable("ExtraordinaryExpenseAuthorizations", "Finance");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.IncidentFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TripFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployeeFullName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.ExpenseConcept).HasMaxLength(100).IsRequired();
        entity.Property(e => e.AmountRequested).HasPrecision(18, 2);
        entity.Property(e => e.AmountApproved).HasPrecision(18, 2);
        entity.Property(e => e.Justification).HasMaxLength(1000).IsRequired();
        entity.Property(e => e.LocationHighway).HasMaxLength(200);
        entity.Property(e => e.ApprovalStatus).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AuthorizedBy).HasMaxLength(150);
        entity.HasIndex(e => new { e.CompanyId, e.TripFolio, e.ApprovalStatus });
    }
}
internal sealed class FuelDispatchVoucherConfiguration : IEntityTypeConfiguration<FuelDispatchVoucher>
{
    public void Configure(EntityTypeBuilder<FuelDispatchVoucher> entity)
    {
        entity.ToTable("FuelDispatchVouchers", "FuelDispatches");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.VehicleCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DriverFullName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.TripFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.GasStationName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.FuelType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.RequestedLiters).HasPrecision(18, 2);
        entity.Property(e => e.ConfirmedLiters).HasPrecision(18, 2);
        entity.Property(e => e.UnitPrice).HasPrecision(18, 4);
        entity.Property(e => e.SubtotalAmount).HasPrecision(18, 2);
        entity.Property(e => e.VatPercentage).HasPrecision(5, 2);
        entity.Property(e => e.VatAmount).HasPrecision(18, 2);
        entity.Property(e => e.IepsAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalAmount).HasPrecision(18, 2);
        entity.Property(e => e.OdometerReading).HasPrecision(18, 2);
        entity.Property(e => e.OdometerEcm).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.Folio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.TripFolio, e.Status });
    }
}
