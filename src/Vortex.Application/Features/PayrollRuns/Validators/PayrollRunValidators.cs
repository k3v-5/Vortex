using FluentValidation;
using Vortex.Application.Features.PayrollRuns.DTOs;

namespace Vortex.Application.Features.PayrollRuns.Validators;

public class CreatePayrollRunRequestValidator : AbstractValidator<CreatePayrollRunRequest>
{
    public CreatePayrollRunRequestValidator()
    {
        RuleFor(x => x.FiscalYear)
            .InclusiveBetween(2020, 2030)
            .WithMessage("El ejercicio fiscal debe estar entre 2020 y 2030.");

        RuleFor(x => x.PeriodNumber)
            .GreaterThan(0)
            .WithMessage("El número de periodo debe ser mayor a cero.");

        RuleFor(x => x.Description)
            .NotEmpty()
            .MaximumLength(250)
            .WithMessage("La descripción del periodo es obligatoria.");

        RuleFor(x => x.EndDate)
            .GreaterThanOrEqualTo(x => x.StartDate)
            .WithMessage("La fecha final del periodo debe ser mayor o igual a la fecha inicial.");

        RuleFor(x => x.PaymentDate)
            .GreaterThanOrEqualTo(x => x.StartDate)
            .WithMessage("La fecha de pago debe ser posterior o igual al inicio del periodo.");
    }
}

public class CalculatePayrollRunRequestValidator : AbstractValidator<CalculatePayrollRunRequest>
{
    public CalculatePayrollRunRequestValidator()
    {
        RuleFor(x => x.RunHeaderId)
            .GreaterThan(0)
            .WithMessage("El identificador del periodo de nómina es obligatorio.");

        RuleFor(x => x.StateCode)
            .NotEmpty()
            .MaximumLength(10)
            .WithMessage("El código de entidad federativa para ISN es obligatorio.");

        RuleFor(x => x.UmaValue)
            .GreaterThan(0)
            .WithMessage("El valor de la UMA diaria debe ser mayor a cero.");
    }
}

public class AuthorizePayrollRunRequestValidator : AbstractValidator<AuthorizePayrollRunRequest>
{
    public AuthorizePayrollRunRequestValidator()
    {
        RuleFor(x => x.RunHeaderId)
            .GreaterThan(0)
            .WithMessage("El identificador del periodo de nómina es obligatorio.");

        RuleFor(x => x.AuthorizedBy)
            .NotEmpty()
            .MaximumLength(100)
            .WithMessage("El usuario autorizador es obligatorio.");

        RuleFor(x => x.AuthorizationNotes)
            .NotEmpty()
            .MaximumLength(500)
            .WithMessage("Debe incluir justificación o notas de dictamen de autorización.");
    }
}

public class DispersePayrollRunRequestValidator : AbstractValidator<DispersePayrollRunRequest>
{
    public DispersePayrollRunRequestValidator()
    {
        RuleFor(x => x.RunHeaderId)
            .GreaterThan(0)
            .WithMessage("El identificador del periodo de nómina es obligatorio.");

        RuleFor(x => x.BankingDispersalReference)
            .NotEmpty()
            .MaximumLength(100)
            .WithMessage("La referencia bancaria de dispersión SPEI/TEF es obligatoria.");
    }
}

public class CalculateVariabilityRequestValidator : AbstractValidator<CalculateVariabilityRequest>
{
    public CalculateVariabilityRequestValidator()
    {
        RuleFor(x => x.FiscalYear)
            .InclusiveBetween(2020, 2030)
            .WithMessage("El ejercicio fiscal debe ser válido.");

        RuleFor(x => x.UmaDailyValue)
            .GreaterThan(0)
            .WithMessage("El valor de UMA diaria debe ser positivo.");
    }
}

public class ImportSuaConfrontaRequestValidator : AbstractValidator<ImportSuaConfrontaRequest>
{
    public ImportSuaConfrontaRequestValidator()
    {
        RuleFor(x => x.FiscalYear)
            .InclusiveBetween(2020, 2030)
            .WithMessage("Ejercicio fiscal inválido.");

        RuleFor(x => x.MonthNumber)
            .InclusiveBetween(1, 12)
            .WithMessage("El mes debe ser de 1 a 12.");

        RuleFor(x => x.EmployerRegistrationNumber)
            .NotEmpty()
            .MaximumLength(50)
            .WithMessage("El registro patronal IMSS es obligatorio.");

        RuleFor(x => x.Items)
            .NotNull()
            .WithMessage("La lista de ítems de confronta no puede ser nula.");
    }
}

public class UpsertStateTaxConfigRequestValidator : AbstractValidator<UpsertStateTaxConfigRequest>
{
    public UpsertStateTaxConfigRequestValidator()
    {
        RuleFor(x => x.StateCode)
            .NotEmpty()
            .MaximumLength(10)
            .WithMessage("El código del estado es obligatorio (ej. NL, TAM, COA).");

        RuleFor(x => x.StateName)
            .NotEmpty()
            .MaximumLength(100)
            .WithMessage("El nombre del estado es obligatorio.");

        RuleFor(x => x.TaxRatePercentage)
            .InclusiveBetween(0.00m, 0.10m)
            .WithMessage("La tasa de impuesto estatal debe estar entre 0% y 10%.");
    }
}

public class GenerateCrossBorderBatchRequestValidator : AbstractValidator<GenerateCrossBorderBatchRequest>
{
    public GenerateCrossBorderBatchRequestValidator()
    {
        RuleFor(x => x.FiscalYear)
            .InclusiveBetween(2020, 2030)
            .WithMessage("Ejercicio fiscal inválido.");

        RuleFor(x => x.PeriodNumber)
            .GreaterThan(0)
            .WithMessage("El periodo debe ser mayor a cero.");

        RuleFor(x => x.ExchangeRateUsdMxn)
            .GreaterThan(0)
            .WithMessage("El tipo de cambio USD/MXN debe ser positivo.");
    }
}

public class UpsertOperatorSalaryBandRequestValidator : AbstractValidator<UpsertOperatorSalaryBandRequest>
{
    public UpsertOperatorSalaryBandRequestValidator()
    {
        RuleFor(x => x.CategoryCode)
            .NotEmpty()
            .MaximumLength(50)
            .WithMessage("El código de categoría salarial es obligatorio.");

        RuleFor(x => x.CategoryName)
            .NotEmpty()
            .MaximumLength(100)
            .WithMessage("El nombre de la categoría es obligatorio.");

        RuleFor(x => x.GuaranteedDailyRate)
            .GreaterThanOrEqualTo(0)
            .WithMessage("El salario diario garantizado no puede ser negativo.");
    }
}


public class CreateOperatorSalaryClassificationTierRequestValidator : AbstractValidator<CreateOperatorSalaryClassificationTierRequest>
{
    public CreateOperatorSalaryClassificationTierRequestValidator()
    {
        RuleFor(x => x.TabulatorName)
            .NotEmpty()
            .MaximumLength(150)
            .WithMessage("El nombre del tabulador es obligatorio.");

        RuleFor(x => x.CategoryName)
            .NotEmpty()
            .MaximumLength(150)
            .WithMessage("El nombre de la categoría es obligatorio.");

        RuleFor(x => x.StartKm)
            .GreaterThanOrEqualTo(0)
            .WithMessage("El kilometraje inicial no puede ser negativo.");

        RuleFor(x => x.EndKm)
            .GreaterThanOrEqualTo(x => x.StartKm)
            .WithMessage("El kilometraje final debe ser mayor o igual al inicial.");
    }
}
