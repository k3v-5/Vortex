using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class GeneralBalanceSheetFilterRequestValidator : AbstractValidator<GeneralBalanceSheetFilterRequest>
{
    public GeneralBalanceSheetFilterRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a 0.");
        RuleFor(x => x.FiscalYear).InclusiveBetween(2000, 2100).WithMessage("El ejercicio fiscal debe estar entre 2000 y 2100.");
        RuleFor(x => x.MonthNumber).InclusiveBetween(1, 12).When(x => x.MonthNumber.HasValue).WithMessage("El mes debe estar entre 1 y 12.");
    }
}

public class GeneralBalanceSheetPeriodFilterRequestValidator : AbstractValidator<GeneralBalanceSheetPeriodFilterRequest>
{
    public GeneralBalanceSheetPeriodFilterRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a 0.");
        RuleFor(x => x.FiscalYear).InclusiveBetween(2000, 2100).When(x => x.FiscalYear.HasValue).WithMessage("El ejercicio fiscal debe estar entre 2000 y 2100.");
    }
}

public class CloseBalanceSheetPeriodRequestValidator : AbstractValidator<CloseBalanceSheetPeriodRequest>
{
    public CloseBalanceSheetPeriodRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a 0.");
        RuleFor(x => x.PeriodId).GreaterThan(0).WithMessage("El identificador del período debe ser mayor a 0.");
        RuleFor(x => x.ClosedBy).NotEmpty().MaximumLength(100).WithMessage("El usuario que cierra el período es obligatorio.");
    }
}

public class SatTrialBalanceFilterRequestValidator : AbstractValidator<SatTrialBalanceFilterRequest>
{
    public SatTrialBalanceFilterRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a 0.");
        RuleFor(x => x.FiscalYear).InclusiveBetween(2000, 2100).WithMessage("El ejercicio fiscal debe estar entre 2000 y 2100.");
        RuleFor(x => x.MonthNumber).InclusiveBetween(1, 13).WithMessage("El mes de balanza debe estar entre 1 y 13 (incluyendo mes 13 de ajuste).");
    }
}

public class TreasuryBankAccountFilterRequestValidator : AbstractValidator<TreasuryBankAccountFilterRequest>
{
    public TreasuryBankAccountFilterRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a 0.");
    }
}

public class CreateTreasuryBankAccountRequestValidator : AbstractValidator<CreateTreasuryBankAccountRequest>
{
    public CreateTreasuryBankAccountRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a 0.");
        RuleFor(x => x.BankId).GreaterThan(0).WithMessage("El banco es obligatorio.");
        RuleFor(x => x.AccountNumber).NotEmpty().MaximumLength(50).WithMessage("El número de cuenta bancaria es obligatorio.");
        RuleFor(x => x.Clabe).MaximumLength(20).WithMessage("La CLABE interbancaria no puede exceder 20 dígitos.");
        RuleFor(x => x.Currency).NotEmpty().MaximumLength(10).WithMessage("La moneda es obligatoria.");
    }
}

public class UpdateTreasuryBankAccountRequestValidator : AbstractValidator<UpdateTreasuryBankAccountRequest>
{
    public UpdateTreasuryBankAccountRequestValidator()
    {
        RuleFor(x => x.BankContactName).MaximumLength(150);
        RuleFor(x => x.ContactPhone).MaximumLength(50);
        RuleFor(x => x.Comments).MaximumLength(250);
    }
}

public class TreasuryBankStatementFilterRequestValidator : AbstractValidator<TreasuryBankStatementFilterRequest>
{
    public TreasuryBankStatementFilterRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a 0.");
    }
}

public class TreasuryImportBankStatementBatchRequestValidator : AbstractValidator<TreasuryImportBankStatementBatchRequest>
{
    public TreasuryImportBankStatementBatchRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a 0.");
        RuleFor(x => x.BankAccountNumber).NotEmpty().MaximumLength(50).WithMessage("El número de cuenta bancaria es obligatorio.");
        RuleFor(x => x.Items).NotNull().Must(items => items != null && items.Count > 0).WithMessage("Debe incluir al menos un movimiento de estado de cuenta.");
    }
}

public class TreasuryBankTransactionFilterRequestValidator : AbstractValidator<TreasuryBankTransactionFilterRequest>
{
    public TreasuryBankTransactionFilterRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a 0.");
    }
}

public class CreateTreasuryBankTransactionRequestValidator : AbstractValidator<CreateTreasuryBankTransactionRequest>
{
    public CreateTreasuryBankTransactionRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a 0.");
        RuleFor(x => x.Amount).GreaterThan(0).WithMessage("El importe del movimiento bancario debe ser mayor a 0.");
        RuleFor(x => x.Concept).NotEmpty().MaximumLength(250).WithMessage("El concepto del movimiento es obligatorio.");
        RuleFor(x => x.OwnBankAccount).NotEmpty().MaximumLength(50).WithMessage("La cuenta bancaria propia es obligatoria.");
    }
}

public class ConciliateBankTransactionRequestValidator : AbstractValidator<ConciliateBankTransactionRequest>
{
    public ConciliateBankTransactionRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a 0.");
        RuleFor(x => x.TransactionId).GreaterThan(0).WithMessage("El identificador de transacción debe ser mayor a 0.");
        RuleFor(x => x.ConciliatedBy).NotEmpty().MaximumLength(100).WithMessage("El usuario de conciliación es obligatorio.");
    }
}
