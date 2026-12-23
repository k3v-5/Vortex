using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public enum PsychophysicalAptitudeStatus
{
    Apto = 1,
    AptoConRestricciones = 2,
    NoAptoTemporal = 3,
    NoAptoDefinitivo = 4,
    EnEvaluacion = 5
}

public enum ToxicologyTestResult
{
    Negativo = 1,
    Positivo = 2,
    MuestraInvalida = 3,
    NoAplica = 4
}

public enum TrainingCourseModality
{
    Presencial = 1,
    EnLinea = 2,
    Mixta = 3,
    SimuladorManejo = 4,
    EnPista = 5
}

public enum TrainingEnrollmentStatus
{
    Inscrito = 1,
    EnProgreso = 2,
    Aprobado = 3,
    NoAprobado = 4,
    Cancelado = 5
}

public enum StaffingRequisitionStatus
{
    Solicitada = 1,
    Aprobada = 2,
    EnReclutamiento = 3,
    Cubierta = 4,
    Cancelada = 5
}

public class WorkerClinicalHistory : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int WorkerId { get; set; }
    public string WorkerEmployeeNumber { get; set; } = string.Empty;
    public string WorkerFullName { get; set; } = string.Empty;
    public string WorkerJobRole { get; set; } = string.Empty;

    public DateTime EvaluationDate { get; set; } = DateTime.UtcNow;
    public int WorkerAge { get; set; }
    public string Gender { get; set; } = "M";
    public string BloodType { get; set; } = "O+";
    public string ResponsibleDoctor { get; set; } = string.Empty;
    public string MedicalLicenseNumber { get; set; } = string.Empty;

    public decimal SystolicPressure { get; set; } 
    public decimal DiastolicPressure { get; set; } 
    public decimal HeartRateBpm { get; set; } 
    public decimal GlucoseMgDl { get; set; } 
    public decimal WeightKg { get; set; }
    public decimal HeightCm { get; set; }
    public decimal BodyMassIndex { get; set; }
    public decimal VisualAcuityLeftEye { get; set; } 
    public decimal VisualAcuityRightEye { get; set; }

    public PsychophysicalAptitudeStatus AptitudeStatus { get; set; } = PsychophysicalAptitudeStatus.Apto;
    public ToxicologyTestResult ToxicologyResult { get; set; } = ToxicologyTestResult.Negativo;
    public string ToxicologySubstancesTested { get; set; } = "THC,COC,AMP,MET,OPI";
    public bool RequiresCorrectiveLenses { get; set; }
    public DateTime? NextEvaluationDueDate { get; set; }

    public string ClinicalDiagnosis { get; set; } = string.Empty;
    public string MedicalObservations { get; set; } = string.Empty;
    public string Status { get; set; } = "ACTIVO";

    public ICollection<WorkerClinicalReviewDetail> ReviewDetails { get; set; } = new List<WorkerClinicalReviewDetail>();
    public ICollection<WorkerMedicalPrescription> Prescriptions { get; set; } = new List<WorkerMedicalPrescription>();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class WorkerClinicalReviewDetail : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int ClinicalHistoryId { get; set; }
    public WorkerClinicalHistory? ClinicalHistory { get; set; }

    public int CategoryTypeId { get; set; }
    public string CategoryTypeName { get; set; } = string.Empty;
    public int SubCategoryTypeId { get; set; }
    public string SubCategoryTypeName { get; set; } = string.Empty;

    public bool IsReviewed { get; set; } = true;
    public bool HasFindings { get; set; }
    public string FindingsObservation { get; set; } = string.Empty;
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class WorkerMedicalPrescription : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int ClinicalHistoryId { get; set; }
    public WorkerClinicalHistory? ClinicalHistory { get; set; }

    public string PrescriptionFolio { get; set; } = string.Empty;
    public DateTime IssuedDate { get; set; } = DateTime.UtcNow;
    public string MedicationName { get; set; } = string.Empty;
    public string DosageAndFrequency { get; set; } = string.Empty;
    public int TreatmentDurationDays { get; set; } = 3;
    public string Instructions { get; set; } = string.Empty;
    public bool ContraindicatedForDriving { get; set; }
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class WorkerTrainingCourse : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string CourseCode { get; set; } = string.Empty;
    public string CourseName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string InstructorName { get; set; } = string.Empty;
    public TrainingCourseModality Modality { get; set; } = TrainingCourseModality.Presencial;
    public int DurationHours { get; set; } = 8;
    public decimal MinimumPassingGrade { get; set; } = 80m;
    public string TargetDepartment { get; set; } = "Operaciones / Taller";
    public DateTime ScheduledStartDate { get; set; }
    public DateTime ScheduledEndDate { get; set; }
    public string TrainingVenueLocation { get; set; } = "Aula de Capacitación Central";
    public string StpsFormDc3Required { get; set; } = "SI";
    public string Status { get; set; } = "PROGRAMADO"; 

    public ICollection<WorkerTrainingEnrollment> Enrollments { get; set; } = new List<WorkerTrainingEnrollment>();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class WorkerTrainingEnrollment : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CourseId { get; set; }
    public WorkerTrainingCourse? Course { get; set; }

    public int WorkerId { get; set; }
    public string WorkerEmployeeNumber { get; set; } = string.Empty;
    public string WorkerFullName { get; set; } = string.Empty;
    public string WorkerJobRole { get; set; } = string.Empty;

    public TrainingEnrollmentStatus EnrollmentStatus { get; set; } = TrainingEnrollmentStatus.Inscrito;
    public decimal FinalGrade { get; set; }
    public decimal AttendancePercentage { get; set; }
    public string? CertificateFolioDc3 { get; set; }
    public DateTime? CertificationDate { get; set; }
    public string InstructorComments { get; set; } = string.Empty;
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class WorkerStaffingRequisition : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string RequisitionFolio { get; set; } = string.Empty;
    public string JobPositionTitle { get; set; } = string.Empty;
    public string RequestingDepartment { get; set; } = string.Empty;
    public int VacanciesCount { get; set; } = 1;
    public string JustificationReason { get; set; } = "Incremento de flota / Nuevas rutas";
    public decimal ProposedSalaryRangeMin { get; set; }
    public decimal ProposedSalaryRangeMax { get; set; }
    public StaffingRequisitionStatus RequisitionStatus { get; set; } = StaffingRequisitionStatus.Solicitada;
    public string ApprovedByUserName { get; set; } = string.Empty;
    public DateTime? ApprovedAtUtc { get; set; }
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class WorkerStaffingAssignment : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int WorkerId { get; set; }
    public string WorkerEmployeeNumber { get; set; } = string.Empty;
    public string WorkerFullName { get; set; } = string.Empty;
    public string AssignmentAreaType { get; set; } = "Almacen"; 
    public string AssignmentSpecificLocation { get; set; } = "CEDIS Central";
    public DateTime EffectiveStartDate { get; set; } = DateTime.UtcNow;
    public DateTime? EffectiveEndDate { get; set; }
    public string SupervisorWorkerName { get; set; } = string.Empty;
    public string Remarks { get; set; } = string.Empty;
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class WorkerIncidentAgreement : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string AgreementFolio { get; set; } = string.Empty;
    public int WorkerId { get; set; }
    public string WorkerEmployeeNumber { get; set; } = string.Empty;
    public string WorkerFullName { get; set; } = string.Empty;
    public DateTime IncidentDate { get; set; }
    public DateTime AgreementDate { get; set; } = DateTime.UtcNow;
    public string IncidentCategory { get; set; } = "Retardo / Falta Injustificada";
    public string DescriptionOfFacts { get; set; } = string.Empty;
    public string SettlementTerms { get; set; } = string.Empty;
    public string HumanResourcesRepresentative { get; set; } = string.Empty;
    public string UnionRepresentative { get; set; } = string.Empty;
    public string Status { get; set; } = "FIRMADO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class HealthAndQualityLookupItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string CategoryGroup { get; set; } = string.Empty; 
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int? ParentId { get; set; }
    public bool IsRevisionCheck { get; set; }
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
