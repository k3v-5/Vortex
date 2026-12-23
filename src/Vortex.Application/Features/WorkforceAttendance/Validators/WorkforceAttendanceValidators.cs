using FluentValidation;
using Vortex.Application.Features.WorkforceAttendance.DTOs;

namespace Vortex.Application.Features.WorkforceAttendance.Validators;

public class CreateOvertimeRequestValidator : AbstractValidator<CreateOvertimeRequest>
{
    public CreateOvertimeRequestValidator()
    {
        RuleFor(x => x.EmployeeId).GreaterThan(0).WithMessage("El identificador de colaborador es requerido.");
        RuleFor(x => x.EmployeeNumber).NotEmpty().WithMessage("El número de colaborador no puede estar vacío.");
        RuleFor(x => x.EmployeeFullName).NotEmpty().WithMessage("El nombre del colaborador es requerido.");
        RuleFor(x => x.HoursRequested).InclusiveBetween(0.5m, 24m).WithMessage("Las horas extras deben estar entre 0.5 y 24.");
        RuleFor(x => x.HourlyRateMxn).GreaterThan(0).WithMessage("La cuota por hora debe ser mayor a 0.");
        RuleFor(x => x.Reason).NotEmpty().WithMessage("El motivo de las horas extras es obligatorio.");
        RuleFor(x => x.OvertimeType).Must(t => t == "DOUBLE" || t == "TRIPLE").WithMessage("El tipo de tiempo extra debe ser DOUBLE o TRIPLE.");
    }
}

public class CreateHomeOfficeRequestValidator : AbstractValidator<CreateHomeOfficeRequest>
{
    public CreateHomeOfficeRequestValidator()
    {
        RuleFor(x => x.EmployeeId).GreaterThan(0).WithMessage("El colaborador es requerido.");
        RuleFor(x => x.EmployeeFullName).NotEmpty().WithMessage("El nombre de colaborador es obligatorio.");
        RuleFor(x => x.Reason).NotEmpty().WithMessage("El motivo de teletrabajo es requerido.");
    }
}

public class CreateTimeOffRequestValidator : AbstractValidator<CreateTimeOffRequest>
{
    public CreateTimeOffRequestValidator()
    {
        RuleFor(x => x.EmployeeId).GreaterThan(0).WithMessage("El colaborador es requerido.");
        RuleFor(x => x.TotalDays).GreaterThan(0).WithMessage("El número de días solicitados debe ser al menos 1.");
        RuleFor(x => x.StartDate).LessThanOrEqualTo(x => x.EndDate).WithMessage("La fecha inicial debe ser anterior o igual a la final.");
        RuleFor(x => x.Reason).NotEmpty().WithMessage("La justificación del permiso es requerida.");
    }
}

public class RegisterBiometricPunchRequestValidator : AbstractValidator<RegisterBiometricPunchRequest>
{
    public RegisterBiometricPunchRequestValidator()
    {
        RuleFor(x => x.DeviceId).NotEmpty().WithMessage("El identificador del reloj checador es obligatorio.");
        RuleFor(x => x.EmployeeId).GreaterThan(0).WithMessage("El colaborador es requerido.");
        RuleFor(x => x.CheckType).Must(t => t == "IN" || t == "OUT" || t == "LUNCH_OUT" || t == "LUNCH_IN")
            .WithMessage("Tipo de checada inválido (IN, OUT, LUNCH_OUT, LUNCH_IN).");
    }
}

public class CreateDeductionRequestValidator : AbstractValidator<CreateDeductionRequest>
{
    public CreateDeductionRequestValidator()
    {
        RuleFor(x => x.Code).NotEmpty().MaximumLength(50).WithMessage("El código de deducción es obligatorio.");
        RuleFor(x => x.ConceptName).NotEmpty().MaximumLength(200).WithMessage("El concepto de deducción es obligatorio.");
        RuleFor(x => x.SatDeductionCode).NotEmpty().WithMessage("La clave de deducción SAT es obligatoria.");
    }
}

public class CreateMinimumWageTabulatorRequestValidator : AbstractValidator<CreateMinimumWageTabulatorRequest>
{
    public CreateMinimumWageTabulatorRequestValidator()
    {
        RuleFor(x => x.GeneralMinimumWageMxn).GreaterThan(0).WithMessage("El salario mínimo general debe ser positivo.");
        RuleFor(x => x.NorthernBorderMinimumWageMxn).GreaterThan(0).WithMessage("El salario mínimo fronterizo debe ser positivo.");
        RuleFor(x => x.DailyUmaMxn).GreaterThan(0).WithMessage("El valor de la UMA diaria debe ser positivo.");
        RuleFor(x => x.DailyUmiMxn).GreaterThan(0).WithMessage("El valor de la UMI diaria debe ser positivo.");
    }
}

public class CreateOperationalIncidentRequestValidator : AbstractValidator<CreateOperationalIncidentRequest>
{
    public CreateOperationalIncidentRequestValidator()
    {
        RuleFor(x => x.IncidentType).NotEmpty().WithMessage("El tipo de incidencia es obligatorio.");
        RuleFor(x => x.Severity).Must(s => s == "LOW" || s == "MEDIUM" || s == "HIGH" || s == "CRITICAL")
            .WithMessage("La severidad debe ser LOW, MEDIUM, HIGH o CRITICAL.");
        RuleFor(x => x.Description).NotEmpty().WithMessage("La descripción de la incidencia es requerida.");
    }
}


public class SaveLegacySeparationReasonRequestValidator : AbstractValidator<SaveLegacySeparationReasonRequest>
{
    public SaveLegacySeparationReasonRequestValidator()
    {
        RuleFor(x => x.Code).NotEmpty().MaximumLength(50).WithMessage("El código de causa de baja es obligatorio.");
        RuleFor(x => x.Description).NotEmpty().MaximumLength(250).WithMessage("La descripción de la causa de baja es obligatoria.");
    }
}
