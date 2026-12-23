using Vortex.Application.Features.SpecializedDispatch.Dtos;
using FluentValidation;

namespace Vortex.Application.Features.SpecializedDispatch.Validators;

public class CreateSpecializedDispatchRequestValidator : AbstractValidator<CreateSpecializedDispatchRequest>
{
    public CreateSpecializedDispatchRequestValidator()
    {
        RuleFor(x => x.ServiceOrderId).GreaterThan(0).WithMessage("El ID de orden de servicio debe ser válido.");
        RuleFor(x => x.TripReference).NotEmpty().WithMessage("La referencia de viaje no puede estar vacía.");
        RuleFor(x => x.CustomerId).GreaterThan(0).WithMessage("El cliente debe ser válido.");
        RuleFor(x => x.CustomerName).NotEmpty().WithMessage("El nombre del cliente es obligatorio.");
        RuleFor(x => x.OriginLocation).NotEmpty().WithMessage("El origen del despacho es obligatorio.");
        RuleFor(x => x.DestinationLocation).NotEmpty().WithMessage("El destino del despacho es obligatorio.");
        RuleFor(x => x.VehicleCount).GreaterThan(0).WithMessage("El conteo de vehículos debe ser al menos 1.");
    }
}

public class CreateReturnTripRequestValidator : AbstractValidator<CreateReturnTripRequest>
{
    public CreateReturnTripRequestValidator()
    {
        RuleFor(x => x.OriginalServiceOrderId).GreaterThan(0).WithMessage("La orden de servicio de origen debe ser válida.");
        RuleFor(x => x.CustomerId).GreaterThan(0).WithMessage("El cliente debe ser válido.");
        RuleFor(x => x.CustomerName).NotEmpty().WithMessage("El nombre del cliente es requerido.");
        RuleFor(x => x.OriginLocation).NotEmpty().WithMessage("El origen de recolección es requerido.");
        RuleFor(x => x.DestinationLocation).NotEmpty().WithMessage("El destino de devolución es requerido.");
        RuleFor(x => x.InvertedSegmentsCount).GreaterThan(0).WithMessage("Debe incluir al menos 1 tramo invertido.");
        RuleFor(x => x.TotalDistanceKm).GreaterThanOrEqualTo(0).WithMessage("Los kilómetros totales no pueden ser negativos.");
    }
}

public class AuthorizeReturnTripRequestValidator : AbstractValidator<AuthorizeReturnTripRequest>
{
    public AuthorizeReturnTripRequestValidator()
    {
        RuleFor(x => x.AuthorizationCode).NotEmpty().WithMessage("El código de autorización de supervisor es obligatorio.");
    }
}

public class CreateSpecialRouteRequestValidator : AbstractValidator<CreateSpecialRouteRequest>
{
    public CreateSpecialRouteRequestValidator()
    {
        RuleFor(x => x.RouteCode).NotEmpty().WithMessage("El código de ruta especial es obligatorio.");
        RuleFor(x => x.RouteName).NotEmpty().WithMessage("El nombre descriptivo de la ruta es obligatorio.");
        RuleFor(x => x.BaseOriginId).GreaterThan(0).WithMessage("La base operativa de origen debe ser válida.");
        RuleFor(x => x.DestinationCity).NotEmpty().WithMessage("La ciudad de destino es obligatoria.");
        RuleFor(x => x.TotalKilometers).GreaterThan(0).WithMessage("Los kilómetros totales de la ruta deben ser mayores a 0.");
        RuleFor(x => x.DefaultFuelEfficiencyBenchmark).GreaterThan(0).WithMessage("El rendimiento benchmark debe ser mayor a 0.");
    }
}

public class SyncMyScaniaTelemetryRequestValidator : AbstractValidator<SyncMyScaniaTelemetryRequest>
{
    public SyncMyScaniaTelemetryRequestValidator()
    {
        RuleFor(x => x.UnitEconomicNumber).NotEmpty().WithMessage("El número económico de la unidad es requerido.");
        RuleFor(x => x.Vin).NotEmpty().WithMessage("El número de serie / VIN del vehículo es requerido.");
        RuleFor(x => x.OdometerKm).GreaterThanOrEqualTo(0).WithMessage("El odómetro no puede ser negativo.");
        RuleFor(x => x.FuelLevelPercentage).InclusiveBetween(0, 100).WithMessage("El nivel de combustible debe estar entre 0% y 100%.");
    }
}

public class ReallocateUnitBaseRequestValidator : AbstractValidator<ReallocateUnitBaseRequest>
{
    public ReallocateUnitBaseRequestValidator()
    {
        RuleFor(x => x.UnitId).GreaterThan(0).WithMessage("La unidad a reasignar debe ser válida.");
        RuleFor(x => x.UnitEconomicNumber).NotEmpty().WithMessage("El número económico es requerido.");
        RuleFor(x => x.PreviousBaseId).GreaterThan(0).WithMessage("La base de origen debe ser válida.");
        RuleFor(x => x.TargetBaseId).GreaterThan(0).WithMessage("La base de destino debe ser válida.");
        RuleFor(x => x.TargetBaseId).NotEqual(x => x.PreviousBaseId).WithMessage("La base de destino no puede ser idéntica a la base de origen.");
    }
}

public class RegisterUnitRetentionHoldRequestValidator : AbstractValidator<RegisterUnitRetentionHoldRequest>
{
    public RegisterUnitRetentionHoldRequestValidator()
    {
        RuleFor(x => x.UnitId).GreaterThan(0).WithMessage("La unidad es requerida.");
        RuleFor(x => x.UnitEconomicNumber).NotEmpty().WithMessage("El número económico es requerido.");
        RuleFor(x => x.CustomerId).GreaterThan(0).WithMessage("El cliente debe ser válido.");
        RuleFor(x => x.DestinationFacility).NotEmpty().WithMessage("La instalación / patio del cliente es requerida.");
    }
}

public class CoupleEquipmentRelationRequestValidator : AbstractValidator<CoupleEquipmentRelationRequest>
{
    public CoupleEquipmentRelationRequestValidator()
    {
        RuleFor(x => x.PrimaryUnitId).GreaterThan(0).WithMessage("La unidad tractora motriz debe ser válida.");
        RuleFor(x => x.SecondaryUnitId).GreaterThan(0).WithMessage("El equipo secundario / remolque debe ser válido.");
        RuleFor(x => x.SecondaryUnitId).NotEqual(x => x.PrimaryUnitId).WithMessage("La unidad motriz y el equipo acoplado no pueden ser la misma unidad.");
        RuleFor(x => x.SecondaryType).NotEmpty().WithMessage("El tipo de equipo secundario es requerido.");
    }
}
