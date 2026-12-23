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
    private static readonly IReadOnlyDictionary<int, string> LegacyWeekDayNames = new Dictionary<int, string>
    {
        [1] = "Lunes",
        [2] = "Martes",
        [3] = "Miercoles",
        [4] = "Jueves",
        [5] = "Viernes",
        [6] = "Sabado",
        [7] = "Domingo"
    };

    public async Task<Result<IReadOnlyList<TrainingCourseFrequencyItemDto>>> ListCourseFrequencyDaysAsync(
        int companyId,
        int courseId,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<TrainingCourseFrequencyItemDto>>.Failure("Empresa requerida.");

        var items = await _dbContext.TrainingCourseFrequencySchedules
            .AsNoTracking()
            .Where(f => f.CompanyId == companyId && f.TrainingCourseId == courseId && !f.IsDeleted)
            .OrderBy(f => f.DayOfWeekNumber)
            .ThenBy(f => f.StartTimeText)
            .Select(f => new TrainingCourseFrequencyItemDto(
                f.Id, f.CompanyId, f.TrainingCourseId, f.DayOfWeekNumber, f.DayName, f.StartTimeText, f.DurationHours, f.Status))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<TrainingCourseFrequencyItemDto>>.Success(items);
    }

    public async Task<Result<string>> SaveCourseFrequencyDaysAsync(
        int companyId,
        SaveCourseFrequencyDaysRequest request,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");
        if (request.TrainingCourseId <= 0)
            return Result<string>.Failure("Debe guardar primero el curso.");
        if (request.DayNumbers == null || request.DayNumbers.Count == 0 || request.DayNumbers.Any(d => d < 1 || d > 7))
            return Result<string>.Failure("Debe seleccionar días válidos (1..7).");
        if (string.IsNullOrWhiteSpace(request.StartTimeText) || request.DurationHours <= 0)
            return Result<string>.Failure("Hora de inicio y duración son requeridas.");

        var courseExists = await _dbContext.TrainingCourses
            .AnyAsync(c => c.Id == request.TrainingCourseId && c.CompanyId == companyId && !c.IsDeleted, cancellationToken);
        if (!courseExists)
            return Result<string>.Failure("Curso no encontrado.");

        var performer = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var startText = request.StartTimeText.Trim();
        var distinctDays = request.DayNumbers.Distinct().OrderBy(d => d).ToList();

        var existingDays = await _dbContext.TrainingCourseFrequencySchedules
            .Where(f => f.CompanyId == companyId && f.TrainingCourseId == request.TrainingCourseId && !f.IsDeleted)
            .ToListAsync(cancellationToken);

        foreach (var dayNum in distinctDays)
        {
            var existing = existingDays.FirstOrDefault(f => f.DayOfWeekNumber == dayNum && f.StartTimeText == startText);
            if (existing != null)
            {
                existing.DurationHours = request.DurationHours;
                existing.UpdatedAtUtc = DateTime.UtcNow;
                existing.UpdatedBy = performer;
            }
            else
            {
                _dbContext.TrainingCourseFrequencySchedules.Add(new TrainingCourseFrequencySchedule
                {
                    CompanyId = companyId,
                    TrainingCourseId = request.TrainingCourseId,
                    DayOfWeekNumber = dayNum,
                    DayName = LegacyWeekDayNames[dayNum],
                    StartTimeText = startText,
                    DurationHours = request.DurationHours,
                    Status = "ACTIVO",
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = performer
                });
            }
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("Se guardaron los dias");
    }

    public async Task<Result<string>> DeleteCourseFrequencyDayAsync(
        int companyId,
        int frequencyId,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var item = await _dbContext.TrainingCourseFrequencySchedules
            .FirstOrDefaultAsync(f => f.Id == frequencyId && f.CompanyId == companyId && !f.IsDeleted, cancellationToken);

        if (item == null)
            return Result<string>.Failure("Frecuencia de curso no encontrada.");

        item.IsDeleted = true;
        item.Status = "ELIMINADO";
        item.DeletedAtUtc = DateTime.UtcNow;
        item.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("Se elimino el dia.");
    }

    private static string? ValidateLegacyCourseRequest(int companyId, SaveTrainingCourseLegacyRequest request)
    {
        if (companyId <= 0) return "Empresa requerida.";
        if (string.IsNullOrWhiteSpace(request.CourseName)) return "Nombre del Curso es requerido";
        if (string.IsNullOrWhiteSpace(request.LegacyStatus) || request.LegacyStatus.Trim() == "0") return "Estatus es Requerido";
        if (!request.ScheduledStartDateUtc.HasValue) return "Fecha Inicio del Curso es requerido";
        if (!request.ScheduledEndDateUtc.HasValue) return "Fecha Fin del Curso es requerido";
        if (string.IsNullOrWhiteSpace(request.InstructorName)) return "Capacitador del Curso es requerido";
        if (string.IsNullOrWhiteSpace(request.InstructorRfc)) return "RFC Capacitador del Curso es requerido";
        return null;
    }

    private static bool TryParseLegacyCourseStatus(string input, out TrainingCourseStatus status, out string legacyLabel)
    {
        var normalized = input.Trim();
        if (Enum.TryParse<TrainingCourseStatus>(normalized, true, out status))
        {
            legacyLabel = status == TrainingCourseStatus.Cancelado ? "Cancelado" : status.ToString();
            return true;
        }
        status = TrainingCourseStatus.Programado;
        legacyLabel = normalized;
        return false;
    }

    private static TrainingModality ParseLegacyModality(string? input)
    {
        if (string.IsNullOrWhiteSpace(input)) return TrainingModality.Presencial;
        var norm = input.Trim();
        if (norm.Equals("En Linea", StringComparison.OrdinalIgnoreCase) || norm.Equals("Virtual", StringComparison.OrdinalIgnoreCase))
            return TrainingModality.EnLineaVirtual;
        if (norm.Equals("Mixta", StringComparison.OrdinalIgnoreCase))
            return TrainingModality.MixtaBimodal;
        return Enum.TryParse<TrainingModality>(norm, true, out var parsed) ? parsed : TrainingModality.Presencial;
    }

    private static TrainingCourseLegacyItemDto MapLegacyCourseDto(
        TrainingCourse c,
        TrainingCourseLegacyProfile? profile,
        IReadOnlyList<TrainingCourseFrequencySchedule> freqs,
        string message) =>
        new(
            c.Id,
            c.CompanyId,
            c.CourseCode,
            c.CourseName,
            profile?.LegacyStatusText ?? c.Status.ToString(),
            profile?.ValidityStartDateUtc,
            profile?.ValidityEndDateUtc,
            c.TotalSessionsCount,
            profile?.HoursPerSession ?? 0m,
            profile?.EstimatedDurationHours ?? c.TotalDurationHours,
            c.ScheduledStartDateUtc,
            c.ScheduledEndDateUtc,
            c.Description,
            c.InstructorId,
            c.InstructorName,
            c.InstructorRfc,
            profile?.TrainerAgentType ?? string.Empty,
            c.InstructorStpsRegistrationKey,
            c.Modality.ToString(),
            c.TrainingInstitutionName,
            profile?.CoursePlace ?? c.VenueLocation,
            profile?.SiteBaseId,
            profile?.SiteBaseName ?? c.VenueLocation,
            c.TotalCost,
            freqs.Select(f => new TrainingCourseFrequencyItemDto(
                f.Id, f.CompanyId, f.TrainingCourseId, f.DayOfWeekNumber, f.DayName, f.StartTimeText, f.DurationHours, f.Status)).ToList(),
            message);
}
