using Vortex.Application.Features.Procurement.DTOs;
using FluentValidation;

namespace Vortex.Application.Features.Procurement.Validators;

public class CreatePurchaseOrderValidator : AbstractValidator<CreatePurchaseOrderRequest>
{
    public CreatePurchaseOrderValidator()
    {
        RuleFor(x => x.CompanyId)
            .GreaterThan(0)
            .WithMessage("El identificador de empresa debe ser válido.");

        RuleFor(x => x.Folio)
            .NotEmpty().WithMessage("El folio de la orden de compra es obligatorio.")
            .MaximumLength(50).WithMessage("El folio no debe exceder 50 caracteres.");

        RuleFor(x => x.SupplierName)
            .NotEmpty().WithMessage("El nombre o razón social del proveedor es obligatorio.")
            .MaximumLength(200).WithMessage("El proveedor no debe exceder 200 caracteres.");

        RuleFor(x => x.RequesterName)
            .NotEmpty().WithMessage("El solicitante de la compra es obligatorio.")
            .MaximumLength(150).WithMessage("El solicitante no debe exceder 150 caracteres.");

        RuleFor(x => x.WarehouseName)
            .NotEmpty().WithMessage("El almacén asignado es obligatorio.")
            .MaximumLength(100).WithMessage("El almacén no debe exceder 100 caracteres.");

        RuleFor(x => x.Destination)
            .NotEmpty().WithMessage("El destino o centro de costo es obligatorio.")
            .MaximumLength(150).WithMessage("El destino no debe exceder 150 caracteres.");

        RuleFor(x => x.Currency)
            .NotEmpty().WithMessage("La moneda es obligatoria.")
            .Must(c => c is "MXN" or "USD")
            .WithMessage("La moneda debe ser MXN o USD.");
    }
}

public class AddPurchaseOrderItemValidator : AbstractValidator<AddPurchaseOrderItemRequest>
{
    public AddPurchaseOrderItemValidator()
    {
        RuleFor(x => x.ProductCode)
            .NotEmpty().WithMessage("El código del producto es obligatorio.")
            .MaximumLength(50).WithMessage("El código no debe exceder 50 caracteres.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("La descripción de la partida es obligatoria.")
            .MaximumLength(250).WithMessage("La descripción no debe exceder 250 caracteres.");

        RuleFor(x => x.Quantity)
            .GreaterThan(0).WithMessage("La cantidad debe ser mayor a cero.");

        RuleFor(x => x.UnitPrice)
            .GreaterThanOrEqualTo(0).WithMessage("El precio unitario no puede ser negativo.");

        RuleFor(x => x.TaxPercentage)
            .InclusiveBetween(0, 100).WithMessage("El porcentaje de IVA debe estar entre 0 y 100%.");
    }
}

public class UpdatePurchaseOrderStatusValidator : AbstractValidator<UpdatePurchaseOrderStatusRequest>
{
    public UpdatePurchaseOrderStatusValidator()
    {
        RuleFor(x => x.NewStatus)
            .NotEmpty().WithMessage("El nuevo estatus es obligatorio.")
            .Must(s => s is "BORRADOR" or "PENDIENTE_AUTORIZACION" or "AUTORIZADA" or "PARCIAL" or "RECIBIDA" or "CANCELADA")
            .WithMessage("Estatus inválido para la orden de compra.");
    }
}
