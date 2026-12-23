using Vortex.Application.Features.CostAccountingAndBudget.DTOs;
using FluentValidation;

namespace Vortex.Application.Features.CostAccountingAndBudget.Validators;

public class CreateCostCenterRequestValidator : AbstractValidator<CreateCostCenterRequest>
{
    public CreateCostCenterRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
        RuleFor(x => x.Code).NotEmpty().MaximumLength(50).WithMessage("El código de centro de costo es requerido (máx 50 caracteres).");
        RuleFor(x => x.Name).NotEmpty().MaximumLength(150).WithMessage("El nombre del centro de costo es requerido (máx 150 caracteres).");
        RuleFor(x => x.CostType).NotEmpty().MaximumLength(50).WithMessage("El tipo de centro de costo es obligatorio.");
    }
}

public class CreateAnnualBudgetRequestValidator : AbstractValidator<CreateAnnualBudgetRequest>
{
    public CreateAnnualBudgetRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
        RuleFor(x => x.FiscalYear).InclusiveBetween(2020, 2035).WithMessage("El ejercicio fiscal debe estar comprendido entre 2020 y 2035.");
        RuleFor(x => x.AccountId).GreaterThan(0).WithMessage("La cuenta contable es obligatoria.");
        RuleFor(x => x.AccountCode).NotEmpty().MaximumLength(50).WithMessage("El código de cuenta contable es requerido.");
        RuleFor(x => x.AccountDescription).NotEmpty().MaximumLength(150).WithMessage("La descripción de la cuenta es requerida.");
        RuleFor(x => x.January).GreaterThanOrEqualTo(0);
        RuleFor(x => x.February).GreaterThanOrEqualTo(0);
        RuleFor(x => x.March).GreaterThanOrEqualTo(0);
        RuleFor(x => x.April).GreaterThanOrEqualTo(0);
        RuleFor(x => x.May).GreaterThanOrEqualTo(0);
        RuleFor(x => x.June).GreaterThanOrEqualTo(0);
        RuleFor(x => x.July).GreaterThanOrEqualTo(0);
        RuleFor(x => x.August).GreaterThanOrEqualTo(0);
        RuleFor(x => x.September).GreaterThanOrEqualTo(0);
        RuleFor(x => x.October).GreaterThanOrEqualTo(0);
        RuleFor(x => x.November).GreaterThanOrEqualTo(0);
        RuleFor(x => x.December).GreaterThanOrEqualTo(0);
    }
}

public class CreateBudgetGoalRequestValidator : AbstractValidator<CreateBudgetGoalRequest>
{
    public CreateBudgetGoalRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
        RuleFor(x => x.FiscalYear).InclusiveBetween(2020, 2035).WithMessage("El ejercicio fiscal debe estar comprendido entre 2020 y 2035.");
        RuleFor(x => x.ConceptCode).NotEmpty().MaximumLength(50).WithMessage("El código del concepto de meta es requerido.");
        RuleFor(x => x.ConceptName).NotEmpty().MaximumLength(150).WithMessage("El nombre del concepto de meta es requerido.");
        RuleFor(x => x.UnitOfMeasure).NotEmpty().MaximumLength(50).WithMessage("La unidad de medida es obligatoria.");
    }
}

public class CalculateFinancialRatiosRequestValidator : AbstractValidator<CalculateFinancialRatiosRequest>
{
    public CalculateFinancialRatiosRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
        RuleFor(x => x.FiscalPeriod).NotEmpty().MaximumLength(30).WithMessage("El período fiscal a evaluar es requerido.");
        RuleFor(x => x.CurrentLiabilities).GreaterThan(0).WithMessage("El pasivo circulante debe ser mayor a cero para calcular razones de liquidez.");
    }
}

public class CreateCashFlowForecastRequestValidator : AbstractValidator<CreateCashFlowForecastRequest>
{
    public CreateCashFlowForecastRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
        RuleFor(x => x.ForecastType).NotEmpty().Must(t => t == "Cobranza" || t == "Pago").WithMessage("El tipo de pronóstico debe ser 'Cobranza' o 'Pago'.");
        RuleFor(x => x.PartnerName).NotEmpty().MaximumLength(150).WithMessage("El nombre de la contraparte (cliente o proveedor) es obligatorio.");
        RuleFor(x => x.ExpectedAmount).GreaterThan(0).WithMessage("El importe proyectado debe ser mayor a cero.");
        RuleFor(x => x.ProbabilityPercentage).InclusiveBetween(0, 100).WithMessage("La probabilidad debe estar entre 0 y 100%.");
    }
}

public class CreateTaxFuelIepsCostParameterRequestValidator : AbstractValidator<CreateTaxFuelIepsCostParameterRequest>
{
    public CreateTaxFuelIepsCostParameterRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
        RuleFor(x => x.FuelTypeId).GreaterThan(0).WithMessage("El tipo de combustible es obligatorio.");
        RuleFor(x => x.FuelTypeDescription).NotEmpty().MaximumLength(80).WithMessage("La descripción del combustible es requerida.");
        RuleFor(x => x.EffectiveEndDateUtc).GreaterThanOrEqualTo(x => x.EffectiveStartDateUtc).WithMessage("La fecha de fin de vigencia no puede ser menor a la de inicio.");
        RuleFor(x => x.IncentiveAmountPerLiter).GreaterThanOrEqualTo(0).WithMessage("El estímulo por litro no puede ser negativo.");
        RuleFor(x => x.QuotaAmountPerLiter).GreaterThanOrEqualTo(0).WithMessage("La cuota por litro no puede ser negativa.");
    }
}


public class SaveLegacyCostCenterRequestValidator : AbstractValidator<SaveLegacyCostCenterRequest>
{
    public SaveLegacyCostCenterRequestValidator()
    {
        RuleFor(x => x.CostType)
            .NotEmpty()
            .WithMessage("Para guardar, es necesario capturar el campo <b>Tipo</b>");

        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(150)
            .WithMessage("Para guardar, es necesario capturar el campo <b>Nombre</b>");
    }
}

public class SaveLegacySimpleCostCenterRequestValidator : AbstractValidator<SaveLegacySimpleCostCenterRequest>
{
    public SaveLegacySimpleCostCenterRequestValidator()
    {
        RuleFor(x => x.CostCenterCode)
            .NotEmpty()
            .MaximumLength(50)
            .WithMessage("El código de centro de costo es obligatorio.");

        RuleFor(x => x.Description)
            .NotEmpty()
            .MaximumLength(250)
            .WithMessage("La descripción es obligatoria.");
    }
}
