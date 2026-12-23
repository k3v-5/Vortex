using Vortex.Application.Dtos;
using FluentValidation;

namespace Vortex.Application.Validators;

public class CreateAccountingAnnualBudgetValidator : AbstractValidator<CreateAccountingAnnualBudgetDto>
{
    public CreateAccountingAnnualBudgetValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.FiscalYear).InclusiveBetween(2020, 2035);
        RuleFor(x => x.AccountCode).NotEmpty().MaximumLength(50);
        RuleFor(x => x.AccountName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.CostCenterCode).NotEmpty().MaximumLength(50);
        RuleFor(x => x.MonthlyBaseBudget).GreaterThan(0).WithMessage("El presupuesto mensual base debe ser mayor a cero.");
        RuleFor(x => x.ExecutedAmountYtd).GreaterThanOrEqualTo(0);
    }
}

public class CreateOrUpdatePeriodBalanceValidator : AbstractValidator<CreateOrUpdatePeriodBalanceDto>
{
    public CreateOrUpdatePeriodBalanceValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.FiscalYear).InclusiveBetween(2020, 2035);
        RuleFor(x => x.FiscalMonth).InclusiveBetween(1, 13); 
        RuleFor(x => x.AccountCode).NotEmpty().MaximumLength(50);
        RuleFor(x => x.AccountName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.SatGroupCode).NotEmpty().MaximumLength(30);
        RuleFor(x => x.TotalDebits).GreaterThanOrEqualTo(0);
        RuleFor(x => x.TotalCredits).GreaterThanOrEqualTo(0);
        RuleFor(x => x.PeriodLockStatus).NotEmpty().Must(s => s is "ABIERTO" or "CIERRE_PREVENTIVO" or "CERRADO_DEFINITIVO");
    }
}

public class GenerateSatElectronicXmlValidator : AbstractValidator<GenerateSatElectronicXmlDto>
{
    public GenerateSatElectronicXmlValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.Rfc).NotEmpty().MinimumLength(12).MaximumLength(13);
        RuleFor(x => x.FiscalYear).InclusiveBetween(2020, 2035);
        RuleFor(x => x.FiscalMonth).InclusiveBetween(1, 13);
        RuleFor(x => x.DocumentType).NotEmpty().Must(d => d is "CATALOGO_CUENTAS" or "BALANZA_COMPROBACION" or "POLIZAS_PERIODO");
        RuleFor(x => x.SendType).NotEmpty().Must(s => s is "N" or "C");
        RuleFor(x => x.TotalAccountsOrPolicies).GreaterThan(0);
    }
}

public class ExecutePolicyRegenerationBatchValidator : AbstractValidator<ExecutePolicyRegenerationBatchDto>
{
    public ExecutePolicyRegenerationBatchValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.OperationType).NotEmpty().Must(o => o is "REGENERACION_AUTOMATICA" or "IMPORTACION_EXTERNA" or "EXPORTACION_MASIVA");
        RuleFor(x => x.SourceModule).NotEmpty().MaximumLength(50);
        RuleFor(x => x.FiscalYear).InclusiveBetween(2020, 2035);
        RuleFor(x => x.FiscalMonth).InclusiveBetween(1, 13);
        RuleFor(x => x.TotalPoliciesProcessed).GreaterThan(0);
        RuleFor(x => x.TotalDebitsAmount).GreaterThan(0);
        RuleFor(x => x.TotalCreditsAmount).GreaterThan(0);
    }
}
