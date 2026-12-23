using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class CreateYardTireValidator : AbstractValidator<CreateYardTireDto>
{
    public CreateYardTireValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser válido.");
        RuleFor(x => x.TireCode).NotEmpty().MaximumLength(50).WithMessage("El código de llanta es obligatorio.");
        RuleFor(x => x.DotSerialNumber).NotEmpty().MaximumLength(50).WithMessage("El número de serie DOT es obligatorio.");
        RuleFor(x => x.Brand).NotEmpty().MaximumLength(50).WithMessage("La marca del neumático es obligatoria.");
        RuleFor(x => x.Model).NotEmpty().MaximumLength(50).WithMessage("El modelo del neumático es obligatorio.");
        RuleFor(x => x.SizeSpecification).NotEmpty().MaximumLength(30).WithMessage("La medida del neumático es obligatoria.");
        RuleFor(x => x.TireCondition).NotEmpty().WithMessage("La condición del neumático es obligatoria.");
        RuleFor(x => x.YardLocationCode).NotEmpty().WithMessage("El código del patio es obligatorio.");
        RuleFor(x => x.TreadDepthMm).GreaterThanOrEqualTo(0).WithMessage("La profundidad de surco no puede ser negativa.");
        RuleFor(x => x.PressurePsi).GreaterThan(0).WithMessage("La presión del neumático debe ser mayor a cero.");
        RuleFor(x => x.PurchaseCost).GreaterThanOrEqualTo(0).WithMessage("El costo no puede ser negativo.");
    }
}

public class UpdateYardTireValidator : AbstractValidator<UpdateYardTireDto>
{
    public UpdateYardTireValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0).WithMessage("El ID de llanta es obligatorio.");
        RuleFor(x => x.Brand).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Model).NotEmpty().MaximumLength(50);
        RuleFor(x => x.SizeSpecification).NotEmpty().MaximumLength(30);
        RuleFor(x => x.TreadDepthMm).GreaterThanOrEqualTo(0);
        RuleFor(x => x.PressurePsi).GreaterThan(0);
    }
}

public class MountYardTireValidator : AbstractValidator<MountYardTireDto>
{
    public MountYardTireValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.TireInventoryId).GreaterThan(0).WithMessage("Debe seleccionar una llanta válida.");
        RuleFor(x => x.UnitEconomicNumber).NotEmpty().WithMessage("El número económico de la unidad es obligatorio.");
        RuleFor(x => x.AxleNumber).InclusiveBetween(1, 6).WithMessage("El número de eje debe estar entre 1 y 6.");
        RuleFor(x => x.PositionCode).NotEmpty().WithMessage("La posición de montaje es obligatoria.");
        RuleFor(x => x.AxleType).NotEmpty().WithMessage("El tipo de eje es obligatorio.");
        RuleFor(x => x.MountingOdometerKm).GreaterThanOrEqualTo(0).WithMessage("El odómetro no puede ser negativo.");
        RuleFor(x => x.MountingTreadDepthMm).GreaterThan(0).WithMessage("La profundidad milimétrica al montaje debe ser mayor a cero.");
        RuleFor(x => x.TechnicianName).NotEmpty().WithMessage("El nombre del técnico montador es obligatorio.");
        RuleFor(x => x.CalibratedTorqueFootPounds).InclusiveBetween(400m, 550m).WithMessage("El torque de tuercas debe encontrarse entre 400 y 550 lb-ft.");
    }
}

public class DismountYardTireValidator : AbstractValidator<DismountYardTireDto>
{
    public DismountYardTireValidator()
    {
        RuleFor(x => x.MountingId).GreaterThan(0).WithMessage("El registro de montaje es obligatorio.");
        RuleFor(x => x.DismountOdometerKm).GreaterThanOrEqualTo(0).WithMessage("El odómetro de desmontaje debe ser válido.");
        RuleFor(x => x.DismountTreadDepthMm).GreaterThanOrEqualTo(0).WithMessage("La profundidad milimétrica debe ser mayor o igual a cero.");
        RuleFor(x => x.DismountReason).NotEmpty().WithMessage("El motivo de desmontaje es obligatorio.");
        RuleFor(x => x.DismountTechnicianName).NotEmpty().WithMessage("El técnico que desmonta es obligatorio.");
        RuleFor(x => x.TargetDestination).NotEmpty().WithMessage("El destino del neumático es obligatorio.");
    }
}

public class RecordMillimeterInspectionValidator : AbstractValidator<RecordMillimeterInspectionDto>
{
    public RecordMillimeterInspectionValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.TireInventoryId).GreaterThan(0);
        RuleFor(x => x.UnitEconomicNumber).NotEmpty();
        RuleFor(x => x.PositionCode).NotEmpty();
        RuleFor(x => x.InspectorTechnicianName).NotEmpty().WithMessage("El nombre del inspector es obligatorio.");
        RuleFor(x => x.OuterShoulderDepthMm).GreaterThanOrEqualTo(0).WithMessage("La lectura de hombro exterior no puede ser negativa.");
        RuleFor(x => x.CenterTreadDepthMm).GreaterThanOrEqualTo(0).WithMessage("La lectura del centro no puede ser negativa.");
        RuleFor(x => x.InnerShoulderDepthMm).GreaterThanOrEqualTo(0).WithMessage("La lectura de hombro interior no puede ser negativa.");
        RuleFor(x => x.TpmsMeasuredPressurePsi).GreaterThan(0).WithMessage("La presión medida debe ser mayor a cero.");
    }
}

public class ExecuteYardTireRotationValidator : AbstractValidator<ExecuteYardTireRotationDto>
{
    public ExecuteYardTireRotationValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.UnitEconomicNumber).NotEmpty().WithMessage("La unidad vehicular es obligatoria.");
        RuleFor(x => x.RotationTechnicianName).NotEmpty().WithMessage("El técnico responsable es obligatorio.");
        RuleFor(x => x.RotationPattern).NotEmpty().WithMessage("El patrón de rotación es obligatorio.");
        RuleFor(x => x.AppliedTorqueFootPounds).InclusiveBetween(400m, 550m).WithMessage("El torque aplicado debe estar en el rango estándar (400-550 lb-ft).");
        RuleFor(x => x.Movements).NotEmpty().WithMessage("Debe incluir al menos un movimiento de rotación.");
    }
}

public class CreateRetreadShipmentValidator : AbstractValidator<CreateRetreadShipmentDto>
{
    public CreateRetreadShipmentValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.TireInventoryId).GreaterThan(0);
        RuleFor(x => x.RetreadPlantName).NotEmpty().WithMessage("La planta de renovado es obligatoria.");
        RuleFor(x => x.ShipmentGuideNumber).NotEmpty().WithMessage("El número de guía o folio de envío es obligatorio.");
        RuleFor(x => x.ApprovedRetreadTreadPattern).NotEmpty().WithMessage("El dibujo de banda aprobado es obligatorio.");
        RuleFor(x => x.RetreadCycleIndex).NotEmpty().WithMessage("El ciclo de recubrimiento (R1/R2/R3) es obligatorio.");
    }
}

public class ReceiveRetreadOrderValidator : AbstractValidator<ReceiveRetreadOrderDto>
{
    public ReceiveRetreadOrderValidator()
    {
        RuleFor(x => x.OrderId).GreaterThan(0);
        RuleFor(x => x.ReceptionQualityInspector).NotEmpty().WithMessage("El inspector de calidad receptor es obligatorio.");
        RuleFor(x => x.PostRetreadTreadDepthMm).GreaterThan(0).WithMessage("La profundidad milimétrica del neumático renovado debe ser positiva.");
        RuleFor(x => x.RetreadCost).GreaterThanOrEqualTo(0).WithMessage("El costo de renovado no puede ser negativo.");
    }
}

public class RecordScrapDisposalValidator : AbstractValidator<RecordScrapDisposalDto>
{
    public RecordScrapDisposalValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.TireInventoryId).GreaterThan(0);
        RuleFor(x => x.CertifiedTechnicianName).NotEmpty().WithMessage("El técnico certificado que emite el dictamen es obligatorio.");
        RuleFor(x => x.AuthorizingManagerName).NotEmpty().WithMessage("El gerente o supervisor que autoriza la baja es obligatorio.");
        RuleFor(x => x.DamageClassification).NotEmpty().WithMessage("La clasificación de avería o daño es obligatoria.");
        RuleFor(x => x.EcologicalDisposalCertificateNumber).NotEmpty().WithMessage("El número de certificado de disposición ecológica es obligatorio.");
        RuleFor(x => x.ScrapRecyclingFacilityName).NotEmpty().WithMessage("La empresa de reciclaje autorizada es obligatoria.");
    }
}
