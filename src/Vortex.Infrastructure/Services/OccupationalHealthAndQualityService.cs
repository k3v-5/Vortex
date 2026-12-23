using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.OccupationalHealthAndQuality.DTOs;
using Vortex.Application.Features.OccupationalHealthAndQuality.Services;
using Vortex.Application.Features.OccupationalHealthAndQuality.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class OccupationalHealthAndQualityService : IOccupationalHealthAndQualityService
{
    private readonly VortexDbContext _context;
    private readonly ITenantPolicyProvider _tenantPolicyProvider;
    private readonly ITenantContext? _tenantContext;
    private readonly CreateWorkerClinicalHistoryRequestValidator _clinicalHistoryValidator;
    private readonly CreateWorkerPrescriptionRequestValidator _prescriptionValidator;
    private readonly CreateWorkforceTrainingCourseRequestValidator _trainingCourseValidator;
    private readonly EnrollWorkerInCourseRequestValidator _enrollmentValidator;
    private readonly GradeCourseEnrollmentRequestValidator _gradeValidator;
    private readonly CreateStaffingRequisitionRequestValidator _requisitionValidator;
    private readonly AssignWorkerToAreaRequestValidator _assignmentValidator;
    private readonly RegisterIncidentAgreementRequestValidator _agreementValidator;

    public OccupationalHealthAndQualityService(
        VortexDbContext context,
        ITenantPolicyProvider tenantPolicyProvider,
        ITenantContext? tenantContext = null)
    {
        _context = context;
        _tenantPolicyProvider = tenantPolicyProvider;
        _tenantContext = tenantContext;
        _clinicalHistoryValidator = new CreateWorkerClinicalHistoryRequestValidator();
        _prescriptionValidator = new CreateWorkerPrescriptionRequestValidator();
        _trainingCourseValidator = new CreateWorkforceTrainingCourseRequestValidator();
        _enrollmentValidator = new EnrollWorkerInCourseRequestValidator();
        _gradeValidator = new GradeCourseEnrollmentRequestValidator();
        _requisitionValidator = new CreateStaffingRequisitionRequestValidator();
        _assignmentValidator = new AssignWorkerToAreaRequestValidator();
        _agreementValidator = new RegisterIncidentAgreementRequestValidator();
    }

    public async Task<Result<HealthAndQualityKpiSummaryDto>> GetKpiSummaryAsync(
        int companyId,
        CancellationToken cancellationToken = default)
    {
        var clinicalQuery = _context.WorkerClinicalHistories
            .AsNoTracking()
            .Where(h => companyId == 0 || h.CompanyId == companyId);

        int totalEvaluations = await clinicalQuery.CountAsync(cancellationToken);
        int fitDrivers = await clinicalQuery.CountAsync(h => h.AptitudeStatus == PsychophysicalAptitudeStatus.Apto || h.AptitudeStatus == PsychophysicalAptitudeStatus.AptoConRestricciones, cancellationToken);
        int unfitDrivers = await clinicalQuery.CountAsync(h => h.AptitudeStatus == PsychophysicalAptitudeStatus.NoAptoTemporal || h.AptitudeStatus == PsychophysicalAptitudeStatus.NoAptoDefinitivo, cancellationToken);

        decimal fitnessRate = totalEvaluations > 0 ? Math.Round((decimal)fitDrivers / totalEvaluations * 100m, 2) : 100m;

        var coursesQuery = _context.WorkerTrainingCourses
            .AsNoTracking()
            .Where(c => companyId == 0 || c.CompanyId == companyId);

        int activeCourses = await coursesQuery.CountAsync(c => c.Status == "PROGRAMADO" || c.Status == "EN_CURSO", cancellationToken);

        var enrollmentsQuery = _context.WorkerTrainingEnrollments
            .AsNoTracking()
            .Where(e => e.Status == "ACTIVO");

        int enrolledWorkers = await enrollmentsQuery.CountAsync(cancellationToken);

        var summary = new HealthAndQualityKpiSummaryDto(
            totalEvaluations,
            fitDrivers,
            unfitDrivers,
            activeCourses,
            enrolledWorkers,
            fitnessRate
        );

        return Result<HealthAndQualityKpiSummaryDto>.Success(summary);
    }

    private static WorkerClinicalHistoryDto MapHistoryToDto(WorkerClinicalHistory h)
    {
        return new WorkerClinicalHistoryDto(
            h.Id,
            h.CompanyId,
            h.WorkerId,
            h.WorkerEmployeeNumber,
            h.WorkerFullName,
            h.WorkerJobRole,
            h.EvaluationDate,
            h.WorkerAge,
            h.Gender,
            h.BloodType,
            h.ResponsibleDoctor,
            h.MedicalLicenseNumber,
            h.SystolicPressure,
            h.DiastolicPressure,
            h.HeartRateBpm,
            h.GlucoseMgDl,
            h.WeightKg,
            h.HeightCm,
            h.BodyMassIndex,
            h.VisualAcuityLeftEye,
            h.VisualAcuityRightEye,
            h.AptitudeStatus,
            h.ToxicologyResult,
            h.ToxicologySubstancesTested,
            h.RequiresCorrectiveLenses,
            h.NextEvaluationDueDate,
            h.ClinicalDiagnosis,
            h.MedicalObservations,
            h.Status,
            h.ReviewDetails.Select(d => new WorkerClinicalReviewDetailDto(
                d.Id,
                d.ClinicalHistoryId,
                d.CategoryTypeId,
                d.CategoryTypeName,
                d.SubCategoryTypeId,
                d.SubCategoryTypeName,
                d.IsReviewed,
                d.HasFindings,
                d.FindingsObservation,
                d.Status
            )).ToList(),
            h.Prescriptions.Select(p => new WorkerMedicalPrescriptionDto(
                p.Id,
                p.ClinicalHistoryId,
                p.PrescriptionFolio,
                p.IssuedDate,
                p.MedicationName,
                p.DosageAndFrequency,
                p.TreatmentDurationDays,
                p.Instructions,
                p.ContraindicatedForDriving,
                p.Status
            )).ToList()
        );
    }

    private static WorkerTrainingCourseDto MapCourseToDto(WorkerTrainingCourse c)
    {
        return new WorkerTrainingCourseDto(
            c.Id,
            c.CompanyId,
            c.CourseCode,
            c.CourseName,
            c.Description,
            c.InstructorName,
            c.Modality,
            c.DurationHours,
            c.MinimumPassingGrade,
            c.TargetDepartment,
            c.ScheduledStartDate,
            c.ScheduledEndDate,
            c.TrainingVenueLocation,
            c.StpsFormDc3Required,
            c.Status,
            c.Enrollments.Select(MapEnrollmentToDto).ToList()
        );
    }

    private static WorkerTrainingEnrollmentDto MapEnrollmentToDto(WorkerTrainingEnrollment e)
    {
        return new WorkerTrainingEnrollmentDto(
            e.Id,
            e.CourseId,
            e.WorkerId,
            e.WorkerEmployeeNumber,
            e.WorkerFullName,
            e.WorkerJobRole,
            e.EnrollmentStatus,
            e.FinalGrade,
            e.AttendancePercentage,
            e.CertificateFolioDc3,
            e.CertificationDate,
            e.InstructorComments,
            e.Status
        );
    }
}
