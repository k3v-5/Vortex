using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class BatchAssignFuelLoadsBitacoraLegacyRequestValidator : AbstractValidator<BatchAssignFuelLoadsBitacoraLegacyRequest>
{
    public BatchAssignFuelLoadsBitacoraLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.TripMasterLogId).GreaterThan(0).WithMessage("Seleccione la bitácora a la cual se van a relacionar las cargas.");
        RuleFor(x => x.LoadIds).NotNull().Must(ids => ids.Count > 0).WithMessage("Debe seleccionar al menos una carga.");
    }
}

public class BatchMatchInboundReceiptsLegacyRequestValidator : AbstractValidator<BatchMatchInboundReceiptsLegacyRequest>
{
    public BatchMatchInboundReceiptsLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.InvoiceId).GreaterThan(0);
        RuleFor(x => x.InboundReceiptIds).NotNull().Must(ids => ids.Count > 0);
    }
}

public class BatchLinkCarrierTripsInvoiceLegacyRequestValidator : AbstractValidator<BatchLinkCarrierTripsInvoiceLegacyRequest>
{
    public BatchLinkCarrierTripsInvoiceLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.InvoiceId).GreaterThan(0).WithMessage("Debe seleccionar primero un factura.");
        RuleFor(x => x.AssignmentIds).NotNull().Must(ids => ids.Count > 0).WithMessage("Debe seleccionar al menos un viaje.");
    }
}

public class BatchLinkCustomerOrdersTripLegacyRequestValidator : AbstractValidator<BatchLinkCustomerOrdersTripLegacyRequest>
{
    public BatchLinkCustomerOrdersTripLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.TripMasterLogId).GreaterThan(0).WithMessage("Favor de seleccionar una bitacora");
        RuleFor(x => x.OrderLinkIds).NotNull().Must(ids => ids.Count > 0);
    }
}
