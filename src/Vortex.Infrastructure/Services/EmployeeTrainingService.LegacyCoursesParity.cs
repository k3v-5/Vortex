using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class EmployeeTrainingService
{
    public async Task<Result<IReadOnlyList<TrainingCourseSedeOptionDto>>> GetLegacyCourseSedesAsync(
        int companyId,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<TrainingCourseSedeOptionDto>>.Failure("Empresa requerida.");

        var sedes = await _dbContext.OperatingBases
            .AsNoTracking()
            .Where(b => b.CompanyId == companyId && !b.IsDeleted && b.Status != "INACTIVO")
            .OrderBy(b => b.Name)
            .Select(b => new TrainingCourseSedeOptionDto(b.Id, b.Code, b.Name))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<TrainingCourseSedeOptionDto>>.Success(sedes);
    }

    public async Task<Result<IReadOnlyList<TrainingCourseLegacyItemDto>>> ListLegacyCoursesAsync(
        int companyId,
        int? courseIdFilter = null,
        string? courseNameFilter = null,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<TrainingCourseLegacyItemDto>>.Failure("Empresa requerida.");

        var query = _dbContext.TrainingCourses
            .AsNoTracking()
            .Where(c => c.CompanyId == companyId && !c.IsDeleted);

        if (courseIdFilter.HasValue && courseIdFilter.Value > 0)
            query = query.Where(c => c.Id == courseIdFilter.Value);

        if (!string.IsNullOrWhiteSpace(courseNameFilter))
        {
            var term = courseNameFilter.Trim().ToUpperInvariant();
            query = query.Where(c =>
                c.CourseName.ToUpper().Contains(term) ||
                c.CourseCode.ToUpper().Contains(term));
        }

        var courses = await query
            .OrderByDescending(c => c.ScheduledStartDateUtc)
            .ThenBy(c => c.CourseName)
            .ToListAsync(cancellationToken);

        var courseIds = courses.Select(c => c.Id).ToList();
        var profiles = await _dbContext.TrainingCourseLegacyProfiles
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId && !p.IsDeleted && courseIds.Contains(p.TrainingCourseId))
            .ToDictionaryAsync(p => p.TrainingCourseId, cancellationToken);

        var frequencies = await _dbContext.TrainingCourseFrequencySchedules
            .AsNoTracking()
            .Where(f => f.CompanyId == companyId && !f.IsDeleted && courseIds.Contains(f.TrainingCourseId))
            .OrderBy(f => f.DayOfWeekNumber)
            .ThenBy(f => f.StartTimeText)
            .ToListAsync(cancellationToken);

        var freqLookup = frequencies.GroupBy(f => f.TrainingCourseId).ToDictionary(g => g.Key, g => g.ToList());

        var items = courses.Select(c =>
        {
            profiles.TryGetValue(c.Id, out var profile);
            freqLookup.TryGetValue(c.Id, out var freqList);
            return MapLegacyCourseDto(c, profile, freqList ?? [], string.Empty);
        }).ToList();

        return Result<IReadOnlyList<TrainingCourseLegacyItemDto>>.Success(items);
    }

    public async Task<Result<TrainingCourseLegacyItemDto>> GetLegacyCourseByIdAsync(
        int companyId,
        int id,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<TrainingCourseLegacyItemDto>.Failure("Empresa requerida.");

        var course = await _dbContext.TrainingCourses
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id && c.CompanyId == companyId && !c.IsDeleted, cancellationToken);

        if (course == null)
            return Result<TrainingCourseLegacyItemDto>.Failure("Curso no encontrado.");

        var profile = await _dbContext.TrainingCourseLegacyProfiles
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.TrainingCourseId == id && p.CompanyId == companyId && !p.IsDeleted, cancellationToken);

        var freqs = await _dbContext.TrainingCourseFrequencySchedules
            .AsNoTracking()
            .Where(f => f.TrainingCourseId == id && f.CompanyId == companyId && !f.IsDeleted)
            .OrderBy(f => f.DayOfWeekNumber)
            .ThenBy(f => f.StartTimeText)
            .ToListAsync(cancellationToken);

        return Result<TrainingCourseLegacyItemDto>.Success(MapLegacyCourseDto(course, profile, freqs, string.Empty));
    }

    public async Task<Result<TrainingCourseLegacyItemDto>> SaveLegacyCourseAsync(
        int companyId,
        SaveTrainingCourseLegacyRequest request,
        string user,
        CancellationToken cancellationToken = default)
    {
        var validationError = ValidateLegacyCourseRequest(companyId, request);
        if (validationError != null)
            return Result<TrainingCourseLegacyItemDto>.Failure(validationError);

        if (!TryParseLegacyCourseStatus(request.LegacyStatus, out var statusEnum, out var normalizedLegacyStatus))
            return Result<TrainingCourseLegacyItemDto>.Failure("Estatus es Requerido");

        var resolvedSedeName = request.SiteBaseName?.Trim() ?? string.Empty;
        if (request.SiteBaseId.HasValue && request.SiteBaseId.Value > 0)
        {
            var sede = await _dbContext.OperatingBases
                .AsNoTracking()
                .FirstOrDefaultAsync(b => b.Id == request.SiteBaseId.Value && b.CompanyId == companyId && !b.IsDeleted, cancellationToken);
            if (sede == null)
                return Result<TrainingCourseLegacyItemDto>.Failure("La sede seleccionada no pertenece a la empresa.");
            resolvedSedeName = sede.Name;
        }

        var performer = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var modality = ParseLegacyModality(request.Modality);
        var coursePlace = string.IsNullOrWhiteSpace(request.CoursePlace) ? string.Empty : request.CoursePlace.Trim();
        var venueLocation = !string.IsNullOrWhiteSpace(resolvedSedeName) ? resolvedSedeName : coursePlace;

        TrainingCourse? course;
        TrainingCourseLegacyProfile? profile;

        if (request.Id > 0)
        {
            course = await _dbContext.TrainingCourses
                .FirstOrDefaultAsync(c => c.Id == request.Id && c.CompanyId == companyId && !c.IsDeleted, cancellationToken);
            if (course == null)
                return Result<TrainingCourseLegacyItemDto>.Failure("Ocurrio un error al guardar el curso.");

            if (!string.IsNullOrWhiteSpace(request.CourseCode))
            {
                var requestedCode = request.CourseCode.Trim().ToUpperInvariant();
                var codeUsed = await _dbContext.TrainingCourses
                    .AnyAsync(c => c.CompanyId == companyId && c.Id != course.Id && c.CourseCode == requestedCode && !c.IsDeleted, cancellationToken);
                if (codeUsed)
                    return Result<TrainingCourseLegacyItemDto>.Failure($"Ya existe un curso registrado con el código '{requestedCode}'.");
                course.CourseCode = requestedCode;
            }

            course.UpdatedAtUtc = DateTime.UtcNow;
            course.UpdatedBy = performer;

            profile = await _dbContext.TrainingCourseLegacyProfiles
                .FirstOrDefaultAsync(p => p.TrainingCourseId == course.Id && p.CompanyId == companyId && !p.IsDeleted, cancellationToken);
        }
        else
        {
            var courseCode = string.IsNullOrWhiteSpace(request.CourseCode)
                ? $"CUR-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}"
                : request.CourseCode.Trim().ToUpperInvariant();

            var codeExists = await _dbContext.TrainingCourses
                .AnyAsync(c => c.CompanyId == companyId && c.CourseCode == courseCode && !c.IsDeleted, cancellationToken);
            if (codeExists)
                return Result<TrainingCourseLegacyItemDto>.Failure($"Ya existe un curso registrado con el código '{courseCode}'.");

            var policy = _tenantPolicyProvider.GetPolicy<ITrainingPolicy>(companyId);
            course = new TrainingCourse
            {
                CompanyId = companyId,
                CourseCode = courseCode,
                CertificateValidityMonths = policy.Dc3CertificateValidityMonths,
                MaxAttendeesCapacity = 30,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = performer
            };
            _dbContext.TrainingCourses.Add(course);
            profile = null;
        }

        course.CourseName = request.CourseName.Trim();
        course.Description = request.Description?.Trim() ?? string.Empty;
        course.StandardTopicNorm = string.Empty;
        course.Modality = modality;
        course.Status = statusEnum;
        course.ScheduledStartDateUtc = request.ScheduledStartDateUtc!.Value;
        course.ScheduledEndDateUtc = request.ScheduledEndDateUtc!.Value;
        course.TotalSessionsCount = request.TotalSessionsCount > 0 ? request.TotalSessionsCount : 1;
        course.TotalDurationHours = request.EstimatedDurationHours;
        course.InstructorId = request.InstructorId;
        course.InstructorName = request.InstructorName.Trim();
        course.InstructorRfc = request.InstructorRfc.Trim().ToUpperInvariant();
        course.InstructorStpsRegistrationKey = request.InstructorStpsRegistrationKey?.Trim() ?? string.Empty;
        course.TrainingInstitutionName = request.TrainingInstitutionName?.Trim() ?? string.Empty;
        course.VenueLocation = venueLocation;
        course.TotalCost = request.TotalCost;

        await _dbContext.SaveChangesAsync(cancellationToken);

        if (profile == null)
        {
            profile = new TrainingCourseLegacyProfile
            {
                CompanyId = companyId,
                TrainingCourseId = course.Id,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = performer
            };
            _dbContext.TrainingCourseLegacyProfiles.Add(profile);
        }
        else
        {
            profile.UpdatedAtUtc = DateTime.UtcNow;
            profile.UpdatedBy = performer;
        }

        profile.ValidityStartDateUtc = request.ValidityStartDateUtc;
        profile.ValidityEndDateUtc = request.ValidityEndDateUtc;
        profile.HoursPerSession = request.HoursPerSession;
        profile.EstimatedDurationHours = request.EstimatedDurationHours;
        profile.TrainerAgentType = request.TrainerAgentType?.Trim().ToUpperInvariant() ?? string.Empty;
        profile.CoursePlace = coursePlace;
        profile.SiteBaseId = request.SiteBaseId;
        profile.SiteBaseName = resolvedSedeName;
        profile.LegacyStatusText = normalizedLegacyStatus;

        await _dbContext.SaveChangesAsync(cancellationToken);

        var freqs = await _dbContext.TrainingCourseFrequencySchedules
            .AsNoTracking()
            .Where(f => f.TrainingCourseId == course.Id && f.CompanyId == companyId && !f.IsDeleted)
            .OrderBy(f => f.DayOfWeekNumber)
            .ToListAsync(cancellationToken);

        return Result<TrainingCourseLegacyItemDto>.Success(
            MapLegacyCourseDto(course, profile, freqs, "¡Curso guardado correctamente!"));
    }

    public async Task<Result<string>> DeleteLegacyCourseAsync(
        int companyId,
        int id,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var course = await _dbContext.TrainingCourses
            .FirstOrDefaultAsync(c => c.Id == id && c.CompanyId == companyId && !c.IsDeleted, cancellationToken);

        if (course == null)
            return Result<string>.Failure("Ocurrió un error, porfavor intentelo de nuevo o contacte a soporte.");

        var performer = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;

        course.IsDeleted = true;
        course.DeletedAtUtc = now;
        course.DeletedBy = performer;

        var profile = await _dbContext.TrainingCourseLegacyProfiles
            .FirstOrDefaultAsync(p => p.TrainingCourseId == id && p.CompanyId == companyId && !p.IsDeleted, cancellationToken);
        if (profile != null)
        {
            profile.IsDeleted = true;
            profile.DeletedAtUtc = now;
            profile.DeletedBy = performer;
        }

        var freqs = await _dbContext.TrainingCourseFrequencySchedules
            .Where(f => f.TrainingCourseId == id && f.CompanyId == companyId && !f.IsDeleted)
            .ToListAsync(cancellationToken);
        foreach (var freq in freqs)
        {
            freq.IsDeleted = true;
            freq.Status = "ELIMINADO";
            freq.DeletedAtUtc = now;
            freq.DeletedBy = performer;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("Se eliminó el grupo.");
    }
}
