using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class CompletePositionalChecklistLegacyRequestValidator : AbstractValidator<CompletePositionalChecklistLegacyRequest>
{
    public CompletePositionalChecklistLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.ChecklistTemplateId).GreaterThan(0);
        RuleFor(x => x.FormDataJson).NotEmpty();
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class VendorInvoiceBrowserFilterLegacyRequestValidator : AbstractValidator<VendorInvoiceBrowserFilterLegacyRequest>
{
    public VendorInvoiceBrowserFilterLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
    }
}

public class DepositCollectionApplicationFilterLegacyRequestValidator : AbstractValidator<DepositCollectionApplicationFilterLegacyRequest>
{
    public DepositCollectionApplicationFilterLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
    }
}

public class UpsertLegacyBankReconciliationHeaderRequestValidator : AbstractValidator<UpsertLegacyBankReconciliationHeaderRequest>
{
    public UpsertLegacyBankReconciliationHeaderRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.BankAccountId).GreaterThan(0);
        RuleFor(x => x.PeriodYear).InclusiveBetween(2000, 2100);
        RuleFor(x => x.PeriodMonth).InclusiveBetween(1, 12);
        RuleFor(x => x.PeriodEndDateUtc).GreaterThanOrEqualTo(x => x.PeriodStartDateUtc);
        RuleFor(x => x.ConciliationType).NotEmpty().Must(t => t == "TEMPORAL" || t == "DEFINITIVA");
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class LegacyBankReconciliationFilterRequestValidator : AbstractValidator<LegacyBankReconciliationFilterRequest>
{
    public LegacyBankReconciliationFilterRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
    }
}

public class AttachBankReconciliationDossierDocRequestValidator : AbstractValidator<AttachBankReconciliationDossierDocRequest>
{
    private static readonly string[] AllowedTypes = ["CARATULA", "ANEXO1", "ANEXO2", "ANEXO3", "ANEXO4"];

    public AttachBankReconciliationDossierDocRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.BankReconciliationRecordId).GreaterThan(0);
        RuleFor(x => x.DocumentType).NotEmpty().Must(t => System.Array.Exists(AllowedTypes, a => a == t.Trim().ToUpperInvariant()))
            .WithMessage("DocumentType debe ser CARATULA, ANEXO1, ANEXO2, ANEXO3 o ANEXO4.");
        RuleFor(x => x.DocumentTitle).NotEmpty().MaximumLength(200);
        RuleFor(x => x.FileChecksumSha256).NotEmpty().MaximumLength(128);
        RuleFor(x => x.DocumentSizeBytes).GreaterThan(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class BankReconciliationActionByIdRequestValidator : AbstractValidator<BankReconciliationActionByIdRequest>
{
    public BankReconciliationActionByIdRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.BankReconciliationRecordId).GreaterThan(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class UnreconcileBankMatchLegacyRequestValidator : AbstractValidator<UnreconcileBankMatchLegacyRequest>
{
    public UnreconcileBankMatchLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.BankReconciliationRecordId).GreaterThan(0);
        RuleFor(x => x.BankStatementItemId).GreaterThan(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class DeleteBankReconciliationStatementDayRequestValidator : AbstractValidator<DeleteBankReconciliationStatementDayRequest>
{
    public DeleteBankReconciliationStatementDayRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.BankReconciliationRecordId).GreaterThan(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class MonthlyTollPayableReconciliationFilterLegacyRequestValidator : AbstractValidator<MonthlyTollPayableReconciliationFilterLegacyRequest>
{
    public MonthlyTollPayableReconciliationFilterLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
    }
}

public class CreateOrRecalculateMonthlyTollPayableReconciliationRequestValidator : AbstractValidator<CreateOrRecalculateMonthlyTollPayableReconciliationRequest>
{
    public CreateOrRecalculateMonthlyTollPayableReconciliationRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.TagProvider).NotEmpty().MaximumLength(60);
        RuleFor(x => x.PeriodEndDateUtc).GreaterThanOrEqualTo(x => x.PeriodStartDateUtc);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class AuthorizeMonthlyTollPayableDiscrepancyRequestValidator : AbstractValidator<AuthorizeMonthlyTollPayableDiscrepancyRequest>
{
    public AuthorizeMonthlyTollPayableDiscrepancyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.ReconciliationId).GreaterThan(0);
        RuleFor(x => x.Notes).NotEmpty().MaximumLength(500);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}
