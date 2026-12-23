using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class CreateTireAssetRequestValidator : AbstractValidator<CreateTireAssetRequest>
{
    public CreateTireAssetRequestValidator()
    {
        RuleFor(x => x.TireCode)
            .NotEmpty().WithMessage("El código interno de neumático es obligatorio.")
            .MaximumLength(30).WithMessage("El código no puede exceder 30 caracteres.");

        RuleFor(x => x.DotSerialNumber)
            .NotEmpty().WithMessage("El número de serie DOT es obligatorio para auditoría.")
            .MaximumLength(50).WithMessage("El número DOT no puede exceder 50 caracteres.");

        RuleFor(x => x.Brand)
            .NotEmpty().WithMessage("La marca del neumático es obligatoria.")
            .MaximumLength(60);

        RuleFor(x => x.Model)
            .NotEmpty().WithMessage("El modelo del neumático es obligatorio.")
            .MaximumLength(60);

        RuleFor(x => x.SizeSpecification)
            .NotEmpty().WithMessage("La medida del neumático es obligatoria.");

        RuleFor(x => x.PurchaseCost)
            .GreaterThan(0).WithMessage("El costo de adquisición debe ser mayor a 0.");

        RuleFor(x => x.OriginalTreadDepthMm)
            .InclusiveBetween(10.0m, 30.0m)
            .WithMessage("La profundidad original debe estar entre 10.0 y 30.0 mm.");
    }
}

public class MountTireRequestValidator : AbstractValidator<MountTireRequest>
{
    public MountTireRequestValidator()
    {
        RuleFor(x => x.TireAssetId)
            .GreaterThan(0).WithMessage("El ID de neumático es obligatorio.");

        RuleFor(x => x.UnitId)
            .GreaterThan(0).WithMessage("El ID de unidad es obligatorio.");

        RuleFor(x => x.UnitEconomicNumber)
            .NotEmpty().WithMessage("El número económico de la unidad es obligatorio.");

        RuleFor(x => x.AxleNumber)
            .InclusiveBetween(1, 10).WithMessage("El número de eje debe estar entre 1 y 10.");

        RuleFor(x => x.PositionCode)
            .NotEmpty().WithMessage("El código de posición en eje es obligatorio.");

        RuleFor(x => x.MountOdometerKm)
            .GreaterThanOrEqualTo(0).WithMessage("El odómetro de montaje no puede ser negativo.");

        RuleFor(x => x.MountedByTechnician)
            .NotEmpty().WithMessage("El nombre del técnico montador es obligatorio.");
    }
}

public class DismountTireRequestValidator : AbstractValidator<DismountTireRequest>
{
    public DismountTireRequestValidator()
    {
        RuleFor(x => x.DismountOdometerKm)
            .GreaterThan(0).WithMessage("El odómetro de desmontaje debe ser mayor a 0.");

        RuleFor(x => x.DismountTreadDepthMm)
            .InclusiveBetween(0.0m, 30.0m).WithMessage("La profundidad de desmontaje debe ser válida (0 a 30 mm).");

        RuleFor(x => x.DismountReason)
            .NotEmpty().WithMessage("El motivo de desmontaje es obligatorio.");

        RuleFor(x => x.DismountedByTechnician)
            .NotEmpty().WithMessage("El nombre del técnico responsable es obligatorio.");
    }
}

public class RecordTireInspectionRequestValidator : AbstractValidator<RecordTireInspectionRequest>
{
    public RecordTireInspectionRequestValidator()
    {
        RuleFor(x => x.TireAssetId)
            .GreaterThan(0).WithMessage("El ID de neumático es obligatorio.");

        RuleFor(x => x.InspectorName)
            .NotEmpty().WithMessage("El nombre del inspector es obligatorio.");

        RuleFor(x => x.OuterTreadDepthMm)
            .InclusiveBetween(0.0m, 30.0m).WithMessage("Profundidad de hombro exterior inválida.");

        RuleFor(x => x.CenterTreadDepthMm)
            .InclusiveBetween(0.0m, 30.0m).WithMessage("Profundidad de centro inválida.");

        RuleFor(x => x.InnerTreadDepthMm)
            .InclusiveBetween(0.0m, 30.0m).WithMessage("Profundidad de hombro interior inválida.");

        RuleFor(x => x.MeasuredPressurePsi)
            .InclusiveBetween(20.0m, 160.0m).WithMessage("La presión medida debe estar entre 20 y 160 PSI.");
    }
}

public class CreateTireRetreadOrderRequestValidator : AbstractValidator<CreateTireRetreadOrderRequest>
{
    public CreateTireRetreadOrderRequestValidator()
    {
        RuleFor(x => x.TireAssetId)
            .GreaterThan(0).WithMessage("El ID de neumático es obligatorio.");

        RuleFor(x => x.RetreadSupplierName)
            .NotEmpty().WithMessage("El nombre de la planta renovadora es obligatorio.");

        RuleFor(x => x.TreadPatternName)
            .NotEmpty().WithMessage("El diseño de la banda precurada es obligatorio.");

        RuleFor(x => x.TargetTreadDepthMm)
            .InclusiveBetween(12.0m, 26.0m).WithMessage("La profundidad objetivo de la nueva banda debe estar entre 12.0 y 26.0 mm.");

        RuleFor(x => x.RetreadCost)
            .GreaterThan(0).WithMessage("El costo de renovado debe ser mayor a 0.");
    }
}

public class IngestTpmsTelemetryRequestValidator : AbstractValidator<IngestTpmsTelemetryRequest>
{
    public IngestTpmsTelemetryRequestValidator()
    {
        RuleFor(x => x.SensorMacAddress)
            .NotEmpty().WithMessage("La dirección MAC del sensor TPMS es obligatoria.");

        RuleFor(x => x.UnitEconomicNumber)
            .NotEmpty().WithMessage("El número económico de la unidad es obligatorio.");

        RuleFor(x => x.PositionCode)
            .NotEmpty().WithMessage("La posición del sensor es obligatoria.");

        RuleFor(x => x.CurrentPressurePsi)
            .InclusiveBetween(0.0m, 180.0m).WithMessage("La presión del sensor debe ser válida (0 a 180 PSI).");

        RuleFor(x => x.CurrentTemperatureCelsius)
            .InclusiveBetween(-40.0m, 150.0m).WithMessage("La temperatura debe estar en rango vehicular (-40 a 150 °C).");
    }
}
