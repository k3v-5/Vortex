using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class WorkerClinicalHistoryConfiguration : IEntityTypeConfiguration<WorkerClinicalHistory>
{
    public void Configure(EntityTypeBuilder<WorkerClinicalHistory> entity)
    {
        entity.ToTable("WorkerClinicalHistories", "QualityAndHealth");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.WorkerEmployeeNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.WorkerFullName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.WorkerJobRole).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Gender).HasMaxLength(10).IsRequired();
        entity.Property(e => e.BloodType).HasMaxLength(10).IsRequired();
        entity.Property(e => e.ResponsibleDoctor).HasMaxLength(150).IsRequired();
        entity.Property(e => e.MedicalLicenseNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SystolicPressure).HasPrecision(8, 2);
        entity.Property(e => e.DiastolicPressure).HasPrecision(8, 2);
        entity.Property(e => e.HeartRateBpm).HasPrecision(8, 2);
        entity.Property(e => e.GlucoseMgDl).HasPrecision(8, 2);
        entity.Property(e => e.WeightKg).HasPrecision(8, 2);
        entity.Property(e => e.HeightCm).HasPrecision(8, 2);
        entity.Property(e => e.BodyMassIndex).HasPrecision(8, 2);
        entity.Property(e => e.VisualAcuityLeftEye).HasPrecision(8, 2);
        entity.Property(e => e.VisualAcuityRightEye).HasPrecision(8, 2);
        entity.Property(e => e.ToxicologySubstancesTested).HasMaxLength(150);
        entity.Property(e => e.ClinicalDiagnosis).HasMaxLength(500);
        entity.Property(e => e.MedicalObservations).HasMaxLength(1000);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.WorkerId });
        entity.HasIndex(e => new { e.CompanyId, e.EvaluationDate });

        entity.HasMany(e => e.ReviewDetails)
        .WithOne(d => d.ClinicalHistory)
        .HasForeignKey(d => d.ClinicalHistoryId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasMany(e => e.Prescriptions)
        .WithOne(p => p.ClinicalHistory)
        .HasForeignKey(p => p.ClinicalHistoryId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class WorkerClinicalReviewDetailConfiguration : IEntityTypeConfiguration<WorkerClinicalReviewDetail>
{
    public void Configure(EntityTypeBuilder<WorkerClinicalReviewDetail> entity)
    {
        entity.ToTable("WorkerClinicalReviewDetails", "QualityAndHealth");
        entity.HasKey(e => e.Id);
        entity.HasQueryFilter(e => !e.IsDeleted);
        entity.Property(e => e.CategoryTypeName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.SubCategoryTypeName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.FindingsObservation).HasMaxLength(500);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => e.ClinicalHistoryId);
    }
}

internal sealed class WorkerMedicalPrescriptionConfiguration : IEntityTypeConfiguration<WorkerMedicalPrescription>
{
    public void Configure(EntityTypeBuilder<WorkerMedicalPrescription> entity)
    {
        entity.ToTable("WorkerMedicalPrescriptions", "QualityAndHealth");
        entity.HasKey(e => e.Id);
        entity.HasQueryFilter(e => !e.IsDeleted);
        entity.Property(e => e.PrescriptionFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.MedicationName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.DosageAndFrequency).HasMaxLength(250).IsRequired();
        entity.Property(e => e.Instructions).HasMaxLength(500);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => e.ClinicalHistoryId);
    }
}

internal sealed class WorkerTrainingCourseConfiguration : IEntityTypeConfiguration<WorkerTrainingCourse>
{
    public void Configure(EntityTypeBuilder<WorkerTrainingCourse> entity)
    {
        entity.ToTable("WorkerTrainingCourses", "QualityAndHealth");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CourseCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CourseName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(500);
        entity.Property(e => e.InstructorName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.MinimumPassingGrade).HasPrecision(5, 2);
        entity.Property(e => e.TargetDepartment).HasMaxLength(100);
        entity.Property(e => e.TrainingVenueLocation).HasMaxLength(150);
        entity.Property(e => e.StpsFormDc3Required).HasMaxLength(10);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.CourseCode });

        entity.HasMany(e => e.Enrollments)
        .WithOne(d => d.Course)
        .HasForeignKey(d => d.CourseId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class WorkerTrainingEnrollmentConfiguration : IEntityTypeConfiguration<WorkerTrainingEnrollment>
{
    public void Configure(EntityTypeBuilder<WorkerTrainingEnrollment> entity)
    {
        entity.ToTable("WorkerTrainingEnrollments", "QualityAndHealth");
        entity.HasKey(e => e.Id);
        entity.HasQueryFilter(e => !e.IsDeleted);
        entity.Property(e => e.WorkerEmployeeNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.WorkerFullName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.WorkerJobRole).HasMaxLength(100);
        entity.Property(e => e.FinalGrade).HasPrecision(5, 2);
        entity.Property(e => e.AttendancePercentage).HasPrecision(5, 2);
        entity.Property(e => e.CertificateFolioDc3).HasMaxLength(50);
        entity.Property(e => e.InstructorComments).HasMaxLength(500);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => e.CourseId);
        entity.HasIndex(e => e.WorkerId);
    }
}

internal sealed class WorkerStaffingRequisitionConfiguration : IEntityTypeConfiguration<WorkerStaffingRequisition>
{
    public void Configure(EntityTypeBuilder<WorkerStaffingRequisition> entity)
    {
        entity.ToTable("WorkerStaffingRequisitions", "QualityAndHealth");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.RequisitionFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.JobPositionTitle).HasMaxLength(150).IsRequired();
        entity.Property(e => e.RequestingDepartment).HasMaxLength(100).IsRequired();
        entity.Property(e => e.JustificationReason).HasMaxLength(500);
        entity.Property(e => e.ProposedSalaryRangeMin).HasPrecision(18, 2);
        entity.Property(e => e.ProposedSalaryRangeMax).HasPrecision(18, 2);
        entity.Property(e => e.ApprovedByUserName).HasMaxLength(100);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.RequisitionFolio });
    }
}

internal sealed class WorkerStaffingAssignmentConfiguration : IEntityTypeConfiguration<WorkerStaffingAssignment>
{
    public void Configure(EntityTypeBuilder<WorkerStaffingAssignment> entity)
    {
        entity.ToTable("WorkerStaffingAssignments", "QualityAndHealth");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.WorkerEmployeeNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.WorkerFullName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.AssignmentAreaType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AssignmentSpecificLocation).HasMaxLength(150);
        entity.Property(e => e.SupervisorWorkerName).HasMaxLength(150);
        entity.Property(e => e.Remarks).HasMaxLength(500);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.WorkerId });
    }
}

internal sealed class WorkerIncidentAgreementConfiguration : IEntityTypeConfiguration<WorkerIncidentAgreement>
{
    public void Configure(EntityTypeBuilder<WorkerIncidentAgreement> entity)
    {
        entity.ToTable("WorkerIncidentAgreements", "QualityAndHealth");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AgreementFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.WorkerEmployeeNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.WorkerFullName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.IncidentCategory).HasMaxLength(100).IsRequired();
        entity.Property(e => e.DescriptionOfFacts).HasMaxLength(1000).IsRequired();
        entity.Property(e => e.SettlementTerms).HasMaxLength(1000).IsRequired();
        entity.Property(e => e.HumanResourcesRepresentative).HasMaxLength(150);
        entity.Property(e => e.UnionRepresentative).HasMaxLength(150);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.AgreementFolio });
    }
}

internal sealed class HealthAndQualityLookupItemConfiguration : IEntityTypeConfiguration<HealthAndQualityLookupItem>
{
    public void Configure(EntityTypeBuilder<HealthAndQualityLookupItem> entity)
    {
        entity.ToTable("HealthAndQualityLookupItems", "QualityAndHealth");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CategoryGroup).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Code).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Name).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(250);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.CategoryGroup, e.Code });
    }
}

internal sealed class IsoDocumentArchiveLocationConfiguration : IEntityTypeConfiguration<IsoDocumentArchiveLocation>
{
    public void Configure(EntityTypeBuilder<IsoDocumentArchiveLocation> entity)
    {
        entity.ToTable("IsoDocumentArchiveLocations", "QualityAndCompliance");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.LocationCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.LocationName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(250);
        entity.Property(e => e.PhysicalBuilding).HasMaxLength(150);
        entity.Property(e => e.RackOrVaultShelf).HasMaxLength(100);
        entity.Property(e => e.StorageBucketUrl).HasMaxLength(500);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.LocationCode });
    }
}

internal sealed class IsoDocumentUserPermissionConfiguration : IEntityTypeConfiguration<IsoDocumentUserPermission>
{
    public void Configure(EntityTypeBuilder<IsoDocumentUserPermission> entity)
    {
        entity.ToTable("IsoDocumentUserPermissions", "QualityAndCompliance");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.DocumentCode).HasMaxLength(50);
        entity.Property(e => e.DepartmentName).HasMaxLength(150);
        entity.Property(e => e.UserLogin).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UserFullName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.UserId, e.DocumentId });
    }
}

internal sealed class QualityDeliveryDateEstimateConfiguration : IEntityTypeConfiguration<QualityDeliveryDateEstimate>
{
    public void Configure(EntityTypeBuilder<QualityDeliveryDateEstimate> entity)
    {
        entity.ToTable("QualityDeliveryDateEstimates", "QualityAndCompliance");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.OrderFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ClientName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.CalculationMethod).HasMaxLength(100).IsRequired();
        entity.Property(e => e.ConfidencePercentage).HasPrecision(5, 2);
        entity.Property(e => e.RiskLevel).HasMaxLength(30).IsRequired();
        entity.Property(e => e.QualityAssuranceNotes).HasMaxLength(500);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.OrderId });
    }
}

internal sealed class VolumetricControlParameterConfiguration : IEntityTypeConfiguration<VolumetricControlParameter>
{
    public void Configure(EntityTypeBuilder<VolumetricControlParameter> entity)
    {
        entity.ToTable("VolumetricControlParameters", "QualityAndCompliance");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ParameterCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TankEquipmentType).HasMaxLength(150).IsRequired();
        entity.Property(e => e.FluidType).HasMaxLength(100).IsRequired();
        entity.Property(e => e.MaxGrossCapacityLiters).HasPrecision(12, 2);
        entity.Property(e => e.ExpansionTolerancePercentage).HasPrecision(5, 2);
        entity.Property(e => e.CalibrationCertificateFolio).HasMaxLength(100);
        entity.Property(e => e.AccreditedLabName).HasMaxLength(200);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.ParameterCode });
    }
}

internal sealed class UserDynamicControlConfigurationConfiguration : IEntityTypeConfiguration<UserDynamicControlConfiguration>
{
    public void Configure(EntityTypeBuilder<UserDynamicControlConfiguration> entity)
    {
        entity.ToTable("UserDynamicControlConfigurations", "QualityAndCompliance");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.UserLogin).HasMaxLength(100).IsRequired();
        entity.Property(e => e.ScreenKey).HasMaxLength(150).IsRequired();
        entity.Property(e => e.ControlOrColumnId).HasMaxLength(100).IsRequired();
        entity.Property(e => e.CustomDisplayName).HasMaxLength(150);
        entity.Property(e => e.CustomSettingsJson).HasMaxLength(2000);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.UserId, e.ScreenKey });
    }
}

internal sealed class OrderDeliveryLocationQualityConfiguration : IEntityTypeConfiguration<OrderDeliveryLocationQuality>
{
    public void Configure(EntityTypeBuilder<OrderDeliveryLocationQuality> entity)
    {
        entity.ToTable("OrderDeliveryLocationQualities", "QualityAndCompliance");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.LocationCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.LocationName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.FullAddress).HasMaxLength(300).IsRequired();
        entity.Property(e => e.Latitude).HasPrecision(10, 7);
        entity.Property(e => e.Longitude).HasPrecision(10, 7);
        entity.Property(e => e.SpecialEntryProtocols).HasMaxLength(500);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.LocationCode });
    }
}
