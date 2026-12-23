using Vortex.Application.Dtos;
using FluentValidation;

namespace Vortex.Application.Validators;

public class CreateOperationalRouteValidator : AbstractValidator<CreateOperationalRouteRequest>
{
    public CreateOperationalRouteValidator()
    {
        RuleFor(x => x.RouteCode)
            .NotEmpty().WithMessage("El código de ruta es obligatorio.")
            .MaximumLength(50).WithMessage("El código de ruta no puede exceder 50 caracteres.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre de la ruta es obligatorio.")
            .MaximumLength(250).WithMessage("El nombre no puede exceder 250 caracteres.");

        RuleFor(x => x.OriginLocationId)
            .GreaterThan(0).WithMessage("El ID de la localidad origen debe ser válido.");

        RuleFor(x => x.DestinationLocationId)
            .GreaterThan(0).WithMessage("El ID de la localidad destino debe ser válido.");

        RuleFor(x => x.DistanceKm)
            .GreaterThan(0).WithMessage("La distancia de la ruta debe ser mayor a 0 km.");

        RuleFor(x => x.EstimatedTransitHours)
            .GreaterThan(0).WithMessage("El tiempo estimado de tránsito debe ser mayor a 0 horas.");
    }
}

public class CreateRouteSubSegmentValidator : AbstractValidator<CreateRouteSubSegmentRequest>
{
    public CreateRouteSubSegmentValidator()
    {
        RuleFor(x => x.RouteId)
            .GreaterThan(0).WithMessage("El ID de ruta operativa es obligatorio.");

        RuleFor(x => x.SequenceOrder)
            .GreaterThan(0).WithMessage("El orden de secuencia debe ser mayor a 0.");

        RuleFor(x => x.SegmentCode)
            .NotEmpty().WithMessage("El código de sub-tramo es obligatorio.")
            .MaximumLength(50);

        RuleFor(x => x.OriginPointName)
            .NotEmpty().WithMessage("El punto de origen del tramo es obligatorio.")
            .MaximumLength(200);

        RuleFor(x => x.DestinationPointName)
            .NotEmpty().WithMessage("El punto de destino del tramo es obligatorio.")
            .MaximumLength(200);

        RuleFor(x => x.DistanceKm)
            .GreaterThan(0).WithMessage("La distancia del tramo debe ser mayor a 0 km.");
    }
}

public class CreateRouteCheckpointValidator : AbstractValidator<CreateRouteCheckpointRequest>
{
    public CreateRouteCheckpointValidator()
    {
        RuleFor(x => x.RouteId)
            .GreaterThan(0).WithMessage("El ID de ruta operativa es obligatorio.");

        RuleFor(x => x.CheckpointCode)
            .NotEmpty().WithMessage("El código de punto de control es obligatorio.")
            .MaximumLength(50);

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre del punto de control es obligatorio.")
            .MaximumLength(200);

        RuleFor(x => x.CheckpointType)
            .NotEmpty().WithMessage("El tipo de punto de control es obligatorio.")
            .MaximumLength(50);

        RuleFor(x => x.MaxAllowedStayMinutes)
            .GreaterThanOrEqualTo(0).WithMessage("El tiempo de estancia máximo no puede ser negativo.");
    }
}

public class CreateRouteGeofenceValidator : AbstractValidator<CreateRouteGeofenceRequest>
{
    public CreateRouteGeofenceValidator()
    {
        RuleFor(x => x.RouteId)
            .GreaterThan(0).WithMessage("El ID de ruta operativa es obligatorio.");

        RuleFor(x => x.GeofenceCode)
            .NotEmpty().WithMessage("El código de geocerca es obligatorio.")
            .MaximumLength(50);

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre de la geocerca es obligatorio.")
            .MaximumLength(200);

        RuleFor(x => x.RadiusMeters)
            .GreaterThan(0).WithMessage("El radio en metros debe ser mayor a 0.");

        RuleFor(x => x.MaxAllowedDeviationMeters)
            .GreaterThanOrEqualTo(0).WithMessage("La desviación máxima permitida no puede ser negativa.");
    }
}

public class CreateRouteTransitTimeMatrixValidator : AbstractValidator<CreateRouteTransitTimeMatrixRequest>
{
    public CreateRouteTransitTimeMatrixValidator()
    {
        RuleFor(x => x.RouteId)
            .GreaterThan(0).WithMessage("El ID de ruta operativa es obligatorio.");

        RuleFor(x => x.VehicleConfigurationType)
            .NotEmpty().WithMessage("La configuración vehicular es obligatoria.");

        RuleFor(x => x.MinTransitHours)
            .GreaterThanOrEqualTo(0).WithMessage("El tiempo mínimo de tránsito no puede ser negativo.");

        RuleFor(x => x.MaxTransitHours)
            .GreaterThanOrEqualTo(x => x.MinTransitHours).WithMessage("El tiempo máximo de tránsito debe ser mayor o igual al tiempo mínimo.");

        RuleFor(x => x.MaxSpeedHighwayKmH)
            .GreaterThan(0).WithMessage("La velocidad máxima en carretera debe ser mayor a 0 km/h.");
    }
}

public class CreateRouteSafetyRestrictionValidator : AbstractValidator<CreateRouteSafetyRestrictionRequest>
{
    public CreateRouteSafetyRestrictionValidator()
    {
        RuleFor(x => x.RouteId)
            .GreaterThan(0).WithMessage("El ID de ruta operativa es obligatorio.");

        RuleFor(x => x.RestrictionCode)
            .NotEmpty().WithMessage("El código de restricción es obligatorio.");

        RuleFor(x => x.RestrictionType)
            .NotEmpty().WithMessage("El tipo de restricción es obligatorio.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("La descripción de la restricción es obligatoria.")
            .MaximumLength(1000);
    }
}

public class VerifyRouteComplianceValidator : AbstractValidator<VerifyRouteComplianceRequest>
{
    public VerifyRouteComplianceValidator()
    {
        RuleFor(x => x.RouteId)
            .GreaterThan(0).WithMessage("El ID de ruta operativa es obligatorio.");
    }
}
