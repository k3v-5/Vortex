using Vortex.Application.Features.Accounting.Dtos;
using FluentValidation;

namespace Vortex.Application.Features.Accounting.Validators;

public class CreateSapAccountConceptValidator : AbstractValidator<CreateSapAccountConceptRequest>
{
    public CreateSapAccountConceptValidator()
    {
        RuleFor(x => x.ConceptCode).NotEmpty().MaximumLength(50);
        RuleFor(x => x.ConceptName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.SapAccountCode).NotEmpty().MaximumLength(100);
        RuleFor(x => x.AccountType).NotEmpty().Must(t => t is "ACTIVO" or "PASIVO" or "CAPITAL" or "INGRESO" or "GASTO");
    }
}

public class CreateAccountingPeriodValidator : AbstractValidator<CreateAccountingPeriodRequest>
{
    public CreateAccountingPeriodValidator()
    {
        RuleFor(x => x.FiscalYear).InclusiveBetween(2000, 2100);
        RuleFor(x => x.PeriodMonth).InclusiveBetween(1, 13); 
        RuleFor(x => x.PeriodName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.EndDateUtc).GreaterThanOrEqualTo(x => x.StartDateUtc);
    }
}

public class CreateInProcessVoucherValidator : AbstractValidator<CreateInProcessVoucherRequest>
{
    public CreateInProcessVoucherValidator()
    {
        RuleFor(x => x.VoucherFolio).NotEmpty().MaximumLength(50);
        RuleFor(x => x.VoucherType).NotEmpty().Must(t => t is "DIARIO" or "INGRESO" or "EGRESO");
        RuleFor(x => x.TotalDebitMxn).GreaterThanOrEqualTo(0);
        RuleFor(x => x.TotalCreditMxn).GreaterThanOrEqualTo(0);
        RuleFor(x => x.ConceptDescription).NotEmpty().MaximumLength(500);
    }
}

public class CreateCorporateBudgetValidator : AbstractValidator<CreateCorporateBudgetRequest>
{
    public CreateCorporateBudgetValidator()
    {
        RuleFor(x => x.FiscalYear).InclusiveBetween(2000, 2100);
        RuleFor(x => x.AccountCode).NotEmpty().MaximumLength(100);
        RuleFor(x => x.CostCenterCode).NotEmpty().MaximumLength(100);
        RuleFor(x => x.AllocatedBudgetMxn).GreaterThan(0);
    }
}

public class ExecuteInterAccountTransferValidator : AbstractValidator<ExecuteInterAccountTransferRequest>
{
    public ExecuteInterAccountTransferValidator()
    {
        RuleFor(x => x.TransferFolio).NotEmpty().MaximumLength(50);
        RuleFor(x => x.SourceBankAccountId).GreaterThan(0);
        RuleFor(x => x.DestinationBankAccountId).GreaterThan(0);
        RuleFor(x => x.TransferAmountMxn).GreaterThan(0);
        RuleFor(x => x.BankingReference).NotEmpty().MaximumLength(100);
    }
}

public class CreateFinancialBillingCutoffValidator : AbstractValidator<CreateFinancialBillingCutoffRequest>
{
    public CreateFinancialBillingCutoffValidator()
    {
        RuleFor(x => x.CutoffFolio).NotEmpty().MaximumLength(50);
        RuleFor(x => x.CutoffType).NotEmpty().Must(t => t is "SEMANAL" or "QUINCENAL" or "MENSUAL");
        RuleFor(x => x.TotalBilledMxn).GreaterThanOrEqualTo(0);
    }
}

public class RegisterLogisticsAgingBalanceValidator : AbstractValidator<RegisterLogisticsAgingBalanceRequest>
{
    public RegisterLogisticsAgingBalanceValidator()
    {
        RuleFor(x => x.ClientId).GreaterThan(0);
        RuleFor(x => x.InvoiceFolio).NotEmpty().MaximumLength(50);
        RuleFor(x => x.FiscalUuid).NotEmpty().Length(36);
        RuleFor(x => x.TotalAmountMxn).GreaterThan(0);
        RuleFor(x => x.CurrentBalanceMxn).GreaterThanOrEqualTo(0);
    }
}

public class CreateCorporateExpenseCardValidator : AbstractValidator<CreateCorporateExpenseCardRequest>
{
    public CreateCorporateExpenseCardValidator()
    {
        RuleFor(x => x.CardNumberMasked).NotEmpty().MaximumLength(30);
        RuleFor(x => x.BankOrVendorName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.CreditLimitMxn).GreaterThan(0);
    }
}

public class AssignExpenseCardValidator : AbstractValidator<AssignExpenseCardRequest>
{
    public AssignExpenseCardValidator()
    {
        RuleFor(x => x.CardId).GreaterThan(0);
        RuleFor(x => x.EmployeeId).GreaterThan(0);
        RuleFor(x => x.DailySpendingLimitMxn).GreaterThan(0);
    }
}

public class CloseAccountingPeriodValidator : AbstractValidator<CloseAccountingPeriodRequest>
{
    public CloseAccountingPeriodValidator()
    {
        RuleFor(x => x.PeriodId).GreaterThan(0);
        RuleFor(x => x.ClosedBy).NotEmpty().MaximumLength(100);
    }
}

public class PostAccountingVoucherValidator : AbstractValidator<PostAccountingVoucherRequest>
{
    public PostAccountingVoucherValidator()
    {
        RuleFor(x => x.VoucherId).GreaterThan(0);
        RuleFor(x => x.ApprovedBy).NotEmpty().MaximumLength(100);
    }
}

public class SaveLegacySapConceptRequestValidator : AbstractValidator<SaveLegacySapConceptRequest>
{
    public SaveLegacySapConceptRequestValidator()
    {
        RuleFor(x => x.AccountType)
            .Must(t => !string.IsNullOrWhiteSpace(t))
            .WithMessage("El tipo de concepto es obligatorio");

        RuleFor(x => x.ConceptCode)
            .Must(c => !string.IsNullOrWhiteSpace(c))
            .WithMessage("El codigo es obligatorio");

        RuleFor(x => x.ConceptName)
            .Must(n => !string.IsNullOrWhiteSpace(n))
            .WithMessage("El campo descripcion es obligatorio");
    }
}
