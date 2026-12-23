using System;
using System.Linq;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using FluentAssertions;
using Xunit;

namespace Vortex.Tests.Features;

public class EmployeeTrainingAttendanceAndCertificationTests : EmployeeTrainingTestBase
{
    [Fact]
    public async Task RecordAttendanceAndScoreAsync_ShouldEvaluatePassingGrade_AccordingToTenantPolicy()
    {
        var (service, context) = CreateService();

        var courseE1 = new TrainingCourse
        {
            CompanyId = 1,
            CourseCode = "CUR-E1-01",
            CourseName = "Curso E1",
            Description = "Test",
            StandardTopicNorm = "Horas de Servicio",
            InstructorName = "Inst",
            InstructorRfc = "RFC",
            InstructorStpsRegistrationKey = "STPS",
            TrainingInstitutionName = "Inst",
            VenueLocation = "Aula"
        };
        var enrollmentE1 = new CourseEnrollment
        {
            CompanyId = 1,
            TrainingCourse = courseE1,
            EmployeeId = 101,
            EmployeeNumber = "EMP-0101",
            EmployeeName = "Alumno E1",
            Department = "Op",
            JobPosition = "Op"
        };
        context.TrainingCourses.Add(courseE1);
        context.CourseEnrollments.Add(enrollmentE1);

        var courseE2 = new TrainingCourse
        {
            CompanyId = 2,
            CourseCode = "CUR-E2-01",
            CourseName = "Curso E2",
            Description = "Test Seguridad",
            StandardTopicNorm = "Seguridad",
            InstructorName = "Inst",
            InstructorRfc = "RFC",
            InstructorStpsRegistrationKey = "STPS",
            TrainingInstitutionName = "Inst",
            VenueLocation = "Aula"
        };
        var enrollmentE2 = new CourseEnrollment
        {
            CompanyId = 2,
            TrainingCourse = courseE2,
            EmployeeId = 201,
            EmployeeNumber = "EMP-0201",
            EmployeeName = "Alumno E2",
            Department = "Op",
            JobPosition = "Op"
        };
        context.TrainingCourses.Add(courseE2);
        context.CourseEnrollments.Add(enrollmentE2);
        await context.SaveChangesAsync();

        var resE1 = await service.CreateAttendanceAndScoreAsync(new RecordCourseAttendanceAndScoreRequest(
            EnrollmentId: enrollmentE1.Id,
            AttendedSessionsCount: 4,
            AttendancePercentage: 85m,
            EvaluationScore: 75m,
            Remarks: "Buen desempeño"
        ), companyId: 1);

        resE1.IsSuccess.Should().BeTrue();
        resE1.Value.HasPassedCourse.Should().BeTrue();
        resE1.Value.Status.Should().Be(EnrollmentStatus.Completado);

        var resE2 = await service.CreateAttendanceAndScoreAsync(new RecordCourseAttendanceAndScoreRequest(
            EnrollmentId: enrollmentE2.Id,
            AttendedSessionsCount: 4,
            AttendancePercentage: 85m,
            EvaluationScore: 75m,
            Remarks: "No alcanza estándar Seguridad"
        ), companyId: 2);

        resE2.IsSuccess.Should().BeTrue();
        resE2.Value.HasPassedCourse.Should().BeFalse();
        resE2.Value.Status.Should().Be(EnrollmentStatus.Reprobado);
    }

    [Fact]
    public async Task IssueDc3CertificateAsync_ShouldGenerateCertificateWithQrHashAndValidity()
    {
        var (service, context) = CreateService();

        var course = new TrainingCourse
        {
            CompanyId = 2,
            CourseCode = "CUR-DC3-01",
            CourseName = "Seguridad Supply Chain Security",
            Description = "Seguridad Seguridad",
            StandardTopicNorm = "Seguridad",
            InstructorName = "Lic. Valente Villarreal",
            InstructorRfc = "VICV820912TC2",
            InstructorStpsRegistrationKey = "STPS-VTXSEC-0144",
            TrainingInstitutionName = "Consultores Fronterizos",
            VenueLocation = "Terminal Nuevo Laredo",
            CertificateValidityMonths = 12
        };
        context.TrainingCourses.Add(course);
        await context.SaveChangesAsync();

        var request = new IssueDc3CertificateRequest(
            TrainingCourseId: course.Id,
            EmployeeId: 201,
            EmployeeNumber: "EMP-0201",
            EmployeeName: "Miguel Ángel Cavazos Silva",
            EmployeeCurp: "CASM850412HNLVLG01",
            EmployeeOccupationCategory: "Conductor de Tractocamión Quinta Rueda",
            FinalGrade: 96.5m,
            StpsTrainerRegistrationNumber: "STPS-VTXSEC-0144",
            StpsTrainerRepresentativeSignature: "Lic. Valente Villarreal",
            CompanyLegalRepresentativeSignature: "Ing. Javier Morales",
            JointCommissionRepresentativeSignature: "C. Pedro Escamilla",
            IsCtpatEndorsed: true,
            CompanyId: 2
        );

        var result = await service.IssueDc3CertificateAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.CertificateFolio.Should().StartWith("DC3-");
        result.Value.DigitalValidationQrHash.Should().NotBeNullOrEmpty();
        result.Value.Result.Should().Be(CertificationResult.Acreditado);
        result.Value.IsCtpatEndorsed.Should().BeTrue();
        result.Value.ExpiryDateUtc.Should().BeAfter(result.Value.IssueDateUtc);
    }

    [Fact]
    public async Task ReleaseEmployeeToSoloRouteAsync_ShouldEnforceMultiTenantHoursAndMedicalExamCriteria()
    {
        var (service, context) = CreateService();

        var profileE1 = new EmployeeTrainingProfile
        {
            CompanyId = 1,
            EmployeeId = 101,
            EmployeeNumber = "EMP-0101",
            EmployeeName = "Juan Carlos Rodríguez",
            Department = "Operaciones",
            ProgramType = TrainingProgramType.OperadorAprendizEscuelita,
            TrainingStartDateUtc = DateTime.UtcNow.AddMonths(-2),
            ClassroomHoursCompleted = 25m,
            SimulatorHoursCompleted = 10m,
            YardManeuverHoursCompleted = 30m,
            SupervisedRouteHoursCompleted = 20m, 
            HasPassedMedicalPsychophysicalExam = true,
            HasPassedToxicologyAntidopingExam = true,
            HasPassedCtpatBackgroundSecurityCheck = true,
            EvaluationStatus = "EnFormacion"
        };
        context.EmployeeTrainingProfiles.Add(profileE1);

        var profileE2 = new EmployeeTrainingProfile
        {
            CompanyId = 2,
            EmployeeId = 201,
            EmployeeNumber = "EMP-0201",
            EmployeeName = "Aprendiz Vortex",
            Department = "Operaciones",
            ProgramType = TrainingProgramType.OperadorAprendizEscuelita,
            TrainingStartDateUtc = DateTime.UtcNow.AddMonths(-2),
            ClassroomHoursCompleted = 30m,
            SimulatorHoursCompleted = 20m, 
            YardManeuverHoursCompleted = 30m,
            SupervisedRouteHoursCompleted = 20m, 
            HasPassedMedicalPsychophysicalExam = true,
            HasPassedToxicologyAntidopingExam = true,
            HasPassedCtpatBackgroundSecurityCheck = true,
            EvaluationStatus = "EnFormacion"
        };
        context.EmployeeTrainingProfiles.Add(profileE2);
        await context.SaveChangesAsync();

        var resE1 = await service.ReleaseEmployeeToSoloRouteAsync(new ReleaseEmployeeToRouteRequest(
            EmployeeTrainingProfileId: profileE1.Id,
            AuthorizingSupervisorUserId: "SUPERVISOR_TRAFICO_MTY",
            FinalReleaseNotes: "Cumple con las 80 horas de programa y prueba de manejo aprobada."
        ), companyId: 1);

        resE1.IsSuccess.Should().BeTrue();
        resE1.Value.IsGraduatedAndReleasedToSoloRoute.Should().BeTrue();
        resE1.Value.GraduationDateUtc.Should().NotBeNull();
        resE1.Value.EvaluationStatus.Should().Be("GraduadoAprobadoParaRuta");

        var resE2 = await service.ReleaseEmployeeToSoloRouteAsync(new ReleaseEmployeeToRouteRequest(
            EmployeeTrainingProfileId: profileE2.Id,
            AuthorizingSupervisorUserId: "SUPERVISOR_VTXSEC_LDO",
            FinalReleaseNotes: "Intento de liberación prematura."
        ), companyId: 2);

        resE2.IsSuccess.Should().BeFalse();
        resE2.Error.Should().Contain("no cumple los criterios de la política de empresa");
    }

    [Fact]
    public async Task GetMetricsSummaryAsync_ShouldReturnAccurateAggregatedCounts()
    {
        var (service, context) = CreateService();

        var course = new TrainingCourse
        {
            CompanyId = 1,
            CourseCode = "CUR-MET-01",
            CourseName = "Curso Activo",
            Description = "Desc",
            StandardTopicNorm = "Horas de Servicio",
            Status = TrainingCourseStatus.Programado,
            InstructorName = "Inst",
            InstructorRfc = "RFC",
            InstructorStpsRegistrationKey = "STPS",
            TrainingInstitutionName = "Inst",
            VenueLocation = "Aula"
        };
        context.TrainingCourses.Add(course);

        var cert = new CourseCertification
        {
            CompanyId = 1,
            CertificateFolio = "DC3-2026-999999",
            TrainingCourse = course,
            EmployeeId = 101,
            EmployeeNumber = "EMP-0101",
            EmployeeName = "Empleado Certificado",
            EmployeeCurp = "CURP12345678901234",
            EmployeeOccupationCategory = "Conductor",
            FinalGrade = 90m,
            Result = CertificationResult.Acreditado,
            IssueDateUtc = DateTime.UtcNow,
            ExpiryDateUtc = DateTime.UtcNow.AddMonths(24),
            StpsTrainerRegistrationNumber = "STPS",
            StpsTrainerRepresentativeSignature = "Sig",
            CompanyLegalRepresentativeSignature = "Sig",
            JointCommissionRepresentativeSignature = "Sig",
            DigitalValidationQrHash = "HASH"
        };
        context.CourseCertifications.Add(cert);
        await context.SaveChangesAsync();

        var metricsRes = await service.GetMetricsSummaryAsync(companyId: 1);

        metricsRes.IsSuccess.Should().BeTrue();
        metricsRes.Value.TotalScheduledCourses.Should().Be(1);
        metricsRes.Value.TotalCertifiedOperatorsThisYear.Should().Be(1);
    }
}
