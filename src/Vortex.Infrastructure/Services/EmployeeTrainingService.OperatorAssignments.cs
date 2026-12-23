using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class EmployeeTrainingService
{
    public async Task<Result<IReadOnlyList<OperatorTrainingAssignmentDto>>> GetOperatorTrainingAssignmentsAsync(
        int companyId,
        int? courseId,
        int? employeeId,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.CourseEnrollments
            .AsNoTracking()
            .Include(e => e.TrainingCourse)
            .Where(e => e.CompanyId == companyId && !e.IsDeleted);

        if (courseId.HasValue && courseId.Value > 0)
            query = query.Where(e => e.TrainingCourseId == courseId.Value);

        if (employeeId.HasValue && employeeId.Value > 0)
            query = query.Where(e => e.EmployeeId == employeeId.Value);

        var items = await query
            .OrderByDescending(e => e.EnrollmentDateUtc)
            .Select(e => new OperatorTrainingAssignmentDto(
                e.Id,
                e.TrainingCourseId,
                e.TrainingCourse != null ? e.TrainingCourse.CourseName : string.Empty,
                e.EmployeeId,
                e.EmployeeNumber,
                e.EmployeeName,
                e.EnrollmentDateUtc,
                e.EvaluationRemarks,
                e.Status,
                "OK",
                e.CompanyId))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<OperatorTrainingAssignmentDto>>.Success(items);
    }

    public async Task<Result<OperatorTrainingAssignmentDto>> RegisterOperatorTrainingAsync(
        RegisterOperatorTrainingRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.TrainingCourseId <= 0)
            return Result<OperatorTrainingAssignmentDto>.Failure("Debe seleccionar una Capacitación.");

        if (request.EmployeeId <= 0)
            return Result<OperatorTrainingAssignmentDto>.Failure("Debe seleccionar un Trabajador");

        if (!request.StartDate.HasValue || request.StartDate.Value == default)
            return Result<OperatorTrainingAssignmentDto>.Failure("Debe seleccionar la Fecha de Inicio");

        var startDate = request.StartDate.Value.Date;
        var today = DateTime.UtcNow.Date;
        if (startDate < today.AddYears(-1) || startDate > today.AddYears(1))
            return Result<OperatorTrainingAssignmentDto>.Failure("La Fecha es incorrecta");

        try
        {
            var course = await _dbContext.TrainingCourses
                .FirstOrDefaultAsync(c => c.Id == request.TrainingCourseId && c.CompanyId == request.CompanyId && !c.IsDeleted, cancellationToken);

            if (course == null)
                return Result<OperatorTrainingAssignmentDto>.Failure("El curso de capacitación especificado no existe.");

            var duplicateExists = await _dbContext.CourseEnrollments
                .AnyAsync(e => e.CompanyId == request.CompanyId &&
                               e.TrainingCourseId == request.TrainingCourseId &&
                               e.EmployeeId == request.EmployeeId &&
                               !e.IsDeleted &&
                               e.Status != EnrollmentStatus.BajaODesercion,
                    cancellationToken);

            if (duplicateExists)
                return Result<OperatorTrainingAssignmentDto>.Failure("El trabajador ya se encuentra asignado a esta capacitación.");

            var worker = await _dbContext.Employees
                .AsNoTracking()
                .FirstOrDefaultAsync(w => w.Id == request.EmployeeId && w.CompanyId == request.CompanyId, cancellationToken);

            var performer = string.IsNullOrWhiteSpace(request.RegisteredBy) ? "SYSTEM" : request.RegisteredBy.Trim();
            var startDateUtc = DateTime.SpecifyKind(request.StartDate.Value, DateTimeKind.Utc);

            var enrollment = new CourseEnrollment
            {
                TrainingCourseId = request.TrainingCourseId,
                EmployeeId = request.EmployeeId,
                EmployeeNumber = worker?.EmployeeNumber ?? $"EMP-{request.EmployeeId}",
                EmployeeName = worker != null
                    ? (!string.IsNullOrWhiteSpace(worker.FullName) ? worker.FullName : $"{worker.FirstName} {worker.LastName}".Trim())
                    : $"Operador #{request.EmployeeId}",
                Department = "Operaciones",
                JobPosition = worker?.JobTitle ?? "Operador",
                EnrollmentDateUtc = startDateUtc,
                Status = EnrollmentStatus.Inscrito,
                EvaluationRemarks = string.IsNullOrWhiteSpace(request.Remarks) ? null : request.Remarks.Trim(),
                CompanyId = request.CompanyId,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = performer
            };

            _dbContext.CourseEnrollments.Add(enrollment);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return Result<OperatorTrainingAssignmentDto>.Success(new OperatorTrainingAssignmentDto(
                enrollment.Id,
                enrollment.TrainingCourseId,
                course.CourseName,
                enrollment.EmployeeId,
                enrollment.EmployeeNumber,
                enrollment.EmployeeName,
                enrollment.EnrollmentDateUtc,
                enrollment.EvaluationRemarks,
                enrollment.Status,
                "Trabajador Agregado!",
                enrollment.CompanyId));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al asignar trabajador {EmployeeId} a capacitación {CourseId}", request.EmployeeId, request.TrainingCourseId);
            return Result<OperatorTrainingAssignmentDto>.Failure("Ocurrió un error al registrar la capacitación del operador.");
        }
    }

    public Task<Result<string>> RemoveOperatorTrainingAssignmentAsync(
        int enrollmentId,
        int companyId,
        string user,
        CancellationToken cancellationToken = default)
        => RemoveAttendeeFromCourseAsync(enrollmentId, companyId, user, cancellationToken);
}
