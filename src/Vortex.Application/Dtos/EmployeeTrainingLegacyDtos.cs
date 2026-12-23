using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record TrainingCourseSedeOptionDto(
    int Id,
    string Code,
    string Name
);

public record TrainingCourseFrequencyItemDto(
    int Id,
    int CompanyId,
    int TrainingCourseId,
    int DayOfWeekNumber,
    string DayName,
    string StartTimeText,
    decimal DurationHours,
    string Status
);

public record SaveCourseFrequencyDaysRequest(
    int TrainingCourseId,
    int CompanyId,
    IReadOnlyList<int> DayNumbers,
    string StartTimeText,
    decimal DurationHours,
    string? User
);

public record TrainingCourseLegacyItemDto(
    int Id,
    int CompanyId,
    string CourseCode,
    string CourseName,
    string LegacyStatus,
    DateTime? ValidityStartDateUtc,
    DateTime? ValidityEndDateUtc,
    int TotalSessionsCount,
    decimal HoursPerSession,
    decimal EstimatedDurationHours,
    DateTime ScheduledStartDateUtc,
    DateTime ScheduledEndDateUtc,
    string Description,
    int? InstructorId,
    string InstructorName,
    string InstructorRfc,
    string TrainerAgentType,
    string InstructorStpsRegistrationKey,
    string Modality,
    string TrainingInstitutionName,
    string CoursePlace,
    int? SiteBaseId,
    string SiteBaseName,
    decimal TotalCost,
    IReadOnlyList<TrainingCourseFrequencyItemDto> Frequencies,
    string Message
);

public record SaveTrainingCourseLegacyRequest(
    int Id,
    int CompanyId,
    string? CourseCode,
    string CourseName,
    string LegacyStatus,
    DateTime? ValidityStartDateUtc,
    DateTime? ValidityEndDateUtc,
    int TotalSessionsCount,
    decimal HoursPerSession,
    decimal EstimatedDurationHours,
    DateTime? ScheduledStartDateUtc,
    DateTime? ScheduledEndDateUtc,
    string? Description,
    int? InstructorId,
    string InstructorName,
    string InstructorRfc,
    string? TrainerAgentType,
    string? InstructorStpsRegistrationKey,
    string? Modality,
    string? TrainingInstitutionName,
    string? CoursePlace,
    int? SiteBaseId,
    string? SiteBaseName,
    decimal TotalCost,
    string? User
);
