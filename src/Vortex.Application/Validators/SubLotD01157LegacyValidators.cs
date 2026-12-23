using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public sealed class UpsertExternalEdiOrderLegacyRequestValidator : AbstractValidator<UpsertExternalEdiOrderLegacyRequest>
{
    public UpsertExternalEdiOrderLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.EdiReference).NotEmpty().MaximumLength(80);
        RuleFor(x => x.ClientName).NotEmpty().MaximumLength(180);
        RuleFor(x => x.OriginCity).NotEmpty().MaximumLength(120);
        RuleFor(x => x.DestinationCity).NotEmpty().MaximumLength(120);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public sealed class AuthorizeExternalEdiOrderLegacyRequestValidator : AbstractValidator<AuthorizeExternalEdiOrderLegacyRequest>
{
    public AuthorizeExternalEdiOrderLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.EdiOrderId).GreaterThan(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public sealed class RejectExternalEdiOrderLegacyRequestValidator : AbstractValidator<RejectExternalEdiOrderLegacyRequest>
{
    public RejectExternalEdiOrderLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.EdiOrderId).GreaterThan(0);
        RuleFor(x => x.RejectionReason).NotEmpty().WithMessage("Favor de registrar la razon de rechazo.").MaximumLength(300);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public sealed class RecordPettyCashStatementMovementLegacyRequestValidator : AbstractValidator<RecordPettyCashStatementMovementLegacyRequest>
{
    public RecordPettyCashStatementMovementLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.PettyCashBoxId).GreaterThan(0);
        RuleFor(x => x.PettyCashBoxName).NotEmpty().MaximumLength(120);
        RuleFor(x => x.Concept).NotEmpty().MaximumLength(80);
        RuleFor(x => x.RequesterName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.BeneficiaryName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.ChargeAmount).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.CreditAmount).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public sealed class SaveCrmExecutiveLegacyRequestValidator : AbstractValidator<SaveCrmExecutiveLegacyRequest>
{
    public SaveCrmExecutiveLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.ExecutiveName).NotEmpty().WithMessage("Es necesario capturar el Nombre del Ejecutivo.").MaximumLength(160);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public sealed class AssignCompanyToCrmExecutiveLegacyRequestValidator : AbstractValidator<AssignCompanyToCrmExecutiveLegacyRequest>
{
    public AssignCompanyToCrmExecutiveLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.CrmExecutiveId).GreaterThan(0);
        RuleFor(x => x.CommercialName).NotEmpty().MaximumLength(180);
        RuleFor(x => x.TaxRfc).NotEmpty().MaximumLength(20);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public sealed class RecordUnlinkedAuditedExpenseLegacyRequestValidator : AbstractValidator<RecordUnlinkedAuditedExpenseLegacyRequest>
{
    public RecordUnlinkedAuditedExpenseLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.ExpenseFolio).NotEmpty().MaximumLength(60);
        RuleFor(x => x.OperatorName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.TripFolio).NotEmpty().MaximumLength(60);
        RuleFor(x => x.ExpenseConcept).NotEmpty().MaximumLength(120);
        RuleFor(x => x.AuditedAmount).GreaterThan(0m);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public sealed class UpsertPendingOrderForMassDeleteLegacyRequestValidator : AbstractValidator<UpsertPendingOrderForMassDeleteLegacyRequest>
{
    public UpsertPendingOrderForMassDeleteLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.OrderId).GreaterThan(0);
        RuleFor(x => x.ClientName).NotEmpty().MaximumLength(180);
        RuleFor(x => x.AgreementId).GreaterThan(0);
        RuleFor(x => x.AgreementName).NotEmpty().MaximumLength(160);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public sealed class MassDeletePendingOrdersLegacyRequestValidator : AbstractValidator<MassDeletePendingOrdersLegacyRequest>
{
    public MassDeletePendingOrdersLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.OrderIds).NotEmpty();
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public sealed class UpsertCompanyFiscalProfileLegacyRequestValidator : AbstractValidator<UpsertCompanyFiscalProfileLegacyRequest>
{
    public UpsertCompanyFiscalProfileLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.LegalBusinessName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.TaxRfc).NotEmpty().MaximumLength(20);
        RuleFor(x => x.FiscalRegimeCode).NotEmpty().MaximumLength(20);
        RuleFor(x => x.CsdCertificateNumber).NotEmpty().MaximumLength(40);
        RuleFor(x => x.InvoiceSeries).NotEmpty().MaximumLength(20);
        RuleFor(x => x.CartaPorteSeries).NotEmpty().MaximumLength(20);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}
