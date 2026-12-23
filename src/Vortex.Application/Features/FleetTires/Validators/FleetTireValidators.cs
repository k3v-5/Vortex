using FluentValidation;
using Vortex.Application.Features.FleetTires.Dtos;

namespace Vortex.Application.Features.FleetTires.Validators;

public class CreateOrUpdateTireValidator : AbstractValidator<CreateOrUpdateTirePayload>
{
    public CreateOrUpdateTireValidator()
    {
        RuleFor(x => x.TireCode)
            .NotEmpty().WithMessage("El código del neumático es requerido.")
            .MaximumLength(50).WithMessage("El código del neumático no puede exceder 50 caracteres.");

        RuleFor(x => x.SerialNumber)
            .NotEmpty().WithMessage("El número de serie es requerido.")
            .MaximumLength(100).WithMessage("El número de serie no puede exceder 100 caracteres.");

        RuleFor(x => x.DotCode)
            .NotEmpty().WithMessage("El código DOT es requerido.")
            .MaximumLength(20).WithMessage("El código DOT no puede exceder 20 caracteres.");

        RuleFor(x => x.Brand)
            .NotEmpty().WithMessage("La marca del neumático es requerida.")
            .MaximumLength(100).WithMessage("La marca no puede exceder 100 caracteres.");

        RuleFor(x => x.Model)
            .NotEmpty().WithMessage("El modelo del neumático es requerido.")
            .MaximumLength(100).WithMessage("El modelo no puede exceder 100 caracteres.");

        RuleFor(x => x.Size)
            .NotEmpty().WithMessage("La medida del neumático es requerida.")
            .MaximumLength(50).WithMessage("La medida no puede exceder 50 caracteres.");

        RuleFor(x => x.InitialTreadDepthMm)
            .GreaterThan(0).WithMessage("La profundidad inicial de la banda de rodamiento debe ser mayor a 0 mm.");

        RuleFor(x => x.TargetPressurePsi)
            .GreaterThan(0).WithMessage("La presión objetivo de inflado debe ser mayor a 0 PSI.");

        RuleFor(x => x.PurchaseCost)
            .GreaterThanOrEqualTo(0).WithMessage("El costo de adquisición no puede ser negativo.");

        RuleFor(x => x.WarehouseLocation)
            .NotEmpty().WithMessage("La ubicación o almacén es requerida.")
            .MaximumLength(150).WithMessage("La ubicación no puede exceder 150 caracteres.");
    }
}

public class AssignTireValidator : AbstractValidator<AssignTirePayload>
{
    public AssignTireValidator()
    {
        RuleFor(x => x.TireId)
            .GreaterThan(0).WithMessage("El identificador del neumático debe ser válido.");

        RuleFor(x => x.UnitId)
            .GreaterThan(0).WithMessage("El identificador de la unidad debe ser válido.");

        RuleFor(x => x.UnitEconomicNumber)
            .NotEmpty().WithMessage("El número económico de la unidad es requerido.")
            .MaximumLength(50).WithMessage("El número económico no puede exceder 50 caracteres.");

        RuleFor(x => x.UnitType)
            .NotEmpty().WithMessage("El tipo de unidad es requerido.")
            .MaximumLength(50).WithMessage("El tipo de unidad no puede exceder 50 caracteres.");

        RuleFor(x => x.WheelPosition)
            .NotEmpty().WithMessage("La posición de la rueda es requerida.")
            .MaximumLength(20).WithMessage("La posición no puede exceder 20 caracteres.");

        RuleFor(x => x.MountOdometerKm)
            .GreaterThanOrEqualTo(0).WithMessage("El odómetro al montaje no puede ser negativo.");

        RuleFor(x => x.MountedByWorkerName)
            .NotEmpty().WithMessage("El técnico o mecánico responsable del montaje es requerido.")
            .MaximumLength(150).WithMessage("El nombre del técnico no puede exceder 150 caracteres.");
    }
}

public class DismountTireValidator : AbstractValidator<DismountTirePayload>
{
    public DismountTireValidator()
    {
        RuleFor(x => x.AssignmentId)
            .GreaterThan(0).WithMessage("El identificador de la asignación debe ser válido.");

        RuleFor(x => x.DismountOdometerKm)
            .GreaterThanOrEqualTo(0).WithMessage("El odómetro al desmontaje no puede ser negativo.");

        RuleFor(x => x.DismountTreadDepthMm)
            .GreaterThanOrEqualTo(0).WithMessage("La profundidad de rodamiento al desmontaje no puede ser negativa.");

        RuleFor(x => x.DismountReason)
            .NotEmpty().WithMessage("El motivo de desmontaje es requerido.")
            .MaximumLength(100).WithMessage("El motivo no puede exceder 100 caracteres.");

        RuleFor(x => x.NewWarehouseLocation)
            .NotEmpty().WithMessage("El nuevo almacén o ubicación de destino es requerido.")
            .MaximumLength(150).WithMessage("La ubicación de destino no puede exceder 150 caracteres.");
    }
}

public class RegisterInspectionValidator : AbstractValidator<RegisterInspectionPayload>
{
    public RegisterInspectionValidator()
    {
        RuleFor(x => x.TireId)
            .GreaterThan(0).WithMessage("El identificador del neumático debe ser válido.");

        RuleFor(x => x.OuterTreadDepthMm)
            .GreaterThanOrEqualTo(0).WithMessage("La profundidad exterior no puede ser negativa.");

        RuleFor(x => x.CenterTreadDepthMm)
            .GreaterThanOrEqualTo(0).WithMessage("La profundidad central no puede ser negativa.");

        RuleFor(x => x.InnerTreadDepthMm)
            .GreaterThanOrEqualTo(0).WithMessage("La profundidad interior no puede ser negativa.");

        RuleFor(x => x.MeasuredPressurePsi)
            .GreaterThanOrEqualTo(0).WithMessage("La presión medida no puede ser negativa.");

        RuleFor(x => x.InspectorWorkerName)
            .NotEmpty().WithMessage("El inspector responsable es requerido.")
            .MaximumLength(150).WithMessage("El nombre del inspector no puede exceder 150 caracteres.");
    }
}

public class CreateRetreadOrderValidator : AbstractValidator<CreateRetreadOrderPayload>
{
    public CreateRetreadOrderValidator()
    {
        RuleFor(x => x.TireId)
            .GreaterThan(0).WithMessage("El identificador del neumático debe ser válido.");

        RuleFor(x => x.VendorProviderId)
            .GreaterThan(0).WithMessage("El identificador del proveedor renovador debe ser válido.");

        RuleFor(x => x.VendorProviderName)
            .NotEmpty().WithMessage("El nombre de la planta renovadora es requerido.")
            .MaximumLength(150).WithMessage("El nombre del proveedor no puede exceder 150 caracteres.");

        RuleFor(x => x.CasingTrackingToken)
            .NotEmpty().WithMessage("El código o folio de rastreo del casco es requerido.")
            .MaximumLength(100).WithMessage("El código de rastreo no puede exceder 100 caracteres.");

        RuleFor(x => x.RepairType)
            .NotEmpty().WithMessage("El tipo de reparación o recauchutado es requerido.")
            .MaximumLength(100).WithMessage("El tipo de reparación no puede exceder 100 caracteres.");

        RuleFor(x => x.TreadPatternModel)
            .NotEmpty().WithMessage("El modelo o diseño de la banda de rodado es requerido.")
            .MaximumLength(100).WithMessage("El diseño de banda no puede exceder 100 caracteres.");

        RuleFor(x => x.RetreadCostMxn)
            .GreaterThanOrEqualTo(0).WithMessage("El costo de renovado no puede ser negativo.");

        RuleFor(x => x.WarrantyMonths)
            .GreaterThanOrEqualTo(0).WithMessage("Los meses de garantía no pueden ser negativos.");
    }
}

public class RegisterScrapValidator : AbstractValidator<RegisterScrapPayload>
{
    public RegisterScrapValidator()
    {
        RuleFor(x => x.TireId)
            .GreaterThan(0).WithMessage("El identificador del neumático debe ser válido.");

        RuleFor(x => x.TechnicalScrapReason)
            .NotEmpty().WithMessage("El dictamen técnico o motivo de desecho es requerido.")
            .MaximumLength(200).WithMessage("El motivo de desecho no puede exceder 200 caracteres.");

        RuleFor(x => x.FinalTreadDepthMm)
            .GreaterThanOrEqualTo(0).WithMessage("La profundidad final no puede ser negativa.");

        RuleFor(x => x.CertifiedInspectorName)
            .NotEmpty().WithMessage("El perito o inspector certificador es requerido.")
            .MaximumLength(150).WithMessage("El nombre del inspector no puede exceder 150 caracteres.");

        RuleFor(x => x.DisposalMethod)
            .NotEmpty().WithMessage("El método de disposición ecológica o confinamiento es requerido.")
            .MaximumLength(150).WithMessage("El método de disposición no puede exceder 150 caracteres.");
    }
}
