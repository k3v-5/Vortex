using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class EmployeeTrainingService
{
    public async Task<Result<CourseEnrollmentScreenLegacyDto>> GetCourseEnrollmentLegacyAsync(
        int companyId,
        int courseId,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0 || courseId <= 0)
            return Result<CourseEnrollmentScreenLegacyDto>.Failure("Curso o empresa inválidos.");

        var course = await _dbContext.TrainingCourses
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == courseId && c.CompanyId == companyId && !c.IsDeleted, cancellationToken);

        if (course == null)
            return Result<CourseEnrollmentScreenLegacyDto>.Failure("Curso no encontrado.");

        var attendees = await BuildLegacyAttendeeRowsAsync(companyId, courseId, cancellationToken);

        return Result<CourseEnrollmentScreenLegacyDto>.Success(new CourseEnrollmentScreenLegacyDto(
            course.Id,
            course.CompanyId,
            course.CourseName,
            course.ScheduledStartDateUtc,
            course.ScheduledEndDateUtc,
            course.InstructorName,
            course.InstructorRfc,
            attendees));
    }

    public async Task<Result<IReadOnlyList<EligibleCourseAttendeeLegacyDto>>> SearchEligibleCourseAttendeesLegacyAsync(
        int companyId,
        int courseId,
        string? employeeNumber = null,
        string? workerName = null,
        string? rfc = null,
        string? workerType = null,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<EligibleCourseAttendeeLegacyDto>>.Failure("Empresa requerida.");

        var enrolledEmployeeIds = courseId > 0
            ? await _dbContext.CourseEnrollments
                .IgnoreQueryFilters()
                .AsNoTracking()
                .Where(e => e.CompanyId == companyId &&
                            e.TrainingCourseId == courseId &&
                            !e.IsDeleted &&
                            e.Status != EnrollmentStatus.BajaODesercion)
                .Select(e => e.EmployeeId)
                .ToListAsync(cancellationToken)
            : [];

        var query = _dbContext.Employees
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(w => w.CompanyId == companyId && !w.IsDeleted && w.Status == "ACTIVO");

        if (enrolledEmployeeIds.Count > 0)
            query = query.Where(w => !enrolledEmployeeIds.Contains(w.Id));

        if (!string.IsNullOrWhiteSpace(employeeNumber))
        {
            var num = employeeNumber.Trim().ToLowerInvariant();
            query = query.Where(w => w.EmployeeNumber.ToLower().Contains(num));
        }

        if (!string.IsNullOrWhiteSpace(workerName))
        {
            var name = workerName.Trim().ToLowerInvariant();
            query = query.Where(w => w.FullName.ToLower().Contains(name));
        }

        if (!string.IsNullOrWhiteSpace(rfc))
        {
            var rfcNorm = rfc.Trim().ToUpperInvariant();
            query = query.Where(w => w.Rfc.Contains(rfcNorm));
        }

        if (!string.IsNullOrWhiteSpace(workerType))
        {
            var typeTerm = workerType.Trim().ToUpperInvariant();
            query = query.Where(w => w.JobTitle.ToUpper().Contains(typeTerm));
        }

        var workers = await query
            .OrderBy(w => w.FullName)
            .Select(w => new EligibleCourseAttendeeLegacyDto(
                w.Id,
                w.EmployeeNumber,
                w.FullName,
                w.Rfc,
                w.Curp,
                w.JobTitle,
                w.Status))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<EligibleCourseAttendeeLegacyDto>>.Success(workers);
    }

    public async Task<Result<BulkEnrollCourseAttendeesLegacyResultDto>> BulkEnrollCourseAttendeesLegacyAsync(
        int companyId,
        BulkEnrollCourseAttendeesLegacyRequest request,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0 || request.TrainingCourseId <= 0)
            return Result<BulkEnrollCourseAttendeesLegacyResultDto>.Failure("¡Error al registrar información, intente más tarde o contacte a soporte por favor!.");

        var distinctIds = (request.EmployeeIds ?? [])
            .Where(id => id > 0)
            .Distinct()
            .ToList();

        if (distinctIds.Count == 0)
            return Result<BulkEnrollCourseAttendeesLegacyResultDto>.Failure("Seleccione al menos un trabajador para inscribir.");

        var course = await _dbContext.TrainingCourses
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(c => c.Id == request.TrainingCourseId && c.CompanyId == companyId && !c.IsDeleted, cancellationToken);

        if (course == null)
            return Result<BulkEnrollCourseAttendeesLegacyResultDto>.Failure("¡Error al registrar información, intente más tarde o contacte a soporte por favor!.");

        var activeEnrolledIds = await _dbContext.CourseEnrollments
            .IgnoreQueryFilters()
            .Where(e => e.CompanyId == companyId &&
                        e.TrainingCourseId == request.TrainingCourseId &&
                        !e.IsDeleted &&
                        e.Status != EnrollmentStatus.BajaODesercion)
            .Select(e => e.EmployeeId)
            .ToListAsync(cancellationToken);

        var workers = await _dbContext.Employees
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(w => w.CompanyId == companyId && !w.IsDeleted && distinctIds.Contains(w.Id))
            .ToDictionaryAsync(w => w.Id, cancellationToken);

        var toEnroll = distinctIds.Where(id => !activeEnrolledIds.Contains(id) && workers.ContainsKey(id)).ToList();
        var skipped = distinctIds.Count - toEnroll.Count;

        if (course.MaxAttendeesCapacity > 0 && activeEnrolledIds.Count + toEnroll.Count > course.MaxAttendeesCapacity)
        {
            return Result<BulkEnrollCourseAttendeesLegacyResultDto>.Failure(
                $"El curso alcanzó su cupo máximo de {course.MaxAttendeesCapacity} participantes.");
        }

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;

        foreach (var empId in toEnroll)
        {
            var emp = workers[empId];
            _dbContext.CourseEnrollments.Add(new CourseEnrollment
            {
                CompanyId = companyId,
                TrainingCourseId = course.Id,
                EmployeeId = emp.Id,
                EmployeeNumber = emp.EmployeeNumber,
                EmployeeName = string.IsNullOrWhiteSpace(emp.FullName) ? $"{emp.FirstName} {emp.LastName}".Trim() : emp.FullName,
                Department = "Operaciones",
                JobPosition = emp.JobTitle,
                EnrollmentDateUtc = now,
                Status = EnrollmentStatus.Inscrito,
                CreatedAtUtc = now,
                CreatedBy = actor
            });
        }

        if (toEnroll.Count > 0)
            await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<BulkEnrollCourseAttendeesLegacyResultDto>.Success(
            new BulkEnrollCourseAttendeesLegacyResultDto(
                course.Id,
                toEnroll.Count,
                skipped,
                "¡Asistentes registrados correctamente al Curso!"));
    }

    public async Task<Result<CourseProgramReportLegacyDto>> GetCourseProgramReportLegacyAsync(
        int companyId,
        int courseId,
        string reportKind,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0 || courseId <= 0)
            return Result<CourseProgramReportLegacyDto>.Failure("Deben existir registros para poder generar el reporte.");

        var course = await _dbContext.TrainingCourses
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == courseId && c.CompanyId == companyId && !c.IsDeleted, cancellationToken);

        if (course == null)
            return Result<CourseProgramReportLegacyDto>.Failure("Deben existir registros para poder generar el reporte.");

        var attendees = await BuildLegacyAttendeeRowsAsync(companyId, courseId, cancellationToken);
        if (attendees.Count == 0)
            return Result<CourseProgramReportLegacyDto>.Failure("Deben existir registros para poder generar el reporte.");

        var normalizedKind = string.IsNullOrWhiteSpace(reportKind)
            ? "REPORTE_CAPACITACION"
            : reportKind.Trim().ToUpperInvariant();

        return Result<CourseProgramReportLegacyDto>.Success(new CourseProgramReportLegacyDto(
            course.Id,
            normalizedKind,
            course.CourseName,
            course.ScheduledStartDateUtc,
            course.ScheduledEndDateUtc,
            course.InstructorName,
            course.InstructorRfc,
            attendees.Count,
            attendees));
    }

    private async Task<List<CourseEnrollmentAttendeeLegacyDto>> BuildLegacyAttendeeRowsAsync(
        int companyId,
        int courseId,
        CancellationToken cancellationToken)
    {
        var enrollments = await _dbContext.CourseEnrollments
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(e => e.CompanyId == companyId &&
                        e.TrainingCourseId == courseId &&
                        !e.IsDeleted &&
                        e.Status != EnrollmentStatus.BajaODesercion)
            .OrderBy(e => e.EmployeeName)
            .ToListAsync(cancellationToken);

        var empIds = enrollments.Select(e => e.EmployeeId).Distinct().ToList();
        var workers = await _dbContext.Employees
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(w => w.CompanyId == companyId && empIds.Contains(w.Id))
            .ToDictionaryAsync(w => w.Id, cancellationToken);

        return enrollments.Select(e =>
        {
            workers.TryGetValue(e.EmployeeId, out var emp);
            return new CourseEnrollmentAttendeeLegacyDto(
                e.Id,
                e.TrainingCourseId,
                e.EmployeeId,
                e.EmployeeNumber,
                e.EmployeeName,
                emp?.Curp ?? string.Empty,
                emp?.BirthDate,
                e.Department,
                e.JobPosition,
                string.Empty,
                emp?.Gender ?? string.Empty,
                emp?.AddressState ?? string.Empty,
                emp?.AddressCity ?? string.Empty,
                e.EvaluationScore,
                e.Status.ToString());
        }).ToList();
    }
}
