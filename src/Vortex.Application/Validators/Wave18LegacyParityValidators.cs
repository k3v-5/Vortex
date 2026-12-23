using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public sealed class ReopenTripOrEditDatesWave18RequestValidator : AbstractValidator<ReopenTripOrEditDatesWave18Request>
{
    public ReopenTripOrEditDatesWave18RequestValidator()
    {
        RuleFor(x => x.TripLogId).GreaterThan(0);
    }
}

public sealed class ImssSuaMovementWave18RequestValidator : AbstractValidator<ImssSuaMovementWave18Request>
{
    public ImssSuaMovementWave18RequestValidator()
    {
        RuleFor(x => x.WorkerId).GreaterThan(0);
        RuleFor(x => x.WorkerFullName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.MovementKind).NotEmpty().MaximumLength(40);
        RuleFor(x => x.IntegratedDailySalary).GreaterThan(0m);
    }
}

public sealed class WorkshopKioskTaskKitWave18RequestValidator : AbstractValidator<WorkshopKioskTaskKitWave18Request>
{
    public WorkshopKioskTaskKitWave18RequestValidator()
    {
        RuleFor(x => x.WorkOrderId).GreaterThan(0);
        RuleFor(x => x.Quantity).NotNull().GreaterThan(0m).WithMessage("La cantidad no debe estar vacia.");
        RuleFor(x => x.Quantity!.Value).LessThanOrEqualTo(x => x.AvailableStock)
            .When(x => x.Quantity.HasValue)
            .WithMessage("La cantidad debe ser menor o igual a la existencia.");
    }
}

public sealed class WorkshopInvoiceCxpReconcileWave18RequestValidator : AbstractValidator<WorkshopInvoiceCxpReconcileWave18Request>
{
    public WorkshopInvoiceCxpReconcileWave18RequestValidator()
    {
        RuleFor(x => x.WorkOrderId).GreaterThan(0);
        RuleFor(x => x.SelectedInvoiceOrCxpId).NotNull().GreaterThan(0)
            .WithMessage(x => x.Unlink ? "Debe Seleccionar un registro a eliminar!." : "Debe seleccionar primero un factura.");
    }
}

public sealed class QuickCreateTicketWave18RequestValidator : AbstractValidator<QuickCreateTicketWave18Request>
{
    public QuickCreateTicketWave18RequestValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Description).NotEmpty().MaximumLength(2000);
    }
}

public sealed class ManagePricingQuoteOrAgreementWave18RequestValidator : AbstractValidator<ManagePricingQuoteOrAgreementWave18Request>
{
    public ManagePricingQuoteOrAgreementWave18RequestValidator()
    {
        RuleFor(x => x.ActionType).NotEmpty().MaximumLength(40);
        RuleFor(x => x.CustomerOrOrigin).NotEmpty().MaximumLength(150);
        RuleFor(x => x.BaseRateAmount).GreaterThanOrEqualTo(0m);
    }
}
