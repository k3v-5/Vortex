using FluentValidation;
using Vortex.Application.Features.OperationalTracking.Dtos;

namespace Vortex.Application.Features.OperationalTracking.Validators;

public class CreateTripLogValidator : AbstractValidator<CreateTripLogRequest>
{
    public CreateTripLogValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
        RuleFor(x => x.AssignmentOrderId).GreaterThan(0).WithMessage("La orden de asignación es obligatoria.");
        RuleFor(x => x.AssignmentOrderFolio).NotEmpty().MaximumLength(50).WithMessage("El folio de la orden de asignación es obligatorio.");
        RuleFor(x => x.TractorUnitId).GreaterThan(0).WithMessage("La unidad tractocamión es obligatoria.");
        RuleFor(x => x.TractorEconomicNumber).NotEmpty().MaximumLength(50).WithMessage("El número económico del tracto es obligatorio.");
        RuleFor(x => x.DriverEmployeeId).GreaterThan(0).WithMessage("El operador es obligatorio.");
        RuleFor(x => x.DriverFullName).NotEmpty().MaximumLength(150).WithMessage("El nombre del operador es obligatorio.");
        RuleFor(x => x.Origin).NotEmpty().MaximumLength(150).WithMessage("El origen es obligatorio.");
        RuleFor(x => x.Destination).NotEmpty().MaximumLength(150).WithMessage("El destino es obligatorio.");
        RuleFor(x => x.InitialOdometer).GreaterThanOrEqualTo(0).WithMessage("El odómetro inicial debe ser mayor o igual a cero.");
    }
}

public class AddTripCheckpointValidator : AbstractValidator<AddTripCheckpointRequest>
{
    public AddTripCheckpointValidator()
    {
        RuleFor(x => x.TripLogId).GreaterThan(0).WithMessage("El ID de bitácora de viaje es obligatorio.");
        RuleFor(x => x.EventType).NotEmpty().WithMessage("El tipo de evento es obligatorio.");
        RuleFor(x => x.LocationName).NotEmpty().MaximumLength(200).WithMessage("El nombre de la ubicación es obligatorio.");
        RuleFor(x => x.Odometer).GreaterThanOrEqualTo(0).WithMessage("El odómetro debe ser mayor o igual a cero.");
        RuleFor(x => x.ReportedBy).NotEmpty().MaximumLength(100).WithMessage("El usuario o reportero es obligatorio.");
    }
}

public class AddTripObservationValidator : AbstractValidator<AddTripObservationRequest>
{
    public AddTripObservationValidator()
    {
        RuleFor(x => x.TripLogId).GreaterThan(0).WithMessage("El ID de bitácora de viaje es obligatorio.");
        RuleFor(x => x.Category).NotEmpty().MaximumLength(50).WithMessage("La categoría de la observación es obligatoria.");
        RuleFor(x => x.Title).NotEmpty().MaximumLength(150).WithMessage("El título o resumen es obligatorio.");
        RuleFor(x => x.Comments).NotEmpty().MaximumLength(1000).WithMessage("Los comentarios son obligatorios.");
    }
}

public class RecordRouteDeviationValidator : AbstractValidator<RecordRouteDeviationRequest>
{
    public RecordRouteDeviationValidator()
    {
        RuleFor(x => x.TripLogId).GreaterThan(0).WithMessage("El ID de bitácora de viaje es obligatorio.");
        RuleFor(x => x.OriginalRouteName).NotEmpty().MaximumLength(150).WithMessage("La ruta original es obligatoria.");
        RuleFor(x => x.DeviatedRouteName).NotEmpty().MaximumLength(150).WithMessage("La ruta desviada es obligatoria.");
        RuleFor(x => x.Reason).NotEmpty().MaximumLength(300).WithMessage("El motivo del desvío es obligatorio.");
    }
}

public class TruncateRouteValidator : AbstractValidator<TruncateRouteRequest>
{
    public TruncateRouteValidator()
    {
        RuleFor(x => x.TripLogId).GreaterThan(0).WithMessage("El ID de bitácora de viaje es obligatorio.");
        RuleFor(x => x.ReasonCategory).NotEmpty().MaximumLength(100).WithMessage("La categoría de causa de truncado es obligatoria.");
        RuleFor(x => x.Description).NotEmpty().MaximumLength(500).WithMessage("La descripción detallada es obligatoria.");
    }
}

public class FinishRouteValidator : AbstractValidator<FinishRouteRequest>
{
    public FinishRouteValidator()
    {
        RuleFor(x => x.TripLogId).GreaterThan(0).WithMessage("El ID de bitácora de viaje es obligatorio.");
        RuleFor(x => x.FinalOdometer).GreaterThan(0).WithMessage("El odómetro final debe ser mayor a cero.");
        RuleFor(x => x.FinishedBy).NotEmpty().MaximumLength(100).WithMessage("El usuario que concluye la ruta es obligatorio.");
    }
}
