using Vortex.Application.Dtos;
using FluentValidation;

namespace Vortex.Application.Validators;

public class CreateTireAxleSchemePositionValidator : AbstractValidator<CreateTireAxleSchemePositionDto>
{
    public CreateTireAxleSchemePositionValidator()
    {
        RuleFor(x => x.VehicleConfiguration)
            .NotEmpty().WithMessage("La configuración del vehículo es requerida.")
            .MaximumLength(50);

        RuleFor(x => x.AxleNumber)
            .InclusiveBetween(1, 8).WithMessage("El número de eje debe ubicarse entre 1 y 8.");

        RuleFor(x => x.PositionCode)
            .NotEmpty().WithMessage("El código de posición es requerido.")
            .MaximumLength(30);

        RuleFor(x => x.PositionName)
            .NotEmpty().WithMessage("El nombre descriptivo de posición es requerido.")
            .MaximumLength(100);

        RuleFor(x => x.AxleFunction)
            .NotEmpty().WithMessage("La función del eje es requerida (DIRECCION, TRACCION, ARRASTRE).");
    }
}

public class CreateTireModelDesignValidator : AbstractValidator<CreateTireModelDesignDto>
{
    public CreateTireModelDesignValidator()
    {
        RuleFor(x => x.BrandName)
            .NotEmpty().WithMessage("La marca de neumático es requerida.")
            .MaximumLength(80);

        RuleFor(x => x.ModelCode)
            .NotEmpty().WithMessage("El código de modelo es requerido.")
            .MaximumLength(50);

        RuleFor(x => x.ModelName)
            .NotEmpty().WithMessage("El nombre de modelo es requerido.")
            .MaximumLength(120);

        RuleFor(x => x.SizeSpecification)
            .NotEmpty().WithMessage("La medida del neumático es requerida.")
            .MaximumLength(40);

        RuleFor(x => x.OriginalTreadDepthMm)
            .GreaterThan(0).WithMessage("La profundidad original debe ser mayor a cero.")
            .LessThanOrEqualTo(35).WithMessage("La profundidad de dibujo excede el límite físico razonable (35 mm).");

        RuleFor(x => x.RecommendedInflationPsi)
            .InclusiveBetween(70m, 140m).WithMessage("La presión nominal debe estar en el rango de 70 a 140 PSI.");
    }
}

public class CreateTireSpecificationValidator : AbstractValidator<CreateTireSpecificationDto>
{
    public CreateTireSpecificationValidator()
    {
        RuleFor(x => x.TireCode)
            .NotEmpty().WithMessage("El código económico de la llanta es requerido.")
            .MaximumLength(50);

        RuleFor(x => x.DotCode)
            .NotEmpty().WithMessage("El código DOT de fabricación es requerido.")
            .MaximumLength(40);

        RuleFor(x => x.Brand)
            .NotEmpty().WithMessage("La marca es requerida.");

        RuleFor(x => x.Model)
            .NotEmpty().WithMessage("El modelo es requerido.");

        RuleFor(x => x.Size)
            .NotEmpty().WithMessage("La medida es requerida.");

        RuleFor(x => x.PurchaseCost)
            .GreaterThanOrEqualTo(0).WithMessage("El costo de adquisición no puede ser negativo.");

        RuleFor(x => x.InitialTreadDepthMm)
            .GreaterThan(0).WithMessage("La profundidad inicial debe ser mayor a cero.");
    }
}

public class TireMountRequestValidator : AbstractValidator<MountTireRequestDto>
{
    public TireMountRequestValidator()
    {
        RuleFor(x => x.TireCode)
            .NotEmpty().WithMessage("El código del neumático a montar es requerido.");

        RuleFor(x => x.UnitPlate)
            .NotEmpty().WithMessage("La placa de la unidad de destino es requerida.");

        RuleFor(x => x.PositionCode)
            .NotEmpty().WithMessage("El código de posición de eje es requerido.");

        RuleFor(x => x.MountingOdometer)
            .GreaterThan(0).WithMessage("El odómetro de montaje debe ser mayor a cero.");

        RuleFor(x => x.MountingTreadDepthMm)
            .GreaterThan(0).WithMessage("La medición de profundidad milimétrica al montar debe ser mayor a cero.");

        RuleFor(x => x.CurrentPressurePsi)
            .InclusiveBetween(50m, 140m).WithMessage("La presión de inflado medida debe ubicarse entre 50 y 140 PSI.");

        RuleFor(x => x.TechnicianUsername)
            .NotEmpty().WithMessage("El nombre o usuario del técnico montador es requerido.");
    }
}

public class TireDismountRequestValidator : AbstractValidator<DismountTireRequestDto>
{
    public TireDismountRequestValidator()
    {
        RuleFor(x => x.TireCode)
            .NotEmpty().WithMessage("El código del neumático a desmontar es requerido.");

        RuleFor(x => x.DismountOdometer)
            .GreaterThan(0).WithMessage("El odómetro de desmontaje debe ser mayor a cero.");

        RuleFor(x => x.CurrentTreadDepthMm)
            .GreaterThanOrEqualTo(0).WithMessage("La profundidad actual no puede ser negativa.");

        RuleFor(x => x.Reason)
            .NotEmpty().WithMessage("El motivo de desmontaje es requerido (ROTACION, DESGASTE, DANIO, SCRAP).");

        RuleFor(x => x.DestinationStatus)
            .NotEmpty().WithMessage("El estatus destino es requerido (ALMACEN, EN_RENOVADO, DESECHO).");

        RuleFor(x => x.TechnicianUsername)
            .NotEmpty().WithMessage("El técnico que realiza el desmontaje es requerido.");
    }
}

public class CreateTireDamageDiagnosisValidator : AbstractValidator<CreateTireDamageDiagnosisDto>
{
    public CreateTireDamageDiagnosisValidator()
    {
        RuleFor(x => x.TireCode)
            .NotEmpty().WithMessage("El código del neumático diagnosticado es requerido.");

        RuleFor(x => x.AffectedZone)
            .NotEmpty().WithMessage("La zona afectada del neumático es requerida.");

        RuleFor(x => x.DamageType)
            .NotEmpty().WithMessage("El tipo de daño es requerido.");

        RuleFor(x => x.RootCause)
            .NotEmpty().WithMessage("La causa raíz del daño es requerida.");

        RuleFor(x => x.TechnicalVerdict)
            .NotEmpty().WithMessage("El dictamen técnico es requerido.");

        RuleFor(x => x.TechnicianUsername)
            .NotEmpty().WithMessage("El técnico o perito dictaminador es requerido.");
    }
}

public class CreateRoadsideEmergencyServiceValidator : AbstractValidator<CreateRoadsideEmergencyServiceDto>
{
    public CreateRoadsideEmergencyServiceValidator()
    {
        RuleFor(x => x.TireCode)
            .NotEmpty().WithMessage("El código del neumático reparado es requerido.");

        RuleFor(x => x.UnitPlate)
            .NotEmpty().WithMessage("La placa del tracto o remolque es requerida.");

        RuleFor(x => x.RepairType)
            .NotEmpty().WithMessage("El tipo de servicio o talacha es requerido.");

        RuleFor(x => x.ServiceProviderName)
            .NotEmpty().WithMessage("El nombre del proveedor llantero o vulcanizadora es requerido.");

        RuleFor(x => x.ServiceCost)
            .GreaterThanOrEqualTo(0).WithMessage("El costo del auxilio llantero no puede ser negativo.");

        RuleFor(x => x.AuthorizedByUsername)
            .NotEmpty().WithMessage("El usuario que autoriza el gasto de talacha es requerido.");
    }
}

public class CreateRetreadBatchItemValidator : AbstractValidator<CreateRetreadBatchItemDto>
{
    public CreateRetreadBatchItemValidator()
    {
        RuleFor(x => x.BatchFolio)
            .NotEmpty().WithMessage("El folio de lote de renovado es requerido.");

        RuleFor(x => x.TireCode)
            .NotEmpty().WithMessage("El código de llanta/casco es requerido.");

        RuleFor(x => x.RetreadPlantName)
            .NotEmpty().WithMessage("La planta de renovado es requerida.");

        RuleFor(x => x.AppliedTreadPattern)
            .NotEmpty().WithMessage("El diseño de banda de renovado es requerido.");

        RuleFor(x => x.RetreadUnitCost)
            .GreaterThanOrEqualTo(0).WithMessage("El costo unitario de renovado no puede ser negativo.");
    }
}
