using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class CreateSavingsContributionRequestValidator : AbstractValidator<CreateSavingsContributionRequest>
{
    public CreateSavingsContributionRequestValidator()
    {
        RuleFor(x => x.SavingsAccountId)
            .GreaterThan(0).WithMessage("El identificador de la cuenta de ahorro debe ser válido.");

        RuleFor(x => x.EmployeeId)
            .GreaterThan(0).WithMessage("El identificador del empleado debe ser válido.");

        RuleFor(x => x.RequestedAmount)
            .GreaterThan(0).WithMessage("El monto de la aportación solicitada debe ser mayor a cero.")
            .LessThanOrEqualTo(50000).WithMessage("El monto de aportación no puede exceder $50,000.00 por evento.");

        RuleFor(x => x.MonthlySalary)
            .GreaterThan(0).WithMessage("El salario mensual base debe ser mayor a cero.");

        RuleFor(x => x.ContributionType)
            .NotEmpty().WithMessage("El tipo de aportación es obligatorio.");
    }
}

public class CreateSavingsPeriodCycleValidator : AbstractValidator<CreateSavingsPeriodCycleRequest>
{
    public CreateSavingsPeriodCycleValidator()
    {
        RuleFor(x => x.CycleCode)
            .NotEmpty().WithMessage("El código del ciclo de caja de ahorro es obligatorio.")
            .MaximumLength(30).WithMessage("El código no puede superar 30 caracteres.");

        RuleFor(x => x.CycleName)
            .NotEmpty().WithMessage("El nombre descriptivo del ciclo es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre no puede superar 150 caracteres.");

        RuleFor(x => x.StartDateUtc)
            .NotEmpty().WithMessage("La fecha de inicio del ciclo es obligatoria.");

        RuleFor(x => x.EndDateUtc)
            .NotEmpty().WithMessage("La fecha de fin del ciclo es obligatoria.")
            .GreaterThan(x => x.StartDateUtc).WithMessage("La fecha de fin debe ser posterior a la fecha de inicio.");

        RuleFor(x => x.SettlementDateUtc)
            .GreaterThanOrEqualTo(x => x.EndDateUtc).WithMessage("La fecha programada de entrega/liquidación debe ser igual o posterior al fin del ciclo.");

        RuleFor(x => x.AnnualLoanInterestRatePercentage)
            .InclusiveBetween(0m, 36m).WithMessage("La tasa de interés anual de préstamos debe ubicarse entre 0% y 36%.");
    }
}

public class RequestSavingsLoanApplicationValidator : AbstractValidator<RequestSavingsLoanApplication>
{
    public RequestSavingsLoanApplicationValidator()
    {
        RuleFor(x => x.SavingsAccountId)
            .GreaterThan(0).WithMessage("El ID de cuenta de ahorro debe ser válido.");

        RuleFor(x => x.EmployeeId)
            .GreaterThan(0).WithMessage("El ID del empleado debe ser válido.");

        RuleFor(x => x.PrincipalAmount)
            .GreaterThan(0).WithMessage("El monto del préstamo solicitado debe ser mayor a cero.")
            .LessThanOrEqualTo(200000).WithMessage("El monto máximo por préstamo institucional no puede superar $200,000.00.");

        RuleFor(x => x.TermInstallmentsCount)
            .InclusiveBetween(1, 52).WithMessage("El número de parcialidades debe ubicarse entre 1 y 52 cuotas.");

        RuleFor(x => x.DeductionPeriodicity)
            .NotEmpty().WithMessage("La periodicidad de deducción es obligatoria.");
    }
}

public class TripartiteApproveLoanValidator : AbstractValidator<TripartiteApproveLoanRequest>
{
    public TripartiteApproveLoanValidator()
    {
        RuleFor(x => x.LoanId)
            .GreaterThan(0).WithMessage("El identificador del préstamo debe ser válido.");

        RuleFor(x => x.ApproverRole)
            .Must(r => r == "PRESIDENTE" || r == "TESORERO" || r == "COMISARIO")
            .WithMessage("El rol del aprobador debe ser PRESIDENTE, TESORERO o COMISARIO.");

        RuleFor(x => x.ApproverUserId)
            .NotEmpty().WithMessage("El identificador de usuario aprobador es obligatorio.");
    }
}

public class CreateCafeteriaMenuItemValidator : AbstractValidator<CreateCafeteriaMenuItemRequest>
{
    public CreateCafeteriaMenuItemValidator()
    {
        RuleFor(x => x.ItemCode)
            .NotEmpty().WithMessage("La clave del platillo/menú es obligatoria.")
            .MaximumLength(30).WithMessage("La clave no puede exceder 30 caracteres.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre del platillo es obligatorio.")
            .MaximumLength(200).WithMessage("El nombre no puede exceder 200 caracteres.");

        RuleFor(x => x.BasePrice)
            .GreaterThan(0).WithMessage("El precio base del menú debe ser mayor a cero.");

        RuleFor(x => x.EmployerSubsidyPercentage)
            .InclusiveBetween(0m, 100m).WithMessage("El porcentaje de subsidio patronal debe estar entre 0% y 100%.");
    }
}

public class IssueMealTicketValidator : AbstractValidator<IssueMealTicketRequest>
{
    public IssueMealTicketValidator()
    {
        RuleFor(x => x.MenuItemId)
            .GreaterThan(0).WithMessage("Debe seleccionar un menú/platillo válido.");

        RuleFor(x => x.Quantity)
            .InclusiveBetween(1, 10).WithMessage("La cantidad de boletos debe ubicarse entre 1 y 10.");

        RuleFor(x => x.CurrentUmaDaily)
            .GreaterThan(0).WithMessage("El valor de la UMA diaria vigente debe ser mayor a cero.");
    }
}

public class CalculateOperatorAnnualDeductionValidator : AbstractValidator<CalculateOperatorAnnualDeductionRequest>
{
    public CalculateOperatorAnnualDeductionValidator()
    {
        RuleFor(x => x.FiscalYear)
            .InclusiveBetween(2020, 2035).WithMessage("El ejercicio fiscal debe ser válido.");

        RuleFor(x => x.EmployeeId)
            .GreaterThan(0).WithMessage("El identificador de empleado debe ser válido.");

        RuleFor(x => x.DailyBaseWage)
            .GreaterThan(0).WithMessage("El salario base diario debe ser mayor a cero.");

        RuleFor(x => x.DailyIntegratedWageSbc)
            .GreaterThanOrEqualTo(x => x.DailyBaseWage).WithMessage("El SBC diario debe ser igual o superior al salario base.");
    }
}
