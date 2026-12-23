using System.Text.RegularExpressions;
using Vortex.Application.Features.ImssIdse.DTOs;
using FluentValidation;

namespace Vortex.Application.Features.ImssIdse.Validators;

public class RegisterAfiliatoryMovementValidator : AbstractValidator<RegisterAfiliatoryMovementRequest>
{
    private static readonly Regex CurpRegex = new(@"^[A-Z]{4}\d{6}[HM][A-Z]{5}[0-9A-Z]\d$", RegexOptions.Compiled);
    private static readonly Regex NssRegex = new(@"^\d{11}$", RegexOptions.Compiled);

    public RegisterAfiliatoryMovementValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.WorkerId).GreaterThan(0).WithMessage("El colaborador es obligatorio.");
        RuleFor(x => x.WorkerFullName).NotEmpty().MaximumLength(200).WithMessage("El nombre del colaborador es obligatorio.");
        RuleFor(x => x.EmployerRegistrationNumber).NotEmpty().Length(10, 11).WithMessage("El Registro Patronal debe tener entre 10 y 11 caracteres.");
        RuleFor(x => x.SocialSecurityNumber)
            .NotEmpty()
            .Matches(NssRegex)
            .WithMessage("El Número de Seguridad Social (NSS) debe ser de 11 dígitos numéricos.");
        RuleFor(x => x.Curp)
            .NotEmpty()
            .Matches(CurpRegex)
            .WithMessage("La CURP no cumple con la estructura oficial de 18 caracteres de RENAPO.");
        RuleFor(x => x.Rfc).NotEmpty().Length(12, 13).WithMessage("El RFC debe tener 12 o 13 caracteres alfanuméricos.");
        RuleFor(x => x.MovementType)
            .NotEmpty()
            .Must(m => m == "08" || m == "02" || m == "07")
            .WithMessage("El tipo de movimiento debe ser 08 (Alta/Reingreso), 02 (Baja) o 07 (Modificación de Salario).");
        RuleFor(x => x.IntegratedDailySalary).GreaterThan(0).WithMessage("El Salario Diario Integrado (SBC) debe ser mayor a 0.");
        RuleFor(x => x.MovementDate).NotEmpty().WithMessage("La fecha del movimiento es obligatoria.");
        RuleFor(x => x.MedicalUnitClinic).NotEmpty().MaximumLength(10).WithMessage("La Clínica UMF es obligatoria.");
        RuleFor(x => x.SubdelegationGuide).NotEmpty().MaximumLength(10).WithMessage("La Guía de Subdelegación es obligatoria.");
    }
}

public class GenerateDispmagBatchValidator : AbstractValidator<GenerateDispmagBatchRequest>
{
    public GenerateDispmagBatchValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.MovementIds).NotEmpty().WithMessage("Debe especificar al menos un movimiento para generar el lote DISPMAG.");
        RuleFor(x => x.MovementType)
            .NotEmpty()
            .Must(m => m == "08" || m == "02" || m == "07" || m == "MIXTO")
            .WithMessage("El tipo de movimiento del lote debe ser 08, 02, 07 o MIXTO.");
    }
}

public class CreateOrUpdateAppUserValidator : AbstractValidator<CreateOrUpdateAppUserRequest>
{
    public CreateOrUpdateAppUserValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.Username).NotEmpty().Length(3, 100).WithMessage("El nombre de usuario debe tener entre 3 y 100 caracteres.");
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(150).WithMessage("El correo electrónico no tiene un formato válido.");
        RuleFor(x => x.FullName).NotEmpty().MaximumLength(200).WithMessage("El nombre completo es obligatorio.");
        RuleFor(x => x.ProfileRole).NotEmpty().MaximumLength(50).WithMessage("El rol o perfil de usuario es obligatorio.");
        RuleFor(x => x.DepartmentName).NotEmpty().MaximumLength(100).WithMessage("El departamento es obligatorio.");
    }
}

public class CreateReportScheduleValidator : AbstractValidator<CreateReportScheduleRequest>
{
    public CreateReportScheduleValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("El usuario asignado es obligatorio.");
        RuleFor(x => x.ReportKey).NotEmpty().MaximumLength(100).WithMessage("La clave de reporte es obligatoria.");
        RuleFor(x => x.ReportTitle).NotEmpty().MaximumLength(200).WithMessage("El título del reporte es obligatorio.");
        RuleFor(x => x.CronExpression).NotEmpty().MaximumLength(100).WithMessage("La expresión cron es obligatoria.");
        RuleFor(x => x.OutputFormat)
            .NotEmpty()
            .Must(f => f == "PDF" || f == "EXCEL" || f == "CSV")
            .WithMessage("El formato de salida debe ser PDF, EXCEL o CSV.");
        RuleFor(x => x.RecipientEmails).NotEmpty().MaximumLength(500).WithMessage("La lista de destinatarios es obligatoria.");
    }
}
