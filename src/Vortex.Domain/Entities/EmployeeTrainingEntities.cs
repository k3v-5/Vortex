using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public enum TrainingModality
{
    Presencial = 1,
    EnLineaVirtual = 2,
    SimuladorCabina = 3,
    PracticaPatioManiobras = 4,
    RutaAcompanadaMentor = 5,
    MixtaBimodal = 6
}

public enum TrainingCourseStatus
{
    Borrador = 1,
    Programado = 2,
    EnCurso = 3,
    Concluido = 4,
    Cancelado = 5
}

public enum EnrollmentStatus
{
    Inscrito = 1,
    Asistiendo = 2,
    Completado = 3,
    Reprobado = 4,
    BajaODesercion = 5
}

public enum CertificationResult
{
    Acreditado = 1,
    NoAcreditado = 2,
    PendienteEvaluacion = 3,
    ExentoPorEquivalencia = 4
}

public enum TrainingProgramType
{
    OperadorAprendizEscuelita = 1,
    OperadorForaneoTransfer = 2,
    MecanicoTallerDiesel = 3,
    PersonalManiobrasPatio = 4,
    SeguridadPatrimonialCtpat = 5
}

public class TrainingCourse
{
    public int Id { get; set; }

    public string CourseCode { get; set; } = string.Empty;
    public string CourseName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string StandardTopicNorm { get; set; } = string.Empty; 

    public TrainingModality Modality { get; set; } = TrainingModality.Presencial;
    public TrainingCourseStatus Status { get; set; } = TrainingCourseStatus.Programado;

    public DateTime ScheduledStartDateUtc { get; set; }
    public DateTime ScheduledEndDateUtc { get; set; }
    public int TotalSessionsCount { get; set; } = 1;
    public decimal TotalDurationHours { get; set; } = 8.0m;

    public int? InstructorId { get; set; }
    public string InstructorName { get; set; } = string.Empty;
    public string InstructorRfc { get; set; } = string.Empty;
    public string InstructorStpsRegistrationKey { get; set; } = string.Empty; 
    public string TrainingInstitutionName { get; set; } = string.Empty;

    public string VenueLocation { get; set; } = string.Empty; 
    public int MaxAttendeesCapacity { get; set; } = 25;
    public decimal TotalCost { get; set; } = 0m;
    public bool IssuesStpsDc3Certificate { get; set; } = true;
    public int CertificateValidityMonths { get; set; } = 12;

    public int CompanyId { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public virtual ICollection<TrainingModuleSession> Sessions { get; set; } = new List<TrainingModuleSession>();
    public virtual ICollection<CourseEnrollment> Enrollments { get; set; } = new List<CourseEnrollment>();
    public virtual ICollection<CourseCertification> Certifications { get; set; } = new List<CourseCertification>();
    public virtual ICollection<CourseAttachmentEvidence> Attachments { get; set; } = new List<CourseAttachmentEvidence>();
}

public class TrainingModuleSession
{
    public int Id { get; set; }

    public int TrainingCourseId { get; set; }
    public virtual TrainingCourse? TrainingCourse { get; set; }

    public int SessionOrderNumber { get; set; } = 1;
    public string TopicTitle { get; set; } = string.Empty;
    public DateTime SessionDateUtc { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public decimal DurationHours { get; set; } = 4.0m;
    public string SessionInstructorName { get; set; } = string.Empty;
    public string VenueRoom { get; set; } = string.Empty;

    public int CompanyId { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CourseEnrollment
{
    public int Id { get; set; }

    public int TrainingCourseId { get; set; }
    public virtual TrainingCourse? TrainingCourse { get; set; }

    public int EmployeeId { get; set; }
    public string EmployeeNumber { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string JobPosition { get; set; } = string.Empty;

    public DateTime EnrollmentDateUtc { get; set; } = DateTime.UtcNow;
    public EnrollmentStatus Status { get; set; } = EnrollmentStatus.Inscrito;

    public int AttendedSessionsCount { get; set; } = 0;
    public decimal AttendancePercentage { get; set; } = 0m;
    public decimal? EvaluationScore { get; set; } 
    public bool HasPassedCourse { get; set; } = false;
    public string? EvaluationRemarks { get; set; }

    public int CompanyId { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CourseCertification
{
    public int Id { get; set; }

    public string CertificateFolio { get; set; } = string.Empty; 
    public int TrainingCourseId { get; set; }
    public virtual TrainingCourse? TrainingCourse { get; set; }

    public int EmployeeId { get; set; }
    public string EmployeeNumber { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public string EmployeeCurp { get; set; } = string.Empty;
    public string EmployeeOccupationCategory { get; set; } = string.Empty; 

    public decimal FinalGrade { get; set; } = 0m;
    public CertificationResult Result { get; set; } = CertificationResult.Acreditado;
    public DateTime IssueDateUtc { get; set; } = DateTime.UtcNow;
    public DateTime ExpiryDateUtc { get; set; }
    public bool IsExpired => DateTime.UtcNow > ExpiryDateUtc;

    public string StpsTrainerRegistrationNumber { get; set; } = string.Empty;
    public string StpsTrainerRepresentativeSignature { get; set; } = string.Empty;
    public string CompanyLegalRepresentativeSignature { get; set; } = string.Empty;
    public string JointCommissionRepresentativeSignature { get; set; } = string.Empty; 

    public string DigitalValidationQrHash { get; set; } = string.Empty;
    public bool IsCtpatEndorsed { get; set; } = false;

    public int CompanyId { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class EmployeeTrainingProfile
{
    public int Id { get; set; }

    public int EmployeeId { get; set; }
    public string EmployeeNumber { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;

    public TrainingProgramType ProgramType { get; set; } = TrainingProgramType.OperadorAprendizEscuelita;
    public DateTime TrainingStartDateUtc { get; set; }
    public DateTime? GraduationDateUtc { get; set; }
    public bool IsGraduatedAndReleasedToSoloRoute { get; set; } = false;

    public decimal ClassroomHoursCompleted { get; set; } = 0m;
    public decimal SimulatorHoursCompleted { get; set; } = 0m;
    public decimal YardManeuverHoursCompleted { get; set; } = 0m;
    public decimal SupervisedRouteHoursCompleted { get; set; } = 0m;
    public decimal TotalTrainingHoursCompleted => ClassroomHoursCompleted + SimulatorHoursCompleted + YardManeuverHoursCompleted + SupervisedRouteHoursCompleted;

    public int? MentorInstructorEmployeeId { get; set; }
    public string MentorInstructorName { get; set; } = string.Empty;

    public bool HasPassedMedicalPsychophysicalExam { get; set; } = true;
    public bool HasPassedToxicologyAntidopingExam { get; set; } = true;
    public bool HasPassedCtpatBackgroundSecurityCheck { get; set; } = true;

    public string EvaluationStatus { get; set; } = "EnFormacion"; 
    public string? PerformanceNotes { get; set; }

    public int CompanyId { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CourseAttachmentEvidence
{
    public int Id { get; set; }

    public int TrainingCourseId { get; set; }
    public virtual TrainingCourse? TrainingCourse { get; set; }

    public int? EmployeeId { get; set; }
    public string AttachmentName { get; set; } = string.Empty;
    public string DocumentType { get; set; } = "FormatoDC3"; 
    public string FileExtension { get; set; } = ".pdf";
    public string ContentType { get; set; } = "application/pdf";
    public string StoragePathOrBlobToken { get; set; } = string.Empty;
    public long FileSizeBytes { get; set; } = 0;
    public string? Remarks { get; set; }

    public int CompanyId { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
