using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

// L779 Validator
public class UpsertElectronicAccountingFiscalPeriodLegacyRequestValidator : AbstractValidator<UpsertElectronicAccountingFiscalPeriodLegacyRequest>
{
    public UpsertElectronicAccountingFiscalPeriodLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.FiscalYear).InclusiveBetween(2000, 2100);
        RuleFor(x => x.FiscalMonth).InclusiveBetween(1, 13);
        RuleFor(x => x.CompanyRfc).NotEmpty().MaximumLength(20);
        RuleFor(x => x.PeriodEndDateUtc).GreaterThanOrEqualTo(x => x.PeriodStartDateUtc);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

// L777 & L778 Validators
public class UpsertElectronicAccountingChartAccountLegacyRequestValidator : AbstractValidator<UpsertElectronicAccountingChartAccountLegacyRequest>
{
    public UpsertElectronicAccountingChartAccountLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.AccountNumber).NotEmpty().MaximumLength(60);
        RuleFor(x => x.AccountName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.AccountLevel).GreaterThan(0);
        RuleFor(x => x.AccountNature).NotEmpty().Must(n => n.Trim().ToUpperInvariant() is "D" or "A");
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class GenerateElectronicAccountingChartXmlLegacyRequestValidator : AbstractValidator<GenerateElectronicAccountingChartXmlLegacyRequest>
{
    public GenerateElectronicAccountingChartXmlLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.FiscalPeriodId).GreaterThan(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

// L776 Validator
public class GenerateAndSaveTrialBalanceXmlLegacyRequestValidator : AbstractValidator<GenerateAndSaveTrialBalanceXmlLegacyRequest>
{
    public GenerateAndSaveTrialBalanceXmlLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.FiscalPeriodId).GreaterThan(0);
        RuleFor(x => x.SendType).NotEmpty().Must(t => t.Trim().ToUpperInvariant() is "N" or "C");
        RuleFor(x => x.OutputFormat).NotEmpty().Must(f => f.Trim().ToUpperInvariant() is "XML" or "XLS");
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

// L780 & L781 Validators (legacy brwContabilidadElectronica_PolizaXML.aspx.cs L31-41)
public class UpsertElectronicAccountingPolicyHeaderLegacyRequestValidator : AbstractValidator<UpsertElectronicAccountingPolicyHeaderLegacyRequest>
{
    public UpsertElectronicAccountingPolicyHeaderLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.FiscalPeriodId).GreaterThan(0);
        RuleFor(x => x.RequestType).NotEmpty().Must(t => t.Trim().ToUpperInvariant() is "AF" or "FC" or "DE" or "OC");
        RuleFor(x => x.OrderNumber)
            .NotEmpty()
            .When(x => x.RequestType.Trim().ToUpperInvariant() is "AF" or "FC")
            .WithMessage("Num. Orden es requerido.");
        RuleFor(x => x.ProcessNumber)
            .NotEmpty()
            .When(x => x.RequestType.Trim().ToUpperInvariant() is "DE" or "OC")
            .WithMessage("Num. Tramite es requerido.");
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class AddElectronicAccountingPolicyEntryLegacyRequestValidator : AbstractValidator<AddElectronicAccountingPolicyEntryLegacyRequest>
{
    public AddElectronicAccountingPolicyEntryLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.PolicyHeaderId).GreaterThan(0);
        RuleFor(x => x.PolicyNumber).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Concept).NotEmpty().MaximumLength(300);
        RuleFor(x => x.AccountNumber).NotEmpty().MaximumLength(60);
        RuleFor(x => x.AccountName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.DebitAmount).GreaterThanOrEqualTo(0);
        RuleFor(x => x.CreditAmount).GreaterThanOrEqualTo(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class GenerateElectronicAccountingPolicyXmlLegacyRequestValidator : AbstractValidator<GenerateElectronicAccountingPolicyXmlLegacyRequest>
{
    public GenerateElectronicAccountingPolicyXmlLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.PolicyHeaderId).GreaterThan(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}
