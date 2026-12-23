using Vortex.Application.Features.WarehousePartsRequisition.Dtos;
using FluentValidation;

namespace Vortex.Application.Features.WarehousePartsRequisition.Validators;

public class CreateWarehouseLocationValidator : AbstractValidator<CreateWarehouseLocationRequest>
{
    public CreateWarehouseLocationValidator()
    {
        RuleFor(x => x.WarehouseCode)
            .NotEmpty().WithMessage("El código de almacén es requerido.")
            .MaximumLength(30).WithMessage("El código de almacén no debe exceder 30 caracteres.");

        RuleFor(x => x.WarehouseName)
            .NotEmpty().WithMessage("El nombre del almacén es requerido.")
            .MaximumLength(150).WithMessage("El nombre del almacén no debe exceder 150 caracteres.");
    }
}

public class CreatePartItemValidator : AbstractValidator<CreatePartItemRequest>
{
    public CreatePartItemValidator()
    {
        RuleFor(x => x.WarehouseId)
            .GreaterThan(0).WithMessage("Debe seleccionar un almacén válido.");

        RuleFor(x => x.PartNumber)
            .NotEmpty().WithMessage("El número de parte es requerido.")
            .MaximumLength(60).WithMessage("El número de parte no debe exceder 60 caracteres.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("La descripción de la parte es requerida.")
            .MaximumLength(200).WithMessage("La descripción no debe exceder 200 caracteres.");

        RuleFor(x => x.CurrentStock)
            .GreaterThanOrEqualTo(0).WithMessage("El stock actual no puede ser negativo.");

        RuleFor(x => x.MinimumStock)
            .GreaterThanOrEqualTo(0).WithMessage("El stock mínimo no puede ser negativo.");
    }
}

public class CreateWarehouseRequisitionValidator : AbstractValidator<CreateWarehouseRequisitionRequest>
{
    public CreateWarehouseRequisitionValidator()
    {
        RuleFor(x => x.WarehouseId)
            .GreaterThan(0).WithMessage("Debe seleccionar el almacén destino.");

        RuleFor(x => x.RequestedBy)
            .NotEmpty().WithMessage("El nombre del solicitante es requerido.")
            .MaximumLength(150).WithMessage("El solicitante no debe exceder 150 caracteres.");

        RuleFor(x => x.Items)
            .NotEmpty().WithMessage("La requisición debe incluir al menos una partida de refacción.");

        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.PartItemId)
                .GreaterThan(0).WithMessage("El artículo o refacción debe ser válido.");

            item.RuleFor(i => i.RequestedQuantity)
                .GreaterThan(0).WithMessage("La cantidad solicitada debe ser mayor a cero.");
        });
    }
}

public class RegisterStockMovementValidator : AbstractValidator<RegisterStockMovementRequest>
{
    public RegisterStockMovementValidator()
    {
        RuleFor(x => x.WarehouseId)
            .GreaterThan(0).WithMessage("El almacén es requerido.");

        RuleFor(x => x.MovementType)
            .NotEmpty().WithMessage("El tipo de movimiento es requerido.");

        RuleFor(x => x.PartItemId)
            .GreaterThan(0).WithMessage("La parte o refacción es requerida.");

        RuleFor(x => x.Quantity)
            .GreaterThan(0).WithMessage("La cantidad debe ser mayor a cero.");
    }
}

public class RegisterMaterialRecoveryValidator : AbstractValidator<RegisterMaterialRecoveryRequest>
{
    public RegisterMaterialRecoveryValidator()
    {
        RuleFor(x => x.WarehouseId)
            .GreaterThan(0).WithMessage("El almacén es requerido.");

        RuleFor(x => x.OriginalPartNumber)
            .NotEmpty().WithMessage("El número de parte original es requerido.");

        RuleFor(x => x.RecoveredDescription)
            .NotEmpty().WithMessage("La descripción del material recuperado es requerida.");

        RuleFor(x => x.AssignedValuationAmount)
            .GreaterThanOrEqualTo(0).WithMessage("La valuación asignada no puede ser negativa.");
    }
}
