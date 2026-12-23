using Vortex.Application.Features.PayrollExecution.DTOs;
using FluentValidation;

namespace Vortex.Application.Features.PayrollExecution.Validators;

public class CreatePayrollPeriodValidator : AbstractValidator<CreatePayrollPeriodRequest>
{
    private static readonly string[] ValidPeriodTypes = { "SEMANAL", "QUINCENAL", "MENSUAL", "EXTRAORDINARIO" };

    public CreatePayrollPeriodValidator()
    {
        RuleFor(x => x.CompanyId)
            .GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a cero.");

        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("El código del periodo de nómina es obligatorio.")
            .MaximumLength(50).WithMessage("El código del periodo no puede exceder 50 caracteres.");

        RuleFor(x => x.PeriodType)
            .NotEmpty().WithMessage("El tipo de periodo es obligatorio.")
            .Must(type => ValidPeriodTypes.Contains(type.ToUpperInvariant()))
            .WithMessage("El tipo de periodo debe ser SEMANAL, QUINCENAL, MENSUAL o EXTRAORDINARIO.");

        RuleFor(x => x.FiscalYear)
            .InclusiveBetween(2020, 2035).WithMessage("El ejercicio fiscal debe estar entre 2020 y 2035.");

        RuleFor(x => x.PeriodNumber)
            .GreaterThan(0).WithMessage("El número de periodo debe ser mayor a cero.");

        RuleFor(x => x.EndDate)
            .GreaterThanOrEqualTo(x => x.StartDate)
            .WithMessage("La fecha de fin debe ser posterior o igual a la fecha de inicio.");

        RuleFor(x => x.PaymentDate)
            .GreaterThanOrEqualTo(x => x.StartDate)
            .WithMessage("La fecha de pago debe ser igual o posterior a la fecha de inicio del periodo.");
    }
}

public class CalculatePayrollReceiptValidator : AbstractValidator<CalculatePayrollReceiptRequest>
{
    public CalculatePayrollReceiptValidator()
    {
        RuleFor(x => x.CompanyId)
            .GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a cero.");

        RuleFor(x => x.PayrollPeriodId)
            .GreaterThan(0).WithMessage("El identificador del periodo de nómina debe ser mayor a cero.");

        RuleFor(x => x.EmployeeId)
            .GreaterThan(0).WithMessage("El identificador del empleado debe ser mayor a cero.");

        RuleFor(x => x.DaysWorked)
            .InclusiveBetween(0.5m, 31m).WithMessage("Los días laborados deben estar entre 0.5 y 31 días.");

        RuleFor(x => x.KilometersTraveled)
            .GreaterThanOrEqualTo(0).WithMessage("Los kilómetros recorridos no pueden ser negativos.");

        RuleFor(x => x.CompletedTrips)
            .GreaterThanOrEqualTo(0).WithMessage("El conteo de viajes completados no puede ser negativo.");

        RuleFor(x => x.RequestedLoanDeduction)
            .GreaterThanOrEqualTo(0).WithMessage("La cuota de préstamo solicitada no puede ser negativa.");
    }
}

public class CreateEmployeeLoanValidator : AbstractValidator<CreateEmployeeLoanRequest>
{
    private static readonly string[] ValidLoanTypes = { "PERSONAL", "CAJA_AHORRO", "ANTICIPO", "HERRAMIENTAS" };

    public CreateEmployeeLoanValidator()
    {
        RuleFor(x => x.CompanyId)
            .GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a cero.");

        RuleFor(x => x.EmployeeId)
            .GreaterThan(0).WithMessage("El identificador del empleado debe ser mayor a cero.");

        RuleFor(x => x.PrincipalAmount)
            .GreaterThan(0).WithMessage("El monto del préstamo debe ser mayor a cero.");

        RuleFor(x => x.TotalInstallments)
            .InclusiveBetween(1, 104).WithMessage("El plazo del préstamo debe estar entre 1 y 104 cuotas semanales/quincenales.");

        RuleFor(x => x.LoanType)
            .NotEmpty().WithMessage("El tipo de préstamo es obligatorio.")
            .Must(t => ValidLoanTypes.Contains(t.ToUpperInvariant()))
            .WithMessage("El tipo de préstamo debe ser PERSONAL, CAJA_AHORRO, ANTICIPO o HERRAMIENTAS.");

        RuleFor(x => x.AuthorizedBy)
            .NotEmpty().WithMessage("El usuario autorizador del préstamo es obligatorio.")
            .MaximumLength(100).WithMessage("El usuario autorizador no puede exceder 100 caracteres.");
    }
}
