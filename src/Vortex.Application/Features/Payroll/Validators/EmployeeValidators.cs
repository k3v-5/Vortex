using System.Text.RegularExpressions;
using Vortex.Application.Features.Payroll.DTOs;
using FluentValidation;

namespace Vortex.Application.Features.Payroll.Validators;

public class CreateEmployeeValidator : AbstractValidator<CreateEmployeeRequest>
{
    private static readonly Regex RfcRegex = new(@"^[A-ZÑ&]{3,4}\d{6}[A-Z0-9]{3}$", RegexOptions.Compiled | RegexOptions.IgnoreCase);
    private static readonly Regex CurpRegex = new(@"^[A-Z]{4}\d{6}[HM][A-Z]{5}[A-Z0-9]\d$", RegexOptions.Compiled | RegexOptions.IgnoreCase);

    public CreateEmployeeValidator()
    {
        RuleFor(x => x.CompanyId)
            .GreaterThan(0)
            .WithMessage("El identificador de empresa (CompanyId) es obligatorio.");

        RuleFor(x => x.EmployeeNumber)
            .NotEmpty().WithMessage("El número de nómina o empleado es obligatorio.")
            .MaximumLength(50).WithMessage("El número de empleado no puede exceder 50 caracteres.");

        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("El nombre es obligatorio.")
            .MaximumLength(100);

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("El apellido paterno es obligatorio.")
            .MaximumLength(100);

        RuleFor(x => x.Rfc)
            .NotEmpty().WithMessage("El RFC es obligatorio.")
            .Must(rfc => RfcRegex.IsMatch(rfc.Trim()))
            .WithMessage("El RFC no cumple con el formato fiscal válido del SAT.");

        RuleFor(x => x.Curp)
            .NotEmpty().WithMessage("El CURP es obligatorio.")
            .Must(curp => CurpRegex.IsMatch(curp.Trim()))
            .WithMessage("El CURP no cumple con el formato oficial de 18 caracteres.");

        RuleFor(x => x.JobTitle)
            .NotEmpty().WithMessage("El puesto o cargo laboral es obligatorio.");

        When(x => x.IsDriver, () =>
        {
            RuleFor(x => x.LicenseNumber)
                .NotEmpty()
                .WithMessage("Para el perfil de operador / chofer, el número de licencia federal es obligatorio.");
        });
    }
}

public class UpdateEmployeeValidator : AbstractValidator<UpdateEmployeeRequest>
{
    public UpdateEmployeeValidator()
    {
        RuleFor(x => x.FirstName).NotEmpty().WithMessage("El nombre es obligatorio.");
        RuleFor(x => x.LastName).NotEmpty().WithMessage("El apellido paterno es obligatorio.");
        RuleFor(x => x.JobTitle).NotEmpty().WithMessage("El puesto de trabajo es obligatorio.");
        RuleFor(x => x.Status).NotEmpty().WithMessage("El estatus del empleado es obligatorio.");
    }
}

public class AddEmployeeIncidentValidator : AbstractValidator<AddEmployeeIncidentRequest>
{
    public AddEmployeeIncidentValidator()
    {
        RuleFor(x => x.IncidentType)
            .NotEmpty().WithMessage("El tipo de incidencia es obligatorio.");

        RuleFor(x => x.DaysCount)
            .GreaterThanOrEqualTo(1).WithMessage("La cantidad de días debe ser al menos 1.");

        RuleFor(x => x.EndDate)
            .GreaterThanOrEqualTo(x => x.StartDate)
            .WithMessage("La fecha fin no puede ser anterior a la fecha de inicio.");
    }
}

public class CalculatePayrollValidator : AbstractValidator<CalculatePayrollRequest>
{
    public CalculatePayrollValidator()
    {
        RuleFor(x => x.EmployeeId)
            .GreaterThan(0).WithMessage("El ID del empleado es obligatorio.");

        RuleFor(x => x.KilometersTraveled)
            .GreaterThanOrEqualTo(0).WithMessage("Los kilómetros recorridos no pueden ser negativos.");

        RuleFor(x => x.UnjustifiedAbsences)
            .GreaterThanOrEqualTo(0).WithMessage("Las faltas injustificadas no pueden ser negativas.");
    }
}
