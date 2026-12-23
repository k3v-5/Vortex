using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class AnnualSocialSecurityOperatorDeductionConfiguration : IEntityTypeConfiguration<AnnualSocialSecurityOperatorDeduction>
{
    public void Configure(EntityTypeBuilder<AnnualSocialSecurityOperatorDeduction> entity)
    {
        entity.ToTable("AnnualSocialSecurityOperatorDeductions", "EmployeeSavings");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.EmployeeNumber).HasMaxLength(30).IsRequired();
        entity.Property(e => e.EmployeeFullName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.SocialSecurityNumber).HasMaxLength(30).IsRequired();
        entity.Property(e => e.JobPosition).HasMaxLength(100).IsRequired();
        entity.Property(e => e.DailyBaseWage).HasColumnType("decimal(18,2)");
        entity.Property(e => e.DailyIntegratedWageSbc).HasColumnType("decimal(18,2)");
        entity.Property(e => e.TotalDaysWorked).HasColumnType("decimal(8,2)");
        entity.Property(e => e.AnnualGrossWage).HasColumnType("decimal(18,2)");
        entity.Property(e => e.TotalImssWorkerDeduction).HasColumnType("decimal(18,2)");
        entity.Property(e => e.TotalImssEmployerQuota).HasColumnType("decimal(18,2)");
        entity.Property(e => e.TotalInfonavitRetention).HasColumnType("decimal(18,2)");
        entity.Property(e => e.TotalInfonavitEmployerContribution).HasColumnType("decimal(18,2)");
        entity.Property(e => e.TotalRetirementSavingsSar).HasColumnType("decimal(18,2)");
        entity.Property(e => e.TotalSavingsDeductionsWorker).HasColumnType("decimal(18,2)");
        entity.Property(e => e.TotalSavingsContributionsEmployer).HasColumnType("decimal(18,2)");
        entity.Property(e => e.TotalCafeteriaDeductionsWorker).HasColumnType("decimal(18,2)");
        entity.Property(e => e.TotalCafeteriaSubsidiesEmployer).HasColumnType("decimal(18,2)");
        entity.Property(e => e.TotalNetPrevisionSocialBenefit).HasColumnType("decimal(18,2)");
        entity.Property(e => e.ConciliationStatus).HasMaxLength(30).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.FiscalYear, e.EmployeeId }).IsUnique();
    }
}

internal sealed class SavingsFinancialRunDetailConfiguration : IEntityTypeConfiguration<SavingsFinancialRunDetail>
{
    public void Configure(EntityTypeBuilder<SavingsFinancialRunDetail> entity)
    {
        entity.ToTable("SavingsFinancialRunDetails", "EmployeeSavings");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.RunFolio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.CycleCode).HasMaxLength(30).IsRequired();
        entity.Property(e => e.EmployeeFullName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.InitialSavingsBalance).HasColumnType("decimal(18,2)");
        entity.Property(e => e.ScheduledMonthlyContribution).HasColumnType("decimal(18,2)");
        entity.Property(e => e.EmployerMatchContribution).HasColumnType("decimal(18,2)");
        entity.Property(e => e.AccumulatedYieldEarned).HasColumnType("decimal(18,2)");
        entity.Property(e => e.LoanPrincipalBalance).HasColumnType("decimal(18,2)");
        entity.Property(e => e.LoanInterestPaid).HasColumnType("decimal(18,2)");
        entity.Property(e => e.ProjectedFinalEquity).HasColumnType("decimal(18,2)");
        entity.Property(e => e.AnnualizedYieldPercentage).HasColumnType("decimal(8,4)");
        entity.Property(e => e.CalculationEngineVersion).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.SavingsPeriodId, e.SavingsAccountId });
    }
}

internal sealed class SavingsAndCafeteriaAuditLogConfiguration : IEntityTypeConfiguration<SavingsAndCafeteriaAuditLog>
{
    public void Configure(EntityTypeBuilder<SavingsAndCafeteriaAuditLog> entity)
    {
        entity.ToTable("SavingsAndCafeteriaAuditLogs", "EmployeeSavings");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ModuleName).HasMaxLength(60).IsRequired();
        entity.Property(e => e.EntityType).HasMaxLength(60).IsRequired();
        entity.Property(e => e.Action).HasMaxLength(60).IsRequired();
        entity.Property(e => e.PerformedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.HmacSignature).HasMaxLength(64).IsRequired();
        entity.Property(e => e.IpAddress).HasMaxLength(50);

        entity.HasIndex(e => new { e.CompanyId, e.EntityType, e.EntityId });
    }
}

internal sealed class EcmDownloadAuditRecordConfiguration : IEntityTypeConfiguration<EcmDownloadAuditRecord>
{
    public void Configure(EntityTypeBuilder<EcmDownloadAuditRecord> entity)
    {
        entity.ToTable("EcmDownloadAuditRecords", "VehicleTelematics");
        entity.HasKey(e => e.Id);

        entity.Property(e => e.UnitEconomicNumber).HasMaxLength(30).IsRequired();
        entity.Property(e => e.DriverFullName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.DownloadFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EngineBrand).HasMaxLength(40).IsRequired();
        entity.Property(e => e.AuditStatus).HasMaxLength(40).IsRequired();
        entity.Property(e => e.ExtractionCostStatus).HasMaxLength(40).IsRequired();
        entity.Property(e => e.ReviewedBy).HasMaxLength(100);
        entity.Property(e => e.Notes).HasMaxLength(500);

        entity.Property(e => e.EcmOdometrosKm).HasPrecision(18, 2);
        entity.Property(e => e.GpsOdometrosKm).HasPrecision(18, 2);
        entity.Property(e => e.EngineTotalHours).HasPrecision(18, 2);
        entity.Property(e => e.IdleHours).HasPrecision(18, 2);
        entity.Property(e => e.TotalFuelConsumedLiters).HasPrecision(18, 2);
        entity.Property(e => e.IdleFuelConsumedLiters).HasPrecision(18, 2);
        entity.Property(e => e.FuelPumpDispensedLiters).HasPrecision(18, 2);
        entity.Property(e => e.OdometerDeviationPercentage).HasPrecision(18, 2);
        entity.Property(e => e.FuelEfficiencyKmPerLiter).HasPrecision(18, 2);
        entity.Property(e => e.AllowedTolerancePercentage).HasPrecision(18, 2);
        entity.Property(e => e.ExcessFuelConsumedLiters).HasPrecision(18, 2);
        entity.Property(e => e.UnitCostPerLiter).HasPrecision(18, 2);
        entity.Property(e => e.DeductionAmountToDriver).HasPrecision(18, 2);
        entity.Property(e => e.ExtractionCost).HasPrecision(18, 2);

        entity.HasMany(e => e.Events)
        .WithOne()
        .HasForeignKey(ev => ev.DownloadRecordId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasMany(e => e.Attachments)
        .WithOne()
        .HasForeignKey(att => att.DownloadRecordId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasIndex(e => new { e.CompanyId, e.UnitId, e.DownloadDateUtc });
        entity.HasIndex(e => new { e.CompanyId, e.DownloadFolio }).IsUnique();
    }
}

internal sealed class EcmCriticalEngineEventConfiguration : IEntityTypeConfiguration<EcmCriticalEngineEvent>
{
    public void Configure(EntityTypeBuilder<EcmCriticalEngineEvent> entity)
    {
        entity.ToTable("EcmCriticalEngineEvents", "VehicleTelematics");
        entity.HasKey(e => e.Id);

        entity.Property(e => e.UnitEconomicNumber).HasMaxLength(30).IsRequired();
        entity.Property(e => e.DriverFullName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.EventType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.MetricUnit).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Severity).HasMaxLength(30).IsRequired();
        entity.Property(e => e.GeographicReference).HasMaxLength(250);
        entity.Property(e => e.ResolutionComments).HasMaxLength(500);

        entity.Property(e => e.MetricValue).HasPrecision(18, 2);
        entity.Property(e => e.ThresholdLimit).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.UnitId, e.EventType, e.EventTimestampUtc });
    }
}

internal sealed class GpsExternalDeviceHardwareConfiguration : IEntityTypeConfiguration<GpsExternalDeviceHardware>
{
    public void Configure(EntityTypeBuilder<GpsExternalDeviceHardware> entity)
    {
        entity.ToTable("GpsExternalDeviceHardwares", "VehicleTelematics");
        entity.HasKey(e => e.Id);

        entity.Property(e => e.UnitEconomicNumber).HasMaxLength(30).IsRequired();
        entity.Property(e => e.ProviderName).HasMaxLength(40).IsRequired();
        entity.Property(e => e.DeviceType).HasMaxLength(40).IsRequired();
        entity.Property(e => e.SerialNumber).HasMaxLength(80).IsRequired();
        entity.Property(e => e.Imei).HasMaxLength(80).IsRequired();
        entity.Property(e => e.SimCardIccid).HasMaxLength(80).IsRequired();
        entity.Property(e => e.Carrier).HasMaxLength(50).IsRequired();
        entity.Property(e => e.PhoneNumber).HasMaxLength(30);
        entity.Property(e => e.HardwareStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Notes).HasMaxLength(500);

        entity.Property(e => e.MonthlyServiceCost).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.SerialNumber }).IsUnique();
    }
}

internal sealed class GpsDeviceReplacementRequestConfiguration : IEntityTypeConfiguration<GpsDeviceReplacementRequest>
{
    public void Configure(EntityTypeBuilder<GpsDeviceReplacementRequest> entity)
    {
        entity.ToTable("GpsDeviceReplacementRequests", "VehicleTelematics");
        entity.HasKey(e => e.Id);

        entity.Property(e => e.UnitEconomicNumber).HasMaxLength(30).IsRequired();
        entity.Property(e => e.ReplacementFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.FailureReason).HasMaxLength(40).IsRequired();
        entity.Property(e => e.ResponsibleDriverFullName).HasMaxLength(150);
        entity.Property(e => e.WorkshopDiagnosisNotes).HasMaxLength(500);
        entity.Property(e => e.ApprovalStatus).HasMaxLength(40).IsRequired();
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.Property(e => e.SecurityHmacToken).HasMaxLength(128);
        entity.Property(e => e.NewSerialNumber).HasMaxLength(80);
        entity.Property(e => e.NewImei).HasMaxLength(80);

        entity.Property(e => e.EstimatedReplacementCost).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.ReplacementFolio }).IsUnique();
    }
}

internal sealed class EcmDownloadAttachmentConfiguration : IEntityTypeConfiguration<EcmDownloadAttachment>
{
    public void Configure(EntityTypeBuilder<EcmDownloadAttachment> entity)
    {
        entity.ToTable("EcmDownloadAttachments", "VehicleTelematics");
        entity.HasKey(e => e.Id);

        entity.Property(e => e.DocumentType).HasMaxLength(40).IsRequired();
        entity.Property(e => e.FileName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.FileExtension).HasMaxLength(20).IsRequired();
        entity.Property(e => e.StoragePath).HasMaxLength(300).IsRequired();
        entity.Property(e => e.UploadedBy).HasMaxLength(100).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.DownloadRecordId });
    }
}

internal sealed class TelemetryEcmAuditLogConfiguration : IEntityTypeConfiguration<TelemetryEcmAuditLog>
{
    public void Configure(EntityTypeBuilder<TelemetryEcmAuditLog> entity)
    {
        entity.ToTable("TelemetryEcmAuditLogs", "VehicleTelematics");
        entity.HasKey(e => e.Id);

        entity.Property(e => e.EntityName).HasMaxLength(60).IsRequired();
        entity.Property(e => e.Action).HasMaxLength(60).IsRequired();
        entity.Property(e => e.PerformedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.IpAddress).HasMaxLength(50);

        entity.HasIndex(e => new { e.CompanyId, e.EntityName, e.EntityId });
    }
}

internal sealed class ExpenseToVerifyVoucherConfiguration : IEntityTypeConfiguration<ExpenseToVerifyVoucher>
{
    public void Configure(EntityTypeBuilder<ExpenseToVerifyVoucher> entity)
    {
        entity.ToTable("ExpenseToVerifyVouchers", "ExpenseVerification");
        entity.HasKey(e => e.Id);

        entity.Property(e => e.VoucherFolio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.EmployeeCode).HasMaxLength(30).IsRequired();
        entity.Property(e => e.EmployeeName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.DriverClassificationB1).HasMaxLength(50);
        entity.Property(e => e.AssignmentOrderFolio).HasMaxLength(40);
        entity.Property(e => e.UnitEcoNumber).HasMaxLength(30);
        entity.Property(e => e.SettlementReceiptFolio).HasMaxLength(40);
        entity.Property(e => e.DepositReferenceFolio).HasMaxLength(80).IsRequired();
        entity.Property(e => e.ExpenseCategory).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CurrencyCodeB1).HasMaxLength(10).IsRequired();
        entity.Property(e => e.PaymentMethodB1).HasMaxLength(60);
        entity.Property(e => e.EfsInvoiceNumber).HasMaxLength(80);
        entity.Property(e => e.AgreementFrequencyB1).HasMaxLength(50);
        entity.Property(e => e.Status).HasMaxLength(40).IsRequired();
        entity.Property(e => e.Observations).HasMaxLength(500);

        entity.Property(e => e.AdvancedAmount).HasPrecision(18, 2);
        entity.Property(e => e.VerifiedAmount).HasPrecision(18, 2);
        entity.Property(e => e.PendingBalanceAmount).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.VoucherFolio }).IsUnique();
    }
}

internal sealed class VerifiedExpenseReceiptConfiguration : IEntityTypeConfiguration<VerifiedExpenseReceipt>
{
    public void Configure(EntityTypeBuilder<VerifiedExpenseReceipt> entity)
    {
        entity.ToTable("VerifiedExpenseReceipts", "ExpenseVerification");
        entity.HasKey(e => e.Id);

        entity.Property(e => e.ReceiptFolio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.VoucherFolio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.EmployeeName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.AssignmentOrderFolio).HasMaxLength(40);
        entity.Property(e => e.UnitEcoNumber).HasMaxLength(30);
        entity.Property(e => e.VendorRfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.VendorName).HasMaxLength(180).IsRequired();
        entity.Property(e => e.DocumentType).HasMaxLength(40).IsRequired();
        entity.Property(e => e.DocumentFolio).HasMaxLength(80).IsRequired();
        entity.Property(e => e.CfdiUuid).HasMaxLength(50);
        entity.Property(e => e.CurrencyCodeB1).HasMaxLength(10).IsRequired();
        entity.Property(e => e.MatchedKeywordCategory).HasMaxLength(80);
        entity.Property(e => e.TollBoothTicketNumber).HasMaxLength(60);
        entity.Property(e => e.AuthorizedByUser).HasMaxLength(100);
        entity.Property(e => e.AuthorizationTokenHmac).HasMaxLength(128);
        entity.Property(e => e.Status).HasMaxLength(40).IsRequired();
        entity.Property(e => e.Observations).HasMaxLength(500);

        entity.Property(e => e.SubtotalAmount).HasPrecision(18, 2);
        entity.Property(e => e.VatRatePercent).HasPrecision(9, 2);
        entity.Property(e => e.VatAmount).HasPrecision(18, 2);
        entity.Property(e => e.RetainedVatAmount).HasPrecision(18, 2);
        entity.Property(e => e.IepsOrOtherTaxAmount).HasPrecision(18, 2);
        entity.Property(e => e.NetVerifiedAmount).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.ReceiptFolio }).IsUnique();
    }
}
