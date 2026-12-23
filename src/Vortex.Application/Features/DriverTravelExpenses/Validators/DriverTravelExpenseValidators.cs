using FluentValidation;
using Vortex.Application.Features.DriverTravelExpenses.Dtos;

namespace Vortex.Application.Features.DriverTravelExpenses.Validators;

public class CreateDriverAdvancePayloadValidator : AbstractValidator<CreateDriverAdvancePayload>
{
    public CreateDriverAdvancePayloadValidator()
    {
        RuleFor(x => x.OperatorName)
            .NotEmpty().WithMessage("El nombre del operador es obligatorio.")
            .MaximumLength(200).WithMessage("El nombre del operador no puede exceder 200 caracteres.");

        RuleFor(x => x.UnitEconomicNumber)
            .NotEmpty().WithMessage("El número económico de la unidad es obligatorio.")
            .MaximumLength(50).WithMessage("El número económico no puede exceder 50 caracteres.");

        RuleFor(x => x.RequestedAmount)
            .GreaterThan(0).WithMessage("El importe solicitado debe ser mayor a cero.");

        RuleFor(x => x.EstimatedReturnDateUtc)
            .GreaterThanOrEqualTo(x => x.DepartureDateUtc)
            .WithMessage("La fecha estimada de regreso debe ser posterior o igual a la fecha de salida.");
    }
}

public class RegisterExpenseProofPayloadValidator : AbstractValidator<RegisterExpenseProofPayload>
{
    public RegisterExpenseProofPayloadValidator()
    {
        RuleFor(x => x.DocumentFolio)
            .NotEmpty().WithMessage("El folio o número de comprobante es obligatorio.")
            .MaximumLength(100).WithMessage("El folio no puede exceder 100 caracteres.");

        RuleFor(x => x.TotalAmount)
            .GreaterThan(0).WithMessage("El importe total del comprobante debe ser mayor a cero.");

        RuleFor(x => x.Category)
            .NotEmpty().WithMessage("La categoría del gasto es obligatoria.");

        When(x => x.DocumentType == "CFDI_FACTURA", () =>
        {
            RuleFor(x => x.FiscalUuid)
                .NotEmpty().WithMessage("El UUID fiscal es obligatorio para comprobantes de tipo Factura CFDI.");
        });
    }
}

public class AuthorizeDriverAdvancePayloadValidator : AbstractValidator<AuthorizeDriverAdvancePayload>
{
    public AuthorizeDriverAdvancePayloadValidator()
    {
        RuleFor(x => x.AuthorizedAmount)
            .GreaterThan(0).WithMessage("El importe autorizado debe ser mayor a cero.");

        RuleFor(x => x.User)
            .NotEmpty().WithMessage("El usuario autorizador es obligatorio.");
    }
}

public class DisburseDriverAdvancePayloadValidator : AbstractValidator<DisburseDriverAdvancePayload>
{
    public DisburseDriverAdvancePayloadValidator()
    {
        RuleFor(x => x.DisbursedAmount)
            .GreaterThan(0).WithMessage("El importe dispersado debe ser mayor a cero.");

        RuleFor(x => x.BankDepositReference)
            .NotEmpty().WithMessage("La referencia bancaria del depósito es obligatoria.");

        RuleFor(x => x.User)
            .NotEmpty().WithMessage("El usuario que realiza la dispersión es obligatorio.");
    }
}
