using Vortex.Application.Features.ElectronicAccounting.Dtos;
using FluentValidation;

namespace Vortex.Application.Features.ElectronicAccounting.Validators;

public class CreateAccountingAccountValidator : AbstractValidator<CreateAccountingAccountRequest>
{
    private static readonly string[] ValidAccountTypes = { "ACTIVO", "PASIVO", "CAPITAL", "RESULTADOS_DEUDORAS", "RESULTADOS_ACREEDORAS", "ORDEN" };
    private static readonly string[] ValidNatures = { "DEUDORA", "ACREEDORA" };

    public CreateAccountingAccountValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.AccountNumber).NotEmpty().WithMessage("El número de cuenta contable es obligatorio.")
            .MaximumLength(50).WithMessage("El número de cuenta no debe exceder 50 caracteres.");
        RuleFor(x => x.AccountName).NotEmpty().WithMessage("El nombre de la cuenta contable es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre no debe exceder 150 caracteres.");
        RuleFor(x => x.AccountType).Must(t => ValidAccountTypes.Contains(t.ToUpperInvariant()))
            .WithMessage("Tipo de cuenta inválido. Opciones: ACTIVO, PASIVO, CAPITAL, RESULTADOS_DEUDORAS, RESULTADOS_ACREEDORAS, ORDEN.");
        RuleFor(x => x.Nature).Must(n => ValidNatures.Contains(n.ToUpperInvariant()))
            .WithMessage("Naturaleza inválida. Opciones: DEUDORA, ACREEDORA.");
        RuleFor(x => x.Level).InclusiveBetween(1, 5).WithMessage("El nivel de cuenta debe estar entre 1 y 5.");
    }
}

public class CreateJournalVoucherItemValidator : AbstractValidator<CreateJournalVoucherItemRequest>
{
    private static readonly string[] ValidMovements = { "CARGO", "ABONO" };

    public CreateJournalVoucherItemValidator()
    {
        RuleFor(x => x.LineNumber).GreaterThan(0).WithMessage("El número de partida debe ser mayor a 0.");
        RuleFor(x => x.AccountId).GreaterThan(0).WithMessage("La cuenta contable es obligatoria.");
        RuleFor(x => x.MovementType).Must(m => ValidMovements.Contains(m.ToUpperInvariant()))
            .WithMessage("Tipo de movimiento inválido. Debe ser CARGO o ABONO.");
        RuleFor(x => x.Concept).NotEmpty().WithMessage("El concepto de la partida es obligatorio.");
        RuleFor(x => x)
            .Must(x => (x.DebitAmount > 0 && x.CreditAmount == 0) || (x.CreditAmount > 0 && x.DebitAmount == 0))
            .WithMessage("Cada partida debe tener un importe mayor a 0 exclusivamente en Cargo o en Abono.");
    }
}

public class CreateJournalVoucherValidator : AbstractValidator<CreateJournalVoucherRequest>
{
    private static readonly string[] ValidVoucherTypes = { "DIARIO", "INGRESOS", "EGRESOS", "ORDEN" };

    public CreateJournalVoucherValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.FiscalYear).InclusiveBetween(2000, 2100).WithMessage("El ejercicio fiscal debe ser válido.");
        RuleFor(x => x.PeriodNumber).InclusiveBetween(1, 13).WithMessage("El periodo debe estar entre 1 (enero) y 13 (cierre anual).");
        RuleFor(x => x.VoucherType).Must(t => ValidVoucherTypes.Contains(t.ToUpperInvariant()))
            .WithMessage("Tipo de póliza inválido. Debe ser DIARIO, INGRESOS, EGRESOS u ORDEN.");
        RuleFor(x => x.Folio).GreaterThan(0).WithMessage("El folio debe ser mayor a 0.");
        RuleFor(x => x.Concept).NotEmpty().WithMessage("El concepto de la póliza es obligatorio.")
            .MaximumLength(500).WithMessage("El concepto no debe exceder 500 caracteres.");
        RuleFor(x => x.Items).NotNull().Must(i => i != null && i.Count >= 2)
            .WithMessage("La póliza debe contener al menos 2 partidas (un cargo y un abono).");
        RuleForEach(x => x.Items).SetValidator(new CreateJournalVoucherItemValidator());
    }
}

public class ChangeAccountingPeriodStatusValidator : AbstractValidator<ChangeAccountingPeriodStatusRequest>
{
    private static readonly string[] ValidStatuses = { "ABIERTO", "CERRADO" };

    public ChangeAccountingPeriodStatusValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.FiscalYear).InclusiveBetween(2000, 2100).WithMessage("Ejercicio fiscal inválido.");
        RuleFor(x => x.PeriodNumber).InclusiveBetween(1, 13).WithMessage("Periodo inválido (1-13).");
        RuleFor(x => x.TargetStatus).Must(s => ValidStatuses.Contains(s.ToUpperInvariant()))
            .WithMessage("Estatus inválido. Debe ser ABIERTO o CERRADO.");
        RuleFor(x => x.User).NotEmpty().WithMessage("El usuario responsable es obligatorio.");
    }
}

public class GenerateSatXmlValidator : AbstractValidator<GenerateSatXmlRequest>
{
    private static readonly string[] ValidXmlTypes = { "CATALOGO_CUENTAS", "BALANZA_COMPROBACION", "POLIZAS_PERIODO" };

    public GenerateSatXmlValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.FiscalYear).InclusiveBetween(2000, 2100).WithMessage("Ejercicio fiscal inválido.");
        RuleFor(x => x.PeriodNumber).InclusiveBetween(1, 13).WithMessage("Periodo inválido (1-13).");
        RuleFor(x => x.XmlType).Must(t => ValidXmlTypes.Contains(t.ToUpperInvariant()))
            .WithMessage("Tipo de XML inválido. Opciones: CATALOGO_CUENTAS, BALANZA_COMPROBACION, POLIZAS_PERIODO.");
        RuleFor(x => x.Rfc).NotEmpty().Length(12, 13).WithMessage("El RFC debe tener entre 12 y 13 caracteres.");
    }
}
