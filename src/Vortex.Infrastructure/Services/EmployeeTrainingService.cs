using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class EmployeeTrainingService : IEmployeeTrainingService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _tenantPolicyProvider;
    private readonly ILogger<EmployeeTrainingService> _logger;

    public EmployeeTrainingService(
        VortexDbContext dbContext,
        ITenantPolicyProvider tenantPolicyProvider,
        ILogger<EmployeeTrainingService> logger)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _tenantPolicyProvider = tenantPolicyProvider ?? throw new ArgumentNullException(nameof(tenantPolicyProvider));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<Result<TrainingMetricsSummaryDto>> GetMetricsSummaryAsync(int companyId, CancellationToken cancellationToken = default)
    {
        try
        {
            var courses = await _dbContext.TrainingCourses
                .Where(c => c.CompanyId == companyId && !c.IsDeleted)
                .ToListAsync(cancellationToken);

            var enrollments = await _dbContext.CourseEnrollments
                .Where(e => e.CompanyId == companyId && !e.IsDeleted)
                .ToListAsync(cancellationToken);

            var certifications = await _dbContext.CourseCertifications
                .Where(c => c.CompanyId == companyId && !c.IsDeleted)
                .ToListAsync(cancellationToken);

            var profiles = await _dbContext.EmployeeTrainingProfiles
                .Where(p => p.CompanyId == companyId && !p.IsDeleted)
                .ToListAsync(cancellationToken);

            var currentYear = DateTime.UtcNow.Year;
            var in30Days = DateTime.UtcNow.AddDays(30);

            var summary = new TrainingMetricsSummaryDto(
                TotalScheduledCourses: courses.Count(c => c.Status == TrainingCourseStatus.Programado || c.Status == TrainingCourseStatus.EnCurso),
                TotalActiveEnrollments: enrollments.Count(e => e.Status == EnrollmentStatus.Inscrito || e.Status == EnrollmentStatus.Asistiendo),
                TotalCertifiedOperatorsThisYear: certifications.Count(c => c.IssueDateUtc.Year == currentYear && c.Result == CertificationResult.Acreditado),
                TotalEscuelitaApprentices: profiles.Count(p => p.ProgramType == TrainingProgramType.OperadorAprendizEscuelita && !p.IsGraduatedAndReleasedToSoloRoute),
                ReleasedOperatorsCount: profiles.Count(p => p.IsGraduatedAndReleasedToSoloRoute),
                ExpiringCertificatesNext30Days: certifications.Count(c => c.ExpiryDateUtc <= in30Days && c.ExpiryDateUtc >= DateTime.UtcNow)
            );

            return Result<TrainingMetricsSummaryDto>.Success(summary);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener métricas de capacitación para CompanyId {CompanyId}", companyId);
            return Result<TrainingMetricsSummaryDto>.Failure("Ocurrió un error al obtener las métricas de capacitación.");
        }
    }

    public async Task<Result<IReadOnlyList<TrainingCourseDto>>> GetCoursesAsync(int companyId, string? status = null, CancellationToken cancellationToken = default)
    {
        try
        {
            var query = _dbContext.TrainingCourses
                .AsNoTracking()
                .Include(c => c.Enrollments.Where(e => !e.IsDeleted))
                .Where(c => c.CompanyId == companyId && !c.IsDeleted);

            if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<TrainingCourseStatus>(status, true, out var statusEnum))
            {
                query = query.Where(c => c.Status == statusEnum);
            }

            var courses = await query
                .OrderByDescending(c => c.ScheduledStartDateUtc)
                .Select(c => new TrainingCourseDto(
                    c.Id,
                    c.CourseCode,
                    c.CourseName,
                    c.Description,
                    c.StandardTopicNorm,
                    c.Modality,
                    c.Status,
                    c.ScheduledStartDateUtc,
                    c.ScheduledEndDateUtc,
                    c.TotalSessionsCount,
                    c.TotalDurationHours,
                    c.InstructorId,
                    c.InstructorName,
                    c.InstructorRfc,
                    c.InstructorStpsRegistrationKey,
                    c.TrainingInstitutionName,
                    c.VenueLocation,
                    c.MaxAttendeesCapacity,
                    c.Enrollments.Count,
                    c.TotalCost,
                    c.IssuesStpsDc3Certificate,
                    c.CertificateValidityMonths,
                    c.CompanyId
                ))
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<TrainingCourseDto>>.Success(courses);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al listar cursos de capacitación para CompanyId {CompanyId}", companyId);
            return Result<IReadOnlyList<TrainingCourseDto>>.Failure("Ocurrió un error al consultar los cursos de capacitación.");
        }
    }

    public async Task<Result<TrainingCourseDto>> GetCourseByIdAsync(int id, int companyId, CancellationToken cancellationToken = default)
    {
        try
        {
            var course = await _dbContext.TrainingCourses
                .AsNoTracking()
                .Include(c => c.Enrollments.Where(e => !e.IsDeleted))
                .FirstOrDefaultAsync(c => c.Id == id && c.CompanyId == companyId && !c.IsDeleted, cancellationToken);

            if (course == null)
                return Result<TrainingCourseDto>.Failure("El curso solicitado no existe.");

            var dto = new TrainingCourseDto(
                course.Id,
                course.CourseCode,
                course.CourseName,
                course.Description,
                course.StandardTopicNorm,
                course.Modality,
                course.Status,
                course.ScheduledStartDateUtc,
                course.ScheduledEndDateUtc,
                course.TotalSessionsCount,
                course.TotalDurationHours,
                course.InstructorId,
                course.InstructorName,
                course.InstructorRfc,
                course.InstructorStpsRegistrationKey,
                course.TrainingInstitutionName,
                course.VenueLocation,
                course.MaxAttendeesCapacity,
                course.Enrollments.Count,
                course.TotalCost,
                course.IssuesStpsDc3Certificate,
                course.CertificateValidityMonths,
                course.CompanyId
            );

            return Result<TrainingCourseDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener curso {Id} para CompanyId {CompanyId}", id, companyId);
            return Result<TrainingCourseDto>.Failure("Ocurrió un error al obtener el detalle del curso.");
        }
    }

    public async Task<Result<TrainingCourseDto>> CreateCourseAsync(CreateTrainingCourseRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var exists = await _dbContext.TrainingCourses
                .AnyAsync(c => c.CompanyId == request.CompanyId && c.CourseCode == request.CourseCode && !c.IsDeleted, cancellationToken);

            if (exists)
                return Result<TrainingCourseDto>.Failure($"Ya existe un curso registrado con el código '{request.CourseCode}'.");

            var policy = _tenantPolicyProvider.GetPolicy<ITrainingPolicy>(request.CompanyId);

            var course = new TrainingCourse
            {
                CourseCode = request.CourseCode,
                CourseName = request.CourseName,
                Description = request.Description,
                StandardTopicNorm = request.StandardTopicNorm,
                Modality = request.Modality,
                Status = TrainingCourseStatus.Programado,
                ScheduledStartDateUtc = request.ScheduledStartDateUtc,
                ScheduledEndDateUtc = request.ScheduledEndDateUtc,
                TotalSessionsCount = request.TotalSessionsCount,
                TotalDurationHours = request.TotalDurationHours,
                InstructorId = request.InstructorId,
                InstructorName = request.InstructorName,
                InstructorRfc = request.InstructorRfc,
                InstructorStpsRegistrationKey = request.InstructorStpsRegistrationKey,
                TrainingInstitutionName = request.TrainingInstitutionName,
                VenueLocation = request.VenueLocation,
                MaxAttendeesCapacity = request.MaxAttendeesCapacity,
                TotalCost = request.TotalCost,
                IssuesStpsDc3Certificate = request.IssuesStpsDc3Certificate,
                CertificateValidityMonths = request.CertificateValidityMonths > 0 ? request.CertificateValidityMonths : policy.Dc3CertificateValidityMonths,
                CompanyId = request.CompanyId,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "TRAINING-COORD-01"
            };

            _dbContext.TrainingCourses.Add(course);
            await _dbContext.SaveChangesAsync(cancellationToken);

            var dto = new TrainingCourseDto(
                course.Id,
                course.CourseCode,
                course.CourseName,
                course.Description,
                course.StandardTopicNorm,
                course.Modality,
                course.Status,
                course.ScheduledStartDateUtc,
                course.ScheduledEndDateUtc,
                course.TotalSessionsCount,
                course.TotalDurationHours,
                course.InstructorId,
                course.InstructorName,
                course.InstructorRfc,
                course.InstructorStpsRegistrationKey,
                course.TrainingInstitutionName,
                course.VenueLocation,
                course.MaxAttendeesCapacity,
                0,
                course.TotalCost,
                course.IssuesStpsDc3Certificate,
                course.CertificateValidityMonths,
                course.CompanyId
            );

            return Result<TrainingCourseDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear curso de capacitación para CompanyId {CompanyId}", request.CompanyId);
            return Result<TrainingCourseDto>.Failure("Ocurrió un error al registrar el curso de capacitación.");
        }
    }

    public async Task<Result<TrainingCourseDto>> UpdateCourseAsync(int id, UpdateTrainingCourseRequest request, int companyId, CancellationToken cancellationToken = default)
    {
        try
        {
            var course = await _dbContext.TrainingCourses
                .Include(c => c.Enrollments)
                .FirstOrDefaultAsync(c => c.Id == id && c.CompanyId == companyId && !c.IsDeleted, cancellationToken);

            if (course == null)
                return Result<TrainingCourseDto>.Failure("El curso no existe.");

            course.CourseName = request.CourseName;
            course.Description = request.Description;
            course.StandardTopicNorm = request.StandardTopicNorm;
            course.Modality = request.Modality;
            course.Status = request.Status;
            course.ScheduledStartDateUtc = request.ScheduledStartDateUtc;
            course.ScheduledEndDateUtc = request.ScheduledEndDateUtc;
            course.TotalSessionsCount = request.TotalSessionsCount;
            course.TotalDurationHours = request.TotalDurationHours;
            course.InstructorName = request.InstructorName;
            course.InstructorRfc = request.InstructorRfc;
            course.InstructorStpsRegistrationKey = request.InstructorStpsRegistrationKey;
            course.TrainingInstitutionName = request.TrainingInstitutionName;
            course.VenueLocation = request.VenueLocation;
            course.MaxAttendeesCapacity = request.MaxAttendeesCapacity;
            course.TotalCost = request.TotalCost;
            course.IssuesStpsDc3Certificate = request.IssuesStpsDc3Certificate;
            course.CertificateValidityMonths = request.CertificateValidityMonths;
            course.UpdatedAtUtc = DateTime.UtcNow;
            course.UpdatedBy = "TRAINING-COORD-01";

            await _dbContext.SaveChangesAsync(cancellationToken);

            var dto = new TrainingCourseDto(
                course.Id,
                course.CourseCode,
                course.CourseName,
                course.Description,
                course.StandardTopicNorm,
                course.Modality,
                course.Status,
                course.ScheduledStartDateUtc,
                course.ScheduledEndDateUtc,
                course.TotalSessionsCount,
                course.TotalDurationHours,
                course.InstructorId,
                course.InstructorName,
                course.InstructorRfc,
                course.InstructorStpsRegistrationKey,
                course.TrainingInstitutionName,
                course.VenueLocation,
                course.MaxAttendeesCapacity,
                course.Enrollments.Count(e => !e.IsDeleted),
                course.TotalCost,
                course.IssuesStpsDc3Certificate,
                course.CertificateValidityMonths,
                course.CompanyId
            );

            return Result<TrainingCourseDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar curso {Id} para CompanyId {CompanyId}", id, companyId);
            return Result<TrainingCourseDto>.Failure("Ocurrió un error al actualizar el curso.");
        }
    }

    public async Task<Result<bool>> DeleteCourseAsync(int id, int companyId, CancellationToken cancellationToken = default)
    {
        try
        {
            var course = await _dbContext.TrainingCourses
                .FirstOrDefaultAsync(c => c.Id == id && c.CompanyId == companyId && !c.IsDeleted, cancellationToken);

            if (course == null)
                return Result<bool>.Failure("El curso a eliminar no existe.");

            course.IsDeleted = true;
            course.DeletedAtUtc = DateTime.UtcNow;
            course.DeletedBy = "TRAINING-COORD-01";

            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al eliminar curso {Id} para CompanyId {CompanyId}", id, companyId);
            return Result<bool>.Failure("Ocurrió un error al eliminar el curso.");
        }
    }
}
