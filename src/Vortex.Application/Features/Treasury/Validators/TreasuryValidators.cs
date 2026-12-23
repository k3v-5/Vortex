using Vortex.Application.Features.Treasury.DTOs;
using Vortex.Common.Security;
using Vortex.Common.Validation;
using FluentValidation;

namespace Vortex.Application.Features.Treasury.Validators;

public class CreateBankAccountValidator : AbstractValidator<CreateBankAccountRequest>
{
    private static readonly string[] ValidAccountTypes =
        ["CHEQUES", "CONCENTRADORA", "DISPERSION_NOMINA", "GASTOS_VIAJE"];

    public CreateBankAccountValidator()
    {
        RuleFor(x => x.CompanyId)
            .GreaterThan(0).WithMessage("La empresa asociada es obligatoria.");

        RuleFor(x => x.BankName)
            .NotEmpty().WithMessage("El nombre del banco es obligatorio.")
            .MaximumLength(100);

        RuleFor(x => x.AccountNumber)
            .NotEmpty().WithMessage("El número de cuenta es obligatorio.")
            .MaximumLength(50);

        RuleFor(x => x.Clabe)
            .NotEmpty().WithMessage("La clave interbancaria (CLABE) es obligatoria.")
            .Length(18).WithMessage("La CLABE interbancaria debe tener exactamente 18 dígitos numéricos.")
            .Matches(@"^\d{18}$").WithMessage("La CLABE solo debe contener caracteres numéricos.");

        RuleFor(x => x.Alias)
            .NotEmpty().WithMessage("El alias de la cuenta es obligatorio.")
            .MaximumLength(150);

        RuleFor(x => x.AccountType)
            .Must(t => ValidAccountTypes.Contains(t?.ToUpperInvariant()))
            .WithMessage($"El tipo de cuenta debe ser uno de: {string.Join(", ", ValidAccountTypes)}.");
    }
}

public class CreateBankMovementValidator : AbstractValidator<CreateBankMovementRequest>
{
    private static readonly string[] ValidMovementTypes = ["INGRESO", "EGRESO"];
    private static readonly string[] ValidCategories =
        ["COBRO_CLIENTE", "PAGO_PROVEEDOR", "DISPERSION_NOMINA", "ANTICIPO_VIAJE", "PAGO_LIQUIDACION", "COMISION_BANCARIA", "TRANSFERENCIA"];

    public CreateBankMovementValidator()
    {
        RuleFor(x => x.CompanyId)
            .GreaterThan(0).WithMessage("La empresa asociada es obligatoria.");

        RuleFor(x => x.BankAccountId)
            .GreaterThan(0).WithMessage("La cuenta bancaria es obligatoria.");

        RuleFor(x => x.MovementType)
            .Must(t => ValidMovementTypes.Contains(t?.ToUpperInvariant()))
            .WithMessage("El tipo de movimiento debe ser 'INGRESO' o 'EGRESO'.");

        RuleFor(x => x.Category)
            .Must(c => ValidCategories.Contains(c?.ToUpperInvariant()))
            .WithMessage($"La categoría debe ser una de: {string.Join(", ", ValidCategories)}.");

        RuleFor(x => x.Amount)
            .GreaterThan(0m).WithMessage("El importe del movimiento bancario debe ser mayor a cero.");

        RuleFor(x => x.Concept)
            .NotEmpty().WithMessage("El concepto del movimiento es obligatorio.")
            .MaximumLength(250);

        RuleFor(x => x.ReferenceNumber)
            .NotEmpty().WithMessage("El número de referencia o clave de rastreo es obligatorio.")
            .MaximumLength(100);

        RuleFor(x => x.BeneficiaryRfc)
            .Must(rfc => string.IsNullOrWhiteSpace(rfc) || TaxValidationHelper.IsValidRfc(rfc))
            .WithMessage("El RFC del beneficiario o cliente no tiene un formato válido ante el SAT.");
    }
}

public class ReconcileBankMovementValidator : AbstractValidator<ReconcileBankMovementRequest>
{
    public ReconcileBankMovementValidator()
    {
        RuleFor(x => x.BankStatementFolio)
            .NotEmpty().WithMessage("El folio de estado de cuenta bancario es obligatorio.")
            .MaximumLength(50);

        RuleFor(x => x.BankStatementDateUtc)
            .NotEmpty().WithMessage("La fecha del estado de cuenta es obligatoria.")
            .LessThanOrEqualTo(DateTime.UtcNow.AddDays(1)).WithMessage("La fecha del estado de cuenta no puede ser futura.");
    }
}

public class CreatePaymentComplementValidator : AbstractValidator<CreatePaymentComplementRequest>
{
    private static readonly string[] ValidPaymentForms =
        ["01", "02", "03", "04", "28", "99"];

    public CreatePaymentComplementValidator()
    {
        RuleFor(x => x.CompanyId)
            .GreaterThan(0).WithMessage("La empresa emisora es obligatoria.");

        RuleFor(x => x.ClientId)
            .GreaterThan(0).WithMessage("El cliente receptor es obligatorio.");

        RuleFor(x => x.ClientRfc)
            .NotEmpty().WithMessage("El RFC del cliente receptor es obligatorio.")
            .Must(TaxValidationHelper.IsValidRfc).WithMessage("El RFC del receptor no cumple con el formato oficial del SAT.");

        RuleFor(x => x.ClientBusinessName)
            .NotEmpty().WithMessage("La razón social del receptor es obligatoria.")
            .MaximumLength(200);

        RuleFor(x => x.PaymentForm)
            .Must(f => ValidPaymentForms.Contains(f))
            .WithMessage("La forma de pago SAT no es válida (ej. 03 Transferencia, 01 Efectivo, 02 Cheque).");

        RuleFor(x => x.RelatedDocuments)
            .NotNull().WithMessage("Debe incluir al menos una factura relacionada.")
            .Must(docs => docs != null && docs.Count > 0)
            .WithMessage("Se requiere al menos un documento relacionado para emitir el complemento de pago.");

        RuleForEach(x => x.RelatedDocuments).SetValidator(new PaymentComplementDocItemValidator());
    }
}

public class PaymentComplementDocItemValidator : AbstractValidator<PaymentComplementDocItemRequest>
{
    public PaymentComplementDocItemValidator()
    {
        RuleFor(x => x.RelatedInvoiceId)
            .GreaterThan(0).WithMessage("El ID de la factura relacionada es obligatorio.");

        RuleFor(x => x.InstallmentNumber)
            .GreaterThan(0).WithMessage("El número de parcialidad debe ser al menos 1.");

        RuleFor(x => x.PreviousBalanceAmount)
            .GreaterThan(0m).WithMessage("El saldo anterior debe ser mayor a cero.");

        RuleFor(x => x.PaidAmount)
            .GreaterThan(0m).WithMessage("El importe pagado debe ser mayor a cero.")
            .LessThanOrEqualTo(x => x.PreviousBalanceAmount)
            .WithMessage("El importe pagado no puede exceder el saldo anterior.");
    }
}
