using FluentValidation;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FleetMaster.Dtos;
using Vortex.Application.Features.FuelDiesel.Dtos;

namespace Vortex.Application.Validators;

public sealed class SubmitOrderNewChargeAuthWave04RequestValidator : AbstractValidator<SubmitOrderNewChargeAuthWave04Request>
{
    public SubmitOrderNewChargeAuthWave04RequestValidator()
    {
        RuleFor(x => x.FreightOrderId).GreaterThan(0);
        RuleFor(x => x.ConceptCode).NotEmpty().MaximumLength(64);
        RuleFor(x => x.ConceptDescription).NotEmpty().MaximumLength(250);
        RuleFor(x => x.Subtotal).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.VatPercentage).InclusiveBetween(0m, 100m);
    }
}

public sealed class UploadLoadPlanWave04RequestValidator : AbstractValidator<UploadLoadPlanWave04Request>
{
    public UploadLoadPlanWave04RequestValidator()
    {
        RuleFor(x => x.Rows).NotNull();
    }
}

public sealed class AddAssignmentRouteSegmentWave04RequestValidator : AbstractValidator<AddAssignmentRouteSegmentWave04Request>
{
    public AddAssignmentRouteSegmentWave04RequestValidator()
    {
        RuleFor(x => x.BitacoraId).GreaterThan(0);
        RuleFor(x => x.SegmentName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Kms).GreaterThanOrEqualTo(0m);
    }
}

public sealed class CreateSavingsLoanRequestWave04RequestValidator : AbstractValidator<CreateSavingsLoanRequestWave04Request>
{
    public CreateSavingsLoanRequestWave04RequestValidator()
    {
        RuleFor(x => x.EmployeeId).GreaterThan(0);
        RuleFor(x => x.PrincipalAmount).GreaterThan(0m);
        RuleFor(x => x.TermInstallmentsCount).GreaterThan(0);
        RuleFor(x => x.InterestRatePercentage).InclusiveBetween(0m, 100m);
    }
}

public sealed class UploadExternalCfdiWave04RequestValidator : AbstractValidator<UploadExternalCfdiWave04Request>
{
    public UploadExternalCfdiWave04RequestValidator()
    {
        RuleFor(x => x.UuidSat).NotEmpty().MaximumLength(64);
        RuleFor(x => x.RfcEmisor).NotEmpty().MaximumLength(20);
        RuleFor(x => x.RfcReceptor).NotEmpty().MaximumLength(20);
        RuleFor(x => x.Total).GreaterThanOrEqualTo(0m);
    }
}

public sealed class StampClassicCartaPorteWave04RequestValidator : AbstractValidator<StampClassicCartaPorteWave04Request>
{
    public StampClassicCartaPorteWave04RequestValidator()
    {
        RuleFor(x => x.CartaPorteId).GreaterThan(0);
    }
}

public sealed class FulfillRequisitionWave04RequestValidator : AbstractValidator<FulfillRequisitionWave04Request>
{
    public FulfillRequisitionWave04RequestValidator()
    {
        RuleFor(x => x.RequisitionId).GreaterThan(0);
        RuleFor(x => x.Items).NotEmpty();
    }
}

public sealed class ConfirmSelfConsumptionTransferWave04RequestValidator : AbstractValidator<ConfirmSelfConsumptionTransferWave04Request>
{
    public ConfirmSelfConsumptionTransferWave04RequestValidator()
    {
        RuleFor(x => x.TransferRequestId).GreaterThan(0);
        RuleFor(x => x.ConfirmedLiters).GreaterThan(0m);
    }
}

public sealed class ToggleVinBitacoraLinkWave04RequestValidator : AbstractValidator<ToggleVinBitacoraLinkWave04Request>
{
    public ToggleVinBitacoraLinkWave04RequestValidator()
    {
        RuleFor(x => x.LinkRecordId).GreaterThan(0);
    }
}

public sealed class UpdatePreBitacoraVinWave04RequestValidator : AbstractValidator<UpdatePreBitacoraVinWave04Request>
{
    public UpdatePreBitacoraVinWave04RequestValidator()
    {
        RuleFor(x => x.VinMasterId).GreaterThan(0);
    }
}

public sealed class DecideQuoteExpirationWave04RequestValidator : AbstractValidator<DecideQuoteExpirationWave04Request>
{
    public DecideQuoteExpirationWave04RequestValidator()
    {
        RuleFor(x => x.RequisitionId).GreaterThan(0);
        RuleFor(x => x.Action).NotEmpty().Must(a => a is "AUTHORIZE" or "DELETE");
    }
}

public sealed class MergeViaticosRequestsWave04RequestValidator : AbstractValidator<MergeViaticosRequestsWave04Request>
{
    public MergeViaticosRequestsWave04RequestValidator()
    {
        RuleFor(x => x.TargetAdvanceRequestId).GreaterThan(0);
        RuleFor(x => x.SourceAdvanceRequestIds).NotEmpty();
    }
}
