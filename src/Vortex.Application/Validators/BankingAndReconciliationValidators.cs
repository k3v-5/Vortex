using System.Text.RegularExpressions;
using Vortex.Application.Dtos;
using FluentValidation;

namespace Vortex.Application.Validators;

public class UpsertBankingInstitutionValidator : AbstractValidator<UpsertBankingInstitutionDto>
{
    private static readonly Regex RfcRegex = new(@"^[A-Z&Ñ]{3,4}\d{6}[A-V1-9][A-Z1-9][0-9A]$", RegexOptions.Compiled | RegexOptions.IgnoreCase);

    public UpsertBankingInstitutionValidator()
    {
        RuleFor(x => x.BankCode)
            .NotEmpty().WithMessage("La clave de institución bancaria (SAT) es obligatoria.")
            .MaximumLength(10).WithMessage("La clave bancaria no debe exceder 10 caracteres.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre corto del banco es obligatorio.")
            .MaximumLength(100).WithMessage("El nombre corto no debe exceder 100 caracteres.");

        RuleFor(x => x.BusinessName)
            .NotEmpty().WithMessage("La razón social bancaria es obligatoria.")
            .MaximumLength(250).WithMessage("La razón social no debe exceder 250 caracteres.");

        RuleFor(x => x.Rfc)
            .NotEmpty().WithMessage("El RFC de la institución bancaria es obligatorio.")
            .Must(rfc => string.IsNullOrWhiteSpace(rfc) || RfcRegex.IsMatch(rfc))
            .WithMessage("El formato del RFC bancario no es válido ante el SAT.");
    }
}

public class UpsertCorporateBankAccountValidator : AbstractValidator<UpsertCorporateBankAccountDto>
{
    private static readonly Regex ClabeRegex = new(@"^\d{18}$", RegexOptions.Compiled);

    public UpsertCorporateBankAccountValidator()
    {
        RuleFor(x => x.BankId)
            .GreaterThan(0).WithMessage("Debe seleccionar una institución bancaria válida.");

        RuleFor(x => x.AccountNumber)
            .NotEmpty().WithMessage("El número de cuenta bancaria es obligatorio.")
            .MaximumLength(30).WithMessage("El número de cuenta no debe exceder 30 caracteres.");

        RuleFor(x => x.Clabe)
            .NotEmpty().WithMessage("La CLABE interbancaria es obligatoria.")
            .Must(clabe => string.IsNullOrWhiteSpace(clabe) || ClabeRegex.IsMatch(clabe))
            .WithMessage("La CLABE interbancaria debe componerse exactamente de 18 dígitos numéricos.");

        RuleFor(x => x.Currency)
            .NotEmpty().WithMessage("La moneda es obligatoria.")
            .Must(c => c == "MXN" || c == "USD")
            .WithMessage("La moneda de la cuenta debe ser 'MXN' o 'USD'.");

        RuleFor(x => x.Alias)
            .NotEmpty().WithMessage("El alias/nombre comercial de la cuenta es obligatorio.")
            .MaximumLength(100).WithMessage("El alias no debe exceder 100 caracteres.");

        RuleFor(x => x.AccountType)
            .NotEmpty().WithMessage("El tipo de cuenta es obligatorio.");

        RuleFor(x => x.AccountingAccount)
            .NotEmpty().WithMessage("La cuenta contable asociada es obligatoria para la partida doble.");
    }
}

public class ExecuteInterbankTransferValidator : AbstractValidator<ExecuteInterbankTransferDto>
{
    public ExecuteInterbankTransferValidator()
    {
        RuleFor(x => x.SourceBankAccountId)
            .GreaterThan(0).WithMessage("Debe seleccionar una cuenta bancaria de origen.");

        RuleFor(x => x.TargetBankAccountId)
            .GreaterThan(0).WithMessage("Debe seleccionar una cuenta bancaria de destino.");

        RuleFor(x => x)
            .Must(x => x.SourceBankAccountId != x.TargetBankAccountId)
            .WithMessage("La cuenta bancaria de origen no puede ser la misma que la cuenta de destino.");

        RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage("El monto a transferir debe ser mayor a cero.");

        RuleFor(x => x.ExchangeRate)
            .GreaterThan(0).WithMessage("El tipo de cambio debe ser superior a cero.");

        RuleFor(x => x.Concept)
            .NotEmpty().WithMessage("El concepto de la transferencia es obligatorio.")
            .MaximumLength(500).WithMessage("El concepto no debe exceder 500 caracteres.");
    }
}

public class RegisterTreasuryMovementValidator : AbstractValidator<RegisterTreasuryMovementDto>
{
    private static readonly string[] AllowedTypes = { "INGRESO", "EGRESO", "TRASPASO_SALIDA", "TRASPASO_ENTRADA", "CHEQUE", "COMISION_BANCARIA" };

    public RegisterTreasuryMovementValidator()
    {
        RuleFor(x => x.BankAccountId)
            .GreaterThan(0).WithMessage("La cuenta bancaria es obligatoria.");

        RuleFor(x => x.MovementType)
            .NotEmpty().WithMessage("El tipo de movimiento es obligatorio.")
            .Must(t => AllowedTypes.Contains(t))
            .WithMessage("El tipo de movimiento especificado no es válido.");

        RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage("El importe del movimiento debe ser superior a cero.");

        RuleFor(x => x.ExchangeRate)
            .GreaterThan(0).WithMessage("El tipo de cambio debe ser superior a cero.");

        RuleFor(x => x.Concept)
            .NotEmpty().WithMessage("El concepto del movimiento es obligatorio.")
            .MaximumLength(500).WithMessage("El concepto no debe exceder 500 caracteres.");
    }
}

public class OpenBankReconciliationPeriodValidator : AbstractValidator<OpenBankReconciliationPeriodDto>
{
    public OpenBankReconciliationPeriodValidator()
    {
        RuleFor(x => x.BankAccountId)
            .GreaterThan(0).WithMessage("Debe especificar una cuenta bancaria para conciliar.");

        RuleFor(x => x.Year)
            .InclusiveBetween(2000, 2100).WithMessage("El ejercicio anual debe estar entre 2000 y 2100.");

        RuleFor(x => x.Month)
            .InclusiveBetween(1, 12).WithMessage("El periodo mensual debe estar entre 1 y 12.");
    }
}
