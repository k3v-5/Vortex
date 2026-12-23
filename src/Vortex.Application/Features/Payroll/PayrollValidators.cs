using System;
using FluentValidation;

namespace Vortex.Application.Features.Payroll;

public class CreatePayrollEnginePeriodRequestValidator : AbstractValidator<CreatePayrollEnginePeriodRequest>
{
    public CreatePayrollEnginePeriodRequestValidator()
    {
        RuleFor(x => x.PeriodCode)
            .NotEmpty().WithMessage("El código del periodo de nómina es obligatorio.")
            .MaximumLength(50).WithMessage("El código del periodo no puede exceder 50 caracteres.");

        RuleFor(x => x.FiscalYear)
            .InclusiveBetween(2020, 2035).WithMessage("El ejercicio fiscal debe estar entre 2020 y 2035.");

        RuleFor(x => x.PeriodNumber)
            .InclusiveBetween(1, 54).WithMessage("El número de periodo debe estar entre 1 y 54.");

        RuleFor(x => x.EndDateUtc)
            .GreaterThanOrEqualTo(x => x.StartDateUtc).WithMessage("La fecha de fin debe ser igual o posterior a la fecha de inicio.");

        RuleFor(x => x.PaymentDateUtc)
            .GreaterThanOrEqualTo(x => x.StartDateUtc).WithMessage("La fecha de pago debe ser posterior a la fecha de inicio.");
    }
}

public class AuthorizePayrollEnginePeriodRequestValidator : AbstractValidator<AuthorizePayrollEnginePeriodRequest>
{
    public AuthorizePayrollEnginePeriodRequestValidator()
    {
        RuleFor(x => x.AuthorizedByUser)
            .NotEmpty().WithMessage("El usuario autorizador principal es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre de usuario autorizador no puede exceder 150 caracteres.");
    }
}

public class CalculatePayrollEngineReceiptRequestValidator : AbstractValidator<CalculatePayrollEngineReceiptRequest>
{
    public CalculatePayrollEngineReceiptRequestValidator()
    {
        RuleFor(x => x.PayrollPeriodId)
            .GreaterThan(0).WithMessage("El identificador del periodo de nómina debe ser válido.");

        RuleFor(x => x.EmployeeId)
            .GreaterThan(0).WithMessage("El identificador del empleado debe ser válido.");

        RuleFor(x => x.EmployeeNumber)
            .NotEmpty().WithMessage("El número de empleado es obligatorio.")
            .MaximumLength(50).WithMessage("El número de empleado no puede exceder 50 caracteres.");

        RuleFor(x => x.EmployeeName)
            .NotEmpty().WithMessage("El nombre del colaborador es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre no puede exceder 150 caracteres.");

        RuleFor(x => x.EmployeeRfc)
            .NotEmpty().WithMessage("El RFC del colaborador es obligatorio.")
            .Matches(@"^[A-Z&Ñ]{3,4}[0-9]{2}(0[1-9]|1[0-2])(0[1-9]|[12][0-9]|3[01])[A-Z0-9]{2}[0-9A]$")
            .WithMessage("El formato del RFC del colaborador no es válido conforme a la estructura oficial del SAT.");

        RuleFor(x => x.DailySalary)
            .GreaterThan(0).WithMessage("El salario diario debe ser mayor a cero.");

        RuleFor(x => x.DaysWorked)
            .GreaterThan(0).WithMessage("Los días trabajados deben ser mayores a cero.")
            .LessThanOrEqualTo(31).WithMessage("Los días trabajados no pueden exceder 31 días.");
    }
}

public class CreatePayrollEnginePerceptionRequestValidator : AbstractValidator<CreatePayrollEnginePerceptionRequest>
{
    public CreatePayrollEnginePerceptionRequestValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("El código interno de percepción es obligatorio.")
            .MaximumLength(30).WithMessage("El código no puede exceder 30 caracteres.");

        RuleFor(x => x.SatKey)
            .NotEmpty().WithMessage("La clave de percepción SAT (c_TipoPercepcion) es obligatoria.")
            .MaximumLength(10).WithMessage("La clave SAT no puede exceder 10 caracteres.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre descriptivo de la percepción es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre no puede exceder 150 caracteres.");
    }
}

public class CreatePayrollEngineDeductionRequestValidator : AbstractValidator<CreatePayrollEngineDeductionRequest>
{
    public CreatePayrollEngineDeductionRequestValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("El código interno de deducción es obligatorio.")
            .MaximumLength(30).WithMessage("El código no puede exceder 30 caracteres.");

        RuleFor(x => x.SatKey)
            .NotEmpty().WithMessage("La clave de deducción SAT (c_TipoDeduccion) es obligatoria.")
            .MaximumLength(10).WithMessage("La clave SAT no puede exceder 10 caracteres.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre descriptivo de la deducción es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre no puede exceder 150 caracteres.");
    }
}

public class PayrollEngineGrossNetSimulationRequestValidator : AbstractValidator<PayrollEngineGrossNetSimulationRequest>
{
    public PayrollEngineGrossNetSimulationRequestValidator()
    {
        RuleFor(x => x.TargetAmount)
            .GreaterThan(0).WithMessage("El importe objetivo a simular debe ser mayor a cero.");
    }
}
