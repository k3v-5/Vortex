using Vortex.Application.Features.Workshop.DTOs;
using FluentValidation;

namespace Vortex.Application.Features.Workshop.Validators;

public class CreateWorkOrderValidator : AbstractValidator<CreateWorkOrderRequest>
{
    private static readonly string[] ValidOrderTypes = ["PREVENTIVO", "CORRECTIVO", "CARROCERIA", "LLANTAS"];

    public CreateWorkOrderValidator()
    {
        RuleFor(x => x.CompanyId)
            .GreaterThan(0)
            .WithMessage("El identificador de empresa debe ser mayor a cero.");

        RuleFor(x => x.Folio)
            .NotEmpty()
            .WithMessage("El folio de la orden de servicio es obligatorio.")
            .MaximumLength(50)
            .WithMessage("El folio no puede exceder 50 caracteres.");

        RuleFor(x => x.OrderType)
            .Must(t => ValidOrderTypes.Contains(t.ToUpperInvariant()))
            .WithMessage("El tipo de orden debe ser PREVENTIVO, CORRECTIVO, CARROCERIA o LLANTAS.");

        RuleFor(x => x.UnitId)
            .GreaterThan(0)
            .WithMessage("Debe seleccionar una unidad válida para la orden de taller.");

        RuleFor(x => x.UnitEconomicNumber)
            .NotEmpty()
            .WithMessage("El número económico de la unidad es requerido.");

        RuleFor(x => x.WorkshopId)
            .GreaterThan(0)
            .WithMessage("Debe seleccionar un taller válido.");

        RuleFor(x => x.WorkshopName)
            .NotEmpty()
            .WithMessage("El nombre del taller es obligatorio.");

        RuleFor(x => x.Mileage)
            .GreaterThanOrEqualTo(0)
            .WithMessage("El kilometraje no puede ser negativo.");
    }
}

public class UpdateWorkOrderStatusValidator : AbstractValidator<UpdateWorkOrderStatusRequest>
{
    private static readonly string[] ValidStatuses = ["ABIERTA", "EN_PROCESO", "PENDIENTE_AUTORIZACION", "COMPLETADA", "CANCELADA"];

    public UpdateWorkOrderStatusValidator()
    {
        RuleFor(x => x.NewStatus)
            .NotEmpty()
            .WithMessage("El nuevo estatus es obligatorio.")
            .Must(s => ValidStatuses.Contains(s.ToUpperInvariant()))
            .WithMessage("Estatus inválido. Valores válidos: ABIERTA, EN_PROCESO, PENDIENTE_AUTORIZACION, COMPLETADA, CANCELADA.");
    }
}
