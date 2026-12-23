using System;
using System.Threading.Tasks;
using Xunit;
using FluentAssertions;
using Vortex.Application.Features.OccupationalHealthAndQuality.DTOs;
using Vortex.Domain.Entities;

namespace Vortex.Tests.Features;

public class OccupationalHealthTrainingAndIncidentTests : OccupationalHealthAndQualityTestBase
{
    [Fact]
    public async Task CreateTrainingCourse_ValidRequest_CreatesCourse()
    {
        var req = new CreateWorkforceTrainingCourseRequest(
            CompanyId: 1,
            CourseCode: "CURSO-MAN-01",
            CourseName: "Manejo Defensivo y Conducción Técnico-Económica",
            Description: "Capacitación obligatoria STPS para operadores de tractocamión",
            InstructorName: "Ing. Rodolfo Alanís - Agente Capacitador STPS",
            Modality: TrainingCourseModality.Presencial,
            DurationHours: 16,
            MinimumPassingGrade: 80m,
            TargetDepartment: "Operaciones",
            ScheduledStartDate: DateTime.UtcNow.AddDays(5),
            ScheduledEndDate: DateTime.UtcNow.AddDays(7),
            TrainingVenueLocation: "Auditorio Base Monterrey",
            StpsFormDc3Required: "SI"
        );

        var result = await _service.CreateTrainingCourseAsync(req);

        result.IsSuccess.Should().BeTrue();
        result.Value.CourseCode.Should().Be("CURSO-MAN-01");
        result.Value.Status.Should().Be("PROGRAMADO");

        var paged = await _service.GetTrainingCoursesPagedAsync(1, "Manejo Defensivo", 1, 10);
        paged.IsSuccess.Should().BeTrue();
        paged.Value.Items.Should().HaveCount(1);
    }

    [Fact]
    public async Task EnrollWorkerInCourse_DuplicateEnrollment_ReturnsFailure()
    {
        var reqCourse = new CreateWorkforceTrainingCourseRequest(
            CompanyId: 1,
            CourseCode: "CURSO-SEG-02",
            CourseName: "Seguridad e Higiene Industrial NOM-035",
            Description: "Curso normativo para taller y patio",
            InstructorName: "Lic. Mariana Garza",
            Modality: TrainingCourseModality.Presencial,
            DurationHours: 8,
            MinimumPassingGrade: 80m,
            TargetDepartment: "Mantenimiento",
            ScheduledStartDate: DateTime.UtcNow.AddDays(2),
            ScheduledEndDate: DateTime.UtcNow.AddDays(3),
            TrainingVenueLocation: "Sala Polivalente",
            StpsFormDc3Required: "SI"
        );

        var courseResult = await _service.CreateTrainingCourseAsync(reqCourse);
        courseResult.IsSuccess.Should().BeTrue();

        var enrollReq = new EnrollWorkerInCourseRequest(
            CourseId: courseResult.Value.Id,
            WorkerId: 201,
            WorkerEmployeeNumber: "T-0201",
            WorkerFullName: "Raúl Sánchez Fuentes",
            WorkerJobRole: "Técnico Mecánico B"
        );

        var enroll1 = await _service.EnrollWorkerInCourseAsync(enrollReq);
        enroll1.IsSuccess.Should().BeTrue();

        var enroll2 = await _service.EnrollWorkerInCourseAsync(enrollReq);
        enroll2.IsSuccess.Should().BeFalse();
        enroll2.Error.Should().Contain("ya se encuentra inscrito");
    }

    [Fact]
    public async Task GradeCourseEnrollment_Passed_GeneratesDc3Certificate()
    {
        var reqCourse = new CreateWorkforceTrainingCourseRequest(
            CompanyId: 1,
            CourseCode: "CURSO-HAZ-03",
            CourseName: "Transporte Seguro de Materiales Peligrosos NOM-002-SCT",
            Description: "Acreditación SCT / STPS",
            InstructorName: "Cap. Fernando De la Rosa",
            Modality: TrainingCourseModality.Presencial,
            DurationHours: 24,
            MinimumPassingGrade: 80m,
            TargetDepartment: "Operaciones",
            ScheduledStartDate: DateTime.UtcNow.AddDays(1),
            ScheduledEndDate: DateTime.UtcNow.AddDays(4),
            TrainingVenueLocation: "Centro de Capacitación",
            StpsFormDc3Required: "SI"
        );

        var courseResult = await _service.CreateTrainingCourseAsync(reqCourse);
        courseResult.IsSuccess.Should().BeTrue();

        var enrollReq = new EnrollWorkerInCourseRequest(
            CourseId: courseResult.Value.Id,
            WorkerId: 301,
            WorkerEmployeeNumber: "OP-0301",
            WorkerFullName: "Manuel Coronado Paz",
            WorkerJobRole: "Operador Especializado"
        );

        var enrollResult = await _service.EnrollWorkerInCourseAsync(enrollReq);
        enrollResult.IsSuccess.Should().BeTrue();

        var gradeReq = new GradeCourseEnrollmentRequest(
            EnrollmentId: enrollResult.Value.Id,
            FinalGrade: 92.5m,
            AttendancePercentage: 100m,
            InstructorComments: "Desempeño sobresaliente en simulacros de contingencia."
        );

        var gradeResult = await _service.GradeCourseEnrollmentAsync(gradeReq);

        gradeResult.IsSuccess.Should().BeTrue();
        gradeResult.Value.EnrollmentStatus.Should().Be(TrainingEnrollmentStatus.Aprobado);
        gradeResult.Value.CertificateFolioDc3.Should().StartWith("DC3-");
        gradeResult.Value.CertificationDate.Should().NotBeNull();
    }

    [Fact]
    public async Task GradeCourseEnrollment_Failed_SetsNoAprobadoWithoutDc3()
    {
        var reqCourse = new CreateWorkforceTrainingCourseRequest(
            CompanyId: 1,
            CourseCode: "CURSO-MEC-04",
            CourseName: "Diagnóstico Electrónico de Motores Cummins",
            Description: "Curso avanzado",
            InstructorName: "Ing. Arturo Bravo",
            Modality: TrainingCourseModality.Presencial,
            DurationHours: 20,
            MinimumPassingGrade: 80m,
            TargetDepartment: "Taller",
            ScheduledStartDate: DateTime.UtcNow.AddDays(1),
            ScheduledEndDate: DateTime.UtcNow.AddDays(3),
            TrainingVenueLocation: "Taller Central",
            StpsFormDc3Required: "SI"
        );

        var courseResult = await _service.CreateTrainingCourseAsync(reqCourse);

        var enrollReq = new EnrollWorkerInCourseRequest(
            CourseId: courseResult.Value.Id,
            WorkerId: 401,
            WorkerEmployeeNumber: "T-0401",
            WorkerFullName: "Esteban Morales",
            WorkerJobRole: "Ayudante de Taller"
        );

        var enrollResult = await _service.EnrollWorkerInCourseAsync(enrollReq);

        var gradeReq = new GradeCourseEnrollmentRequest(
            EnrollmentId: enrollResult.Value.Id,
            FinalGrade: 65.0m,
            AttendancePercentage: 85m,
            InstructorComments: "No alcanzó la calificación mínima aprobatoria."
        );

        var gradeResult = await _service.GradeCourseEnrollmentAsync(gradeReq);

        gradeResult.IsSuccess.Should().BeTrue();
        gradeResult.Value.EnrollmentStatus.Should().Be(TrainingEnrollmentStatus.NoAprobado);
        gradeResult.Value.CertificateFolioDc3.Should().BeNull();
    }

    [Fact]
    public async Task CreateStaffingRequisition_ValidData_CreatesRequisition()
    {
        var req = new CreateStaffingRequisitionRequest(
            CompanyId: 1,
            JobPositionTitle: "Operador Foráneo Full",
            RequestingDepartment: "Tráfico y Logística",
            VacanciesCount: 5,
            JustificationReason: "Apertura de nueva ruta Monterrey - Nuevo Laredo",
            ProposedSalaryRangeMin: 35000m,
            ProposedSalaryRangeMax: 45000m
        );

        var result = await _service.CreateStaffingRequisitionAsync(req);

        result.IsSuccess.Should().BeTrue();
        result.Value.RequisitionFolio.Should().StartWith("REQ-");
        result.Value.JobPositionTitle.Should().Be("Operador Foráneo Full");
        result.Value.RequisitionStatus.Should().Be(StaffingRequisitionStatus.Solicitada);

        var paged = await _service.GetStaffingRequisitionsPagedAsync(1, StaffingRequisitionStatus.Solicitada, 1, 10);
        paged.IsSuccess.Should().BeTrue();
        paged.Value.Items.Should().HaveCount(1);
    }

    [Fact]
    public async Task AssignWorkerToArea_ValidData_CreatesAssignment()
    {
        var req = new AssignWorkerToAreaRequest(
            CompanyId: 1,
            WorkerId: 501,
            WorkerEmployeeNumber: "ALM-0501",
            WorkerFullName: "David Martínez Cano",
            AssignmentAreaType: "Almacén de Refacciones",
            AssignmentSpecificLocation: "Nave 2 - Pasillo B",
            EffectiveStartDate: DateTime.UtcNow.Date,
            SupervisorWorkerName: "Ing. Javier Lozano",
            Remarks: "Asignación para control de conteos cíclicos de llantas y balatas"
        );

        var result = await _service.AssignWorkerToAreaAsync(req);

        result.IsSuccess.Should().BeTrue();
        result.Value.AssignmentAreaType.Should().Be("Almacén de Refacciones");
        result.Value.Status.Should().Be("ACTIVO");

        var paged = await _service.GetWorkerAssignmentsPagedAsync(1, "Almacén de Refacciones", 1, 10);
        paged.IsSuccess.Should().BeTrue();
        paged.Value.Items.Should().HaveCount(1);
    }

    [Fact]
    public async Task RegisterIncidentAgreement_ValidData_CreatesSignedAgreement()
    {
        var req = new RegisterIncidentAgreementRequest(
            CompanyId: 1,
            WorkerId: 601,
            WorkerEmployeeNumber: "OP-0601",
            WorkerFullName: "Ignacio Domínguez Rivas",
            IncidentDate: DateTime.UtcNow.AddDays(-2),
            IncidentCategory: "Daño leve en maniobra de acoplamiento",
            DescriptionOfFacts: "Contacto leve con rampa durante retroceso en andén 4 sin afectación a la carga.",
            SettlementTerms: "El colaborador acepta apercibimiento administrativo y reforzamiento en curso de maniobras en reversa.",
            HumanResourcesRepresentative: "Lic. Andrea Quiroga",
            UnionRepresentative: "C. Daniel Benítez"
        );

        var result = await _service.CreateIncidentAgreementAsync(req);

        result.IsSuccess.Should().BeTrue();
        result.Value.AgreementFolio.Should().StartWith("ACTA-");
        result.Value.Status.Should().Be("FIRMADO");
        result.Value.IncidentCategory.Should().Be("Daño leve en maniobra de acoplamiento");

        var paged = await _service.GetIncidentAgreementsPagedAsync(1, 601, 1, 10);
        paged.IsSuccess.Should().BeTrue();
        paged.Value.Items.Should().HaveCount(1);
    }

    [Fact]
    public async Task CreateAndGetLookupItems_ReturnsCategoryItems()
    {
        var item1 = await _service.CreateLookupItemAsync(
            companyId: 1,
            categoryGroup: "HistorialMedicoTipo",
            code: "EXAM-INGRESO",
            name: "Examen Médico de Ingreso",
            description: "Evaluación inicial de aptitud psicofísica previa a contratación",
            parentId: null,
            isRevisionCheck: false
        );

        var item2 = await _service.CreateLookupItemAsync(
            companyId: 1,
            categoryGroup: "HistorialMedicoSubTipo",
            code: "SUB-CARDIO",
            name: "Electrocardiograma de Esfuerzo",
            description: "Prueba cardiológica complementaria para operadores",
            parentId: item1.Value.Id,
            isRevisionCheck: true
        );

        item1.IsSuccess.Should().BeTrue();
        item2.IsSuccess.Should().BeTrue();

        var list = await _service.GetLookupItemsAsync(1, "HistorialMedicoTipo");
        list.IsSuccess.Should().BeTrue();
        list.Value.Should().Contain(x => x.Code == "EXAM-INGRESO");
    }
}
