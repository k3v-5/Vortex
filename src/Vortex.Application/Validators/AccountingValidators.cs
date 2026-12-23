using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class CreateChartOfAccountValidator : AbstractValidator<CreateChartOfAccountRequest>
{
    public CreateChartOfAccountValidator()
    {
        RuleFor(x => x.AccountNumber).NotEmpty().MaximumLength(50).WithMessage("El número de cuenta contable es obligatorio (máx 50 caracteres).");
        RuleFor(x => x.AccountName).NotEmpty().MaximumLength(200).WithMessage("El nombre de la cuenta es obligatorio (máx 200 caracteres).");
        RuleFor(x => x.SatGroupingCode).NotEmpty().MaximumLength(50).WithMessage("El Código Agrupador del SAT (Anexo 24) es obligatorio.");
        RuleFor(x => x.AccountLevel).InclusiveBetween(1, 10).WithMessage("El nivel de cuenta debe estar entre 1 y 10.");
        RuleFor(x => x.Nature).Must(n => n == "DEUDORA" || n == "ACREEDORA").WithMessage("La naturaleza de la cuenta debe ser 'DEUDORA' o 'ACREEDORA'.");
    }
}

public class GenerateTrialBalanceValidator : AbstractValidator<GenerateTrialBalanceRequest>
{
    public GenerateTrialBalanceValidator()
    {
        RuleFor(x => x.FiscalYear).InclusiveBetween(2000, 2100).WithMessage("El ejercicio fiscal debe ser válido (entre 2000 y 2100).");
        RuleFor(x => x.FiscalMonth).InclusiveBetween(1, 13).WithMessage("El mes fiscal debe ser de 1 a 12 (o 13 para periodo de cierre/ajuste).");
        RuleFor(x => x.BalanceType).Must(t => t == "NORMAL" || t == "COMPLEMENTARIA").WithMessage("El tipo de balanza debe ser 'NORMAL' o 'COMPLEMENTARIA'.");
    }
}

public class CreateAccountingVoucherValidator : AbstractValidator<CreateAccountingVoucherRequest>
{
    public CreateAccountingVoucherValidator()
    {
        RuleFor(x => x.VoucherType).Must(t => t == "INGRESO" || t == "EGRESO" || t == "DIARIO").WithMessage("El tipo de póliza debe ser 'INGRESO', 'EGRESO' o 'DIARIO'.");
        RuleFor(x => x.AccountingDateUtc).NotEmpty().WithMessage("La fecha contable es obligatoria.");
        RuleFor(x => x.Concept).NotEmpty().MaximumLength(500).WithMessage("El concepto de la póliza es obligatorio (máx 500 caracteres).");
        RuleFor(x => x.Entries).NotEmpty().WithMessage("La póliza contable debe contener movimientos.").Must(e => e != null && e.Count >= 2).WithMessage("La póliza debe tener al menos 2 movimientos (partida doble).");
    }
}

public class ClosePeriodValidator : AbstractValidator<ClosePeriodRequest>
{
    public ClosePeriodValidator()
    {
        RuleFor(x => x.FiscalYear).InclusiveBetween(2000, 2100).WithMessage("El ejercicio fiscal debe ser válido.");
        RuleFor(x => x.FiscalMonth).InclusiveBetween(1, 13).WithMessage("El mes fiscal debe estar entre 1 y 13.");
    }
}

public class ReopenPeriodValidator : AbstractValidator<ReopenPeriodRequest>
{
    public ReopenPeriodValidator()
    {
        RuleFor(x => x.FiscalYear).InclusiveBetween(2000, 2100).WithMessage("El ejercicio fiscal debe ser válido.");
        RuleFor(x => x.FiscalMonth).InclusiveBetween(1, 13).WithMessage("El mes fiscal debe estar entre 1 y 13.");
        RuleFor(x => x.Reason).NotEmpty().MaximumLength(300).WithMessage("La justificación para la reapertura del periodo contable es obligatoria.");
    }
}
