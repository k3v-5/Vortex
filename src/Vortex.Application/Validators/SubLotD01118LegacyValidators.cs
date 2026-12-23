using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public sealed class GenerateUserTrafficExpenseAuthorizationLegacyRequestValidator
    : AbstractValidator<GenerateUserTrafficExpenseAuthorizationLegacyRequest>
{
    public GenerateUserTrafficExpenseAuthorizationLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.CurrentFilterStatus).NotEmpty().MaximumLength(30);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Items).NotNull();
        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.Id).GreaterThan(0);
            item.RuleFor(i => i.OriginCode)
                .NotEmpty()
                .Must(code => code is "GC" or "AN")
                .WithMessage("El origen debe ser 'GC' o 'AN'.");
        });
    }
}

public sealed class CreateSettlementModificationAuthorizationLegacyRequestValidator
    : AbstractValidator<CreateSettlementModificationAuthorizationLegacyRequest>
{
    public CreateSettlementModificationAuthorizationLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.SettlementId).GreaterThan(0);
        RuleFor(x => x.OperatorId).GreaterThan(0);
        RuleFor(x => x.OperatorFullName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.ConceptId).GreaterThanOrEqualTo(0);
        RuleFor(x => x.ConceptDescription).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Comments).MaximumLength(300);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public sealed class ResolveSettlementModificationAuthorizationLegacyRequestValidator
    : AbstractValidator<ResolveSettlementModificationAuthorizationLegacyRequest>
{
    public ResolveSettlementModificationAuthorizationLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.Status)
            .NotEmpty()
            .Must(s => s is "AUTORIZADO" or "DENEGADO")
            .WithMessage("El estatus debe ser AUTORIZADO o DENEGADO.");
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public sealed class SavePartnerSettlementAuthorizationRecordLegacyRequestValidator
    : AbstractValidator<SavePartnerSettlementAuthorizationRecordLegacyRequest>
{
    public SavePartnerSettlementAuthorizationRecordLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.BaseId).GreaterThan(0);
        RuleFor(x => x.BaseName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.PartnerId).GreaterThan(0);
        RuleFor(x => x.PartnerName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Concept).MaximumLength(300);
        RuleFor(x => x.TripBitacoras).MaximumLength(500);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public sealed class AuthorizePartnerSettlementsBatchLegacyRequestValidator
    : AbstractValidator<AuthorizePartnerSettlementsBatchLegacyRequest>
{
    public AuthorizePartnerSettlementsBatchLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.SettlementIds).NotNull().NotEmpty().WithMessage("Debe seleccionar al menos 1 registro.");
        RuleForEach(x => x.SettlementIds).GreaterThan(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public sealed class DeauthorizePartnerSettlementByIdLegacyRequestValidator
    : AbstractValidator<DeauthorizePartnerSettlementByIdLegacyRequest>
{
    public DeauthorizePartnerSettlementByIdLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.SettlementId).GreaterThan(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public sealed class BatchWorkerTerminationRequestLegacyDtoValidator
    : AbstractValidator<BatchWorkerTerminationRequestLegacyDto>
{
    public BatchWorkerTerminationRequestLegacyDtoValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.RequestIds).NotNull();
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public sealed class DeleteSingleWorkerTerminationRequestLegacyDtoValidator
    : AbstractValidator<DeleteSingleWorkerTerminationRequestLegacyDto>
{
    public DeleteSingleWorkerTerminationRequestLegacyDtoValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public sealed class SavePrintableTripBitacoraLegacyRequestValidator
    : AbstractValidator<SavePrintableTripBitacoraLegacyRequest>
{
    public SavePrintableTripBitacoraLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.AssignmentOrderId).GreaterThan(0);
        RuleFor(x => x.BitacoraFolio).NotEmpty().MaximumLength(50);
        RuleFor(x => x.UnitCode).NotEmpty().MaximumLength(50);
        RuleFor(x => x.OperatorName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.HelperName).MaximumLength(200);
        RuleFor(x => x.DieselLiters).GreaterThanOrEqualTo(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Items).NotNull();
        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.ItemCategory).NotEmpty().MaximumLength(40);
            item.RuleFor(i => i.Kilometers).GreaterThanOrEqualTo(0);
        });
    }
}
