using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class CreateTripTrackingMasterRequestValidator : AbstractValidator<CreateTripTrackingMasterRequest>
{
    public CreateTripTrackingMasterRequestValidator()
    {
        RuleFor(x => x.CompanyId)
            .GreaterThan(0).WithMessage("El ID de la empresa debe ser mayor a 0.");

        RuleFor(x => x.AssignmentOrderId)
            .GreaterThan(0).WithMessage("La orden de asignación de viaje es obligatoria.");

        RuleFor(x => x.AssignmentOrderFolio)
            .NotEmpty().WithMessage("El folio de la orden de asignación es obligatorio.")
            .MaximumLength(40);

        RuleFor(x => x.EmployeeId)
            .GreaterThan(0).WithMessage("El operador es obligatorio.");

        RuleFor(x => x.EmployeeFullName)
            .NotEmpty().WithMessage("El nombre del operador es obligatorio.")
            .MaximumLength(150);

        RuleFor(x => x.VehicleEconomicNumber)
            .NotEmpty().WithMessage("El número económico del tractocamión es obligatorio.")
            .MaximumLength(30);

        RuleFor(x => x.OriginCity)
            .NotEmpty().WithMessage("La ciudad de origen es requerida.")
            .MaximumLength(100);

        RuleFor(x => x.DestinationCity)
            .NotEmpty().WithMessage("La ciudad de destino es requerida.")
            .MaximumLength(100);

        RuleFor(x => x.TotalDistanceKm)
            .GreaterThan(0).WithMessage("La distancia total debe ser mayor a cero.");

        RuleFor(x => x.PlannedEtaUtc)
            .GreaterThan(x => x.PlannedDepartureUtc)
            .WithMessage("La fecha estimada de llegada (ETA) debe ser posterior a la salida planificada.");
    }
}

public class RecordCheckpointArrivalRequestValidator : AbstractValidator<RecordCheckpointArrivalRequest>
{
    public RecordCheckpointArrivalRequestValidator()
    {
        RuleFor(x => x.CheckpointId)
            .GreaterThan(0).WithMessage("El ID de punto de control es inválido.");

        RuleFor(x => x.ActualArrivalUtc)
            .NotEmpty().WithMessage("La fecha de arribo real es obligatoria.");
    }
}

public class ReportTrackingIncidentRequestValidator : AbstractValidator<ReportTrackingIncidentRequest>
{
    public ReportTrackingIncidentRequestValidator()
    {
        RuleFor(x => x.MasterTrackingId)
            .GreaterThan(0).WithMessage("El ID de bitácora de seguimiento es obligatorio.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("La descripción del incidente es obligatoria.")
            .MaximumLength(500);

        RuleFor(x => x.ReportedByUsername)
            .NotEmpty().WithMessage("El usuario reportante es obligatorio.")
            .MaximumLength(80);
    }
}

public class ResolveTrackingIncidentRequestValidator : AbstractValidator<ResolveTrackingIncidentRequest>
{
    public ResolveTrackingIncidentRequestValidator()
    {
        RuleFor(x => x.IncidentId)
            .GreaterThan(0).WithMessage("El ID de incidente es obligatorio.");

        RuleFor(x => x.ResolutionNotes)
            .NotEmpty().WithMessage("Las notas de resolución son obligatorias.")
            .MaximumLength(500);

        RuleFor(x => x.ResolvedByUsername)
            .NotEmpty().WithMessage("El usuario resolutor es obligatorio.")
            .MaximumLength(80);
    }
}

public class IngestGpsPingRequestValidator : AbstractValidator<IngestGpsPingRequest>
{
    public IngestGpsPingRequestValidator()
    {
        RuleFor(x => x.MasterTrackingId)
            .GreaterThan(0).WithMessage("El ID de bitácora de seguimiento es obligatorio.");

        RuleFor(x => x.Latitude)
            .InclusiveBetween(-90m, 90m).WithMessage("La latitud debe estar en el rango de -90 a 90 grados.");

        RuleFor(x => x.Longitude)
            .InclusiveBetween(-180m, 180m).WithMessage("La longitud debe estar en el rango de -180 a 180 grados.");

        RuleFor(x => x.SpeedKph)
            .GreaterThanOrEqualTo(0m).WithMessage("La velocidad GPS no puede ser negativa.");
    }
}

public class CloseTripTrackingRequestValidator : AbstractValidator<CloseTripTrackingRequest>
{
    public CloseTripTrackingRequestValidator()
    {
        RuleFor(x => x.MasterTrackingId)
            .GreaterThan(0).WithMessage("El ID de bitácora de seguimiento es obligatorio.");

        RuleFor(x => x.FirstControllerSignature)
            .NotEmpty().WithMessage("La firma del controlador de monitoreo es obligatoria.")
            .MaximumLength(100);
    }
}
