using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class CreateTireRfidPairingValidator : AbstractValidator<CreateTireRfidPairingDto>
{
    public CreateTireRfidPairingValidator()
    {
        RuleFor(x => x.TireCode)
            .NotEmpty().WithMessage("El código del neumático es obligatorio.")
            .MaximumLength(30).WithMessage("El código del neumático no puede exceder 30 caracteres.");

        RuleFor(x => x.RfidTagEpcHex)
            .NotEmpty().WithMessage("El código EPC del tag RFID es obligatorio.")
            .MinimumLength(16).WithMessage("El EPC hexadecimal debe contener al menos 16 caracteres.")
            .MaximumLength(64).WithMessage("El EPC hexadecimal no puede exceder 64 caracteres.");

        RuleFor(x => x.PairedByTechnician)
            .NotEmpty().WithMessage("El nombre del técnico que realiza el emparejamiento es obligatorio.");
    }
}

public class CreateTireDismountRecordValidator : AbstractValidator<CreateTireDismountRecordDto>
{
    public CreateTireDismountRecordValidator()
    {
        RuleFor(x => x.TireCode)
            .NotEmpty().WithMessage("El código del neumático a desmontar es obligatorio.");

        RuleFor(x => x.UnitEconomicNumber)
            .NotEmpty().WithMessage("El número económico de la unidad es obligatorio.");

        RuleFor(x => x.PositionCode)
            .NotEmpty().WithMessage("La posición del neumático es obligatoria.");

        RuleFor(x => x.DismountOdometerKm)
            .GreaterThanOrEqualTo(0).WithMessage("El odómetro al desmontar debe ser mayor o igual a cero.");

        RuleFor(x => x.DismountTreadDepthMm)
            .InclusiveBetween(0m, 35m).WithMessage("La profundidad de dibujo debe encontrarse entre 0 y 35 mm.");

        RuleFor(x => x.DispositionDestination)
            .NotEmpty().WithMessage("El dictamen de destino posterior al desmonte es obligatorio.");
    }
}

public class CreateTireAxleWearAnalysisValidator : AbstractValidator<CreateTireAxleWearAnalysisDto>
{
    public CreateTireAxleWearAnalysisValidator()
    {
        RuleFor(x => x.UnitEconomicNumber)
            .NotEmpty().WithMessage("El número económico de la unidad evaluada es obligatorio.");

        RuleFor(x => x.AxleNumber)
            .InclusiveBetween(1, 6).WithMessage("El número de eje debe encontrarse entre 1 y 6.");

        RuleFor(x => x.LeftOuterMm)
            .InclusiveBetween(0m, 35m).WithMessage("La profundidad de dibujo exterior izquierda debe estar entre 0 y 35 mm.");

        RuleFor(x => x.LeftInnerMm)
            .InclusiveBetween(0m, 35m).WithMessage("La profundidad de dibujo interior izquierda debe estar entre 0 y 35 mm.");

        RuleFor(x => x.RightOuterMm)
            .InclusiveBetween(0m, 35m).WithMessage("La profundidad de dibujo exterior derecha debe estar entre 0 y 35 mm.");

        RuleFor(x => x.RightInnerMm)
            .InclusiveBetween(0m, 35m).WithMessage("La profundidad de dibujo interior derecha debe estar entre 0 y 35 mm.");
    }
}

public class CreateTireCasingRetreadEvaluationValidator : AbstractValidator<CreateTireCasingRetreadEvaluationDto>
{
    public CreateTireCasingRetreadEvaluationValidator()
    {
        RuleFor(x => x.TireCode)
            .NotEmpty().WithMessage("El código del casco a evaluar es obligatorio.");

        RuleFor(x => x.RetreadPlantName)
            .NotEmpty().WithMessage("El nombre de la planta de renovado certificada es obligatorio.");

        RuleFor(x => x.AccumulatedRetreadCycles)
            .GreaterThanOrEqualTo(0).WithMessage("Los ciclos previos de renovado deben ser mayores o iguales a 0.");
    }
}

public class CreateTireConditionCatalogValidator : AbstractValidator<CreateTireConditionCatalogDto>
{
    public CreateTireConditionCatalogValidator()
    {
        RuleFor(x => x.ConditionCode)
            .NotEmpty().WithMessage("El código de la condición es obligatorio.")
            .MaximumLength(30).WithMessage("El código de la condición no puede superar 30 caracteres.");

        RuleFor(x => x.ConditionName)
            .NotEmpty().WithMessage("El nombre descriptivo de la condición es obligatorio.");
    }
}

public class CreateTireSizeSpecificationCatalogValidator : AbstractValidator<CreateTireSizeSpecificationCatalogDto>
{
    public CreateTireSizeSpecificationCatalogValidator()
    {
        RuleFor(x => x.SizeCode)
            .NotEmpty().WithMessage("La clave de medida es obligatoria (ej. 295/75R22.5).");

        RuleFor(x => x.NominalWidthMm)
            .GreaterThan(100).WithMessage("El ancho nominal debe ser mayor a 100 mm.");

        RuleFor(x => x.RimDiameterInches)
            .GreaterThan(10m).WithMessage("El diámetro del rin debe ser mayor a 10 pulgadas.");
    }
}

public class CreateTireDamageTypeCatalogValidator : AbstractValidator<CreateTireDamageTypeCatalogDto>
{
    public CreateTireDamageTypeCatalogValidator()
    {
        RuleFor(x => x.DamageCode)
            .NotEmpty().WithMessage("El código de daño es obligatorio.");

        RuleFor(x => x.DamageName)
            .NotEmpty().WithMessage("La descripción del daño es obligatoria.");
    }
}

public class CreateTireBrandModelCatalogValidator : AbstractValidator<CreateTireBrandModelCatalogDto>
{
    public CreateTireBrandModelCatalogValidator()
    {
        RuleFor(x => x.BrandName)
            .NotEmpty().WithMessage("El nombre de la marca es obligatorio.");

        RuleFor(x => x.ModelName)
            .NotEmpty().WithMessage("El nombre del modelo es obligatorio.");

        RuleFor(x => x.OriginalTreadDepthMm)
            .GreaterThan(0m).WithMessage("La profundidad original debe ser mayor a 0 mm.");
    }
}

public class RecordRfidScanValidator : AbstractValidator<RecordRfidScanDto>
{
    public RecordRfidScanValidator()
    {
        RuleFor(x => x.PairingId)
            .GreaterThan(0).WithMessage("El identificador del emparejamiento RFID es obligatorio.");

        RuleFor(x => x.ScannedLocation)
            .NotEmpty().WithMessage("La ubicación del escaneo RFID es obligatoria.")
            .MaximumLength(150).WithMessage("La ubicación no puede exceder 150 caracteres.");

        RuleFor(x => x.RssiSignalDbm)
            .InclusiveBetween(-120m, 20m).WithMessage("La intensidad de señal RSSI debe estar entre -120 y 20 dBm.");
    }
}

public class SaveTireEntryConditionLegacyValidator : AbstractValidator<SaveTireEntryConditionLegacyDto>
{
    public SaveTireEntryConditionLegacyValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThanOrEqualTo(0).WithMessage("El identificador debe ser mayor o igual a 0.");

        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El nombre de la condición de entrada es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre no puede exceder 150 caracteres.");
    }
}
