using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class RestructuredDebtAgreementConfiguration : IEntityTypeConfiguration<RestructuredDebtAgreement>
{
    public void Configure(EntityTypeBuilder<RestructuredDebtAgreement> entity)
    {
        entity.ToTable("RestructuredDebtAgreements", "LegalCollection");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AgreementFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CustomerName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.AgreementType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.OriginalTotalDebtMxn).HasPrecision(18, 2);
        entity.Property(e => e.AgreedDiscountQuitaMxn).HasPrecision(18, 2);
        entity.Property(e => e.NetRestructuredDebtMxn).HasPrecision(18, 2);
        entity.Property(e => e.PaymentFrequency).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CourtAgreementFolio).HasMaxLength(100);
        entity.Property(e => e.SuspensionReason).HasMaxLength(500);
        entity.Property(e => e.DigitalSignatureSha256).HasMaxLength(128);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.AgreementFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.CustomerId, e.Status });
        entity.HasOne(e => e.LitigationCase)
        .WithMany(c => c.RestructuredAgreements)
        .HasForeignKey(e => e.LitigationCaseId)
        .OnDelete(DeleteBehavior.SetNull);
    }
}

internal sealed class PromissoryNoteInstallmentConfiguration : IEntityTypeConfiguration<PromissoryNoteInstallment>
{
    public void Configure(EntityTypeBuilder<PromissoryNoteInstallment> entity)
    {
        entity.ToTable("PromissoryNoteInstallments", "LegalCollection");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.PromissoryNoteFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.PrincipalAmountMxn).HasPrecision(18, 2);
        entity.Property(e => e.InterestAmountMxn).HasPrecision(18, 2);
        entity.Property(e => e.TotalInstallmentAmountMxn).HasPrecision(18, 2);
        entity.Property(e => e.PaidAmountMxn).HasPrecision(18, 2);
        entity.Property(e => e.RemainingBalanceMxn).HasPrecision(18, 2);
        entity.Property(e => e.BankDepositReference).HasMaxLength(100);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.HasIndex(e => new { e.AgreementId, e.InstallmentNumber });
        entity.HasIndex(e => new { e.AgreementId, e.PromissoryNoteFolio }).IsUnique();
        entity.HasOne(e => e.Agreement)
        .WithMany(a => a.Installments)
        .HasForeignKey(e => e.AgreementId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class UncollectibleDebtWriteOffConfiguration : IEntityTypeConfiguration<UncollectibleDebtWriteOff>
{
    public void Configure(EntityTypeBuilder<UncollectibleDebtWriteOff> entity)
    {
        entity.ToTable("UncollectibleDebtWriteOffs", "LegalCollection");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.WriteOffFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CustomerName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.InvoiceFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.OutstandingAmountMxn).HasPrecision(18, 2);
        entity.Property(e => e.UncollectibleReason).HasMaxLength(100).IsRequired();
        entity.Property(e => e.AccountingJournalEntryFolio).HasMaxLength(50);
        entity.Property(e => e.AuthorizedByUser).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.Property(e => e.DigitalSealSha256).HasMaxLength(128);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.WriteOffFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.CustomerId, e.InvoiceId });
    }
}

internal sealed class DriverDailyAvailabilityRecordConfiguration : IEntityTypeConfiguration<DriverDailyAvailabilityRecord>
{
    public void Configure(EntityTypeBuilder<DriverDailyAvailabilityRecord> entity)
    {
        entity.ToTable("DriverDailyAvailabilityRecords", "DriverAvailability");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.DriverName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.DriverEmployeeNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TractorEconomicNumber).HasMaxLength(50);
        entity.Property(e => e.TrailerEconomicNumber).HasMaxLength(50);
        entity.Property(e => e.OperationalCellName).HasMaxLength(100);
        entity.Property(e => e.AvailabilityStatus).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DrivingHoursAccumulated).HasPrecision(18, 2);
        entity.Property(e => e.RestHoursAccumulated).HasPrecision(18, 2);
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.Property(e => e.DigitalSignatureSha256).HasMaxLength(128);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.AvailabilityDateUtc, e.DriverId }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.AvailabilityStatus });
        entity.HasIndex(e => new { e.CompanyId, e.OperationalCellId });
    }
}

internal sealed class DriverRestCycleNom087Configuration : IEntityTypeConfiguration<DriverRestCycleNom087>
{
    public void Configure(EntityTypeBuilder<DriverRestCycleNom087> entity)
    {
        entity.ToTable("DriverRestCycleNom087s", "DriverAvailability");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.DriverName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.DrivingHoursAccumulated).HasPrecision(18, 2);
        entity.Property(e => e.RestHoursAccumulated).HasPrecision(18, 2);
        entity.Property(e => e.ContinuousDrivingHoursWithoutBreak).HasPrecision(18, 2);
        entity.Property(e => e.ViolationCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ViolationNotes).HasMaxLength(500);
        entity.Property(e => e.DigitalAuditSealSha256).HasMaxLength(128);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.ShiftDateUtc, e.DriverId });
        entity.HasIndex(e => new { e.CompanyId, e.IsNom087Compliant });
    }
}

internal sealed class DriverAbsenceIncidentConfiguration : IEntityTypeConfiguration<DriverAbsenceIncident>
{
    public void Configure(EntityTypeBuilder<DriverAbsenceIncident> entity)
    {
        entity.ToTable("DriverAbsenceIncidents", "DriverAvailability");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.IncidentFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DriverName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.AbsenceTypeCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AbsenceTypeName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.ApprovedByUserName).HasMaxLength(100);
        entity.Property(e => e.SupportingDocumentFolio).HasMaxLength(100);
        entity.Property(e => e.Reason).HasMaxLength(500);
        entity.Property(e => e.ResolutionNotes).HasMaxLength(500);
        entity.Property(e => e.DigitalSignatureSha256).HasMaxLength(128);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.IncidentFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.DriverId, e.StartDateUtc });
        entity.HasIndex(e => new { e.CompanyId, e.AbsenceTypeCode });
        entity.HasIndex(e => new { e.CompanyId, e.Status });
    }
}

internal sealed class OperationalWorkCellConfiguration : IEntityTypeConfiguration<OperationalWorkCell>
{
    public void Configure(EntityTypeBuilder<OperationalWorkCell> entity)
    {
        entity.ToTable("OperationalWorkCells", "DriverAvailability");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CellCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CellName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.SupervisorName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.PrimaryOperatingZone).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.CellCode }).IsUnique();
    }
}

internal sealed class DriverCellAssignmentConfiguration : IEntityTypeConfiguration<DriverCellAssignment>
{
    public void Configure(EntityTypeBuilder<DriverCellAssignment> entity)
    {
        entity.ToTable("DriverCellAssignments", "DriverAvailability");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.DriverName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.DriverCategory).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DesignatedTractorEconomicNumber).HasMaxLength(50);
        entity.Property(e => e.DesignatedTrailerEconomicNumber).HasMaxLength(50);
        entity.Property(e => e.TeamPartnerDriverName).HasMaxLength(150);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.OperationalWorkCellId, e.DriverId });
        entity.HasIndex(e => new { e.DriverId, e.Status });
        entity.HasOne(e => e.OperationalWorkCell)
        .WithMany(c => c.Assignments)
        .HasForeignKey(e => e.OperationalWorkCellId)
        .OnDelete(DeleteBehavior.Cascade);
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class DriverWeeklyShiftScheduleConfiguration : IEntityTypeConfiguration<DriverWeeklyShiftSchedule>
{
    public void Configure(EntityTypeBuilder<DriverWeeklyShiftSchedule> entity)
    {
        entity.ToTable("DriverWeeklyShiftSchedules", "DriverAvailability");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.DriverName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.ShiftPatternName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.TotalScheduledHours).HasPrecision(18, 2);
        entity.Property(e => e.ApprovedByUserName).HasMaxLength(100);
        entity.Property(e => e.DigitalSignatureSha256).HasMaxLength(128);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.DriverId, e.Year, e.WeekNumber }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.Year, e.WeekNumber });
    }
}

internal sealed class TripCashAdvanceDisbursementConfiguration : IEntityTypeConfiguration<TripCashAdvanceDisbursement>
{
    public void Configure(EntityTypeBuilder<TripCashAdvanceDisbursement> entity)
    {
        entity.ToTable("TripCashAdvanceDisbursements", "TripAdvances");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AdvanceNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TripReference).HasMaxLength(100).IsRequired();
        entity.Property(e => e.OperatorName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.SecondaryOperatorName).HasMaxLength(150);
        entity.Property(e => e.ConceptName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Amount).HasPrecision(18, 2);
        entity.Property(e => e.Currency).HasMaxLength(10).IsRequired();
        entity.Property(e => e.ExchangeRate).HasPrecision(18, 4);
        entity.Property(e => e.DisbursementMethod).HasMaxLength(50).IsRequired();
        entity.Property(e => e.RecipientAccount).HasMaxLength(50);
        entity.Property(e => e.RecipientBank).HasMaxLength(50);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.Property(e => e.BankReference).HasMaxLength(100);
        entity.Property(e => e.VoucherToken).HasMaxLength(100);
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.AdvanceNumber }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.AssignmentOrderId });
        entity.HasIndex(e => new { e.CompanyId, e.OperatorId, e.Status });
    }
}

internal sealed class TreasuryDisbursementBatchConfiguration : IEntityTypeConfiguration<TreasuryDisbursementBatch>
{
    public void Configure(EntityTypeBuilder<TreasuryDisbursementBatch> entity)
    {
        entity.ToTable("TreasuryDisbursementBatches", "TripAdvances");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.BatchFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.BankCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.OriginAccountNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TotalAmount).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.Property(e => e.GenerationToken).HasMaxLength(100).IsRequired();
        entity.Property(e => e.GeneratedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.BankResponseFolio).HasMaxLength(100);
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.BatchFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.BankCode, e.Status });
    }
}

internal sealed class VendorSubcontractorAdvanceConfiguration : IEntityTypeConfiguration<VendorSubcontractorAdvance>
{
    public void Configure(EntityTypeBuilder<VendorSubcontractorAdvance> entity)
    {
        entity.ToTable("VendorSubcontractorAdvances", "TripAdvances");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AdvanceNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.VendorBusinessName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.TripFolio).HasMaxLength(100);
        entity.Property(e => e.BankName).HasMaxLength(100);
        entity.Property(e => e.BankAccountNumber).HasMaxLength(50);
        entity.Property(e => e.Clabe).HasMaxLength(50);
        entity.Property(e => e.Amount).HasPrecision(18, 2);
        entity.Property(e => e.Currency).HasMaxLength(10).IsRequired();
        entity.Property(e => e.ExchangeRate).HasPrecision(18, 4);
        entity.Property(e => e.AuthorizationStatus).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.Property(e => e.AuthorizationToken).HasMaxLength(100);
        entity.Property(e => e.RejectionReason).HasMaxLength(300);
        entity.Property(e => e.BankDisbursementReference).HasMaxLength(100);
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.AdvanceNumber }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.VendorId, e.AuthorizationStatus });
    }
}
