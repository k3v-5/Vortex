using System;
using Vortex.Application.Dtos;
using FluentValidation;

namespace Vortex.Application.Validators;

public class CreateTrainingCourseRequestValidator : AbstractValidator<CreateTrainingCourseRequest>
{
    public CreateTrainingCourseRequestValidator()
    {
        RuleFor(x => x.CourseCode)
            .NotEmpty().WithMessage("El código del curso es obligatorio.")
            .MaximumLength(30).WithMessage("El código no debe superar 30 caracteres.");

        RuleFor(x => x.CourseName)
            .NotEmpty().WithMessage("El nombre del curso es obligatorio.")
            .MaximumLength(200).WithMessage("El nombre no debe superar 200 caracteres.");

        RuleFor(x => x.StandardTopicNorm)
            .NotEmpty().WithMessage("La norma o temática oficial es obligatoria.");

        RuleFor(x => x.TotalDurationHours)
            .GreaterThan(0).WithMessage("La duración total en horas debe ser mayor a cero.");

        RuleFor(x => x.ScheduledEndDateUtc)
            .GreaterThanOrEqualTo(x => x.ScheduledStartDateUtc)
            .WithMessage("La fecha de fin debe ser posterior o igual a la fecha de inicio.");

        RuleFor(x => x.MaxAttendeesCapacity)
            .GreaterThan(0).WithMessage("El cupo máximo debe ser de al menos 1 participante.");

        RuleFor(x => x.TotalCost)
            .GreaterThanOrEqualTo(0).WithMessage("El costo no puede ser negativo.");

        RuleFor(x => x.CompanyId)
            .GreaterThan(0).WithMessage("El identificador de empresa debe ser válido.");
    }
}

public class CreateTrainingModuleSessionRequestValidator : AbstractValidator<CreateTrainingModuleSessionRequest>
{
    public CreateTrainingModuleSessionRequestValidator()
    {
        RuleFor(x => x.TrainingCourseId)
            .GreaterThan(0).WithMessage("El ID del curso es obligatorio.");

        RuleFor(x => x.TopicTitle)
            .NotEmpty().WithMessage("El título del módulo o sesión es obligatorio.")
            .MaximumLength(250).WithMessage("El título no debe superar 250 caracteres.");

        RuleFor(x => x.DurationHours)
            .GreaterThan(0).WithMessage("La duración de la sesión debe ser mayor a cero.");

        RuleFor(x => x.CompanyId)
            .GreaterThan(0).WithMessage("El identificador de empresa debe ser válido.");
    }
}

public class CreateCourseEnrollmentRequestValidator : AbstractValidator<CreateCourseEnrollmentRequest>
{
    public CreateCourseEnrollmentRequestValidator()
    {
        RuleFor(x => x.TrainingCourseId)
            .GreaterThan(0).WithMessage("El ID del curso es obligatorio.");

        RuleFor(x => x.EmployeeId)
            .GreaterThan(0).WithMessage("El ID del colaborador es obligatorio.");

        RuleFor(x => x.EmployeeNumber)
            .NotEmpty().WithMessage("El número de nómina es obligatorio.");

        RuleFor(x => x.EmployeeName)
            .NotEmpty().WithMessage("El nombre del colaborador es obligatorio.");

        RuleFor(x => x.CompanyId)
            .GreaterThan(0).WithMessage("El identificador de empresa debe ser válido.");
    }
}

public class RecordCourseAttendanceAndScoreRequestValidator : AbstractValidator<RecordCourseAttendanceAndScoreRequest>
{
    public RecordCourseAttendanceAndScoreRequestValidator()
    {
        RuleFor(x => x.EnrollmentId)
            .GreaterThan(0).WithMessage("El ID de inscripción es obligatorio.");

        RuleFor(x => x.AttendedSessionsCount)
            .GreaterThanOrEqualTo(0).WithMessage("El conteo de sesiones asistidas no puede ser negativo.");

        RuleFor(x => x.AttendancePercentage)
            .InclusiveBetween(0m, 100m).WithMessage("El porcentaje de asistencia debe estar entre 0% y 100%.");

        RuleFor(x => x.EvaluationScore)
            .InclusiveBetween(0m, 100m).WithMessage("La calificación debe estar entre 0 y 100.");
    }
}

public class IssueDc3CertificateRequestValidator : AbstractValidator<IssueDc3CertificateRequest>
{
    public IssueDc3CertificateRequestValidator()
    {
        RuleFor(x => x.TrainingCourseId)
            .GreaterThan(0).WithMessage("El ID del curso es obligatorio.");

        RuleFor(x => x.EmployeeId)
            .GreaterThan(0).WithMessage("El ID del colaborador es obligatorio.");

        RuleFor(x => x.EmployeeCurp)
            .NotEmpty().WithMessage("La CURP del trabajador es obligatoria para el formato DC-3.")
            .Length(18).WithMessage("La CURP debe tener exactamente 18 caracteres.");

        RuleFor(x => x.FinalGrade)
            .InclusiveBetween(0m, 100m).WithMessage("La calificación final debe estar entre 0 y 100.");

        RuleFor(x => x.CompanyId)
            .GreaterThan(0).WithMessage("El identificador de empresa debe ser válido.");
    }
}

public class SaveEmployeeTrainingProfileRequestValidator : AbstractValidator<SaveEmployeeTrainingProfileRequest>
{
    public SaveEmployeeTrainingProfileRequestValidator()
    {
        RuleFor(x => x.EmployeeId)
            .GreaterThan(0).WithMessage("El ID del colaborador es obligatorio.");

        RuleFor(x => x.EmployeeNumber)
            .NotEmpty().WithMessage("El número de nómina es obligatorio.");

        RuleFor(x => x.EmployeeName)
            .NotEmpty().WithMessage("El nombre del colaborador es obligatorio.");

        RuleFor(x => x.ClassroomHoursCompleted)
            .GreaterThanOrEqualTo(0).WithMessage("Las horas de aula no pueden ser negativas.");

        RuleFor(x => x.SimulatorHoursCompleted)
            .GreaterThanOrEqualTo(0).WithMessage("Las horas de simulador no pueden ser negativas.");

        RuleFor(x => x.YardManeuverHoursCompleted)
            .GreaterThanOrEqualTo(0).WithMessage("Las horas de patio no pueden ser negativas.");

        RuleFor(x => x.SupervisedRouteHoursCompleted)
            .GreaterThanOrEqualTo(0).WithMessage("Las horas de ruta supervisada no pueden ser negativas.");

        RuleFor(x => x.CompanyId)
            .GreaterThan(0).WithMessage("El identificador de empresa debe ser válido.");
    }
}

public class RegisterOperatorTrainingRequestValidator : AbstractValidator<RegisterOperatorTrainingRequest>
{
    public RegisterOperatorTrainingRequestValidator()
    {
        RuleFor(x => x.CompanyId)
            .GreaterThan(0).WithMessage("El identificador de empresa debe ser válido.");

        RuleFor(x => x.TrainingCourseId)
            .GreaterThan(0).WithMessage("Debe seleccionar una Capacitación.");

        RuleFor(x => x.EmployeeId)
            .GreaterThan(0).WithMessage("Debe seleccionar un Trabajador");

        RuleFor(x => x.StartDate)
            .Must(d => d.HasValue && d.Value != default)
            .WithMessage("Debe seleccionar la Fecha de Inicio");

        RuleFor(x => x.StartDate)
            .Must(d => !d.HasValue || d.Value == default ||
                       (d.Value.Date >= DateTime.UtcNow.Date.AddYears(-1) && d.Value.Date <= DateTime.UtcNow.Date.AddYears(1)))
            .WithMessage("La Fecha es incorrecta");
    }
}
