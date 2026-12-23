using FluentValidation;
using Vortex.Application.Features.ShippingOrdersSpecialized.Dtos;

namespace Vortex.Application.Features.ShippingOrdersSpecialized.Validators;

public class UpdateOrderPricingValidator : AbstractValidator<UpdateOrderPricingRequest>
{
    public UpdateOrderPricingValidator()
    {
        RuleFor(x => x.ShippingOrderId)
            .GreaterThan(0).WithMessage("El identificador del pedido debe ser válido.");

        RuleFor(x => x.OrderFolio)
            .NotEmpty().WithMessage("El folio del pedido es obligatorio.");

        RuleFor(x => x.NewSubtotal)
            .GreaterThanOrEqualTo(0).WithMessage("El subtotal no puede ser negativo.");

        RuleFor(x => x.ChargeConceptCode)
            .NotEmpty().WithMessage("El concepto de cobro es obligatorio.");

        RuleFor(x => x.ModificationReason)
            .NotEmpty().WithMessage("El motivo de ajuste o modificación de tarifa es mandatorio.");
    }
}

public class AddSpecializedProductValidator : AbstractValidator<AddSpecializedProductRequest>
{
    public AddSpecializedProductValidator()
    {
        RuleFor(x => x.ShippingOrderId)
            .GreaterThan(0).WithMessage("El pedido de carga debe ser válido.");

        RuleFor(x => x.ProductName)
            .NotEmpty().WithMessage("La descripción comercial del producto es requerida.");

        RuleFor(x => x.Quantity)
            .GreaterThan(0).WithMessage("La cantidad debe ser mayor a cero.");

        RuleFor(x => x.GrossWeightKg)
            .GreaterThanOrEqualTo(0).WithMessage("El peso bruto no puede ser negativo.");
    }
}

public class RegisterCofeprisDetailValidator : AbstractValidator<RegisterCofeprisDetailRequest>
{
    public RegisterCofeprisDetailValidator()
    {
        RuleFor(x => x.ShippingOrderId)
            .GreaterThan(0).WithMessage("El pedido debe ser válido.");

        RuleFor(x => x.ProductId)
            .GreaterThan(0).WithMessage("El producto sanitario debe ser válido.");

        RuleFor(x => x.SanitaryRegistrationNumber)
            .NotEmpty().WithMessage("El registro sanitario COFEPRIS es requerido.");

        RuleFor(x => x.BatchNumber)
            .NotEmpty().WithMessage("El número de lote farmacéutico es obligatorio.");
    }
}

public class RegisterInternationalCargoValidator : AbstractValidator<RegisterInternationalCargoRequest>
{
    public RegisterInternationalCargoValidator()
    {
        RuleFor(x => x.ShippingOrderId)
            .GreaterThan(0).WithMessage("El pedido debe ser válido.");

        RuleFor(x => x.ProductId)
            .GreaterThan(0).WithMessage("El producto internacional debe ser válido.");

        RuleFor(x => x.CustomsDeclarationNumber)
            .NotEmpty().WithMessage("El folio de pedimento aduanal es mandatorio.");

        RuleFor(x => x.CustomsOfficeCode)
            .NotEmpty().WithMessage("La clave de aduana es requerida.");
    }
}

public class RegisterTankerDetailValidator : AbstractValidator<RegisterTankerDetailRequest>
{
    public RegisterTankerDetailValidator()
    {
        RuleFor(x => x.ShippingOrderId)
            .GreaterThan(0).WithMessage("El pedido debe ser válido.");

        RuleFor(x => x.ProductId)
            .GreaterThan(0).WithMessage("El producto químico/alimenticio debe ser válido.");

        RuleFor(x => x.TankerType)
            .NotEmpty().WithMessage("El tipo de cisterna o pipa es obligatorio.");

        RuleFor(x => x.WashCertificateFolio)
            .NotEmpty().WithMessage("El certificado de lavado / vaporizado es requerido para pipas.");
    }
}

public class AddPickupStopValidator : AbstractValidator<AddPickupStopRequest>
{
    public AddPickupStopValidator()
    {
        RuleFor(x => x.ShippingOrderId)
            .GreaterThan(0).WithMessage("El pedido de recolección debe ser válido.");

        RuleFor(x => x.FacilityName)
            .NotEmpty().WithMessage("El nombre de la instalación o bodega de recolección es requerido.");

        RuleFor(x => x.Address)
            .NotEmpty().WithMessage("La dirección de recolección es requerida.");

        RuleFor(x => x.SequenceNumber)
            .GreaterThan(0).WithMessage("El número de secuencia de parada debe ser mayor a cero.");
    }
}
