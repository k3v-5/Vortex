using System;
using System.Linq;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using FluentAssertions;
using Xunit;

namespace Vortex.Tests.Features;

public class EmployeeTrainingCourseAndEnrollmentTests : EmployeeTrainingTestBase
{
    [Fact]
    public async Task CreateCourseAsync_ShouldCreateCourse_WhenValid()
    {
        var (service, context) = CreateService();

        var request = new CreateTrainingCourseRequest(
            CourseCode: "CUR-TEST-01",
            CourseName: "Técnicas de Manejo Defensivo y Prevención de Vuelcos",
            Description: "Capacitación en control de frenado y estabilidad de tractocamión full",
            StandardTopicNorm: "Horas de Servicio-SCT-2017",
            Modality: TrainingModality.Presencial,
            ScheduledStartDateUtc: DateTime.UtcNow.AddDays(2),
            ScheduledEndDateUtc: DateTime.UtcNow.AddDays(4),
            TotalSessionsCount: 2,
            TotalDurationHours: 16.0m,
            InstructorId: 10,
            InstructorName: "Ing. Manuel Hinojosa",
            InstructorRfc: "HINM750101AB1",
            InstructorStpsRegistrationKey: "STPS-REG-2026-999",
            TrainingInstitutionName: "Centro de Capacitación del Transporte",
            VenueLocation: "Aula Patio Monterrey",
            MaxAttendeesCapacity: 20,
            TotalCost: 25000.00m,
            IssuesStpsDc3Certificate: true,
            CertificateValidityMonths: 24,
            CompanyId: 1
        );

        var result = await service.CreateCourseAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.CourseCode.Should().Be("CUR-TEST-01");
        result.Value.IssuesStpsDc3Certificate.Should().BeTrue();

        var entity = await context.TrainingCourses.FirstOrDefaultAsync(c => c.CourseCode == "CUR-TEST-01");
        entity.Should().NotBeNull();
        entity!.TotalDurationHours.Should().Be(16.0m);
    }

    [Fact]
    public async Task CreateCourseAsync_ShouldFail_WhenCodeAlreadyExistsInSameCompany()
    {
        var (service, _) = CreateService();

        var request = new CreateTrainingCourseRequest(
            CourseCode: "CUR-DUP-01",
            CourseName: "Curso Duplicado",
            Description: "Descripción",
            StandardTopicNorm: "NOM-017",
            Modality: TrainingModality.Presencial,
            ScheduledStartDateUtc: DateTime.UtcNow,
            ScheduledEndDateUtc: DateTime.UtcNow.AddDays(1),
            TotalSessionsCount: 1,
            TotalDurationHours: 8.0m,
            InstructorId: null,
            InstructorName: "Instructor",
            InstructorRfc: "XAXX010101000",
            InstructorStpsRegistrationKey: "STPS-001",
            TrainingInstitutionName: "Instituto",
            VenueLocation: "Aula",
            MaxAttendeesCapacity: 10,
            TotalCost: 1000m,
            IssuesStpsDc3Certificate: true,
            CertificateValidityMonths: 12,
            CompanyId: 1
        );

        var res1 = await service.CreateCourseAsync(request);
        res1.IsSuccess.Should().BeTrue();

        var res2 = await service.CreateCourseAsync(request);
        res2.IsSuccess.Should().BeFalse();
        res2.Error.Should().Contain("Ya existe un curso registrado");
    }

    [Fact]
    public async Task AddCourseSessionAsync_ShouldAddSessionToCourse()
    {
        var (service, context) = CreateService();

        var course = new TrainingCourse
        {
            CompanyId = 1,
            CourseCode = "CUR-SES-01",
            CourseName = "Curso con Sesiones",
            Description = "Detalle",
            StandardTopicNorm = "Horas de Servicio",
            InstructorName = "Instructor",
            InstructorRfc = "RFC123456789",
            InstructorStpsRegistrationKey = "STPS-01",
            TrainingInstitutionName = "Inst",
            VenueLocation = "Aula 1"
        };
        context.TrainingCourses.Add(course);
        await context.SaveChangesAsync();

        var request = new CreateTrainingModuleSessionRequest(
            TrainingCourseId: course.Id,
            SessionOrderNumber: 1,
            TopicTitle: "Módulo 1: Física del Movimiento y Distancia de Parada",
            SessionDateUtc: DateTime.UtcNow.AddDays(1),
            StartTime: TimeSpan.FromHours(9),
            EndTime: TimeSpan.FromHours(13),
            DurationHours: 4.0m,
            SessionInstructorName: "Ing. Manuel Hinojosa",
            VenueRoom: "Aula Teórica 2",
            CompanyId: 1
        );

        var result = await service.CreateCourseSessionAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.TopicTitle.Should().Contain("Física del Movimiento");
        result.Value.DurationHours.Should().Be(4.0m);
    }

    [Fact]
    public async Task EnrollEmployeeAsync_ShouldEnroll_WhenCapacityAvailable()
    {
        var (service, context) = CreateService();

        var course = new TrainingCourse
        {
            CompanyId = 1,
            CourseCode = "CUR-ENR-01",
            CourseName = "Curso Cupo 2",
            Description = "Test",
            StandardTopicNorm = "Horas de Servicio",
            InstructorName = "Instructor",
            InstructorRfc = "RFC123",
            InstructorStpsRegistrationKey = "STPS-01",
            TrainingInstitutionName = "Inst",
            VenueLocation = "Aula",
            MaxAttendeesCapacity = 2
        };
        context.TrainingCourses.Add(course);
        await context.SaveChangesAsync();

        var req1 = new CreateCourseEnrollmentRequest(
            TrainingCourseId: course.Id,
            EmployeeId: 101,
            EmployeeNumber: "EMP-0101",
            EmployeeName: "Juan Carlos Rodríguez",
            Department: "Operaciones",
            JobPosition: "Operador Foráneo",
            CompanyId: 1
        );

        var res1 = await service.EnrollEmployeeAsync(req1);
        res1.IsSuccess.Should().BeTrue();

        var resDup = await service.EnrollEmployeeAsync(req1);
        resDup.IsSuccess.Should().BeFalse();
        resDup.Error.Should().Contain("ya está inscrito");

        var req2 = req1 with { EmployeeId = 102, EmployeeNumber = "EMP-0102", EmployeeName = "Pedro Páramo" };
        var res2 = await service.EnrollEmployeeAsync(req2);
        res2.IsSuccess.Should().BeTrue();

        var req3 = req1 with { EmployeeId = 103, EmployeeNumber = "EMP-0103", EmployeeName = "Tercer Alumno" };
        var res3 = await service.EnrollEmployeeAsync(req3);
        res3.IsSuccess.Should().BeFalse();
        res3.Error.Should().Contain("alcanzó su cupo máximo");
    }
}
