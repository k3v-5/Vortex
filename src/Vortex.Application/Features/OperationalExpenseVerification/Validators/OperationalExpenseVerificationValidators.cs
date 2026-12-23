using Vortex.Application.Features.OperationalExpenseVerification.Dtos;
using FluentValidation;

namespace Vortex.Application.Features.OperationalExpenseVerification.Validators;

public class CreateExpenseToVerifyVoucherValidator : AbstractValidator<CreateExpenseToVerifyVoucherRequest>
{
    public CreateExpenseToVerifyVoucherValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.EmployeeCode).NotEmpty().MaximumLength(30);
        RuleFor(x => x.EmployeeName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.DepositReferenceFolio).NotEmpty().MaximumLength(80);
        RuleFor(x => x.ExpenseCategory).NotEmpty().MaximumLength(50);
        RuleFor(x => x.CurrencyCodeB1).NotEmpty().MaximumLength(10);
        RuleFor(x => x.AdvancedAmount).GreaterThan(0m);
    }
}

public class RegisterVerifiedExpenseReceiptValidator : AbstractValidator<RegisterVerifiedExpenseReceiptRequest>
{
    public RegisterVerifiedExpenseReceiptValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.ExpenseToVerifyVoucherId).NotEmpty();
        RuleFor(x => x.VendorRfc).NotEmpty().MaximumLength(20);
        RuleFor(x => x.VendorName).NotEmpty().MaximumLength(180);
        RuleFor(x => x.DocumentType).NotEmpty().MaximumLength(40);
        RuleFor(x => x.DocumentFolio).NotEmpty().MaximumLength(80);
        RuleFor(x => x.SubtotalAmount).GreaterThan(0m);
        RuleFor(x => x.VatRatePercent).GreaterThanOrEqualTo(0m).LessThanOrEqualTo(100m);
    }
}

public class UpsertCfdiAutoKeywordRuleValidator : AbstractValidator<UpsertCfdiAutoKeywordRuleRequest>
{
    public UpsertCfdiAutoKeywordRuleValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.RuleCode).NotEmpty().MaximumLength(40);
        RuleFor(x => x.KeywordPattern).NotEmpty().MaximumLength(120);
        RuleFor(x => x.ExpenseTypeClassification).NotEmpty().MaximumLength(80);
        RuleFor(x => x.LedgerAccountCode).NotEmpty().MaximumLength(40);
        RuleFor(x => x.MaxAutoApproveAmountMxn).GreaterThan(0m);
    }
}

public class CreateYardMovementExpenseTypeValidator : AbstractValidator<CreateYardMovementExpenseTypeRequest>
{
    public CreateYardMovementExpenseTypeValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.YardExpenseCode).NotEmpty().MaximumLength(30);
        RuleFor(x => x.ExpenseName).NotEmpty().MaximumLength(120);
        RuleFor(x => x.YardLocationName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.DefaultTariffAmount).GreaterThan(0m);
        RuleFor(x => x.LedgerAccountCode).NotEmpty().MaximumLength(40);
    }
}

public class ConvertPendingBalanceToAgreementValidator : AbstractValidator<ConvertPendingBalanceToAgreementRequest>
{
    public ConvertPendingBalanceToAgreementValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.ExpenseToVerifyVoucherId).NotEmpty();
        RuleFor(x => x.DeductionFrequency).NotEmpty().MaximumLength(40);
        RuleFor(x => x.TotalInstallmentsCount).GreaterThan(0).LessThanOrEqualTo(48);
        RuleFor(x => x.AuthorizedByUser).NotEmpty().MaximumLength(100);
    }
}
