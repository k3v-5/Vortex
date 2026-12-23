using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.OccupationalHealthAndQuality.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class OccupationalHealthAndQualityService
{
    public async Task<Result<WorkerTrainingCourseDto>> CreateTrainingCourseAsync(
        CreateWorkforceTrainingCourseRequest request,
        CancellationToken cancellationToken = default)
    {
        var validation = await _trainingCourseValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result<WorkerTrainingCourseDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        var course = new WorkerTrainingCourse
        {
            CompanyId = request.CompanyId,
            CourseCode = request.CourseCode,
            CourseName = request.CourseName,
            Description = request.Description,
            InstructorName = request.InstructorName,
            Modality = request.Modality,
            DurationHours = request.DurationHours,
            MinimumPassingGrade = request.MinimumPassingGrade,
            TargetDepartment = request.TargetDepartment,
            ScheduledStartDate = request.ScheduledStartDate,
            ScheduledEndDate = request.ScheduledEndDate,
            TrainingVenueLocation = request.TrainingVenueLocation,
            StpsFormDc3Required = request.StpsFormDc3Required,
            Status = "PROGRAMADO"
        };

        _context.WorkerTrainingCourses.Add(course);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<WorkerTrainingCourseDto>.Success(MapCourseToDto(course));
    }

    public async Task<Result<WorkerTrainingCourseDto>> GetTrainingCourseByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var course = await _context.WorkerTrainingCourses
            .Include(c => c.Enrollments)
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

        if (course == null)
            return Result<WorkerTrainingCourseDto>.Failure($"No se encontró el curso de capacitación con ID {id}.");

        return Result<WorkerTrainingCourseDto>.Success(MapCourseToDto(course));
    }

    public async Task<Result<PagedResult<WorkerTrainingCourseDto>>> GetTrainingCoursesPagedAsync(
        int companyId,
        string? filter,
        int pageNumber = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var query = _context.WorkerTrainingCourses
            .Include(c => c.Enrollments)
            .AsNoTracking()
            .Where(c => companyId == 0 || c.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var f = filter.ToLower();
            query = query.Where(c => c.CourseCode.ToLower().Contains(f) || c.CourseName.ToLower().Contains(f) || c.InstructorName.ToLower().Contains(f));
        }

        var totalItems = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(c => c.ScheduledStartDate)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(c => MapCourseToDto(c))
            .ToListAsync(cancellationToken);

        return Result<PagedResult<WorkerTrainingCourseDto>>.Success(
            new PagedResult<WorkerTrainingCourseDto>(items, totalItems, pageNumber, pageSize));
    }

    public async Task<Result<WorkerTrainingEnrollmentDto>> EnrollWorkerInCourseAsync(
        EnrollWorkerInCourseRequest request,
        CancellationToken cancellationToken = default)
    {
        var validation = await _enrollmentValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result<WorkerTrainingEnrollmentDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        var course = await _context.WorkerTrainingCourses
            .Include(c => c.Enrollments)
            .FirstOrDefaultAsync(c => c.Id == request.CourseId, cancellationToken);

        if (course == null)
            return Result<WorkerTrainingEnrollmentDto>.Failure($"No se encontró el curso con ID {request.CourseId}.");

        var alreadyEnrolled = course.Enrollments.Any(e => e.WorkerId == request.WorkerId && e.Status != "CANCELADO");
        if (alreadyEnrolled)
            return Result<WorkerTrainingEnrollmentDto>.Failure($"El colaborador con ID {request.WorkerId} ya se encuentra inscrito en este curso.");

        var enrollment = new WorkerTrainingEnrollment
        {
            CourseId = request.CourseId,
            WorkerId = request.WorkerId,
            WorkerEmployeeNumber = request.WorkerEmployeeNumber,
            WorkerFullName = request.WorkerFullName,
            WorkerJobRole = request.WorkerJobRole,
            EnrollmentStatus = TrainingEnrollmentStatus.Inscrito,
            FinalGrade = 0,
            AttendancePercentage = 100,
            Status = "ACTIVO"
        };

        _context.WorkerTrainingEnrollments.Add(enrollment);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<WorkerTrainingEnrollmentDto>.Success(MapEnrollmentToDto(enrollment));
    }

    public async Task<Result<WorkerTrainingEnrollmentDto>> GradeCourseEnrollmentAsync(
        GradeCourseEnrollmentRequest request,
        CancellationToken cancellationToken = default)
    {
        var validation = await _gradeValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result<WorkerTrainingEnrollmentDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        var enrollment = await _context.WorkerTrainingEnrollments
            .Include(e => e.Course)
            .FirstOrDefaultAsync(e => e.Id == request.EnrollmentId, cancellationToken);

        if (enrollment == null)
            return Result<WorkerTrainingEnrollmentDto>.Failure($"No se encontró la inscripción con ID {request.EnrollmentId}.");

        var course = enrollment.Course;
        int companyId = course?.CompanyId ?? 1;
        var policy = _tenantPolicyProvider.GetPolicy<IOccupationalHealthAndQualityPolicy>(companyId);

        decimal minGrade = Math.Max(course?.MinimumPassingGrade ?? 80m, policy.GetMinimumPassingGrade(companyId));
        bool passed = request.FinalGrade >= minGrade && request.AttendancePercentage >= 80m;

        enrollment.FinalGrade = request.FinalGrade;
        enrollment.AttendancePercentage = request.AttendancePercentage;
        enrollment.InstructorComments = request.InstructorComments;
        enrollment.EnrollmentStatus = passed ? TrainingEnrollmentStatus.Aprobado : TrainingEnrollmentStatus.NoAprobado;

        if (passed)
        {
            enrollment.CertificationDate = DateTime.UtcNow;
            if (policy.IsDc3CertificationMandatory(companyId) || course?.StpsFormDc3Required == "SI")
            {
                enrollment.CertificateFolioDc3 = $"DC3-{enrollment.CourseId:D4}-{enrollment.WorkerId:D5}-{DateTime.UtcNow:yyyyMMdd}";
            }
        }

        await _context.SaveChangesAsync(cancellationToken);
        return Result<WorkerTrainingEnrollmentDto>.Success(MapEnrollmentToDto(enrollment));
    }
}
