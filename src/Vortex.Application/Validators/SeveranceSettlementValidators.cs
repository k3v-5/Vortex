using Vortex.Application.Dtos;
using FluentValidation;

namespace Vortex.Application.Validators;

public class CreateEmployeeTerminationCauseRequestValidator : AbstractValidator<CreateEmployeeTerminationCauseRequest>
{
    public CreateEmployeeTerminationCauseRequestValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("El código de causa de baja es obligatorio.")
            .MaximumLength(30).WithMessage("El código no puede exceder 30 caracteres.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("La descripción de la causa de baja es obligatoria.")
            .MaximumLength(200).WithMessage("La descripción no puede exceder 200 caracteres.");
    }
}

public class CreateEmployeeTerminationRequestValidator : AbstractValidator<CreateEmployeeTerminationRequest>
{
    public CreateEmployeeTerminationRequestValidator()
    {
        RuleFor(x => x.EmployeeId)
            .GreaterThan(0).WithMessage("El ID de trabajador debe ser mayor a cero.");

        RuleFor(x => x.EmployeeCode)
            .NotEmpty().WithMessage("El código de trabajador es obligatorio.");

        RuleFor(x => x.EmployeeFullName)
            .NotEmpty().WithMessage("El nombre del trabajador es obligatorio.");

        RuleFor(x => x.TerminationCauseId)
            .GreaterThan(0).WithMessage("Debe seleccionar una causa de baja válida.");

        RuleFor(x => x.TerminationDate)
            .GreaterThanOrEqualTo(x => x.HireDate)
            .WithMessage("La fecha de baja no puede ser anterior a la fecha de ingreso.");
    }
}

public class AuthorizeEmployeeTerminationRequestValidator : AbstractValidator<AuthorizeEmployeeTerminationRequest>
{
    public AuthorizeEmployeeTerminationRequestValidator()
    {
        RuleFor(x => x.RequestId)
            .GreaterThan(0).WithMessage("El ID de la solicitud es obligatorio.");

        RuleFor(x => x.ApprovalType)
            .NotEmpty().WithMessage("El tipo de aprobación es obligatorio.");

        RuleFor(x => x.ApprovedBy)
            .NotEmpty().WithMessage("El usuario autorizador es obligatorio.");
    }
}

public class CalculateEmployeeSeveranceRequestValidator : AbstractValidator<CalculateEmployeeSeveranceRequest>
{
    public CalculateEmployeeSeveranceRequestValidator()
    {
        RuleFor(x => x.EmployeeId)
            .GreaterThan(0).WithMessage("El ID de trabajador debe ser válido.");

        RuleFor(x => x.EmployeeCode)
            .NotEmpty().WithMessage("El código de trabajador es requerido.");

        RuleFor(x => x.DailySalary)
            .GreaterThan(0).WithMessage("El salario diario debe ser superior a $0.00 MXN.");

        RuleFor(x => x.TerminationDate)
            .GreaterThanOrEqualTo(x => x.HireDate)
            .WithMessage("La fecha de terminación no puede ser menor a la fecha de ingreso.");

        RuleFor(x => x.TerminationCauseId)
            .GreaterThan(0).WithMessage("Debe especificar una causa de terminación.");
    }
}

public class AuthorizeEmployeeSeveranceRequestValidator : AbstractValidator<AuthorizeEmployeeSeveranceRequest>
{
    public AuthorizeEmployeeSeveranceRequestValidator()
    {
        RuleFor(x => x.SettlementId)
            .GreaterThan(0).WithMessage("El ID del finiquito es obligatorio.");

        RuleFor(x => x.AuthorizedBy)
            .NotEmpty().WithMessage("El nombre de quien autoriza es requerido.");
    }
}

public class CreateSeveranceDisbursementRequestValidator : AbstractValidator<CreateSeveranceDisbursementRequest>
{
    public CreateSeveranceDisbursementRequestValidator()
    {
        RuleFor(x => x.SeveranceSettlementId)
            .GreaterThan(0).WithMessage("El ID del finiquito a dispersar es obligatorio.");

        RuleFor(x => x.BankAccountSource)
            .NotEmpty().WithMessage("Debe indicar la cuenta bancaria de origen para la dispersión.");

        RuleFor(x => x.EmployeeDestinationClabe)
            .NotEmpty().WithMessage("La cuenta o CLABE de destino del trabajador es requerida.");

        RuleFor(x => x.DisbursedBy)
            .NotEmpty().WithMessage("El usuario de tesorería responsable es requerido.");
    }
}
