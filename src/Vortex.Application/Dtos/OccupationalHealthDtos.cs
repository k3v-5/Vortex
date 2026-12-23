using System;
using System.Collections.Generic;
using Vortex.Domain.Entities;

namespace Vortex.Application.Dtos;

public record DriverMedicalExamDto(
    int Id,
    int CompanyId,
    string ExamFolio,
    int EmployeeId,
    string EmployeeFullName,
    string EmployeeRfc,
    string EmployeeCurp,
    int Age,
    string Gender,
    MedicalExamType ExamType,
    DateTime ExamDateUtc,
    DateTime ExpirationDateUtc,
    int SystolicBloodPressure,
    int DiastolicBloodPressure,
    int HeartRateBpm,
    decimal? FastingGlucoseMgDl,
    decimal WeightKg,
    decimal HeightCm,
    decimal BodyMassIndex,
    string VisualAcuityRightEye,
    string VisualAcuityLeftEye,
    bool CorrectiveLensesRequired,
    int? EpworthSleepinessScore,
    MedicalFitnessStatus MedicalFitnessResult,
    string ExaminingPhysicianName,
    string PhysicianProfessionalLicense,
    string ClinicalObservations,
    string? DigitalSignatureHash,
    int CriteriaCount
);

public record CreateDriverMedicalExamDto(
    int CompanyId,
    int EmployeeId,
    string EmployeeFullName,
    string EmployeeRfc,
    string EmployeeCurp,
    int Age,
    string Gender,
    MedicalExamType ExamType,
    DateTime ExamDateUtc,
    int SystolicBloodPressure,
    int DiastolicBloodPressure,
    int HeartRateBpm,
    decimal? FastingGlucoseMgDl,
    decimal WeightKg,
    decimal HeightCm,
    string VisualAcuityRightEye,
    string VisualAcuityLeftEye,
    bool CorrectiveLensesRequired,
    int? EpworthSleepinessScore,
    string ExaminingPhysicianName,
    string PhysicianProfessionalLicense,
    string ClinicalObservations
);

public record MedicalExamCriterionDto(
    int Id,
    int DriverMedicalExamId,
    string CategoryName,
    string CriterionName,
    bool IsNormal,
    string FindingNotes,
    bool RequiresFollowUp
);

public record AddMedicalExamCriterionDto(
    string CategoryName,
    string CriterionName,
    bool IsNormal,
    string FindingNotes,
    bool RequiresFollowUp
);

public record DrugAlcoholTestRecordDto(
    int Id,
    int CompanyId,
    string TestFolio,
    int EmployeeId,
    string EmployeeFullName,
    DrugAlcoholTestReason Reason,
    DrugTestType TestType,
    DateTime TestDateUtc,
    decimal BreathAlcoholLevel,
    bool IsAlcoholNegative,
    string SubstancesDetectedSummary,
    DrugTestResultStatus ResultStatus,
    string CertifiedLaboratoryName,
    string ChainOfCustodyFolio,
    string MedicalReviewOfficerName,
    SubstanceActionTaken AdministrativeAction,
    bool IsClearinghouseReported
);

public record CreateDrugAlcoholTestDto(
    int CompanyId,
    int EmployeeId,
    string EmployeeFullName,
    DrugAlcoholTestReason Reason,
    DrugTestType TestType,
    DateTime TestDateUtc,
    decimal BreathAlcoholLevel,
    string SubstancesDetectedSummary,
    DrugTestResultStatus ResultStatus,
    string CertifiedLaboratoryName,
    string ChainOfCustodyFolio,
    string MedicalReviewOfficerName,
    SubstanceActionTaken AdministrativeAction,
    bool IsClearinghouseReported
);

public record OccupationalDisabilityRecordDto(
    int Id,
    int CompanyId,
    string ImssFolio,
    int EmployeeId,
    string EmployeeFullName,
    DisabilityType DisabilityType,
    DateTime StartDate,
    DateTime EndDate,
    int AuthorizedDays,
    string MedicalDiagnosisCie10,
    string TreatingDoctorName,
    string ImssClinicNumber,
    DisabilityStatus Status,
    string? AuthorizedByHrUser,
    DateTime? AuthorizedAtUtc,
    bool HasAccidentInvestigationReport,
    decimal SubsidyPercentage,
    string? ClinicalEvidenceUrl
);

public record CreateOccupationalDisabilityDto(
    int CompanyId,
    string ImssFolio,
    int EmployeeId,
    string EmployeeFullName,
    DisabilityType DisabilityType,
    DateTime StartDate,
    DateTime EndDate,
    int AuthorizedDays,
    string MedicalDiagnosisCie10,
    string TreatingDoctorName,
    string ImssClinicNumber,
    bool HasAccidentInvestigationReport,
    decimal SubsidyPercentage,
    string? ClinicalEvidenceUrl
);

public record AuthorizeDisabilityDto(
    string AuthorizedByHrUser,
    bool Approve,
    string? RejectionNotes
);

public record DriverFatigueAssessmentNOM087Dto(
    int Id,
    int CompanyId,
    string AssessmentFolio,
    int EmployeeId,
    string EmployeeFullName,
    DateTime AssessmentDateUtc,
    string VehicleEconomicNumber,
    decimal ConsecutiveRestHours,
    decimal AccumulatedDrivingHoursLast24,
    decimal BreathAlcoholReading,
    int SystolicBp,
    int DiastolicBp,
    int FatigueScore,
    Nom087FatigueStatus Nom087ComplianceStatus,
    string InspectorOrDoctorName,
    bool DispatchGateCleared
);

public record CreateFatigueAssessmentDto(
    int CompanyId,
    int EmployeeId,
    string EmployeeFullName,
    string VehicleEconomicNumber,
    decimal ConsecutiveRestHours,
    decimal AccumulatedDrivingHoursLast24,
    decimal BreathAlcoholReading,
    int SystolicBp,
    int DiastolicBp,
    int FatigueScore,
    string InspectorOrDoctorName
);

public record OccupationalConsultationPrescriptionDto(
    int Id,
    int CompanyId,
    string PrescriptionFolio,
    int EmployeeId,
    string EmployeeFullName,
    DateTime ConsultationDateUtc,
    string ChiefComplaint,
    string DiagnosisCie10,
    string PrescribedMedications,
    bool IsSedativeDrowsinessRisk,
    int RestDaysGiven,
    string TreatingDoctorName,
    string DoctorLicenseNumber
);

public record CreateConsultationPrescriptionDto(
    int CompanyId,
    int EmployeeId,
    string EmployeeFullName,
    string ChiefComplaint,
    string DiagnosisCie10,
    string PrescribedMedications,
    bool IsSedativeDrowsinessRisk,
    int RestDaysGiven,
    string TreatingDoctorName,
    string DoctorLicenseNumber
);

public record OccupationalHealthSummaryDto(
    int TotalMedicalExams,
    int ActiveDisabilitiesCount,
    int TotalDrugAlcoholTests,
    int Nom087GatePassesCount,
    int TotalFitDrivers,
    int TotalSuspendedDrivers
);
