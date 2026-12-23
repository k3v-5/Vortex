using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class SaveUnitTollCardRequestValidator : AbstractValidator<SaveUnitTollCardRequest>
{
    public SaveUnitTollCardRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es requerida.");
        RuleFor(x => x.UnitId).GreaterThan(0).WithMessage("Primero debe guardar la unidad");
        RuleFor(x => x.SupplierId).GreaterThan(0).WithMessage("Seleccione un proveedor");
        RuleFor(x => x.CardNumber).NotEmpty().WithMessage("Indique la tarjeta").MaximumLength(150);
    }
}

public class SaveUnitAdditionalInsuranceRequestValidator : AbstractValidator<SaveUnitAdditionalInsuranceRequest>
{
    public SaveUnitAdditionalInsuranceRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es requerida.");
        RuleFor(x => x.UnitId).GreaterThan(0).WithMessage("Primero debe guardar la unidad");
        RuleFor(x => x.InsuranceCompanyId).GreaterThan(0).WithMessage("El campo Compañía es obligatorio");
        RuleFor(x => x.CoverageType).NotEmpty().WithMessage("El campo Cobertura es obligatorio").MaximumLength(40);
        RuleFor(x => x.PolicyNumber).NotEmpty().WithMessage("El campo No. de póliza es obligatorio").MaximumLength(50);
        RuleFor(x => x.PolicyValueAmount).GreaterThan(0m).WithMessage("El campo Valor póliza Seguro es obligatorio");
    }
}

public class SaveUnitGpsDeviceDetailRequestValidator : AbstractValidator<SaveUnitGpsDeviceDetailRequest>
{
    public SaveUnitGpsDeviceDetailRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es requerida.");
        RuleFor(x => x.UnitId).GreaterThan(0).WithMessage("Debe guardar la unidad.");
        RuleFor(x => x.GpsType).NotEmpty().WithMessage("El tipo de GPS es obligatorio.").MaximumLength(50);
        RuleFor(x => x.DeviceId).NotEmpty().WithMessage("El ID de equipo GPS es obligatorio.").MaximumLength(80);
        RuleFor(x => x.Price).GreaterThanOrEqualTo(0m).WithMessage("El precio del equipo GPS no puede ser negativo.");
    }
}

public class SaveUnitSatCargoProductRequestValidator : AbstractValidator<SaveUnitSatCargoProductRequest>
{
    public SaveUnitSatCargoProductRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es requerida.");
        RuleFor(x => x.UnitId).GreaterThan(0).WithMessage("Favor de seleccionar una unidad");
        RuleFor(x => x.SatProductId).GreaterThan(0).WithMessage("Favor de seleccionar un producto");
        RuleFor(x => x.ClaveSat).NotEmpty().WithMessage("La clave SAT es requerida.").MaximumLength(50);
    }
}

public class SaveUnitPerformanceCategoryRateRequestValidator : AbstractValidator<SaveUnitPerformanceCategoryRateRequest>
{
    public SaveUnitPerformanceCategoryRateRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es requerida.");
        RuleFor(x => x.UnitId).GreaterThan(0).WithMessage("Favor de seleccionar la unidad primero.");
        RuleFor(x => x.FuelPerformanceCategoryId).GreaterThan(0).WithMessage("Favor de capturar la Categoría Rendimiento.");
        RuleFor(x => x.ExpectedYieldKmPerLiter).GreaterThan(0m).WithMessage("Favor de capturar el Rendimiento.");
    }
}

public class SaveUnitTravelExpensePolicyRequestValidator : AbstractValidator<SaveUnitTravelExpensePolicyRequest>
{
    public SaveUnitTravelExpensePolicyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es requerida.");
        RuleFor(x => x.UnitId).GreaterThan(0).WithMessage("Favor de seleccionar la unidad.");
        RuleFor(x => x.DailyAllowanceCapMxn).GreaterThanOrEqualTo(0m).WithMessage("El tope diario no puede ser negativo.");
        RuleFor(x => x.TollCapMxn).GreaterThanOrEqualTo(0m).WithMessage("El tope de casetas no puede ser negativo.");
        RuleFor(x => x.FuelCapMxn).GreaterThanOrEqualTo(0m).WithMessage("El tope de combustible no puede ser negativo.");
        RuleFor(x => x.OtherExpenseCapMxn).GreaterThanOrEqualTo(0m).WithMessage("El tope de otros gastos no puede ser negativo.");
    }
}
