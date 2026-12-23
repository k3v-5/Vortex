using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data;

public partial class DataSeederService
{
    private async Task SeedDemoPart51Async(CancellationToken cancellationToken)
    {

        var f54Course1 = new TrainingCourse
        {
            CompanyId = 1,
            CourseCode = "CUR-MAN-01",
            CourseName = "Manejo Defensivo y Prevención de Accidentes en Carretera Federal",
            Description = "Técnicas avanzadas de frenado, distancia de seguimiento y control de fatiga Horas de Servicio-SCT.",
            StandardTopicNorm = "Horas de Servicio-SCT-2017",
            Modality = TrainingModality.Presencial,
            Status = TrainingCourseStatus.Programado,
            ScheduledStartDateUtc = DateTime.UtcNow.AddDays(5),
            ScheduledEndDateUtc = DateTime.UtcNow.AddDays(7),
            TotalSessionsCount = 2,
            TotalDurationHours = 16.0m,
            InstructorName = "Ing. Roberto Cantú Morales",
            InstructorRfc = "CAMR780415MN8",
            InstructorStpsRegistrationKey = "STPS-REG-2024-0891",
            TrainingInstitutionName = "Instituto de Capacitación del Autotransporte del Norte",
            VenueLocation = "Aula de Capacitación Patio Monterrey",
            MaxAttendeesCapacity = 25,
            TotalCost = 35000.00m,
            IssuesStpsDc3Certificate = true,
            CertificateValidityMonths = 24
        };

        var f54Course2 = new TrainingCourse
        {
            CompanyId = 2,
            CourseCode = "CUR-VTXSEC-01",
            CourseName = "Seguridad de la Cadena de Suministro Seguridad & OEA: Inspección de 17 Puntos",
            Description = "Protocolos de prevención de contaminación de carga, sellos ISO 17712 y botón de pánico.",
            StandardTopicNorm = "Seguridad / OEA Seguridad Patrimonial",
            Modality = TrainingModality.MixtaBimodal,
            Status = TrainingCourseStatus.EnCurso,
            ScheduledStartDateUtc = DateTime.UtcNow.AddDays(-2),
            ScheduledEndDateUtc = DateTime.UtcNow.AddDays(3),
            TotalSessionsCount = 3,
            TotalDurationHours = 24.0m,
            InstructorName = "Lic. Valente Villarreal Cárdenas",
            InstructorRfc = "VICV820912TC2",
            InstructorStpsRegistrationKey = "STPS-VTXSEC-2025-0144",
            TrainingInstitutionName = "Consultores en Seguridad Patrimonial Fronteriza S.C.",
            VenueLocation = "Terminal Fronteriza Nuevo Laredo",
            MaxAttendeesCapacity = 20,
            TotalCost = 48000.00m,
            IssuesStpsDc3Certificate = true,
            CertificateValidityMonths = 12
        };

        _context.TrainingCourses.AddRange(f54Course1, f54Course2);

        var f54Enrollment1 = new CourseEnrollment
        {
            CompanyId = 1,
            TrainingCourse = f54Course1,
            EmployeeId = 101,
            EmployeeNumber = "EMP-0101",
            EmployeeName = "Juan Carlos Rodríguez Soto",
            Department = "Operaciones",
            JobPosition = "Operador Quinta Rueda Foráneo",
            EnrollmentDateUtc = DateTime.UtcNow.AddDays(-1),
            Status = EnrollmentStatus.Inscrito,
            AttendedSessionsCount = 0,
            AttendancePercentage = 0m,
            EvaluationScore = 0m,
            HasPassedCourse = false
        };

        var f54Enrollment2 = new CourseEnrollment
        {
            CompanyId = 2,
            TrainingCourse = f54Course2,
            EmployeeId = 201,
            EmployeeNumber = "EMP-0201",
            EmployeeName = "Miguel Ángel Cavazos Silva",
            Department = "Tráfico Internacional",
            JobPosition = "Operador de Transfer Fronterizo B1",
            EnrollmentDateUtc = DateTime.UtcNow.AddDays(-3),
            Status = EnrollmentStatus.Asistiendo,
            AttendedSessionsCount = 1,
            AttendancePercentage = 100m,
            EvaluationScore = 95m,
            HasPassedCourse = true
        };

        _context.CourseEnrollments.AddRange(f54Enrollment1, f54Enrollment2);

        var f54Cert1 = new CourseCertification
        {
            CompanyId = 2,
            CertificateFolio = "DC3-2026-000001",
            TrainingCourse = f54Course2,
            EmployeeId = 201,
            EmployeeNumber = "EMP-0201",
            EmployeeName = "Miguel Ángel Cavazos Silva",
            EmployeeCurp = "CASM850412HNLVLG01",
            EmployeeOccupationCategory = "Conductor de camión de carga pesada",
            FinalGrade = 95.0m,
            Result = CertificationResult.Acreditado,
            IssueDateUtc = DateTime.UtcNow.AddDays(-10),
            ExpiryDateUtc = DateTime.UtcNow.AddMonths(12).AddDays(-10),
            StpsTrainerRegistrationNumber = "STPS-VTXSEC-2025-0144",
            StpsTrainerRepresentativeSignature = "Lic. Valente Villarreal Cárdenas",
            CompanyLegalRepresentativeSignature = "Ing. Javier Morales Treviño",
            JointCommissionRepresentativeSignature = "C. Pedro Escamilla Garza",
            DigitalValidationQrHash = "E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855",
            IsCtpatEndorsed = true
        };

        _context.CourseCertifications.Add(f54Cert1);


        var f54Profile1 = new EmployeeTrainingProfile
        {
            CompanyId = 1,
            EmployeeId = 101,
            EmployeeNumber = "EMP-0101",
            EmployeeName = "Juan Carlos Rodríguez Soto",
            Department = "Operaciones",
            ProgramType = TrainingProgramType.OperadorAprendizEscuelita,
            TrainingStartDateUtc = DateTime.UtcNow.AddMonths(-2),
            ClassroomHoursCompleted = 20m,
            SimulatorHoursCompleted = 15m,
            YardManeuverHoursCompleted = 25m,
            SupervisedRouteHoursCompleted = 10m,
            MentorInstructorEmployeeId = 50,
            MentorInstructorName = "Cap. Jesús Saldaña",
            HasPassedMedicalPsychophysicalExam = true,
            HasPassedToxicologyAntidopingExam = true,
            HasPassedCtpatBackgroundSecurityCheck = true,
            EvaluationStatus = "EnFormacion",
            PerformanceNotes = "Avance favorable en maniobras de reversa y acoplamiento en patio."
        };

        var f54Profile2 = new EmployeeTrainingProfile
        {
            CompanyId = 2,
            EmployeeId = 202,
            EmployeeNumber = "EMP-0202",
            EmployeeName = "Guillermo Lozano Benavides",
            Department = "Operaciones",
            ProgramType = TrainingProgramType.OperadorAprendizEscuelita,
            TrainingStartDateUtc = DateTime.UtcNow.AddMonths(-4),
            ClassroomHoursCompleted = 40m,
            SimulatorHoursCompleted = 45m,
            YardManeuverHoursCompleted = 40m,
            SupervisedRouteHoursCompleted = 40m,
            IsGraduatedAndReleasedToSoloRoute = true,
            GraduationDateUtc = DateTime.UtcNow.AddDays(-5),
            MentorInstructorEmployeeId = 60,
            MentorInstructorName = "Master Driver Mario Estrada",
            HasPassedMedicalPsychophysicalExam = true,
            HasPassedToxicologyAntidopingExam = true,
            HasPassedCtpatBackgroundSecurityCheck = true,
            EvaluationStatus = "GraduadoAprobadoParaRuta",
            PerformanceNotes = "Aprobó 165 horas de programa riguroso Seguridad y evaluación en cabina."
        };

        _context.EmployeeTrainingProfiles.AddRange(f54Profile1, f54Profile2);
    }
}
