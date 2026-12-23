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
    public async Task<Result<IReadOnlyList<CourseAttendeeRowWave07Dto>>> GetCourseAttendeesWave07Async(
        int companyId, int trainingCourseId, CancellationToken cancellationToken = default)
    {
        var query = from ce in _dbContext.CourseEnrollments.AsNoTracking()
                    join emp in _dbContext.Employees.AsNoTracking() on ce.EmployeeId equals emp.Id
                    where !ce.IsDeleted && !emp.IsDeleted && emp.CompanyId == companyId && ce.TrainingCourseId == trainingCourseId
                    select ce;

        var list = await query.OrderBy(c => c.EmployeeName).ToListAsync(cancellationToken);
        var rows = list.Select(c => new CourseAttendeeRowWave07Dto(
            c.Id, c.TrainingCourseId, c.EmployeeId, c.EmployeeNumber, c.EmployeeName, c.Status.ToString())).ToList();
        return Result<IReadOnlyList<CourseAttendeeRowWave07Dto>>.Success(rows);
    }

    public async Task<Result<LegacyPickActionResultWave07Dto>> AddCourseAttendeeWave07Async(
        int companyId, AddCourseAttendeeWave07Request request, string user = "system", CancellationToken cancellationToken = default)
    {
        var emp = await _dbContext.Employees.AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == request.EmployeeId && e.CompanyId == companyId && !e.IsDeleted, cancellationToken);
        if (emp is null)
            return Result<LegacyPickActionResultWave07Dto>.Failure("Trabajador no encontrado.");

        var exists = await _dbContext.CourseEnrollments.AsNoTracking()
            .AnyAsync(c => c.TrainingCourseId == request.TrainingCourseId && c.EmployeeId == emp.Id && !c.IsDeleted, cancellationToken);
        if (exists)
            return Result<LegacyPickActionResultWave07Dto>.Failure("El trabajador ya se encuentra inscrito en el curso.");

        var now = DateTime.UtcNow;
        var enrollment = new CourseEnrollment
        {
            TrainingCourseId = request.TrainingCourseId,
            EmployeeId = emp.Id,
            EmployeeNumber = emp.EmployeeNumber,
            EmployeeName = emp.FullName,
            Department = emp.JobTitle,
            JobPosition = emp.JobTitle,
            EnrollmentDateUtc = now,
            Status = EnrollmentStatus.Inscrito,
            CreatedAtUtc = now,
            CreatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user
        };
        _dbContext.CourseEnrollments.Add(enrollment);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<LegacyPickActionResultWave07Dto>.Success(new LegacyPickActionResultWave07Dto(true, enrollment.Id, "Asistente agregado al curso correctamente."));
    }
}
