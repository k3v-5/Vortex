using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class EmployeeTrainingService
{
    public async Task<Result<string>> UpdateTrainingCourseScheduledDatesWave11Async(
        int companyId, UpdateCourseScheduledDateWave11Request request, string user = "system", CancellationToken ct = default)
    {
        var course = await _dbContext.TrainingCourses
            .FirstOrDefaultAsync(c => c.Id == request.TrainingCourseId && c.CompanyId == companyId, ct);
        if (course == null)
            return Result<string>.Failure("Curso de capacitacion no encontrado.", "COURSE_NOT_FOUND");

        course.ScheduledStartDateUtc = request.ScheduledStartDateUtc;
        course.ScheduledEndDateUtc = request.ScheduledEndDateUtc;
        course.UpdatedAtUtc = DateTime.UtcNow;
        course.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success($"Fechas programadas actualizadas en curso {course.CourseCode}.");
    }
}
