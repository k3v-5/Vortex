using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public sealed class WorkshopPreTripInspectionPartsWave26RequestValidator : AbstractValidator<WorkshopPreTripInspectionPartsWave26Request>
{
    public WorkshopPreTripInspectionPartsWave26RequestValidator()
    {
        RuleFor(x => x.ModuleKind).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Folio).NotEmpty().MaximumLength(60);
        RuleFor(x => x.InspectionActivityCount)
            .GreaterThan(0)
            .When(x => x.IsPreTripInspection)
            .WithMessage("No se creo la orden de mtto ya que no existen actividades de inspección");
        RuleFor(x => x.RequestedQuantity)
            .NotNull()
            .When(x => x.IsPartInvoiceAssociation)
            .WithMessage("La cantidad no debe estar vacia.");
        RuleFor(x => x.RequestedQuantity)
            .GreaterThan(0m)
            .When(x => x.IsPartInvoiceAssociation && x.RequestedQuantity.HasValue)
            .WithMessage("La cantidad debe ser mayor a cero.");
        RuleFor(x => x)
            .Must(x => !x.AvailableStock.HasValue || (x.RequestedQuantity.HasValue && x.RequestedQuantity.Value <= x.AvailableStock.Value))
            .When(x => x.IsPartInvoiceAssociation && x.RequestedQuantity.HasValue)
            .WithMessage("La cantidad debe ser menor o igual a la existencia.");
    }
}

public sealed class DriverSettlementFuelBonusTripWave26RequestValidator : AbstractValidator<DriverSettlementFuelBonusTripWave26Request>
{
    public DriverSettlementFuelBonusTripWave26RequestValidator()
    {
        RuleFor(x => x.ModuleKind).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Folio).NotEmpty().MaximumLength(60);
        RuleFor(x => x.SelectedTripCount).GreaterThan(0).WithMessage("Seleccione un viaje pendiente de pago");
        RuleFor(x => x.IsPaymentPeriodExpired).Equal(false).WithMessage("El periodo de Pago Expiro.");
    }
}

public sealed class PayrollPtuOvertimeHomeOfficeWave26RequestValidator : AbstractValidator<PayrollPtuOvertimeHomeOfficeWave26Request>
{
    public PayrollPtuOvertimeHomeOfficeWave26RequestValidator()
    {
        RuleFor(x => x.ModuleKind).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Folio).NotEmpty().MaximumLength(60);
        RuleFor(x => x.SelectedSettlementCount)
            .GreaterThan(0)
            .When(x => x.IsCancelAction)
            .WithMessage("Seleccione al menos una liquidación para cancelar");
    }
}

public sealed class InvoiceCxpMassPostingMatchingWave26RequestValidator : AbstractValidator<InvoiceCxpMassPostingMatchingWave26Request>
{
    public InvoiceCxpMassPostingMatchingWave26RequestValidator()
    {
        RuleFor(x => x.ModuleKind).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Folio).NotEmpty().MaximumLength(60);
        RuleFor(x => x.TotalAmount).GreaterThanOrEqualTo(0m);
    }
}

public sealed class CommercialPricingQuotesTariffsWave26RequestValidator : AbstractValidator<CommercialPricingQuotesTariffsWave26Request>
{
    public CommercialPricingQuotesTariffsWave26RequestValidator()
    {
        RuleFor(x => x.ModuleKind).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Folio).NotEmpty().MaximumLength(60);
        RuleFor(x => x.RateOrAmount).GreaterThanOrEqualTo(0m);
    }
}

public sealed class AssignmentVinsRoutesFuelDeliveryWave26RequestValidator : AbstractValidator<AssignmentVinsRoutesFuelDeliveryWave26Request>
{
    public AssignmentVinsRoutesFuelDeliveryWave26RequestValidator()
    {
        RuleFor(x => x.ModuleKind).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Folio).NotEmpty().MaximumLength(60);
    }
}

public sealed class GovernanceSatMetadataClaimsAuditWave26RequestValidator : AbstractValidator<GovernanceSatMetadataClaimsAuditWave26Request>
{
    public GovernanceSatMetadataClaimsAuditWave26RequestValidator()
    {
        RuleFor(x => x.ModuleKind).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Code).NotEmpty().MaximumLength(60);
    }
}
