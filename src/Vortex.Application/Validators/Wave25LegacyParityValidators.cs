using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public sealed class FreightOrderDispatchOrderWave25RequestValidator : AbstractValidator<FreightOrderDispatchOrderWave25Request>
{
    public FreightOrderDispatchOrderWave25RequestValidator()
    {
        RuleFor(x => x.OrderKind).NotEmpty().MaximumLength(50);
        RuleFor(x => x.OrderFolio).NotEmpty().MaximumLength(60);
        RuleFor(x => x.LoadingDateUtc).NotNull().WithMessage("Fecha carga es requerida");
        RuleFor(x => x.UnloadingDateUtc).NotNull().WithMessage("Fecha descarga es requerida");
        RuleFor(x => x.UnloadingDateUtc)
            .GreaterThan(x => x.LoadingDateUtc!.Value)
            .When(x => x.LoadingDateUtc.HasValue && x.UnloadingDateUtc.HasValue)
            .WithMessage("La Fecha de Descarga debe ser mayor a la de Carga");
        RuleFor(x => x.TripNumber).NotEmpty().WithMessage("El No. Viaje es requerido.");
        RuleFor(x => x.BookingReference).NotEmpty().WithMessage("El campo Referencia Booking es requerido.");
        RuleFor(x => x)
            .Must(x => string.IsNullOrWhiteSpace(x.Trailer2Number) || !string.IsNullOrWhiteSpace(x.Trailer1Number))
            .WithMessage("Para guardar el remolque 2 primero se tiene que guardar el remolque 1 ");
    }
}

public sealed class WorkshopAppointmentsExternalOrderWave25RequestValidator : AbstractValidator<WorkshopAppointmentsExternalOrderWave25Request>
{
    public WorkshopAppointmentsExternalOrderWave25RequestValidator()
    {
        RuleFor(x => x.ModuleKind).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Folio).NotEmpty().MaximumLength(60);
        RuleFor(x => x.EstimatedAmount).GreaterThanOrEqualTo(0m);
    }
}

public sealed class YardOriginsDestHistoryWave25RequestValidator : AbstractValidator<YardOriginsDestHistoryWave25Request>
{
    public YardOriginsDestHistoryWave25RequestValidator()
    {
        RuleFor(x => x.ModuleKind).NotEmpty().MaximumLength(50);
        RuleFor(x => x.ReferenceCode).NotEmpty().MaximumLength(60);
    }
}

public sealed class TreasuryLayoutsLedgersDepositsWave25RequestValidator : AbstractValidator<TreasuryLayoutsLedgersDepositsWave25Request>
{
    public TreasuryLayoutsLedgersDepositsWave25RequestValidator()
    {
        RuleFor(x => x.OperationKind).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Folio).NotEmpty().MaximumLength(60);
        RuleFor(x => x.Amount).GreaterThanOrEqualTo(0m);
    }
}

public sealed class PettyCashReplenishmentsExtraordinaryWave25RequestValidator : AbstractValidator<PettyCashReplenishmentsExtraordinaryWave25Request>
{
    public PettyCashReplenishmentsExtraordinaryWave25RequestValidator()
    {
        RuleFor(x => x.OperationKind).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Folio).NotEmpty().MaximumLength(60);
        RuleFor(x => x.Amount).GreaterThanOrEqualTo(0m);
    }
}

public sealed class BillingPendingStampingSettlementsWave25RequestValidator : AbstractValidator<BillingPendingStampingSettlementsWave25Request>
{
    public BillingPendingStampingSettlementsWave25RequestValidator()
    {
        RuleFor(x => x.DocumentKind).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Folio).NotEmpty().MaximumLength(60);
        RuleFor(x => x.Amount).GreaterThanOrEqualTo(0m);
    }
}

public sealed class AssignmentAvailabilityDispersionRouteWave25RequestValidator : AbstractValidator<AssignmentAvailabilityDispersionRouteWave25Request>
{
    public AssignmentAvailabilityDispersionRouteWave25RequestValidator()
    {
        RuleFor(x => x.ModuleKind).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Folio).NotEmpty().MaximumLength(60);
    }
}

public sealed class GovernanceCrmAttachmentsKpiWarehouseWave25RequestValidator : AbstractValidator<GovernanceCrmAttachmentsKpiWarehouseWave25Request>
{
    public GovernanceCrmAttachmentsKpiWarehouseWave25RequestValidator()
    {
        RuleFor(x => x.ModuleKind).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Code).NotEmpty().MaximumLength(60);
    }
}
