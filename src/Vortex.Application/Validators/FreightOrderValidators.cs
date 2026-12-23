using System;
using Vortex.Application.Dtos;
using FluentValidation;

namespace Vortex.Application.Validators;

public class CreateFreightOrderValidator : AbstractValidator<CreateFreightOrderDto>
{
    public CreateFreightOrderValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa (CompanyId) es obligatoria.");
        RuleFor(x => x.CustomerId).GreaterThan(0).WithMessage("El cliente es obligatorio.");
        RuleFor(x => x.CustomerName).NotEmpty().MaximumLength(150).WithMessage("El nombre del cliente es obligatorio.");
        RuleFor(x => x.OriginLocationName).NotEmpty().MaximumLength(120).WithMessage("La plaza/origen de carga es obligatoria.");
        RuleFor(x => x.DestinationLocationName).NotEmpty().MaximumLength(120).WithMessage("La plaza/destino de entrega es obligatoria.");
        RuleFor(x => x.ScheduledLoadingDateUtc).NotEmpty().WithMessage("La fecha programada de carga es obligatoria.");
        RuleFor(x => x.EstimatedDeliveryDateUtc).GreaterThanOrEqualTo(x => x.ScheduledLoadingDateUtc)
            .WithMessage("La fecha estimada de entrega debe ser posterior o igual a la fecha de carga.");
        RuleFor(x => x.TotalWeightKg).GreaterThanOrEqualTo(0).WithMessage("El peso total no puede ser negativo.");
        RuleFor(x => x.TotalPieces).GreaterThanOrEqualTo(0).WithMessage("Las piezas no pueden ser negativas.");
        RuleFor(x => x.FreightRateAmount).GreaterThanOrEqualTo(0).WithMessage("La tarifa pactada de flete no puede ser negativa.");
    }
}

public class UpdateFreightOrderStatusValidator : AbstractValidator<UpdateFreightOrderStatusDto>
{
    public UpdateFreightOrderStatusValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0).WithMessage("El ID de la orden de pedido es obligatorio.");
        RuleFor(x => x.NewStatus).IsInEnum().WithMessage("El nuevo estatus debe ser un valor válido.");
    }
}

public class AssignFreightOrderToDispatchValidator : AbstractValidator<AssignFreightOrderToDispatchDto>
{
    public AssignFreightOrderToDispatchValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0).WithMessage("El ID de la orden de pedido es obligatorio.");
        RuleFor(x => x.AssignmentOrderId).GreaterThan(0).WithMessage("El ID de la orden de asignación es obligatorio.");
        RuleFor(x => x.AssignmentOrderFolio).NotEmpty().WithMessage("El folio de la orden de asignación es obligatorio.");
        RuleFor(x => x.AssignedTractorCode).NotEmpty().WithMessage("El código del tractocamión asignado es obligatorio.");
        RuleFor(x => x.AssignedDriverFullName).NotEmpty().WithMessage("El nombre del conductor asignado es obligatorio.");
    }
}

public class MarkFreightOrderDeliveredValidator : AbstractValidator<MarkFreightOrderDeliveredDto>
{
    public MarkFreightOrderDeliveredValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0).WithMessage("El ID de la orden de pedido es obligatorio.");
        RuleFor(x => x.ReceivedByPerson).NotEmpty().MaximumLength(120).WithMessage("El nombre de la persona que recibe la carga es obligatorio.");
        RuleFor(x => x.DeliveryDateUtc).NotEmpty().WithMessage("La fecha de entrega es obligatoria.");
    }
}

public class InvoiceFreightOrderValidator : AbstractValidator<InvoiceFreightOrderDto>
{
    public InvoiceFreightOrderValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0).WithMessage("El ID de la orden de pedido es obligatorio.");
        RuleFor(x => x.InvoiceUuid).NotEmpty().Length(36).WithMessage("El UUID fiscal del CFDI 4.0 debe tener exactamente 36 caracteres.");
        RuleFor(x => x.InvoiceFolio).NotEmpty().MaximumLength(30).WithMessage("El folio de factura es obligatorio.");
    }
}

public class AddFreightOrderProductValidator : AbstractValidator<AddFreightOrderProductDto>
{
    public AddFreightOrderProductValidator()
    {
        RuleFor(x => x.FreightOrderId).GreaterThan(0).WithMessage("El ID del pedido es obligatorio.");
        RuleFor(x => x.SatProductServiceCode).NotEmpty().Length(8).WithMessage("La clave SAT de producto/servicio debe tener 8 dígitos.");
        RuleFor(x => x.Description).NotEmpty().MaximumLength(250).WithMessage("La descripción de la mercancía es obligatoria.");
        RuleFor(x => x.Quantity).GreaterThan(0).WithMessage("La cantidad de mercancía debe ser mayor a 0.");
        RuleFor(x => x.WeightKg).GreaterThanOrEqualTo(0).WithMessage("El peso en kilogramos no puede ser negativo.");
        RuleFor(x => x.SatUnitCode).NotEmpty().MaximumLength(10).WithMessage("La clave de unidad SAT es obligatoria.");
    }
}

public class AddFreightOrderChargeValidator : AbstractValidator<AddFreightOrderChargeDto>
{
    public AddFreightOrderChargeValidator()
    {
        RuleFor(x => x.FreightOrderId).GreaterThan(0).WithMessage("El ID del pedido es obligatorio.");
        RuleFor(x => x.ConceptCode).NotEmpty().MaximumLength(40).WithMessage("El código del concepto es obligatorio.");
        RuleFor(x => x.ConceptDescription).NotEmpty().MaximumLength(150).WithMessage("La descripción del concepto es obligatoria.");
        RuleFor(x => x.Subtotal).GreaterThanOrEqualTo(0).WithMessage("El subtotal no puede ser negativo.");
    }
}

public class CloneFreightOrderValidator : AbstractValidator<CloneFreightOrderDto>
{
    public CloneFreightOrderValidator()
    {
        RuleFor(x => x.SourceFreightOrderId).GreaterThan(0).WithMessage("El ID del pedido origen a clonar es obligatorio.");
        RuleFor(x => x.TargetScheduledLoadingDateUtc).NotEmpty().WithMessage("La nueva fecha programada de carga es obligatoria.");
        RuleFor(x => x.TargetEstimatedDeliveryDateUtc).GreaterThanOrEqualTo(x => x.TargetScheduledLoadingDateUtc)
            .WithMessage("La nueva fecha de entrega debe ser posterior o igual a la de carga.");
        RuleFor(x => x.ClonedByUser).NotEmpty().MaximumLength(50).WithMessage("El usuario que clona es obligatorio.");
    }
}
