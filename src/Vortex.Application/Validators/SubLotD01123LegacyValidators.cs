using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class AcknowledgeGeofenceAlertRequestValidator : AbstractValidator<AcknowledgeGeofenceAlertRequest>
{
    public AcknowledgeGeofenceAlertRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
    }
}

public class ResolveDollyMaintenanceAlertRequestValidator : AbstractValidator<ResolveDollyMaintenanceAlertRequest>
{
    public ResolveDollyMaintenanceAlertRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.Notes).MaximumLength(500);
    }
}

public class AssignWorkerCardRequestValidator : AbstractValidator<AssignWorkerCardRequest>
{
    public AssignWorkerCardRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.WorkerId).GreaterThan(0).WithMessage("Debe seleccionar un trabajador");
        RuleFor(x => x.CardId).GreaterThan(0).WithMessage("Debe de seleccionar un numero de tarjeta");
    }
}

public class RemoveWorkerCardRequestValidator : AbstractValidator<RemoveWorkerCardRequest>
{
    public RemoveWorkerCardRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.CardId).GreaterThan(0).WithMessage("Debe de seleccionar un numero de tarjeta");
        RuleFor(x => x.WorkerId).GreaterThan(0).WithMessage("Debe seleccionar un trabajador");
    }
}

public class AttachOrderToInvoiceRequestValidator : AbstractValidator<AttachOrderToInvoiceRequest>
{
    public AttachOrderToInvoiceRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.InvoiceId).GreaterThan(0).WithMessage("Seleccione una factura");
        RuleFor(x => x.OrderId).GreaterThan(0).WithMessage("Seleccione un pedido");
    }
}

public class DetachOrderFromInvoiceRequestValidator : AbstractValidator<DetachOrderFromInvoiceRequest>
{
    public DetachOrderFromInvoiceRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.InvoiceId).GreaterThan(0).WithMessage("Seleccione una factura");
        RuleFor(x => x.OrderId).GreaterThan(0).WithMessage("Seleccione un pedido");
    }
}
