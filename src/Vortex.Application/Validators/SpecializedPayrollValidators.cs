using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class CalculateYearEndBonusRequestValidator : AbstractValidator<CalculateYearEndBonusRequest>
{
    public CalculateYearEndBonusRequestValidator()
    {
        RuleFor(x => x.FiscalYear)
            .InclusiveBetween(2000, 2100)
            .WithMessage("El ejercicio fiscal debe estar entre 2000 y 2100.");

        When(x => x.OverrideStatutoryBonusDays.HasValue, () =>
        {
            RuleFor(x => x.OverrideStatutoryBonusDays!.Value)
                .InclusiveBetween(15, 90)
                .WithMessage("Los días de aguinaldo deben estar entre 15 (mínimo legal LFT) y 90 días.");
        });
    }
}

public class CalculatePtuBatchRequestValidator : AbstractValidator<CalculatePtuBatchRequest>
{
    public CalculatePtuBatchRequestValidator()
    {
        RuleFor(x => x.FiscalYear)
            .InclusiveBetween(2000, 2100)
            .WithMessage("El ejercicio fiscal de PTU debe ser válido.");

        RuleFor(x => x.TotalDistributablePtuAmount)
            .GreaterThan(0)
            .WithMessage("El monto total a repartir de PTU debe ser mayor a $0.00.");
    }
}

public class RegisterCourtOrderedAlimonyRequestValidator : AbstractValidator<RegisterCourtOrderedAlimonyRequest>
{
    public RegisterCourtOrderedAlimonyRequestValidator()
    {
        RuleFor(x => x.EmployeeId)
            .GreaterThan(0)
            .WithMessage("Debe especificar un trabajador válido.");

        RuleFor(x => x.CourtOrderNumber)
            .NotEmpty()
            .MaximumLength(100)
            .WithMessage("El número de oficio judicial de pensión es obligatorio.");

        RuleFor(x => x.FamilyCourtName)
            .NotEmpty()
            .MaximumLength(200)
            .WithMessage("El nombre del juzgado de lo familiar es obligatorio.");

        RuleFor(x => x.BeneficiaryName)
            .NotEmpty()
            .MaximumLength(200)
            .WithMessage("El nombre de la beneficiaria es obligatorio.");

        RuleFor(x => x.DiscountType)
            .Must(t => t == "PORCENTAJE" || t == "MONTO_FIJO")
            .WithMessage("El tipo de descuento debe ser 'PORCENTAJE' o 'MONTO_FIJO'.");

        When(x => x.DiscountType == "PORCENTAJE", () =>
        {
            RuleFor(x => x.DiscountPercentage)
                .InclusiveBetween(1, 75)
                .WithMessage("El porcentaje de pensión alimenticia debe estar entre 1% y 75%.");
        });

        When(x => x.DiscountType == "MONTO_FIJO", () =>
        {
            RuleFor(x => x.FixedDiscountAmount)
                .GreaterThan(0)
                .WithMessage("El monto fijo de pensión alimenticia debe ser mayor a $0.00.");
        });
    }
}

public class RegisterFonacotCreditRequestValidator : AbstractValidator<RegisterFonacotCreditRequest>
{
    public RegisterFonacotCreditRequestValidator()
    {
        RuleFor(x => x.EmployeeId)
            .GreaterThan(0)
            .WithMessage("Debe especificar un trabajador válido.");

        RuleFor(x => x.CreditNumber)
            .NotEmpty()
            .MaximumLength(50)
            .WithMessage("El número de crédito FONACOT es obligatorio.");

        RuleFor(x => x.MonthlyRetentionAmount)
            .GreaterThan(0)
            .WithMessage("La retención mensual debe ser mayor a $0.00.");

        RuleFor(x => x.TotalCreditAmount)
            .GreaterThan(0)
            .WithMessage("El monto total del crédito debe ser mayor a $0.00.");

        RuleFor(x => x.TotalTermsMonths)
            .InclusiveBetween(1, 60)
            .WithMessage("El plazo en meses debe estar entre 1 y 60.");
    }
}

public class CreatePayrollProvisionRuleRequestValidator : AbstractValidator<CreatePayrollProvisionRuleRequest>
{
    public CreatePayrollProvisionRuleRequestValidator()
    {
        RuleFor(x => x.ProvisionCode)
            .NotEmpty()
            .MaximumLength(50)
            .WithMessage("El código de la provisión es obligatorio.");

        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(150)
            .WithMessage("El nombre de la provisión es obligatorio.");

        RuleFor(x => x.MonthlyAccrualPercentage)
            .InclusiveBetween(0.01m, 100.0m)
            .WithMessage("El porcentaje devengado mensual debe estar entre 0.01% y 100.0%.");

        RuleFor(x => x.DepartmentScope)
            .NotEmpty()
            .MaximumLength(50)
            .WithMessage("El alcance por departamento es obligatorio.");
    }
}

public class UpsertStatePayrollTaxRateRequestValidator : AbstractValidator<UpsertStatePayrollTaxRateRequest>
{
    public UpsertStatePayrollTaxRateRequestValidator()
    {
        RuleFor(x => x.StateCode)
            .NotEmpty()
            .MaximumLength(10)
            .WithMessage("El código de entidad federativa es obligatorio (ej. NL, CDMX, JAL).");

        RuleFor(x => x.StateName)
            .NotEmpty()
            .MaximumLength(100)
            .WithMessage("El nombre de la entidad federativa es obligatorio.");

        RuleFor(x => x.TaxRatePercentage)
            .InclusiveBetween(0.5m, 10.0m)
            .WithMessage("La tasa de impuesto estatal sobre nómina (ISN) debe estar entre 0.5% y 10.0%.");
    }
}
