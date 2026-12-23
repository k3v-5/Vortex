using FluentValidation;
using Vortex.Application.Features.TireLifecycle.Dtos;

namespace Vortex.Application.Features.TireLifecycle.Validators;

public class CreateTireMasterValidator : AbstractValidator<CreateTireMasterRequest>
{
    public CreateTireMasterValidator()
    {
        RuleFor(x => x.EconomicNumber).NotEmpty().WithMessage("El número económico de la llanta es obligatorio.").MaximumLength(50);
        RuleFor(x => x.SerialNumber).NotEmpty().WithMessage("El número de serie es obligatorio.").MaximumLength(100);
        RuleFor(x => x.OriginalTreadDepthMm).GreaterThan(0).WithMessage("La profundidad original debe ser mayor a 0 mm.");
        RuleFor(x => x.CurrentPressurePsi).GreaterThan(0).WithMessage("La presión inicial debe ser mayor a 0 PSI.");
    }
}

public class MountTireValidator : AbstractValidator<MountTireRequest>
{
    public MountTireValidator()
    {
        RuleFor(x => x.TireId).GreaterThan(0).WithMessage("El ID de neumático es inválido.");
        RuleFor(x => x.UnitId).GreaterThan(0).WithMessage("El ID de unidad es obligatorio.");
        RuleFor(x => x.PositionCode).NotEmpty().WithMessage("La posición de montaje es obligatoria.").MaximumLength(20);
        RuleFor(x => x.MountOdometerKm).GreaterThanOrEqualTo(0).WithMessage("El odómetro no puede ser negativo.");
        RuleFor(x => x.MountTreadDepthMm).GreaterThan(0).WithMessage("La profundidad al montar debe ser mayor a 0 mm.");
    }
}

public class UnmountTireValidator : AbstractValidator<UnmountTireRequest>
{
    public UnmountTireValidator()
    {
        RuleFor(x => x.MountId).GreaterThan(0).WithMessage("El ID de montaje es inválido.");
        RuleFor(x => x.UnmountOdometerKm).GreaterThanOrEqualTo(0).WithMessage("El odómetro de desmontaje no puede ser negativo.");
        RuleFor(x => x.UnmountTreadDepthMm).GreaterThanOrEqualTo(0).WithMessage("La profundidad de desmontaje no puede ser negativa.");
        RuleFor(x => x.UnmountReason).NotEmpty().WithMessage("El motivo de desmontaje es obligatorio.");
    }
}

public class RecordTireLifecycleInspectionValidator : AbstractValidator<RecordTireLifecycleInspectionRequest>
{
    public RecordTireLifecycleInspectionValidator()
    {
        RuleFor(x => x.TireId).GreaterThan(0).WithMessage("El ID de neumático es obligatorio.");
        RuleFor(x => x.PressurePsi).GreaterThan(0).WithMessage("La presión debe ser mayor a 0 PSI.");
        RuleFor(x => x.DepthInternalMm).GreaterThanOrEqualTo(0).WithMessage("La profundidad interior no puede ser negativa.");
        RuleFor(x => x.DepthCenterMm).GreaterThanOrEqualTo(0).WithMessage("La profundidad central no puede ser negativa.");
        RuleFor(x => x.DepthExternalMm).GreaterThanOrEqualTo(0).WithMessage("La profundidad exterior no puede ser negativa.");
    }
}

public class CreateRetreadOrderValidator : AbstractValidator<CreateRetreadOrderRequest>
{
    public CreateRetreadOrderValidator()
    {
        RuleFor(x => x.TireId).GreaterThan(0).WithMessage("El ID de neumático es obligatorio.");
        RuleFor(x => x.RetreadProviderId).GreaterThan(0).WithMessage("El proveedor de renovado es obligatorio.");
        RuleFor(x => x.EstimatedCost).GreaterThanOrEqualTo(0).WithMessage("El costo estimado no puede ser negativo.");
    }
}

public class ReceiveRetreadOrderValidator : AbstractValidator<ReceiveRetreadOrderRequest>
{
    public ReceiveRetreadOrderValidator()
    {
        RuleFor(x => x.OrderId).GreaterThan(0).WithMessage("El ID de orden de renovado es obligatorio.");
        RuleFor(x => x.ActualCost).GreaterThanOrEqualTo(0).WithMessage("El costo real no puede ser negativo.");
        RuleFor(x => x.AppliedDepthMm).GreaterThan(0).WithMessage("La profundidad de banda aplicada debe ser mayor a 0 mm.");
    }
}

public class ScrapTireValidator : AbstractValidator<ScrapTireRequest>
{
    public ScrapTireValidator()
    {
        RuleFor(x => x.TireId).GreaterThan(0).WithMessage("El ID de neumático es obligatorio.");
        RuleFor(x => x.DisposalReason).NotEmpty().WithMessage("El motivo de desecho es obligatorio.");
        RuleFor(x => x.AuthorizedBy).NotEmpty().WithMessage("Debe especificar quién autoriza el desecho.");
    }
}

public class CreateTireBrandValidator : AbstractValidator<CreateTireBrandRequest>
{
    public CreateTireBrandValidator()
    {
        RuleFor(x => x.BrandCode).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
    }
}

public class CreateTireSizeValidator : AbstractValidator<CreateTireSizeRequest>
{
    public CreateTireSizeValidator()
    {
        RuleFor(x => x.SizeCode).NotEmpty().MaximumLength(50);
        RuleFor(x => x.RimDiameterInches).GreaterThan(0);
        RuleFor(x => x.WidthMm).GreaterThan(0);
    }
}

public class CreateTireModelValidator : AbstractValidator<CreateTireModelRequest>
{
    public CreateTireModelValidator()
    {
        RuleFor(x => x.ModelCode).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.BrandId).GreaterThan(0);
    }
}

public class CreateTirePositionSchemeValidator : AbstractValidator<CreateTirePositionSchemeRequest>
{
    public CreateTirePositionSchemeValidator()
    {
        RuleFor(x => x.PositionCode).NotEmpty().MaximumLength(20);
        RuleFor(x => x.AxleNumber).GreaterThan(0);
    }
}

public class CreateTireDamageTypeValidator : AbstractValidator<CreateTireDamageTypeRequest>
{
    public CreateTireDamageTypeValidator()
    {
        RuleFor(x => x.DamageCode).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
    }
}


public class SaveLegacyTireDamageClassificationValidator : AbstractValidator<SaveLegacyTireDamageClassificationRequest>
{
    public SaveLegacyTireDamageClassificationValidator()
    {
        RuleFor(x => x.Name).NotEmpty().WithMessage("El nombre del daño es obligatorio.").MaximumLength(100);
    }
}
