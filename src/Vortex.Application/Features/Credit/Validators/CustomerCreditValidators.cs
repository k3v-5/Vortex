using Vortex.Application.Features.Credit.DTOs;
using Vortex.Common.Validation;
using FluentValidation;

namespace Vortex.Application.Features.Credit.Validators;

public class CreateCustomerValidator : AbstractValidator<CreateCustomerRequest>
{
    private static readonly string[] ValidCustomerTypes = ["NACIONAL", "EXTRANJERO", "INTERCOMPAÑIA"];

    public CreateCustomerValidator()
    {
        RuleFor(x => x.CompanyId)
            .GreaterThan(0).WithMessage("La empresa asociada es obligatoria.");

        RuleFor(x => x.CustomerCode)
            .NotEmpty().WithMessage("El código del cliente es obligatorio.")
            .MaximumLength(50);

        RuleFor(x => x.LegalName)
            .NotEmpty().WithMessage("La razón social del cliente es obligatoria.")
            .MaximumLength(250);

        RuleFor(x => x.TradeName)
            .NotEmpty().WithMessage("El nombre comercial es obligatorio.")
            .MaximumLength(250);

        RuleFor(x => x.CustomerType)
            .Must(t => ValidCustomerTypes.Contains(t?.ToUpperInvariant()))
            .WithMessage($"El tipo de cliente debe ser uno de: {string.Join(", ", ValidCustomerTypes)}.");

        RuleFor(x => x.CreditLimit)
            .GreaterThanOrEqualTo(0).WithMessage("El límite de crédito no puede ser negativo.");

        RuleFor(x => x.CreditDays)
            .GreaterThanOrEqualTo(0).WithMessage("Los días de crédito no pueden ser negativos.");

        RuleFor(x => x.Rfc)
            .NotEmpty().WithMessage("El RFC del cliente es obligatorio.")
            .Must(rfc => TaxValidationHelper.IsValidRfc(rfc))
            .WithMessage("El formato del RFC no es válido ante el SAT.");

        RuleFor(x => x.FiscalPostalCode)
            .NotEmpty().WithMessage("El código postal fiscal es obligatorio.")
            .Matches(@"^\d{5}$").WithMessage("El código postal debe constar de 5 dígitos numéricos.");
    }
}

public class UpdateCreditProfileValidator : AbstractValidator<UpdateCreditProfileRequest>
{
    public UpdateCreditProfileValidator()
    {
        RuleFor(x => x.CreditLimit)
            .GreaterThanOrEqualTo(0).WithMessage("El límite de crédito no puede ser negativo.");

        RuleFor(x => x.CreditDays)
            .GreaterThanOrEqualTo(0).WithMessage("Los días de crédito no pueden ser negativos.");

        RuleFor(x => x.AllowGraceDays)
            .GreaterThanOrEqualTo(0).WithMessage("Los días de gracia no pueden ser negativos.");
    }
}

public class ApplyCustomerPaymentValidator : AbstractValidator<ApplyCustomerPaymentRequest>
{
    public ApplyCustomerPaymentValidator()
    {
        RuleFor(x => x.CompanyId)
            .GreaterThan(0).WithMessage("La empresa asociada es obligatoria.");

        RuleFor(x => x.CustomerId)
            .GreaterThan(0).WithMessage("El cliente es obligatorio.");

        RuleFor(x => x.InvoiceId)
            .GreaterThan(0).WithMessage("La factura a abonar es obligatoria.");

        RuleFor(x => x.AmountToApply)
            .GreaterThan(0).WithMessage("El importe a aplicar debe ser mayor a cero.");

        RuleFor(x => x.PaymentDateUtc)
            .LessThanOrEqualTo(DateTime.UtcNow.AddMinutes(5))
            .WithMessage("La fecha de pago no puede ser futura.");
    }
}
