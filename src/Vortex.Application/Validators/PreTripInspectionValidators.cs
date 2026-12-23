using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class PreTripInspectionItemValidator : AbstractValidator<PreTripInspectionItemDto>
{
    public PreTripInspectionItemValidator()
    {
        RuleFor(x => x.SystemCategory).NotEmpty().WithMessage("La categoría del sistema inspeccionado es obligatoria.");
        RuleFor(x => x.ItemCode).NotEmpty().WithMessage("El código del punto de inspección es obligatorio.");
        RuleFor(x => x.ItemDescription).NotEmpty().WithMessage("La descripción del ítem de inspección es obligatoria.");
        RuleFor(x => x.Severity).NotEmpty().Must(s => s is "NINGUNA" or "MENOR" or "MAYOR" or "CRITICA")
            .WithMessage("La severidad debe ser NINGUNA, MENOR, MAYOR o CRITICA.");
    }
}

public class RegisterPreTripInspectionValidator : AbstractValidator<RegisterPreTripInspectionDto>
{
    public RegisterPreTripInspectionValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.UnitId).GreaterThan(0).WithMessage("La unidad motriz es obligatoria.");
        RuleFor(x => x.UnitEconomicNumber).NotEmpty().WithMessage("El número económico de la unidad es obligatorio.");
        RuleFor(x => x.DriverId).GreaterThan(0).WithMessage("El operador es obligatorio.");
        RuleFor(x => x.DriverFullName).NotEmpty().WithMessage("El nombre del operador es obligatorio.");
        RuleFor(x => x.InspectorId).GreaterThan(0).WithMessage("El inspector de patio es obligatorio.");
        RuleFor(x => x.InspectorFullName).NotEmpty().WithMessage("El nombre del inspector es obligatorio.");
        RuleFor(x => x.InspectionYardCode).NotEmpty().WithMessage("El código del patio de inspección es obligatorio.");
        RuleFor(x => x.OdometerKm).GreaterThanOrEqualTo(0).WithMessage("El odómetro debe ser mayor o igual a 0.");
        RuleFor(x => x.Items).NotEmpty().WithMessage("Debe incluir al menos un punto de revisión físico-mecánica.");
        RuleForEach(x => x.Items).SetValidator(new PreTripInspectionItemValidator());
    }
}

public class RegisterSecurity17PointInspectionValidator : AbstractValidator<RegisterSecurity17PointInspectionDto>
{
    public RegisterSecurity17PointInspectionValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.TrailerEconomicNumber).NotEmpty().WithMessage("El número de remolque o contenedor es obligatorio.");
        RuleFor(x => x.InspectorName).NotEmpty().WithMessage("El nombre del inspector de seguridad Seguridad es obligatorio.");
        RuleFor(x => x.SecuritySealNumber).NotEmpty().WithMessage("El número de sello de alta seguridad ISO 17712 es obligatorio.");
    }
}

public class CreateSafetyChecklistTemplateValidator : AbstractValidator<CreateSafetyChecklistTemplateDto>
{
    public CreateSafetyChecklistTemplateValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.TemplateCode).NotEmpty().MaximumLength(50).WithMessage("El código de plantilla es obligatorio (máx 50 caracteres).");
        RuleFor(x => x.TemplateName).NotEmpty().MaximumLength(150).WithMessage("El nombre de la plantilla es obligatorio.");
        RuleFor(x => x.VehicleType).NotEmpty().WithMessage("El tipo de vehículo es obligatorio.");
        RuleFor(x => x.TotalCheckpoints).GreaterThan(0).WithMessage("El total de puntos a verificar debe ser mayor a 0.");
        RuleFor(x => x.MandatoryCheckpoints).GreaterThanOrEqualTo(0).WithMessage("Los puntos obligatorios no pueden ser negativos.");
    }
}

public class ExecuteOperationalSafetyChecklistValidator : AbstractValidator<ExecuteOperationalSafetyChecklistDto>
{
    public ExecuteOperationalSafetyChecklistValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.TemplateId).GreaterThan(0).WithMessage("La plantilla de checklist es obligatoria.");
        RuleFor(x => x.UnitEconomicNumber).NotEmpty().WithMessage("El número económico de la unidad es obligatorio.");
        RuleFor(x => x.DriverName).NotEmpty().WithMessage("El nombre del operador es obligatorio.");
        RuleFor(x => x.InspectorName).NotEmpty().WithMessage("El nombre del inspector es obligatorio.");
        RuleFor(x => x.ComplianceScore).InclusiveBetween(0m, 100m).WithMessage("La calificación de cumplimiento debe estar entre 0% y 100%.");
    }
}

public class CreateVehicleSafetyEquipmentValidator : AbstractValidator<CreateVehicleSafetyEquipmentDto>
{
    public CreateVehicleSafetyEquipmentValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.EquipmentCode).NotEmpty().MaximumLength(50).WithMessage("El código de equipo/accesorio es obligatorio.");
        RuleFor(x => x.EquipmentName).NotEmpty().MaximumLength(150).WithMessage("El nombre del equipo/accesorio es obligatorio.");
        RuleFor(x => x.Category).NotEmpty().WithMessage("La categoría del equipo es obligatoria.");
        RuleFor(x => x.StandardQuantityRequired).GreaterThan(0).WithMessage("La cantidad requerida debe ser mayor a 0.");
        RuleFor(x => x.NormativeReference).NotEmpty().WithMessage("La referencia normativa (NOM/DOT) es obligatoria.");
    }
}
