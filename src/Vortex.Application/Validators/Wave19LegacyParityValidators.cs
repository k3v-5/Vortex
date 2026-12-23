using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public sealed class PasswordRecoveryOrRegisterWave19RequestValidator : AbstractValidator<PasswordRecoveryOrRegisterWave19Request>
{
    public PasswordRecoveryOrRegisterWave19RequestValidator()
    {
        RuleFor(x => x.UserNameOrEmail).NotEmpty().MaximumLength(150);
    }
}

public sealed class DocumentScaleIsoWave19RequestValidator : AbstractValidator<DocumentScaleIsoWave19Request>
{
    public DocumentScaleIsoWave19RequestValidator()
    {
        RuleFor(x => x.RecordKind).NotEmpty().MaximumLength(40);
        RuleFor(x => x.ReferenceFolio).NotEmpty().MaximumLength(60);
    }
}

public sealed class ClientStampingRequirementWave19RequestValidator : AbstractValidator<ClientStampingRequirementWave19Request>
{
    public ClientStampingRequirementWave19RequestValidator()
    {
        RuleFor(x => x.CustomerId).GreaterThan(0);
        RuleFor(x => x.BeneficiarySubType)
            .NotEmpty()
            .WithMessage("Por favor seleccione el subtipo de beneficiario.");
    }
}

public sealed class ReviewPettyCashOrTravelVouchersWave19RequestValidator : AbstractValidator<ReviewPettyCashOrTravelVouchersWave19Request>
{
    public ReviewPettyCashOrTravelVouchersWave19RequestValidator()
    {
        RuleFor(x => x.ModuleKind).NotEmpty().MaximumLength(40);
        RuleFor(x => x.SelectedRecordIds)
            .NotEmpty()
            .WithMessage("No se seleccionó ningun regristro.");
    }
}

public sealed class YardExitWave19RequestValidator : AbstractValidator<YardExitWave19Request>
{
    public YardExitWave19RequestValidator()
    {
        RuleFor(x => x.YardLocationId).GreaterThan(0);
        RuleFor(x => x.ActionType).NotEmpty().MaximumLength(20);
    }
}

public sealed class BitacoraTrackingStatusWave19RequestValidator : AbstractValidator<BitacoraTrackingStatusWave19Request>
{
    public BitacoraTrackingStatusWave19RequestValidator()
    {
        RuleFor(x => x.TripLogId).GreaterThan(0);
        RuleFor(x => x.StageAction).NotEmpty().MaximumLength(30);
    }
}
