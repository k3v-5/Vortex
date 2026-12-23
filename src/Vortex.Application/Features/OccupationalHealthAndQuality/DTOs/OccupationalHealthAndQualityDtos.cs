using System;
using System.Collections.Generic;
using Vortex.Domain.Entities;

namespace Vortex.Application.Features.OccupationalHealthAndQuality.DTOs;

public record WorkerClinicalHistoryDto(
    int Id,
    int CompanyId,
    int WorkerId,
    string WorkerEmployeeNumber,
    string WorkerFullName,
    string WorkerJobRole,
    DateTime EvaluationDate,
    int WorkerAge,
    string Gender,
    string BloodType,
    string ResponsibleDoctor,
    string MedicalLicenseNumber,
    decimal SystolicPressure,
    decimal DiastolicPressure,
    decimal HeartRateBpm,
    decimal GlucoseMgDl,
    decimal WeightKg,
    decimal HeightCm,
    decimal BodyMassIndex,
    decimal VisualAcuityLeftEye,
    decimal VisualAcuityRightEye,
    PsychophysicalAptitudeStatus AptitudeStatus,
    ToxicologyTestResult ToxicologyResult,
    string ToxicologySubstancesTested,
    bool RequiresCorrectiveLenses,
    DateTime? NextEvaluationDueDate,
    string ClinicalDiagnosis,
    string MedicalObservations,
    string Status,
    List<WorkerClinicalReviewDetailDto> ReviewDetails,
    List<WorkerMedicalPrescriptionDto> Prescriptions
);

public record WorkerClinicalReviewDetailDto(
    int Id,
    int ClinicalHistoryId,
    int CategoryTypeId,
    string CategoryTypeName,
    int SubCategoryTypeId,
    string SubCategoryTypeName,
    bool IsReviewed,
    bool HasFindings,
    string FindingsObservation,
    string Status
);

public record WorkerMedicalPrescriptionDto(
    int Id,
    int ClinicalHistoryId,
    string PrescriptionFolio,
    DateTime IssuedDate,
    string MedicationName,
    string DosageAndFrequency,
    int TreatmentDurationDays,
    string Instructions,
    bool ContraindicatedForDriving,
    string Status
);

public record WorkerTrainingCourseDto(
    int Id,
    int CompanyId,
    string CourseCode,
    string CourseName,
    string Description,
    string InstructorName,
    TrainingCourseModality Modality,
    int DurationHours,
    decimal MinimumPassingGrade,
    string TargetDepartment,
    DateTime ScheduledStartDate,
    DateTime ScheduledEndDate,
    string TrainingVenueLocation,
    string StpsFormDc3Required,
    string Status,
    List<WorkerTrainingEnrollmentDto> Enrollments
);

public record WorkerTrainingEnrollmentDto(
    int Id,
    int CourseId,
    int WorkerId,
    string WorkerEmployeeNumber,
    string WorkerFullName,
    string WorkerJobRole,
    TrainingEnrollmentStatus EnrollmentStatus,
    decimal FinalGrade,
    decimal AttendancePercentage,
    string? CertificateFolioDc3,
    DateTime? CertificationDate,
    string InstructorComments,
    string Status
);

public record WorkerStaffingRequisitionDto(
    int Id,
    int CompanyId,
    string RequisitionFolio,
    string JobPositionTitle,
    string RequestingDepartment,
    int VacanciesCount,
    string JustificationReason,
    decimal ProposedSalaryRangeMin,
    decimal ProposedSalaryRangeMax,
    StaffingRequisitionStatus RequisitionStatus,
    string ApprovedByUserName,
    DateTime? ApprovedAtUtc,
    string Status
);

public record WorkerStaffingAssignmentDto(
    int Id,
    int CompanyId,
    int WorkerId,
    string WorkerEmployeeNumber,
    string WorkerFullName,
    string AssignmentAreaType,
    string AssignmentSpecificLocation,
    DateTime EffectiveStartDate,
    DateTime? EffectiveEndDate,
    string SupervisorWorkerName,
    string Remarks,
    string Status
);

public record WorkerIncidentAgreementDto(
    int Id,
    int CompanyId,
    string AgreementFolio,
    int WorkerId,
    string WorkerEmployeeNumber,
    string WorkerFullName,
    DateTime IncidentDate,
    DateTime AgreementDate,
    string IncidentCategory,
    string DescriptionOfFacts,
    string SettlementTerms,
    string HumanResourcesRepresentative,
    string UnionRepresentative,
    string Status
);

public record HealthAndQualityLookupItemDto(
    int Id,
    int CompanyId,
    string CategoryGroup,
    string Code,
    string Name,
    string Description,
    int? ParentId,
    bool IsRevisionCheck,
    string Status
);

public record CreateWorkerClinicalHistoryRequest(
    int CompanyId,
    int WorkerId,
    string WorkerEmployeeNumber,
    string WorkerFullName,
    string WorkerJobRole,
    DateTime EvaluationDate,
    int WorkerAge,
    string Gender,
    string BloodType,
    string ResponsibleDoctor,
    string MedicalLicenseNumber,
    decimal SystolicPressure,
    decimal DiastolicPressure,
    decimal HeartRateBpm,
    decimal GlucoseMgDl,
    decimal WeightKg,
    decimal HeightCm,
    decimal VisualAcuityLeftEye,
    decimal VisualAcuityRightEye,
    ToxicologyTestResult ToxicologyResult,
    string ToxicologySubstancesTested,
    bool RequiresCorrectiveLenses,
    string ClinicalDiagnosis,
    string MedicalObservations,
    List<CreateClinicalReviewDetailRequest>? ReviewDetails
);

public record CreateClinicalReviewDetailRequest(
    int CategoryTypeId,
    string CategoryTypeName,
    int SubCategoryTypeId,
    string SubCategoryTypeName,
    bool IsReviewed,
    bool HasFindings,
    string FindingsObservation
);

public record CreateWorkerPrescriptionRequest(
    int ClinicalHistoryId,
    string MedicationName,
    string DosageAndFrequency,
    int TreatmentDurationDays,
    string Instructions,
    bool ContraindicatedForDriving
);

public record CreateWorkforceTrainingCourseRequest(
    int CompanyId,
    string CourseCode,
    string CourseName,
    string Description,
    string InstructorName,
    TrainingCourseModality Modality,
    int DurationHours,
    decimal MinimumPassingGrade,
    string TargetDepartment,
    DateTime ScheduledStartDate,
    DateTime ScheduledEndDate,
    string TrainingVenueLocation,
    string StpsFormDc3Required
);

public record EnrollWorkerInCourseRequest(
    int CourseId,
    int WorkerId,
    string WorkerEmployeeNumber,
    string WorkerFullName,
    string WorkerJobRole
);

public record GradeCourseEnrollmentRequest(
    int EnrollmentId,
    decimal FinalGrade,
    decimal AttendancePercentage,
    string InstructorComments
);

public record CreateStaffingRequisitionRequest(
    int CompanyId,
    string JobPositionTitle,
    string RequestingDepartment,
    int VacanciesCount,
    string JustificationReason,
    decimal ProposedSalaryRangeMin,
    decimal ProposedSalaryRangeMax
);

public record AssignWorkerToAreaRequest(
    int CompanyId,
    int WorkerId,
    string WorkerEmployeeNumber,
    string WorkerFullName,
    string AssignmentAreaType,
    string AssignmentSpecificLocation,
    DateTime EffectiveStartDate,
    string SupervisorWorkerName,
    string Remarks
);

public record RegisterIncidentAgreementRequest(
    int CompanyId,
    int WorkerId,
    string WorkerEmployeeNumber,
    string WorkerFullName,
    DateTime IncidentDate,
    string IncidentCategory,
    string DescriptionOfFacts,
    string SettlementTerms,
    string HumanResourcesRepresentative,
    string UnionRepresentative
);

public record HealthAndQualityKpiSummaryDto(
    int TotalClinicalEvaluationsCount,
    int FitDriversCount,
    int TemporaryUnfitDriversCount,
    int ActiveTrainingCoursesCount,
    int EnrolledWorkersCount,
    decimal DriverFitnessRatePercentage
);
public record IncidentAgreementCatalogItemDto(
    int Id,
    int CompanyId,
    string Name,
    string Description,
    string Status,
    DateTime CreatedAtUtc,
    string CreatedBy,
    DateTime? UpdatedAtUtc,
    string? UpdatedBy
);

public record SaveIncidentAgreementCatalogRequest(
    int Id,
    int CompanyId,
    string Name,
    string Description
);
