using System;
using FluentValidation;

namespace Vortex.Application.Features.RoutePlanning;

public class CreateMasterRouteValidator : AbstractValidator<CreateMasterRouteCommand>
{
    public CreateMasterRouteValidator()
    {
        RuleFor(x => x.RouteCode)
            .NotEmpty().WithMessage("El código de ruta es obligatorio.")
            .MaximumLength(50).WithMessage("El código de ruta no debe exceder 50 caracteres.");

        RuleFor(x => x.RouteName)
            .NotEmpty().WithMessage("El nombre de la ruta es obligatorio.")
            .MaximumLength(200).WithMessage("El nombre no debe exceder 200 caracteres.");

        RuleFor(x => x.OriginLocationName)
            .NotEmpty().WithMessage("La localidad de origen es requerida.");

        RuleFor(x => x.DestinationLocationName)
            .NotEmpty().WithMessage("La localidad de destino es requerida.");

        RuleFor(x => x.TotalDistanceKm)
            .GreaterThan(0).WithMessage("La distancia total debe ser mayor a 0 km.");

        RuleFor(x => x.EstimatedTollCostSingle)
            .GreaterThanOrEqualTo(0).WithMessage("El costo de casetas no puede ser negativo.");

        RuleFor(x => x.EstimatedTollCostFull)
            .GreaterThanOrEqualTo(0).WithMessage("El costo de casetas full no puede ser negativo.");
    }
}

public class UpdateMasterRouteValidator : AbstractValidator<UpdateMasterRouteCommand>
{
    public UpdateMasterRouteValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.RouteName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.OriginLocationName).NotEmpty();
        RuleFor(x => x.DestinationLocationName).NotEmpty();
        RuleFor(x => x.TotalDistanceKm).GreaterThan(0);
    }
}

public class CreateRouteLegValidator : AbstractValidator<CreateRouteLegCommand>
{
    public CreateRouteLegValidator()
    {
        RuleFor(x => x.LegCode)
            .NotEmpty().WithMessage("El código del tramo es obligatorio.")
            .MaximumLength(50);

        RuleFor(x => x.LegName)
            .NotEmpty().WithMessage("El nombre del tramo es obligatorio.")
            .MaximumLength(200);

        RuleFor(x => x.DistanceKm)
            .GreaterThan(0).WithMessage("La distancia del tramo debe ser mayor a 0 km.");

        RuleFor(x => x.StandardTimeMinutes)
            .GreaterThanOrEqualTo(0).WithMessage("El tiempo estimado no puede ser negativo.");

        RuleFor(x => x.MaxSpeedLimitKmH)
            .InclusiveBetween(20, 110).WithMessage("El límite de velocidad debe estar entre 20 y 110 km/h.");
    }
}

public class UpdateRouteLegValidator : AbstractValidator<UpdateRouteLegCommand>
{
    public UpdateRouteLegValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.LegName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.DistanceKm).GreaterThan(0);
        RuleFor(x => x.MaxSpeedLimitKmH).InclusiveBetween(20, 110);
    }
}

public class ConfigureRouteLegsSequenceValidator : AbstractValidator<ConfigureRouteLegsSequenceCommand>
{
    public ConfigureRouteLegsSequenceValidator()
    {
        RuleFor(x => x.MasterRouteId).GreaterThan(0);
        RuleFor(x => x.Legs).NotEmpty().WithMessage("Debe incluir al menos un tramo en la secuencia de la ruta.");
    }
}

public class CreateClientCommercialRouteValidator : AbstractValidator<CreateClientCommercialRouteCommand>
{
    public CreateClientCommercialRouteValidator()
    {
        RuleFor(x => x.MasterRouteId).GreaterThan(0);
        RuleFor(x => x.CustomerId).GreaterThan(0);
        RuleFor(x => x.CustomerName).NotEmpty();
        RuleFor(x => x.EffectiveStartDateUtc).LessThanOrEqualTo(x => x.EffectiveEndDateUtc)
            .WithMessage("La fecha de inicio de vigencia no puede ser posterior a la fecha de fin.");

        RuleFor(x => x.RatePerKm).GreaterThanOrEqualTo(0);
        RuleFor(x => x.RatePerTrip).GreaterThanOrEqualTo(0);
        RuleFor(x => x.RatePerPassenger).GreaterThanOrEqualTo(0);
    }
}

public class SaveRouteOperationalParametersValidator : AbstractValidator<SaveRouteOperationalParametersCommand>
{
    public SaveRouteOperationalParametersValidator()
    {
        RuleFor(x => x.MasterRouteId).GreaterThan(0);
        RuleFor(x => x.GpsGeofenceRadiusMeters).InclusiveBetween(50, 2000);
        RuleFor(x => x.MaxAllowedStops).GreaterThanOrEqualTo(0);
    }
}

public class RecordRouteLegExecutionValidator : AbstractValidator<RecordRouteLegExecutionCommand>
{
    public RecordRouteLegExecutionValidator()
    {
        RuleFor(x => x.TripAssignmentId).GreaterThan(0);
        RuleFor(x => x.TripFolio).NotEmpty();
        RuleFor(x => x.RouteLegId).GreaterThan(0);
        RuleFor(x => x.RecordedDistanceKm).GreaterThan(0);
        RuleFor(x => x.VehicleEconomicNumber).NotEmpty();
    }
}
