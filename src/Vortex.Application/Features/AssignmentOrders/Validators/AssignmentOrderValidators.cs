using FluentValidation;
using Vortex.Application.Features.AssignmentOrders.DTOs;

namespace Vortex.Application.Features.AssignmentOrders.Validators;

public class CreateAssignmentOrderValidator : AbstractValidator<CreateAssignmentOrderRequest>
{
    private static readonly string[] AllowedTripTypes = ["SENCILLO", "FULL", "LOCAL"];

    public CreateAssignmentOrderValidator()
    {
        RuleFor(x => x.CompanyId)
            .GreaterThan(0)
            .WithMessage("El identificador de empresa debe ser mayor a 0.");

        RuleFor(x => x.Folio)
            .NotEmpty().WithMessage("El folio es obligatorio.")
            .MaximumLength(50).WithMessage("El folio no debe superar 50 caracteres.");

        RuleFor(x => x.Serie)
            .NotEmpty().WithMessage("La serie es obligatoria.")
            .MaximumLength(10).WithMessage("La serie no debe superar 10 caracteres.");

        RuleFor(x => x.TripType)
            .NotEmpty().WithMessage("El tipo de viaje es obligatorio.")
            .Must(t => AllowedTripTypes.Contains(t))
            .WithMessage("El tipo de viaje debe ser SENCILLO, FULL o LOCAL.");

        When(x => x.ScheduledDepartureUtc.HasValue && x.ScheduledArrivalUtc.HasValue, () =>
        {
            RuleFor(x => x.ScheduledArrivalUtc)
                .GreaterThan(x => x.ScheduledDepartureUtc)
                .WithMessage("La fecha estimada de llegada debe ser posterior a la de salida.");
        });
    }
}

public class UpdateAssignmentOrderStatusValidator : AbstractValidator<UpdateAssignmentOrderStatusRequest>
{
    private static readonly string[] AllowedStatuses = ["PROGRAMADO", "EN_RUTA", "ENTREGADO", "CANCELADO", "LIQUIDADO"];

    public UpdateAssignmentOrderStatusValidator()
    {
        RuleFor(x => x.NewStatus)
            .NotEmpty().WithMessage("El nuevo estatus es obligatorio.")
            .Must(s => AllowedStatuses.Contains(s))
            .WithMessage("Estatus inválido. Valores permitidos: PROGRAMADO, EN_RUTA, ENTREGADO, CANCELADO, LIQUIDADO.");
    }
}
