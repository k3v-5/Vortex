using System;
using System.Collections.Generic;
using Vortex.Domain.Entities;

namespace Vortex.Application.Dtos;

public record TrainingCourseDto(
    int Id,
    string CourseCode,
    string CourseName,
    string Description,
    string StandardTopicNorm,
    TrainingModality Modality,
    TrainingCourseStatus Status,
    DateTime ScheduledStartDateUtc,
    DateTime ScheduledEndDateUtc,
    int TotalSessionsCount,
    decimal TotalDurationHours,
    int? InstructorId,
    string InstructorName,
    string InstructorRfc,
    string InstructorStpsRegistrationKey,
    string TrainingInstitutionName,
    string VenueLocation,
    int MaxAttendeesCapacity,
    int EnrolledCount,
    decimal TotalCost,
    bool IssuesStpsDc3Certificate,
    int CertificateValidityMonths,
    int CompanyId
);

public record CreateTrainingCourseRequest(
    string CourseCode,
    string CourseName,
    string Description,
    string StandardTopicNorm,
    TrainingModality Modality,
    DateTime ScheduledStartDateUtc,
    DateTime ScheduledEndDateUtc,
    int TotalSessionsCount,
    decimal TotalDurationHours,
    int? InstructorId,
    string InstructorName,
    string InstructorRfc,
    string InstructorStpsRegistrationKey,
    string TrainingInstitutionName,
    string VenueLocation,
    int MaxAttendeesCapacity,
    decimal TotalCost,
    bool IssuesStpsDc3Certificate,
    int CertificateValidityMonths,
    int CompanyId
);

public record UpdateTrainingCourseRequest(
    int Id,
    string CourseName,
    string Description,
    string StandardTopicNorm,
    TrainingModality Modality,
    TrainingCourseStatus Status,
    DateTime ScheduledStartDateUtc,
    DateTime ScheduledEndDateUtc,
    int TotalSessionsCount,
    decimal TotalDurationHours,
    string InstructorName,
    string InstructorRfc,
    string InstructorStpsRegistrationKey,
    string TrainingInstitutionName,
    string VenueLocation,
    int MaxAttendeesCapacity,
    decimal TotalCost,
    bool IssuesStpsDc3Certificate,
    int CertificateValidityMonths
);

public record TrainingModuleSessionDto(
    int Id,
    int TrainingCourseId,
    int SessionOrderNumber,
    string TopicTitle,
    DateTime SessionDateUtc,
    TimeSpan StartTime,
    TimeSpan EndTime,
    decimal DurationHours,
    string SessionInstructorName,
    string VenueRoom,
    int CompanyId
);

public record CreateTrainingModuleSessionRequest(
    int TrainingCourseId,
    int SessionOrderNumber,
    string TopicTitle,
    DateTime SessionDateUtc,
    TimeSpan StartTime,
    TimeSpan EndTime,
    decimal DurationHours,
    string SessionInstructorName,
    string VenueRoom,
    int CompanyId
);

public record CourseEnrollmentDto(
    int Id,
    int TrainingCourseId,
    string CourseName,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeName,
    string Department,
    string JobPosition,
    DateTime EnrollmentDateUtc,
    EnrollmentStatus Status,
    int AttendedSessionsCount,
    decimal AttendancePercentage,
    decimal? EvaluationScore,
    bool HasPassedCourse,
    string? EvaluationRemarks,
    int CompanyId
);

public record CreateCourseEnrollmentRequest(
    int TrainingCourseId,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeName,
    string Department,
    string JobPosition,
    int CompanyId
);

public record RecordCourseAttendanceAndScoreRequest(
    int EnrollmentId,
    int AttendedSessionsCount,
    decimal AttendancePercentage,
    decimal EvaluationScore,
    string? Remarks
);

public record CourseCertificationDto(
    int Id,
    string CertificateFolio,
    int TrainingCourseId,
    string CourseName,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeName,
    string EmployeeCurp,
    string EmployeeOccupationCategory,
    decimal FinalGrade,
    CertificationResult Result,
    DateTime IssueDateUtc,
    DateTime ExpiryDateUtc,
    bool IsExpired,
    string StpsTrainerRegistrationNumber,
    string StpsTrainerRepresentativeSignature,
    string CompanyLegalRepresentativeSignature,
    string JointCommissionRepresentativeSignature,
    string DigitalValidationQrHash,
    bool IsCtpatEndorsed,
    int CompanyId
);

public record IssueDc3CertificateRequest(
    int TrainingCourseId,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeName,
    string EmployeeCurp,
    string EmployeeOccupationCategory,
    decimal FinalGrade,
    string StpsTrainerRegistrationNumber,
    string StpsTrainerRepresentativeSignature,
    string CompanyLegalRepresentativeSignature,
    string JointCommissionRepresentativeSignature,
    bool IsCtpatEndorsed,
    int CompanyId
);

public record EmployeeTrainingProfileDto(
    int Id,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeName,
    string Department,
    TrainingProgramType ProgramType,
    DateTime TrainingStartDateUtc,
    DateTime? GraduationDateUtc,
    bool IsGraduatedAndReleasedToSoloRoute,
    decimal ClassroomHoursCompleted,
    decimal SimulatorHoursCompleted,
    decimal YardManeuverHoursCompleted,
    decimal SupervisedRouteHoursCompleted,
    decimal TotalTrainingHoursCompleted,
    int? MentorInstructorEmployeeId,
    string MentorInstructorName,
    bool HasPassedMedicalPsychophysicalExam,
    bool HasPassedToxicologyAntidopingExam,
    bool HasPassedCtpatBackgroundSecurityCheck,
    string EvaluationStatus,
    string? PerformanceNotes,
    int CompanyId
);

public record SaveEmployeeTrainingProfileRequest(
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeName,
    string Department,
    TrainingProgramType ProgramType,
    DateTime TrainingStartDateUtc,
    decimal ClassroomHoursCompleted,
    decimal SimulatorHoursCompleted,
    decimal YardManeuverHoursCompleted,
    decimal SupervisedRouteHoursCompleted,
    int? MentorInstructorEmployeeId,
    string MentorInstructorName,
    bool HasPassedMedicalPsychophysicalExam,
    bool HasPassedToxicologyAntidopingExam,
    bool HasPassedCtpatBackgroundSecurityCheck,
    string EvaluationStatus,
    string? PerformanceNotes,
    int CompanyId
);

public record ReleaseEmployeeToRouteRequest(
    int EmployeeTrainingProfileId,
    string AuthorizingSupervisorUserId,
    string? FinalReleaseNotes
);

public record CourseAttachmentEvidenceDto(
    int Id,
    int TrainingCourseId,
    int? EmployeeId,
    string AttachmentName,
    string DocumentType,
    string FileExtension,
    string ContentType,
    string StoragePathOrBlobToken,
    long FileSizeBytes,
    string? Remarks,
    DateTime CreatedAtUtc,
    int CompanyId
);

public record CreateCourseAttachmentRequest(
    int TrainingCourseId,
    int? EmployeeId,
    string AttachmentName,
    string DocumentType,
    string FileExtension,
    string ContentType,
    string StoragePathOrBlobToken,
    long FileSizeBytes,
    string? Remarks,
    int CompanyId
);

public record TrainingMetricsSummaryDto(
    int TotalScheduledCourses,
    int TotalActiveEnrollments,
    int TotalCertifiedOperatorsThisYear,
    int TotalEscuelitaApprentices,
    int ReleasedOperatorsCount,
    int ExpiringCertificatesNext30Days
);

public record BatchCourseGradeItemRequest(
    int EnrollmentId,
    decimal EvaluationScore,
    decimal AttendancePercentage,
    EnrollmentStatus? Status,
    string? Remarks
);

public record BatchCourseGradeRequest(
    int TrainingCourseId,
    int CompanyId,
    List<BatchCourseGradeItemRequest> SelectedEnrollments,
    string GradedBy
);

public record RegisterOperatorTrainingRequest(
    int TrainingCourseId,
    int EmployeeId,
    DateTime? StartDate,
    string? Remarks,
    int CompanyId,
    string RegisteredBy
);

public record OperatorTrainingAssignmentDto(
    int EnrollmentId,
    int TrainingCourseId,
    string CourseName,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeName,
    DateTime StartDateUtc,
    string? Remarks,
    EnrollmentStatus Status,
    string Message,
    int CompanyId
);
