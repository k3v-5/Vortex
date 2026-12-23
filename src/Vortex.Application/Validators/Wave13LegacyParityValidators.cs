using System;
using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public sealed class AssignTrailerOrTeamWave13RequestValidator : AbstractValidator<AssignTrailerOrTeamWave13Request>
{
    public AssignTrailerOrTeamWave13RequestValidator()
    {
        RuleFor(x => x.AssignmentOrderId).GreaterThan(0);
        RuleFor(x => x.UnitId).GreaterThan(0);
        RuleFor(x => x.PrimaryDriverId).GreaterThan(0);
    }
}

public sealed class TripTrackingBitacoraWave13RequestValidator : AbstractValidator<TripTrackingBitacoraWave13Request>
{
    public TripTrackingBitacoraWave13RequestValidator()
    {
        RuleFor(x => x.AssignmentOrderId).GreaterThan(0);
        RuleFor(x => x.ActionType).NotEmpty().MaximumLength(60);
    }
}

public sealed class RelocateYardVinWave13RequestValidator : AbstractValidator<RelocateYardVinWave13Request>
{
    public RelocateYardVinWave13RequestValidator()
    {
        RuleFor(x => x.Vin).NotEmpty().MaximumLength(50);
        RuleFor(x => x.NewBlockName).NotEmpty().MaximumLength(50);
        RuleFor(x => x.NewRowName).NotEmpty().MaximumLength(50);
        RuleFor(x => x.NewStallName).NotEmpty().MaximumLength(50);
    }
}

public sealed class ManageFreightTariffChargeWave13RequestValidator : AbstractValidator<ManageFreightTariffChargeWave13Request>
{
    public ManageFreightTariffChargeWave13RequestValidator()
    {
        RuleFor(x => x.FreightOrderId).GreaterThan(0);
        RuleFor(x => x.ActionType).NotEmpty().MaximumLength(30);
        RuleFor(x => x.ConceptCode).NotEmpty().MaximumLength(60)
            .When(x => !string.Equals(x.ActionType, "DELETE", StringComparison.OrdinalIgnoreCase));
        RuleFor(x => x.Subtotal).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.VatPercentage).Must(v => v is 0m or 8m or 16m)
            .WithMessage("El porcentaje de IVA permitido es 0%, 8% o 16%.");
        RuleFor(x => x.VatRetentionPercentage).Must(v => v is 0m or 4m)
            .WithMessage("El porcentaje de retencion permitido es 0% o 4%.");
    }
}

public sealed class SuspendOrReactivateAgreementWave13RequestValidator : AbstractValidator<SuspendOrReactivateAgreementWave13Request>
{
    public SuspendOrReactivateAgreementWave13RequestValidator()
    {
        RuleFor(x => x.AgreementId).GreaterThan(0);
        RuleFor(x => x.Reason).NotEmpty().MaximumLength(500);
    }
}

public sealed class ManageAgreementTariffWave13RequestValidator : AbstractValidator<ManageAgreementTariffWave13Request>
{
    public ManageAgreementTariffWave13RequestValidator()
    {
        RuleFor(x => x.AgreementId).GreaterThan(0);
        RuleFor(x => x.RouteCode).NotEmpty().MaximumLength(60);
        RuleFor(x => x.BaseFreightRate).GreaterThan(0m);
        RuleFor(x => x.VatPercentage).Must(v => v is 0m or 8m or 16m)
            .WithMessage("El porcentaje de IVA permitido es 0%, 8% o 16%.");
        RuleFor(x => x.VatRetentionPercentage).Must(v => v is 0m or 4m)
            .WithMessage("El porcentaje de retencion permitido es 0% o 4%.");
    }
}

public sealed class SerialOutboundTempWave13RequestValidator : AbstractValidator<SerialOutboundTempWave13Request>
{
    public SerialOutboundTempWave13RequestValidator()
    {
        RuleFor(x => x.WarehouseStoreId).GreaterThan(0);
        RuleFor(x => x.ProductCode).NotEmpty().MaximumLength(80);
        RuleFor(x => x.TrackingToken).NotEmpty().MaximumLength(80);
        RuleFor(x => x.SerialNumbers).NotEmpty();
    }
}

public sealed class TicketMonitorOrCloseWave13RequestValidator : AbstractValidator<TicketMonitorOrCloseWave13Request>
{
    public TicketMonitorOrCloseWave13RequestValidator()
    {
        RuleFor(x => x.TicketId).GreaterThan(0);
        RuleFor(x => x.ActionType).NotEmpty().MaximumLength(40);
        RuleFor(x => x.CommentOrReason).NotEmpty().MaximumLength(1000);
        RuleFor(x => x.RatingScore).InclusiveBetween(1, 5).When(x => x.RatingScore.HasValue);
    }
}
