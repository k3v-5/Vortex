using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public enum MedicalExamType
{
    PreEmployment,
    AnnualPeriodicSct,
    PreTripFitnessGate,
    PostAccidentReturn,
    SpecialExit
}

public enum MedicalFitnessStatus
{
    FitForDuty,
    UnfitForDuty,
    ConditionallyFitWithGlasses,
    TemporarilySuspended
}

public enum DrugAlcoholTestReason
{
    RandomPeriodic,
    PreEmployment,
    PostAccidentMandatory,
    ReasonableSuspicion,
    ReturnToDuty
}

public enum DrugTestType
{
    BreathalyzerAlcohol,
    DrugUrinePanel5Sct,
    DrugUrinePanel10Dot,
    HairFollicle
}

public enum DrugTestResultStatus
{
    NegativeClean,
    PositiveConfirmed,
    DilutedAdulterated,
    RefusalToTest
}

public enum SubstanceActionTaken
{
    ClearedForDispatch,
    SuspendedPendingConfirmation,
    PermanentDisqualification,
    RehabilitationReferral
}

public enum DisabilityType
{
    WorkAccidentST7,
    CommuteAccident,
    OccupationalDiseaseST9,
    GeneralIllness,
    MaternityLeave
}

public enum DisabilityStatus
{
    PendingApproval,
    AuthorizedByHR,
    Rejected,
    ClosedReturnToWork
}

public enum Nom087FatigueStatus
{
    FitToDriveClear,
    CautionRestRecommended,
    UnfitFatigueViolation
}

public class DriverMedicalExam : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string ExamFolio { get; set; } = string.Empty;
    public int EmployeeId { get; set; }
    public string EmployeeFullName { get; set; } = string.Empty;
    public string EmployeeRfc { get; set; } = string.Empty;
    public string EmployeeCurp { get; set; } = string.Empty;
    public int Age { get; set; }
    public string Gender { get; set; } = string.Empty;
    public MedicalExamType ExamType { get; set; } = MedicalExamType.AnnualPeriodicSct;
    public DateTime ExamDateUtc { get; set; }
    public DateTime ExpirationDateUtc { get; set; }
    public int SystolicBloodPressure { get; set; }
    public int DiastolicBloodPressure { get; set; }
    public int HeartRateBpm { get; set; }
    public decimal? FastingGlucoseMgDl { get; set; }
    public decimal WeightKg { get; set; }
    public decimal HeightCm { get; set; }
    public decimal BodyMassIndex { get; set; }
    public string VisualAcuityRightEye { get; set; } = "20/20";
    public string VisualAcuityLeftEye { get; set; } = "20/20";
    public bool CorrectiveLensesRequired { get; set; }
    public int? EpworthSleepinessScore { get; set; }
    public MedicalFitnessStatus MedicalFitnessResult { get; set; } = MedicalFitnessStatus.FitForDuty;
    public string ExaminingPhysicianName { get; set; } = string.Empty;
    public string PhysicianProfessionalLicense { get; set; } = string.Empty;
    public string ClinicalObservations { get; set; } = string.Empty;
    public string? DigitalSignatureHash { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public virtual ICollection<MedicalExamCriterionDetail> EvaluationCriteria { get; set; } = new List<MedicalExamCriterionDetail>();
}

public class MedicalExamCriterionDetail : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int DriverMedicalExamId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string CriterionName { get; set; } = string.Empty;
    public bool IsNormal { get; set; } = true;
    public string FindingNotes { get; set; } = string.Empty;
    public bool RequiresFollowUp { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public virtual DriverMedicalExam? DriverMedicalExam { get; set; }
}

public class DrugAlcoholTestRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string TestFolio { get; set; } = string.Empty;
    public int EmployeeId { get; set; }
    public string EmployeeFullName { get; set; } = string.Empty;
    public DrugAlcoholTestReason Reason { get; set; } = DrugAlcoholTestReason.RandomPeriodic;
    public DrugTestType TestType { get; set; } = DrugTestType.DrugUrinePanel5Sct;
    public DateTime TestDateUtc { get; set; }
    public decimal BreathAlcoholLevel { get; set; }
    public bool IsAlcoholNegative { get; set; } = true;
    public string SubstancesDetectedSummary { get; set; } = "Negativo";
    public DrugTestResultStatus ResultStatus { get; set; } = DrugTestResultStatus.NegativeClean;
    public string CertifiedLaboratoryName { get; set; } = string.Empty;
    public string ChainOfCustodyFolio { get; set; } = string.Empty;
    public string MedicalReviewOfficerName { get; set; } = string.Empty;
    public SubstanceActionTaken AdministrativeAction { get; set; } = SubstanceActionTaken.ClearedForDispatch;
    public bool IsClearinghouseReported { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class OccupationalDisabilityRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string ImssFolio { get; set; } = string.Empty;
    public int EmployeeId { get; set; }
    public string EmployeeFullName { get; set; } = string.Empty;
    public DisabilityType DisabilityType { get; set; } = DisabilityType.GeneralIllness;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int AuthorizedDays { get; set; }
    public string MedicalDiagnosisCie10 { get; set; } = string.Empty;
    public string TreatingDoctorName { get; set; } = string.Empty;
    public string ImssClinicNumber { get; set; } = string.Empty;
    public DisabilityStatus Status { get; set; } = DisabilityStatus.PendingApproval;
    public string? AuthorizedByHrUser { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }
    public bool HasAccidentInvestigationReport { get; set; }
    public decimal SubsidyPercentage { get; set; } = 60.00m;
    public string? ClinicalEvidenceUrl { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class DriverFatigueAssessmentNOM087 : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string AssessmentFolio { get; set; } = string.Empty;
    public int EmployeeId { get; set; }
    public string EmployeeFullName { get; set; } = string.Empty;
    public DateTime AssessmentDateUtc { get; set; }
    public string VehicleEconomicNumber { get; set; } = string.Empty;
    public decimal ConsecutiveRestHours { get; set; }
    public decimal AccumulatedDrivingHoursLast24 { get; set; }
    public decimal BreathAlcoholReading { get; set; }
    public int SystolicBp { get; set; }
    public int DiastolicBp { get; set; }
    public int FatigueScore { get; set; }
    public Nom087FatigueStatus Nom087ComplianceStatus { get; set; } = Nom087FatigueStatus.FitToDriveClear;
    public string InspectorOrDoctorName { get; set; } = string.Empty;
    public bool DispatchGateCleared { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class OccupationalConsultationPrescription : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string PrescriptionFolio { get; set; } = string.Empty;
    public int EmployeeId { get; set; }
    public string EmployeeFullName { get; set; } = string.Empty;
    public DateTime ConsultationDateUtc { get; set; }
    public string ChiefComplaint { get; set; } = string.Empty;
    public string DiagnosisCie10 { get; set; } = string.Empty;
    public string PrescribedMedications { get; set; } = string.Empty;
    public bool IsSedativeDrowsinessRisk { get; set; }
    public int RestDaysGiven { get; set; }
    public string TreatingDoctorName { get; set; } = string.Empty;
    public string DoctorLicenseNumber { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
