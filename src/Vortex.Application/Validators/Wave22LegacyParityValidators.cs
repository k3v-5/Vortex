using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public sealed class EmptyTripTollYieldCategoryWave22RequestValidator : AbstractValidator<EmptyTripTollYieldCategoryWave22Request>
{
    public EmptyTripTollYieldCategoryWave22RequestValidator()
    {
        RuleFor(x => x.CatalogKind).NotEmpty().MaximumLength(40);
        RuleFor(x => x.Code).NotEmpty().MaximumLength(60);
    }
}

public sealed class PettyCashLayoutPrintWave22RequestValidator : AbstractValidator<PettyCashLayoutPrintWave22Request>
{
    public PettyCashLayoutPrintWave22RequestValidator()
    {
        RuleFor(x => x.SelectedPolicyIds)
            .NotEmpty()
            .WithMessage("Debe seleccionar al menos una poliza para mandar imprimir");
    }
}

public sealed class CourseGradesAndTrainingWave22RequestValidator : AbstractValidator<CourseGradesAndTrainingWave22Request>
{
    public CourseGradesAndTrainingWave22RequestValidator()
    {
        RuleFor(x => x.SelectedAttendanceIds)
            .NotEmpty()
            .When(x => string.Equals(x.ActionKind, "GRADE", StringComparison.OrdinalIgnoreCase))
            .WithMessage("No se seleccionó Ningún registro. Seleccione alguno por favor. ");
        RuleFor(x => x.StartDateUtc)
            .NotNull()
            .When(x => string.Equals(x.ActionKind, "TRAIN", StringComparison.OrdinalIgnoreCase))
            .WithMessage("Debe seleccionar la Fecha de Inicio");
        RuleFor(x => x.EmployeeId)
            .NotNull().GreaterThan(0)
            .When(x => string.Equals(x.ActionKind, "TRAIN", StringComparison.OrdinalIgnoreCase))
            .WithMessage("Debe seleccionar un Trabajador");
    }
}

public sealed class FuelSelfConsumptionPreventiveTaskWave22RequestValidator : AbstractValidator<FuelSelfConsumptionPreventiveTaskWave22Request>
{
    public FuelSelfConsumptionPreventiveTaskWave22RequestValidator()
    {
        RuleFor(x => x.ModuleKind).NotEmpty().MaximumLength(40);
        RuleFor(x => x.Code).NotEmpty().MaximumLength(60);
    }
}

public sealed class CgiAndTeamAdvanceCollectionWave22RequestValidator : AbstractValidator<CgiAndTeamAdvanceCollectionWave22Request>
{
    public CgiAndTeamAdvanceCollectionWave22RequestValidator()
    {
        RuleFor(x => x.BankAccountId).GreaterThan(0);
        RuleFor(x => x.CardOrTeamCode).NotEmpty().MaximumLength(60);
        RuleFor(x => x.Amount).GreaterThanOrEqualTo(0m);
    }
}

public sealed class CommercialClientRulesWave22RequestValidator : AbstractValidator<CommercialClientRulesWave22Request>
{
    public CommercialClientRulesWave22RequestValidator()
    {
        RuleFor(x => x.CustomerId).GreaterThan(0);
        RuleFor(x => x.CustomerName).NotEmpty().MaximumLength(150);
    }
}
