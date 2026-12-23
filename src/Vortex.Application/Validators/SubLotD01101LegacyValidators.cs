using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public sealed class SaveWorkshopFacilityLegacyRequestValidator : AbstractValidator<SaveWorkshopFacilityLegacyRequest>
{
    public SaveWorkshopFacilityLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.OperatingBaseId).GreaterThan(0).WithMessage("Base operativa requerida.");
        RuleFor(x => x.Name).NotEmpty().WithMessage("Nombre de taller requerido.").MaximumLength(60);
        RuleFor(x => x.Description).MaximumLength(150).When(x => !string.IsNullOrEmpty(x.Description));
    }
}

public sealed class SaveWorkshopSimpleTaskLegacyRequestValidator : AbstractValidator<SaveWorkshopSimpleTaskLegacyRequest>
{
    public SaveWorkshopSimpleTaskLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.ClassificationId).GreaterThanOrEqualTo(0).WithMessage("Clasificación inválida.");
        RuleFor(x => x.Name).NotEmpty().WithMessage("Nombre es requerido.").MaximumLength(60);
        RuleFor(x => x.Description).NotEmpty().WithMessage("Descripción es requerida.").MaximumLength(8000);
    }
}

public sealed class SaveMachineryTaskLegacyRequestValidator : AbstractValidator<SaveMachineryTaskLegacyRequest>
{
    public SaveMachineryTaskLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.Name).NotEmpty().WithMessage("El nombre de la tarea es requerido.").MaximumLength(200);
        RuleFor(x => x.Description).NotEmpty().WithMessage("La descripción de la tarea es requerida.").MaximumLength(600);
    }
}

public sealed class SaveModelYearFuelYieldTariffLegacyRequestValidator : AbstractValidator<SaveModelYearFuelYieldTariffLegacyRequest>
{
    public SaveModelYearFuelYieldTariffLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.ModelYear).InclusiveBetween(1950, 2100).WithMessage("Año modelo inválido.");
        RuleFor(x => x.InitialYieldKmPerLiter).GreaterThanOrEqualTo(0m).WithMessage("El rendimiento inicial no puede ser negativo.");
        RuleFor(x => x.FinalYieldKmPerLiter)
            .GreaterThanOrEqualTo(x => x.InitialYieldKmPerLiter)
            .When(x => x.FinalYieldKmPerLiter.HasValue)
            .WithMessage("El rendimiento final debe ser mayor o igual al rendimiento inicial.");
        RuleFor(x => x.TariffAmount).GreaterThanOrEqualTo(0m).WithMessage("La tarifa no puede ser negativa.");
    }
}

public sealed class SaveHondaFuelTariffCostingLegacyRequestValidator : AbstractValidator<SaveHondaFuelTariffCostingLegacyRequest>
{
    public SaveHondaFuelTariffCostingLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.AuthorizedDateUtc).NotEqual(default(System.DateTime)).WithMessage("Fecha de autorización requerida.");
        RuleFor(x => x.NationalAverageDiesel).GreaterThan(0m).WithMessage("El promedio nacional de diésel debe ser mayor a cero.");
        RuleFor(x => x.YieldKmPerLiter).GreaterThan(0m).WithMessage("El rendimiento debe ser mayor a cero.");
        RuleFor(x => x.DieselFactor).GreaterThanOrEqualTo(0m).WithMessage("El factor diésel no puede ser negativo.");
    }
}

public sealed class SaveManeuverTariffLegacyRequestValidator : AbstractValidator<SaveManeuverTariffLegacyRequest>
{
    public SaveManeuverTariffLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.ProviderId).GreaterThan(0).WithMessage("Proveedor requerido.");
        RuleFor(x => x.ServiceTypeId).GreaterThan(0).WithMessage("Tipo de servicio requerido.");
        RuleFor(x => x.Amount).GreaterThan(0m).WithMessage("Importe debe ser mayor a cero.");
        RuleFor(x => x.VatPercentage).InclusiveBetween(0, 100).WithMessage("Porcentaje de IVA inválido.");
        RuleFor(x => x.VatRetentionPercentage).InclusiveBetween(0, 100).WithMessage("Porcentaje de IVA retenido inválido.");
        RuleFor(x => x.Currency)
            .NotEmpty()
            .Must(c =>
            {
                var u = (c ?? string.Empty).Trim().ToUpperInvariant();
                return u is "PESOS" or "DOLARES" or "MXN" or "USD";
            })
            .WithMessage("Moneda debe ser PESOS o DOLARES.");
    }
}
