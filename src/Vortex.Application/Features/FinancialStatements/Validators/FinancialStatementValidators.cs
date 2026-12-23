using Vortex.Application.Features.FinancialStatements.Dtos;
using FluentValidation;

namespace Vortex.Application.Features.FinancialStatements.Validators;

public class CreateFinancialStatementConfigurationValidator : AbstractValidator<CreateFinancialStatementConfigurationCommand>
{
    public CreateFinancialStatementConfigurationValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre de la configuración es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre no debe superar 150 caracteres.");

        RuleFor(x => x.StatementType)
            .NotEmpty().WithMessage("El tipo de estado financiero es obligatorio.")
            .Must(t => t == "EstadoResultados" || t == "BalanceGeneral")
            .WithMessage("El tipo debe ser 'EstadoResultados' o 'BalanceGeneral'.");

        RuleFor(x => x.AccountantName)
            .NotEmpty().WithMessage("El nombre del contador público es obligatorio.")
            .MaximumLength(150);

        RuleFor(x => x.AuthorizerName)
            .NotEmpty().WithMessage("El nombre de quien autoriza es obligatorio.")
            .MaximumLength(150);
    }
}

public class UpdateCompanyAccountingParameterValidator : AbstractValidator<UpdateCompanyAccountingParameterCommand>
{
    public UpdateCompanyAccountingParameterValidator()
    {
        RuleFor(x => x.ParameterValue)
            .NotNull().WithMessage("El valor del parámetro no puede ser nulo.");

        RuleFor(x => x.Status)
            .NotEmpty().WithMessage("El estatus del parámetro es obligatorio.")
            .Must(s => s == "ACTIVO" || s == "INACTIVO")
            .WithMessage("El estatus debe ser ACTIVO o INACTIVO.");
    }
}

public class CloseAccountingPeriodValidator : AbstractValidator<CloseAccountingPeriodCommand>
{
    public CloseAccountingPeriodValidator()
    {
        RuleFor(x => x.FiscalYear)
            .InclusiveBetween(2000, 2100).WithMessage("El año fiscal debe estar entre 2000 y 2100.");

        RuleFor(x => x.FiscalMonth)
            .InclusiveBetween(1, 13).WithMessage("El mes fiscal debe estar entre 1 y 13.");
    }
}

public class GenerateFinancialStatementReportValidator : AbstractValidator<GenerateFinancialStatementReportQuery>
{
    public GenerateFinancialStatementReportValidator()
    {
        RuleFor(x => x.ConfigurationId)
            .GreaterThan(0).WithMessage("El ID de configuración debe ser mayor a cero.");

        RuleFor(x => x.FiscalYear)
            .InclusiveBetween(2000, 2100).WithMessage("El año fiscal debe estar entre 2000 y 2100.");

        RuleFor(x => x.FiscalMonth)
            .InclusiveBetween(1, 13).WithMessage("El mes fiscal debe estar entre 1 y 13.");
    }
}

public class TransferPolicyDetailMovementValidator : AbstractValidator<TransferPolicyDetailMovementCommand>
{
    public TransferPolicyDetailMovementValidator()
    {
        RuleFor(x => x.SourceMovementId)
            .GreaterThan(0).WithMessage("El ID del movimiento origen es obligatorio.");

        RuleFor(x => x.SourceAccountCode)
            .NotEmpty().WithMessage("La cuenta contable de origen es obligatoria.");

        RuleFor(x => x.TargetAccountCode)
            .NotEmpty().WithMessage("La cuenta contable de destino es obligatoria.");

        RuleFor(x => x.AmountMxn)
            .GreaterThan(0m).WithMessage("El importe a traspasar debe ser mayor a cero.");

        RuleFor(x => x.ReclassificationReason)
            .NotEmpty().WithMessage("La justificación contable de la reclasificación es obligatoria.")
            .MinimumLength(5).WithMessage("La justificación debe contener al menos 5 caracteres.");
    }
}

public class SaveGeneralBalanceItemCommandValidator : AbstractValidator<SaveGeneralBalanceItemCommand>
{
    public SaveGeneralBalanceItemCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Es necesario guardar el Tipo y Nombre")
            .MaximumLength(200);

        RuleFor(x => x.Group1)
            .NotEmpty().WithMessage("Es necesario guardar el Tipo y Nombre")
            .MaximumLength(100);

        RuleFor(x => x.SumaResta)
            .Must(s => s == 1 || s == -1)
            .WithMessage("El factor de suma o resta debe ser 1 o -1.");
    }
}
