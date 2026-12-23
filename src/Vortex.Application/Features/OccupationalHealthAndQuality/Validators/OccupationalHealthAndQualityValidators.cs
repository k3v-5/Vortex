using FluentValidation;
using Vortex.Application.Features.OccupationalHealthAndQuality.DTOs;

namespace Vortex.Application.Features.OccupationalHealthAndQuality.Validators;

public class CreateWorkerClinicalHistoryRequestValidator : AbstractValidator<CreateWorkerClinicalHistoryRequest>
{
    public CreateWorkerClinicalHistoryRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a cero.");
        RuleFor(x => x.WorkerId).GreaterThan(0).WithMessage("El identificador de trabajador es obligatorio.");
        RuleFor(x => x.WorkerEmployeeNumber).NotEmpty().MaximumLength(50).WithMessage("El número de empleado es obligatorio.");
        RuleFor(x => x.WorkerFullName).NotEmpty().MaximumLength(200).WithMessage("El nombre del colaborador es obligatorio.");
        RuleFor(x => x.ResponsibleDoctor).NotEmpty().MaximumLength(150).WithMessage("El médico examinador es obligatorio.");
        RuleFor(x => x.MedicalLicenseNumber).NotEmpty().MaximumLength(50).WithMessage("La cédula profesional del médico es obligatoria.");
        RuleFor(x => x.SystolicPressure).InclusiveBetween(60, 260).WithMessage("La presión sistólica debe estar entre 60 y 260 mmHg.");
        RuleFor(x => x.DiastolicPressure).InclusiveBetween(40, 160).WithMessage("La presión diastólica debe estar entre 40 y 160 mmHg.");
        RuleFor(x => x.GlucoseMgDl).InclusiveBetween(30, 600).WithMessage("El nivel de glucosa debe estar entre 30 y 600 mg/dL.");
        RuleFor(x => x.VisualAcuityLeftEye).InclusiveBetween(0.1m, 2.0m).WithMessage("La agudeza visual ojo izquierdo debe ser válida.");
        RuleFor(x => x.VisualAcuityRightEye).InclusiveBetween(0.1m, 2.0m).WithMessage("La agudeza visual ojo derecho debe ser válida.");
    }
}

public class CreateWorkerPrescriptionRequestValidator : AbstractValidator<CreateWorkerPrescriptionRequest>
{
    public CreateWorkerPrescriptionRequestValidator()
    {
        RuleFor(x => x.ClinicalHistoryId).GreaterThan(0).WithMessage("El identificador del historial clínico es obligatorio.");
        RuleFor(x => x.MedicationName).NotEmpty().MaximumLength(150).WithMessage("El nombre del medicamento es obligatorio.");
        RuleFor(x => x.DosageAndFrequency).NotEmpty().MaximumLength(250).WithMessage("La posología e indicación de frecuencia es obligatoria.");
        RuleFor(x => x.TreatmentDurationDays).InclusiveBetween(1, 180).WithMessage("La duración del tratamiento debe ser entre 1 y 180 días.");
    }
}

public class CreateWorkforceTrainingCourseRequestValidator : AbstractValidator<CreateWorkforceTrainingCourseRequest>
{
    public CreateWorkforceTrainingCourseRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a cero.");
        RuleFor(x => x.CourseCode).NotEmpty().MaximumLength(50).WithMessage("El código del curso es obligatorio.");
        RuleFor(x => x.CourseName).NotEmpty().MaximumLength(200).WithMessage("El nombre del curso es obligatorio.");
        RuleFor(x => x.InstructorName).NotEmpty().MaximumLength(150).WithMessage("El nombre del instructor es obligatorio.");
        RuleFor(x => x.DurationHours).GreaterThan(0).WithMessage("La duración en horas debe ser mayor a cero.");
        RuleFor(x => x.MinimumPassingGrade).InclusiveBetween(60m, 100m).WithMessage("La calificación mínima debe estar entre 60 y 100.");
    }
}

public class EnrollWorkerInCourseRequestValidator : AbstractValidator<EnrollWorkerInCourseRequest>
{
    public EnrollWorkerInCourseRequestValidator()
    {
        RuleFor(x => x.CourseId).GreaterThan(0).WithMessage("El identificador del curso es obligatorio.");
        RuleFor(x => x.WorkerId).GreaterThan(0).WithMessage("El identificador del colaborador es obligatorio.");
        RuleFor(x => x.WorkerEmployeeNumber).NotEmpty().MaximumLength(50).WithMessage("El número de empleado es obligatorio.");
        RuleFor(x => x.WorkerFullName).NotEmpty().MaximumLength(200).WithMessage("El nombre del colaborador es obligatorio.");
    }
}

public class GradeCourseEnrollmentRequestValidator : AbstractValidator<GradeCourseEnrollmentRequest>
{
    public GradeCourseEnrollmentRequestValidator()
    {
        RuleFor(x => x.EnrollmentId).GreaterThan(0).WithMessage("El identificador de inscripción es obligatorio.");
        RuleFor(x => x.FinalGrade).InclusiveBetween(0m, 100m).WithMessage("La calificación final debe estar entre 0 y 100.");
        RuleFor(x => x.AttendancePercentage).InclusiveBetween(0m, 100m).WithMessage("El porcentaje de asistencia debe estar entre 0 y 100.");
    }
}

public class CreateStaffingRequisitionRequestValidator : AbstractValidator<CreateStaffingRequisitionRequest>
{
    public CreateStaffingRequisitionRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a cero.");
        RuleFor(x => x.JobPositionTitle).NotEmpty().MaximumLength(150).WithMessage("El título del puesto es obligatorio.");
        RuleFor(x => x.RequestingDepartment).NotEmpty().MaximumLength(100).WithMessage("El departamento solicitante es obligatorio.");
        RuleFor(x => x.VacanciesCount).GreaterThan(0).WithMessage("El número de vacantes debe ser mayor a cero.");
    }
}

public class AssignWorkerToAreaRequestValidator : AbstractValidator<AssignWorkerToAreaRequest>
{
    public AssignWorkerToAreaRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a cero.");
        RuleFor(x => x.WorkerId).GreaterThan(0).WithMessage("El identificador del colaborador es obligatorio.");
        RuleFor(x => x.WorkerEmployeeNumber).NotEmpty().MaximumLength(50).WithMessage("El número de empleado es obligatorio.");
        RuleFor(x => x.AssignmentAreaType).NotEmpty().MaximumLength(50).WithMessage("El área de asignación es obligatoria.");
    }
}

public class RegisterIncidentAgreementRequestValidator : AbstractValidator<RegisterIncidentAgreementRequest>
{
    public RegisterIncidentAgreementRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a cero.");
        RuleFor(x => x.WorkerId).GreaterThan(0).WithMessage("El identificador del colaborador es obligatorio.");
        RuleFor(x => x.IncidentCategory).NotEmpty().MaximumLength(100).WithMessage("La categoría de incidencia es obligatoria.");
        RuleFor(x => x.DescriptionOfFacts).NotEmpty().WithMessage("La descripción de los hechos es obligatoria.");
        RuleFor(x => x.SettlementTerms).NotEmpty().WithMessage("Los términos del acuerdo son obligatorios.");
    }
}
