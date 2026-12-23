using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class SaveAutoconsumoLoadRequestValidator : AbstractValidator<SaveAutoconsumoLoadRequest>
{
    public SaveAutoconsumoLoadRequestValidator()
    {
        RuleFor(x => x.LoadDate)
            .Must(d => d.HasValue && d.Value != default)
            .WithMessage("La fecha es obligatoria para la carga, por favor seleccione una fecha de carga.");

        RuleFor(x => x.TankId)
            .GreaterThan(0).WithMessage("Debe seleccionar un almacén/tanque de autoconsumo.");

        RuleFor(x => x.LitersCharged)
            .GreaterThan(0).WithMessage("Los litros cargados deben ser mayores a 0.");

        RuleFor(x => x.GrossWeightKg)
            .GreaterThanOrEqualTo(0).WithMessage("El peso bruto no puede ser negativo.");

        RuleFor(x => x.TareWeightKg)
            .GreaterThanOrEqualTo(0).WithMessage("La tara no puede ser negativa.");
    }
}

public class SaveLegacyDieselChargeRequestValidator : AbstractValidator<SaveLegacyDieselChargeRequest>
{
    public SaveLegacyDieselChargeRequestValidator()
    {
        RuleFor(x => x)
            .Must(r => (r.DieselSupplierId.HasValue && r.DieselSupplierId.Value > 0) ||
                       (r.DieselWarehouseId.HasValue && r.DieselWarehouseId.Value > 0) ||
                       (r.UreaSupplierId.HasValue && r.UreaSupplierId.Value > 0) ||
                       (r.UreaWarehouseId.HasValue && r.UreaWarehouseId.Value > 0))
            .WithMessage("Es necesario seleccionar por lo menos un proveedor o un almacén para guardar");

        RuleFor(x => x.CompanyId)
            .GreaterThan(0).WithMessage("La empresa es obligatoria.");

        RuleFor(x => x.UnitId)
            .GreaterThan(0).WithMessage("La unidad es obligatoria.");

        RuleFor(x => x.UnitCode)
            .Must(u => !string.IsNullOrWhiteSpace(u)).WithMessage("El número económico de unidad es obligatorio.");

        RuleFor(x => x.DieselLiters)
            .GreaterThanOrEqualTo(0).WithMessage("Los litros de diésel no pueden ser negativos.");

        RuleFor(x => x.UreaLiters)
            .GreaterThanOrEqualTo(0).WithMessage("Los litros de urea no pueden ser negativos.");
    }
}
