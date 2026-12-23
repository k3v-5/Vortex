using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class EmailOutboxDetailAttachmentRecordConfiguration : IEntityTypeConfiguration<EmailOutboxDetailAttachmentRecord>
{
    public void Configure(EntityTypeBuilder<EmailOutboxDetailAttachmentRecord> entity)
    {
        entity.ToTable("EmailOutboxDetailAttachmentRecords", "Billing");
        entity.HasKey(e => e.Id).HasName("PK_EmailOutboxDetailAttachmentRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.SenderEmail).HasMaxLength(150).IsRequired();
        entity.Property(e => e.RecipientEmail).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Subject).HasMaxLength(250).IsRequired();
        entity.Property(e => e.AttachmentFileName).HasMaxLength(250);
        entity.Property(e => e.AttachmentFileType).HasMaxLength(50);
        entity.Property(e => e.ReadBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.MailBoxId }).HasDatabaseName("IX_EmailOutboxDetailAttachmentRecords_Company_MailBox");
    }
}

internal sealed class BeneficiaryCustomerPortfolioRecordConfiguration : IEntityTypeConfiguration<BeneficiaryCustomerPortfolioRecord>
{
    public void Configure(EntityTypeBuilder<BeneficiaryCustomerPortfolioRecord> entity)
    {
        entity.ToTable("BeneficiaryCustomerPortfolioRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_BeneficiaryCustomerPortfolioRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.BeneficiaryCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.BeneficiaryName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.TaxId).HasMaxLength(20).IsRequired();
        entity.Property(e => e.BeneficiaryType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CreditLimit).HasPrecision(18, 4);
        entity.Property(e => e.CurrentBalance).HasPrecision(18, 4);
        entity.Property(e => e.OverdueBalance).HasPrecision(18, 4);
        entity.Property(e => e.PaymentTerms).HasMaxLength(100);
        entity.Property(e => e.BankName).HasMaxLength(100);
        entity.Property(e => e.BankAccount).HasMaxLength(50);
        entity.Property(e => e.Clabe).HasMaxLength(20);
        entity.Property(e => e.ContactEmail).HasMaxLength(150);
        entity.Property(e => e.ContactPhone).HasMaxLength(50);
        entity.Property(e => e.Status).HasMaxLength(20).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.BeneficiaryCode }).HasDatabaseName("IX_BeneficiaryCustomerPortfolioRecords_Company_Code");
    }
}

internal sealed class BeneficiaryAttachmentRecordConfiguration : IEntityTypeConfiguration<BeneficiaryAttachmentRecord>
{
    public void Configure(EntityTypeBuilder<BeneficiaryAttachmentRecord> entity)
    {
        entity.ToTable("BeneficiaryAttachmentRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_BeneficiaryAttachmentRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.DocumentType).HasMaxLength(100).IsRequired();
        entity.Property(e => e.DocumentName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.FileName).HasMaxLength(250).IsRequired();
        entity.Property(e => e.FileExtension).HasMaxLength(20).IsRequired();
        entity.Property(e => e.StoragePath).HasMaxLength(500).IsRequired();
        entity.Property(e => e.UploadedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.VerifiedBy).HasMaxLength(100);
        entity.Property(e => e.VerificationNotes).HasMaxLength(500);
        entity.Property(e => e.Status).HasMaxLength(20).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.BeneficiaryId, e.DocumentType }).HasDatabaseName("IX_BeneficiaryAttachmentRecords_Company_Beneficiary_DocType");
    }
}

internal sealed class TripCancellationAuditLogRecordConfiguration : IEntityTypeConfiguration<TripCancellationAuditLogRecord>
{
    public void Configure(EntityTypeBuilder<TripCancellationAuditLogRecord> entity)
    {
        entity.ToTable("TripCancellationAuditLogRecords", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_TripCancellationAuditLogRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.TripFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.UnitNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.OperatorName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.CancellationReasonCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CancellationReasonDescription).HasMaxLength(250).IsRequired();
        entity.Property(e => e.CancelledBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.OriginLocation).HasMaxLength(150);
        entity.Property(e => e.DestinationLocation).HasMaxLength(150);
        entity.Property(e => e.RecoveredFuelLiters).HasPrecision(18, 4);
        entity.Property(e => e.CancellationCost).HasPrecision(18, 4);
        entity.Property(e => e.Status).HasMaxLength(20).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.TripId }).HasDatabaseName("IX_TripCancellationAuditLogRecords_Company_Trip");
    }
}

internal sealed class EngineControlModuleDownloadLogRecordConfiguration : IEntityTypeConfiguration<EngineControlModuleDownloadLogRecord>
{
    public void Configure(EntityTypeBuilder<EngineControlModuleDownloadLogRecord> entity)
    {
        entity.ToTable("EngineControlModuleDownloadLogRecords", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_EngineControlModuleDownloadLogRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.UnitNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EngineSerialNumber).HasMaxLength(100);
        entity.Property(e => e.OdometerKm).HasPrecision(18, 4);
        entity.Property(e => e.TotalOperatingHours).HasPrecision(18, 4);
        entity.Property(e => e.IdleHours).HasPrecision(18, 4);
        entity.Property(e => e.TotalFuelConsumedLiters).HasPrecision(18, 4);
        entity.Property(e => e.IdleFuelConsumedLiters).HasPrecision(18, 4);
        entity.Property(e => e.AverageFuelYieldKmPerLiter).HasPrecision(18, 4);
        entity.Property(e => e.MaxSpeedKmH).HasPrecision(18, 4);
        entity.Property(e => e.Status).HasMaxLength(20).IsRequired();
        entity.Property(e => e.DownloadTechnician).HasMaxLength(100);
        entity.Property(e => e.FileName).HasMaxLength(250);
        entity.HasIndex(e => new { e.CompanyId, e.UnitId, e.DownloadDate }).HasDatabaseName("IX_EngineControlModuleDownloadLogRecords_Company_Unit_Date");
    }
}

internal sealed class ElectronicLoggingDeviceHoursOfServiceLogRecordConfiguration : IEntityTypeConfiguration<ElectronicLoggingDeviceHoursOfServiceLogRecord>
{
    public void Configure(EntityTypeBuilder<ElectronicLoggingDeviceHoursOfServiceLogRecord> entity)
    {
        entity.ToTable("ElectronicLoggingDeviceHoursOfServiceLogRecords", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_ElectronicLoggingDeviceHoursOfServiceLogRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.OperatorName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.UnitNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DutyStatus).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ViolationType).HasMaxLength(100);
        entity.Property(e => e.LocationGps).HasMaxLength(150);
        entity.Property(e => e.Status).HasMaxLength(20).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.OperatorId, e.LogDate }).HasDatabaseName("IX_ElectronicLoggingDeviceHoursOfServiceLogRecords_Company_Op_Date");
    }
}
