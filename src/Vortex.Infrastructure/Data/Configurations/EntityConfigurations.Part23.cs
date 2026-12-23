using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class CourseCertificationConfiguration : IEntityTypeConfiguration<CourseCertification>
{
    public void Configure(EntityTypeBuilder<CourseCertification> entity)
    {
        entity.ToTable("CourseCertifications", "EmployeeTraining");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CertificateFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployeeNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployeeName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.EmployeeCurp).HasMaxLength(20).IsRequired();
        entity.Property(e => e.EmployeeOccupationCategory).HasMaxLength(100).IsRequired();
        entity.Property(e => e.StpsTrainerRegistrationNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.StpsTrainerRepresentativeSignature).HasMaxLength(200).IsRequired();
        entity.Property(e => e.CompanyLegalRepresentativeSignature).HasMaxLength(200).IsRequired();
        entity.Property(e => e.JointCommissionRepresentativeSignature).HasMaxLength(200).IsRequired();
        entity.Property(e => e.DigitalValidationQrHash).HasMaxLength(128).IsRequired();
        entity.Property(e => e.FinalGrade).HasPrecision(18, 2);

        entity.HasOne(e => e.TrainingCourse)
        .WithMany(c => c.Certifications)
        .HasForeignKey(e => e.TrainingCourseId)
        .OnDelete(DeleteBehavior.Restrict);

        entity.HasIndex(e => new { e.CompanyId, e.CertificateFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.EmployeeId });
    }
}

internal sealed class EmployeeTrainingProfileConfiguration : IEntityTypeConfiguration<EmployeeTrainingProfile>
{
    public void Configure(EntityTypeBuilder<EmployeeTrainingProfile> entity)
    {
        entity.ToTable("EmployeeTrainingProfiles", "EmployeeTraining");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.EmployeeNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployeeName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Department).HasMaxLength(100).IsRequired();
        entity.Property(e => e.MentorInstructorName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.EvaluationStatus).HasMaxLength(50).IsRequired();
        entity.Property(e => e.PerformanceNotes).HasMaxLength(1000);
        entity.Property(e => e.ClassroomHoursCompleted).HasPrecision(18, 2);
        entity.Property(e => e.SimulatorHoursCompleted).HasPrecision(18, 2);
        entity.Property(e => e.YardManeuverHoursCompleted).HasPrecision(18, 2);
        entity.Property(e => e.SupervisedRouteHoursCompleted).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.EmployeeId }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.ProgramType });
    }
}

internal sealed class CourseAttachmentEvidenceConfiguration : IEntityTypeConfiguration<CourseAttachmentEvidence>
{
    public void Configure(EntityTypeBuilder<CourseAttachmentEvidence> entity)
    {
        entity.ToTable("CourseAttachmentEvidences", "EmployeeTraining");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AttachmentName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.DocumentType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.FileExtension).HasMaxLength(20).IsRequired();
        entity.Property(e => e.ContentType).HasMaxLength(100).IsRequired();
        entity.Property(e => e.StoragePathOrBlobToken).HasMaxLength(500).IsRequired();
        entity.Property(e => e.Remarks).HasMaxLength(500);

        entity.HasOne(e => e.TrainingCourse)
        .WithMany(c => c.Attachments)
        .HasForeignKey(e => e.TrainingCourseId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasIndex(e => new { e.CompanyId, e.TrainingCourseId });
    }
}

internal sealed class EmployeeSocialSecurityProfileConfiguration : IEntityTypeConfiguration<EmployeeSocialSecurityProfile>
{
    public void Configure(EntityTypeBuilder<EmployeeSocialSecurityProfile> entity)
    {
        entity.ToTable("EmployeeSocialSecurityProfiles", "EmployeeSocialSecurity");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.EmployeeNumber).HasMaxLength(30).IsRequired();
        entity.Property(e => e.EmployeeName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Curp).HasMaxLength(18).IsRequired();
        entity.Property(e => e.Rfc).HasMaxLength(13).IsRequired();
        entity.Property(e => e.Nss).HasMaxLength(11).IsRequired();
        entity.Property(e => e.EmployerRegistrationNumber).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Department).HasMaxLength(100).IsRequired();
        entity.Property(e => e.JobPosition).HasMaxLength(100).IsRequired();
        entity.Property(e => e.MedicalClinicUmf).HasMaxLength(50).IsRequired();
        entity.Property(e => e.StateCodeImss).HasMaxLength(10).IsRequired();
        entity.Property(e => e.Remarks).HasMaxLength(500);
        entity.Property(e => e.DailySalary).HasPrecision(18, 2);
        entity.Property(e => e.IntegrationFactor).HasPrecision(18, 4);
        entity.Property(e => e.BaseContributionSalarySbc).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.EmployeeId }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.Nss });
    }
}

internal sealed class SocialSecurityMovementConfiguration : IEntityTypeConfiguration<SocialSecurityMovement>
{
    public void Configure(EntityTypeBuilder<SocialSecurityMovement> entity)
    {
        entity.ToTable("SocialSecurityMovements", "EmployeeSocialSecurity");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.MovementFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployeeNumber).HasMaxLength(30).IsRequired();
        entity.Property(e => e.EmployeeName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Curp).HasMaxLength(18).IsRequired();
        entity.Property(e => e.Nss).HasMaxLength(11).IsRequired();
        entity.Property(e => e.EmployerRegistrationNumber).HasMaxLength(20).IsRequired();
        entity.Property(e => e.SeparationCauseCode).HasMaxLength(20);
        entity.Property(e => e.SeparationCauseDescription).HasMaxLength(200);
        entity.Property(e => e.IdseBatchLotFolio).HasMaxLength(50);
        entity.Property(e => e.IdseAcknowledgmentReceiptHash).HasMaxLength(128);
        entity.Property(e => e.TransmissionErrorMessage).HasMaxLength(500);
        entity.Property(e => e.TransmittedByUserId).HasMaxLength(100).IsRequired();
        entity.Property(e => e.PreviousBaseContributionSalarySbc).HasPrecision(18, 2);
        entity.Property(e => e.NewBaseContributionSalarySbc).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.MovementFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.EmployeeId });
        entity.HasIndex(e => new { e.CompanyId, e.TransmissionStatus });
    }
}

internal sealed class ImssMedicalDisabilityConfiguration : IEntityTypeConfiguration<ImssMedicalDisability>
{
    public void Configure(EntityTypeBuilder<ImssMedicalDisability> entity)
    {
        entity.ToTable("ImssMedicalDisabilities", "EmployeeSocialSecurity");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CertificateFolio).HasMaxLength(20).IsRequired();
        entity.Property(e => e.EmployeeNumber).HasMaxLength(30).IsRequired();
        entity.Property(e => e.EmployeeName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Nss).HasMaxLength(11).IsRequired();
        entity.Property(e => e.StFormatNumber).HasMaxLength(30);
        entity.Property(e => e.AttendingDoctorName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.MedicalClinicUmf).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.DiagnosisSummary).HasMaxLength(500);
        entity.Property(e => e.SubsidizedPercentageByImss).HasPrecision(18, 2);
        entity.Property(e => e.CompanyAbsorbedAmount).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.CertificateFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.EmployeeId });
    }
}

internal sealed class InfonavitLoanRetentionConfiguration : IEntityTypeConfiguration<InfonavitLoanRetention>
{
    public void Configure(EntityTypeBuilder<InfonavitLoanRetention> entity)
    {
        entity.ToTable("InfonavitLoanRetentions", "EmployeeSocialSecurity");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.LoanCreditNumber).HasMaxLength(20).IsRequired();
        entity.Property(e => e.EmployeeNumber).HasMaxLength(30).IsRequired();
        entity.Property(e => e.EmployeeName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Nss).HasMaxLength(11).IsRequired();
        entity.Property(e => e.NoticeRetentionFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SuspensionNoticeFolio).HasMaxLength(50);
        entity.Property(e => e.Remarks).HasMaxLength(500);
        entity.Property(e => e.DiscountValue).HasPrecision(18, 4);
        entity.Property(e => e.MonthlyHousingInsuranceDeduction).HasPrecision(18, 2);
        entity.Property(e => e.AccumulatedBimonthlyRetainedAmount).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.LoanCreditNumber });
        entity.HasIndex(e => new { e.CompanyId, e.EmployeeId });
    }
}

internal sealed class FonacotRetentionCreditConfiguration : IEntityTypeConfiguration<FonacotRetentionCredit>
{
    public void Configure(EntityTypeBuilder<FonacotRetentionCredit> entity)
    {
        entity.ToTable("FonacotRetentionCredits", "EmployeeSocialSecurity");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CreditNumber).HasMaxLength(30).IsRequired();
        entity.Property(e => e.EmployeeNumber).HasMaxLength(30).IsRequired();
        entity.Property(e => e.EmployeeName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Rfc).HasMaxLength(13).IsRequired();
        entity.Property(e => e.ConfrontaDiscrepancyNotes).HasMaxLength(500);
        entity.Property(e => e.MonthlyRetentionAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalCreditAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalRetainedSoFar).HasPrecision(18, 2);
        entity.Property(e => e.OutstandingBalance).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.CreditNumber });
        entity.HasIndex(e => new { e.CompanyId, e.EmployeeId });
    }
}

internal sealed class SocialSecurityTaxReportConfiguration : IEntityTypeConfiguration<SocialSecurityTaxReport>
{
    public void Configure(EntityTypeBuilder<SocialSecurityTaxReport> entity)
    {
        entity.ToTable("SocialSecurityTaxReports", "EmployeeSocialSecurity");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ReportFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployerRegistrationNumber).HasMaxLength(20).IsRequired();
        entity.Property(e => e.SettlementStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.BankPaymentReferenceSipare).HasMaxLength(50);
        entity.Property(e => e.WorkRiskPremiumRate).HasPrecision(18, 5);
        entity.Property(e => e.TotalBaseContributionSalarySbc).HasPrecision(18, 2);
        entity.Property(e => e.TotalEmployerImssQuota).HasPrecision(18, 2);
        entity.Property(e => e.TotalWorkerImssQuota).HasPrecision(18, 2);
        entity.Property(e => e.TotalRcvQuota).HasPrecision(18, 2);
        entity.Property(e => e.TotalInfonavitHousingContribution).HasPrecision(18, 2);
        entity.Property(e => e.TotalInfonavitLoanAmortization).HasPrecision(18, 2);
        entity.Property(e => e.TotalFonacotRetention).HasPrecision(18, 2);
        entity.Property(e => e.TotalIsrWithholdingAmount).HasPrecision(18, 2);
        entity.Property(e => e.GrandTotalSettlementAmount).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.ReportFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.FiscalYear, e.FiscalMonth, e.EmployerRegistrationNumber });
    }
}

internal sealed class ToolEquipmentCategoryConfiguration : IEntityTypeConfiguration<ToolEquipmentCategory>
{
    public void Configure(EntityTypeBuilder<ToolEquipmentCategory> entity)
    {
        entity.ToTable("ToolEquipmentCategories", "EmployeeToolEquipment");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Code).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Name).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(500);
        entity.HasIndex(e => new { e.CompanyId, e.Code }).IsUnique();
    }
}

internal sealed class ToolEquipmentItemConfiguration : IEntityTypeConfiguration<ToolEquipmentItem>
{
    public void Configure(EntityTypeBuilder<ToolEquipmentItem> entity)
    {
        entity.ToTable("ToolEquipmentItems", "EmployeeToolEquipment");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ItemCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Name).HasMaxLength(150).IsRequired();
        entity.Property(e => e.SerialNumber).HasMaxLength(100);
        entity.Property(e => e.Brand).HasMaxLength(100);
        entity.Property(e => e.Model).HasMaxLength(100);
        entity.Property(e => e.ImeiNumber).HasMaxLength(30);
        entity.Property(e => e.SimCardNumber).HasMaxLength(30);
        entity.Property(e => e.PhoneNumber).HasMaxLength(20);
        entity.Property(e => e.MacAddress).HasMaxLength(30);
        entity.Property(e => e.CommercialValue).HasPrecision(18, 2);
        entity.Property(e => e.ReplacementCost).HasPrecision(18, 2);

        entity.HasOne(e => e.Category)
        .WithMany(c => c.Items)
        .HasForeignKey(e => e.CategoryId)
        .OnDelete(DeleteBehavior.Restrict);

        entity.HasIndex(e => new { e.CompanyId, e.ItemCode }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.Status });
    }
}

internal sealed class ToolEquipmentAssignmentConfiguration : IEntityTypeConfiguration<ToolEquipmentAssignment>
{
    public void Configure(EntityTypeBuilder<ToolEquipmentAssignment> entity)
    {
        entity.ToTable("ToolEquipmentAssignments", "EmployeeToolEquipment");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployeeFullName).HasMaxLength(150);
        entity.Property(e => e.EmployeePosition).HasMaxLength(100);
        entity.Property(e => e.UnitPlateOrEco).HasMaxLength(50);
        entity.Property(e => e.DigitalSignatureHash).HasMaxLength(128);
        entity.Property(e => e.ResponsibleSignerName).HasMaxLength(150);

        entity.HasMany(e => e.Details)
        .WithOne(d => d.Assignment)
        .HasForeignKey(d => d.AssignmentId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasMany(e => e.TransferHistory)
        .WithOne(t => t.Assignment)
        .HasForeignKey(t => t.AssignmentId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasIndex(e => new { e.CompanyId, e.Folio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.EmployeeId, e.Status });
        entity.HasIndex(e => new { e.CompanyId, e.UnitId, e.Status });
    }
}
