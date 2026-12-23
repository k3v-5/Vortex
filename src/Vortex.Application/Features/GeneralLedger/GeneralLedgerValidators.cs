using FluentValidation;

namespace Vortex.Application.Features.GeneralLedger;

public class CreateJournalEntryCommandValidator : AbstractValidator<CreateJournalEntryCommand>
{
    public CreateJournalEntryCommandValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.Concept).NotEmpty().WithMessage("El concepto de la póliza es obligatorio.")
            .MaximumLength(500).WithMessage("El concepto no puede exceder 500 caracteres.");
        RuleFor(x => x.FiscalYear).InclusiveBetween(2000, 2100).WithMessage("El ejercicio fiscal debe ser válido.");
        RuleFor(x => x.FiscalMonth).InclusiveBetween(1, 13).WithMessage("El periodo fiscal debe ser entre 1 y 13 (13 para ajuste/cierre).");
        RuleFor(x => x.Items).NotNull().Must(i => i != null && i.Count >= 2)
            .WithMessage("La póliza contable debe contener al menos 2 partidas para cumplir con la partida doble.");

        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.AccountCode).NotEmpty().WithMessage("El código de cuenta es obligatorio en cada partida.");
            item.RuleFor(i => i.Debit).GreaterThanOrEqualTo(0).WithMessage("El cargo no puede ser negativo.");
            item.RuleFor(i => i.Credit).GreaterThanOrEqualTo(0).WithMessage("El abono no puede ser negativo.");
            item.RuleFor(i => i).Must(i => i.Debit > 0 || i.Credit > 0)
                .WithMessage("Cada partida debe tener un importe mayor a cero en Debe o Haber.");
        });
    }
}

public class ApplyJournalEntryCommandValidator : AbstractValidator<ApplyJournalEntryCommand>
{
    public ApplyJournalEntryCommandValidator()
    {
        RuleFor(x => x.JournalEntryId).GreaterThan(0).WithMessage("El ID de la póliza es obligatorio.");
        RuleFor(x => x.AppliedByUser).NotEmpty().WithMessage("El usuario que aplica la póliza es obligatorio.");
    }
}

public class CancelJournalEntryCommandValidator : AbstractValidator<CancelJournalEntryCommand>
{
    public CancelJournalEntryCommandValidator()
    {
        RuleFor(x => x.JournalEntryId).GreaterThan(0).WithMessage("El ID de la póliza es obligatorio.");
        RuleFor(x => x.CancellationReason).NotEmpty().WithMessage("El motivo de cancelación es obligatorio.")
            .MinimumLength(5).WithMessage("El motivo de cancelación debe tener al menos 5 caracteres.");
        RuleFor(x => x.CancelledByUser).NotEmpty().WithMessage("El usuario que cancela es obligatorio.");
    }
}

public class CreateAccountingAccountCommandValidator : AbstractValidator<CreateAccountingAccountCommand>
{
    public CreateAccountingAccountCommandValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.AccountCode).NotEmpty().WithMessage("El código de cuenta contable es obligatorio.")
            .MaximumLength(50).WithMessage("El código de cuenta no puede exceder 50 caracteres.");
        RuleFor(x => x.AccountName).NotEmpty().WithMessage("El nombre de la cuenta es obligatorio.")
            .MaximumLength(200).WithMessage("El nombre de cuenta no puede exceder 200 caracteres.");
        RuleFor(x => x.Level).GreaterThan(0).WithMessage("El nivel de la cuenta debe ser mayor a 0.");
        RuleFor(x => x.SatGroupCode).NotEmpty().WithMessage("El código agrupador del SAT es obligatorio.");
    }
}

public class UpdatePeriodStatusAndLocksCommandValidator : AbstractValidator<UpdatePeriodStatusAndLocksCommand>
{
    public UpdatePeriodStatusAndLocksCommandValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.FiscalYear).InclusiveBetween(2000, 2100).WithMessage("El ejercicio fiscal debe ser válido.");
        RuleFor(x => x.FiscalMonth).InclusiveBetween(1, 13).WithMessage("El mes fiscal debe ser entre 1 y 13.");
        RuleFor(x => x.UpdatedByUser).NotEmpty().WithMessage("El usuario que actualiza es obligatorio.");
    }
}

public class GenerateDiotLayoutCommandValidator : AbstractValidator<GenerateDiotLayoutCommand>
{
    public GenerateDiotLayoutCommandValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.FiscalYear).InclusiveBetween(2000, 2100).WithMessage("El ejercicio fiscal debe ser válido.");
        RuleFor(x => x.FiscalMonth).InclusiveBetween(1, 12).WithMessage("El mes fiscal de la DIOT debe ser entre 1 y 12.");
    }
}
