using FluentValidation;
using Vortex.Application.Features.RouteHighway.Dtos;

namespace Vortex.Application.Features.RouteHighway.Validators;

public class CreateOrUpdateHighwaySegmentValidator : AbstractValidator<CreateOrUpdateHighwaySegmentPayload>
{
    public CreateOrUpdateHighwaySegmentValidator()
    {
        RuleFor(x => x.SegmentCode)
            .NotEmpty().WithMessage("El código del tramo carretero es obligatorio.")
            .MaximumLength(50).WithMessage("El código del tramo no puede exceder 50 caracteres.");

        RuleFor(x => x.SegmentName)
            .NotEmpty().WithMessage("El nombre descriptivo del tramo es mandatorio.")
            .MaximumLength(200).WithMessage("El nombre del tramo no puede exceder 200 caracteres.");

        RuleFor(x => x.OriginLocalityId)
            .GreaterThan(0).WithMessage("Debe seleccionar una localidad de origen válida.");

        RuleFor(x => x.DestinationLocalityId)
            .GreaterThan(0).WithMessage("Debe seleccionar una localidad de destino válida.")
            .NotEqual(x => x.OriginLocalityId).WithMessage("La localidad de origen y destino no pueden ser iguales.");

        RuleFor(x => x.DistanceKm)
            .GreaterThan(0).WithMessage("La distancia en kilómetros debe ser mayor a 0.");

        RuleFor(x => x.StandardTransitHours)
            .GreaterThanOrEqualTo(0).WithMessage("El tiempo de tránsito estándar debe ser mayor o igual a 0.");
    }
}

public class CreateOrUpdateGeographicLocalityValidator : AbstractValidator<CreateOrUpdateGeographicLocalityPayload>
{
    public CreateOrUpdateGeographicLocalityValidator()
    {
        RuleFor(x => x.LocalityCode)
            .NotEmpty().WithMessage("El código de localidad es obligatorio.")
            .MaximumLength(50).WithMessage("El código no puede exceder 50 caracteres.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre de la localidad es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre no puede exceder 150 caracteres.");

        RuleFor(x => x.State)
            .NotEmpty().WithMessage("El estado o entidad federativa es obligatorio.");

        RuleFor(x => x.Latitude)
            .InclusiveBetween(-90.0, 90.0).WithMessage("La latitud debe estar entre -90 y 90 grados.");

        RuleFor(x => x.Longitude)
            .InclusiveBetween(-180.0, 180.0).WithMessage("La longitud debe estar entre -180 y 180 grados.");
    }
}

public class RegisterMovementClassificationValidator : AbstractValidator<RegisterMovementClassificationPayload>
{
    public RegisterMovementClassificationValidator()
    {
        RuleFor(x => x.ClassificationCode)
            .NotEmpty().WithMessage("El código de clasificación es obligatorio.")
            .MaximumLength(30).WithMessage("El código no puede exceder 30 caracteres.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("La descripción de la clasificación es obligatoria.");

        RuleFor(x => x.DriverPayRateMultiplier)
            .GreaterThan(0).WithMessage("El multiplicador de pago al operador debe ser positivo.");

        RuleFor(x => x.FuelAllowanceFactor)
            .GreaterThan(0).WithMessage("El factor de rendimiento de combustible debe ser positivo.");
    }
}

public class RegisterTrajectoryGeometryValidator : AbstractValidator<RegisterTrajectoryGeometryPayload>
{
    public RegisterTrajectoryGeometryValidator()
    {
        RuleFor(x => x.SegmentId)
            .GreaterThan(0).WithMessage("El ID del tramo carretero asociado es obligatorio.");

        RuleFor(x => x.TrajectoryName)
            .NotEmpty().WithMessage("El nombre de la trayectoria cartográfica es obligatorio.");

        RuleFor(x => x.DistanceKm)
            .GreaterThan(0).WithMessage("La distancia calculada de la trayectoria debe ser mayor a 0.");
    }
}

public class CreateHighwayRouteCheckpointValidator : AbstractValidator<CreateRouteCheckpointPayload>
{
    public CreateHighwayRouteCheckpointValidator()
    {
        RuleFor(x => x.SegmentId)
            .GreaterThan(0).WithMessage("El ID del tramo carretero asociado es obligatorio.");

        RuleFor(x => x.CheckpointName)
            .NotEmpty().WithMessage("El nombre del punto de control o geocerca es obligatorio.");

        RuleFor(x => x.RadiusMeters)
            .InclusiveBetween(50, 5000).WithMessage("El radio de la geocerca debe ser entre 50 y 5000 metros.");
    }
}

public class SaveTransferWarehouseBodegaRequestValidator : AbstractValidator<SaveTransferWarehouseBodegaRequest>
{
    public SaveTransferWarehouseBodegaRequestValidator()
    {
        RuleFor(x => x.Clave)
            .NotEmpty().WithMessage("Debe Capturar todos los campos requeridos");

        RuleFor(x => x.NombreBodega)
            .NotEmpty().WithMessage("Debe Capturar todos los campos requeridos");

        RuleFor(x => x.CountryId)
            .GreaterThan(0).WithMessage("Debe Capturar todos los campos requeridos");
    }
}


public class SaveLegacySegmentMovementClassificationValidator : AbstractValidator<SaveLegacySegmentMovementClassificationRequest>
{
    public SaveLegacySegmentMovementClassificationValidator()
    {
        RuleFor(x => x.Name).NotEmpty().WithMessage("El campo Nombre es requerido");
    }
}
