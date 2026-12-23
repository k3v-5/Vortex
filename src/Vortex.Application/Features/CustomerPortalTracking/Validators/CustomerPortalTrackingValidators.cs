using Vortex.Application.Features.CustomerPortalTracking.Dtos;
using FluentValidation;

namespace Vortex.Application.Features.CustomerPortalTracking.Validators;

public class CreateCustomerPortalAccountRequestValidator : AbstractValidator<CreateCustomerPortalAccountRequest>
{
    public CreateCustomerPortalAccountRequestValidator()
    {
        RuleFor(x => x.Username)
            .NotEmpty().WithMessage("El nombre de usuario para el portal es obligatorio.")
            .MinimumLength(3).WithMessage("El usuario debe contener al menos 3 caracteres.")
            .MaximumLength(50).WithMessage("El usuario no puede exceder 50 caracteres.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("El correo electrónico del contacto es obligatorio.")
            .EmailAddress().WithMessage("El formato del correo electrónico no es válido.");

        RuleFor(x => x.CustomerId)
            .GreaterThan(0).WithMessage("El identificador del cliente es obligatorio.");

        RuleFor(x => x.CustomerName)
            .NotEmpty().WithMessage("La razón social del cliente es obligatoria.")
            .MaximumLength(200).WithMessage("La razón social no puede exceder 200 caracteres.");
    }
}

public class CreateFreightShipmentRequestValidator : AbstractValidator<CreateFreightShipmentRequest>
{
    public CreateFreightShipmentRequestValidator()
    {
        RuleFor(x => x.ShipmentFolio)
            .NotEmpty().WithMessage("El folio de embarque / flete es obligatorio.")
            .MaximumLength(50).WithMessage("El folio no puede exceder 50 caracteres.");

        RuleFor(x => x.CustomerId)
            .GreaterThan(0).WithMessage("El cliente asignado es obligatorio.");

        RuleFor(x => x.OriginCity)
            .NotEmpty().WithMessage("La ciudad de origen es obligatoria.")
            .MaximumLength(150).WithMessage("La ciudad de origen no puede exceder 150 caracteres.");

        RuleFor(x => x.DestinationCity)
            .NotEmpty().WithMessage("La ciudad de destino es obligatoria.")
            .MaximumLength(150).WithMessage("La ciudad de destino no puede exceder 150 caracteres.");

        RuleFor(x => x.VehicleUnitEconomic)
            .NotEmpty().WithMessage("La unidad tractora o vehículo económico es obligatorio.");

        RuleFor(x => x.TotalDistanceKm)
            .GreaterThan(0).WithMessage("La distancia estimada de la ruta debe ser mayor a 0 km.");
    }
}

public class RecordGpsPositionRequestValidator : AbstractValidator<RecordGpsPositionRequest>
{
    public RecordGpsPositionRequestValidator()
    {
        RuleFor(x => x.VehicleUnitEconomic)
            .NotEmpty().WithMessage("El número económico de la unidad es obligatorio.");

        RuleFor(x => x.Latitude)
            .InclusiveBetween(-90m, 90m).WithMessage("La latitud debe ser una coordenada válida entre -90 y 90 grados.");

        RuleFor(x => x.Longitude)
            .InclusiveBetween(-180m, 180m).WithMessage("La longitud debe ser una coordenada válida entre -180 y 180 grados.");

        RuleFor(x => x.SpeedKmh)
            .GreaterThanOrEqualTo(0).WithMessage("La velocidad no puede ser negativa.");
    }
}

public class RecordCheckpointEventRequestValidator : AbstractValidator<RecordCheckpointEventRequest>
{
    public RecordCheckpointEventRequestValidator()
    {
        RuleFor(x => x.ShipmentId)
            .GreaterThan(0).WithMessage("El identificador del flete es obligatorio.");

        RuleFor(x => x.EventCode)
            .NotEmpty().WithMessage("El código del hito o checkpoint es obligatorio.")
            .MaximumLength(50).WithMessage("El código del evento no puede exceder 50 caracteres.");

        RuleFor(x => x.EventDescription)
            .NotEmpty().WithMessage("La descripción del checkpoint es obligatoria.")
            .MaximumLength(300).WithMessage("La descripción no puede exceder 300 caracteres.");
    }
}

public class RegisterDeliveryProofRequestValidator : AbstractValidator<RegisterDeliveryProofRequest>
{
    public RegisterDeliveryProofRequestValidator()
    {
        RuleFor(x => x.ShipmentId)
            .GreaterThan(0).WithMessage("El identificador del embarque es obligatorio.");

        RuleFor(x => x.CustomerId)
            .GreaterThan(0).WithMessage("El cliente destinatario es obligatorio.");

        RuleFor(x => x.DocumentType)
            .NotEmpty().WithMessage("El tipo de evidencia documental es obligatorio.");

        RuleFor(x => x.OriginalFileName)
            .NotEmpty().WithMessage("El nombre original del archivo es obligatorio.");

        RuleFor(x => x.FileSizeBytes)
            .GreaterThan(0).WithMessage("El archivo de evidencia no puede estar vacío.");
    }
}

public class CreateCustomerGeofenceRequestValidator : AbstractValidator<CreateCustomerGeofenceRequest>
{
    public CreateCustomerGeofenceRequestValidator()
    {
        RuleFor(x => x.CustomerId)
            .GreaterThan(0).WithMessage("El cliente de la geocerca es obligatorio.");

        RuleFor(x => x.LocationName)
            .NotEmpty().WithMessage("El nombre de la localidad o planta es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre no puede exceder 150 caracteres.");

        RuleFor(x => x.RadiusMeters)
            .InclusiveBetween(50m, 10000m).WithMessage("El radio de la geocerca debe encontrarse entre 50 y 10,000 metros.");
    }
}
