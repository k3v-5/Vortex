using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class SaveTripCostParametersValidator : AbstractValidator<SaveTripCostParametersDto>
{
    public SaveTripCostParametersValidator()
    {
        RuleFor(x => x.CostDieselBase)
            .GreaterThan(0).WithMessage("El costo base del diésel debe ser mayor a cero.");
        RuleFor(x => x.CostMaintenancePerKm)
            .GreaterThanOrEqualTo(0).WithMessage("El costo de mantenimiento por km no puede ser negativo.");
        RuleFor(x => x.CostInsurancePerKm)
            .GreaterThanOrEqualTo(0).WithMessage("El costo de seguro por km no puede ser negativo.");
        RuleFor(x => x.AdministrativeExpensesPercentage)
            .InclusiveBetween(0, 100).WithMessage("El porcentaje de gastos administrativos debe estar entre 0% y 100%.");
    }
}

public class SaveTripCostMatrixValidator : AbstractValidator<SaveTripCostMatrixDto>
{
    public SaveTripCostMatrixValidator()
    {
        RuleFor(x => x.VehicleConfiguration)
            .NotEmpty().WithMessage("La configuración vehicular es obligatoria.")
            .MaximumLength(50).WithMessage("La configuración vehicular no puede superar 50 caracteres.");
        RuleFor(x => x.OperatorCategory)
            .NotEmpty().WithMessage("La categoría de operador es obligatoria.")
            .MaximumLength(50).WithMessage("La categoría de operador no puede superar 50 caracteres.");
        RuleFor(x => x.LoadedRatePerKm)
            .GreaterThanOrEqualTo(0).WithMessage("La tarifa cargada por km no puede ser negativa.");
        RuleFor(x => x.EmptyRatePerKm)
            .GreaterThanOrEqualTo(0).WithMessage("La tarifa en vacío por km no puede ser negativa.");
        RuleFor(x => x.Currency)
            .NotEmpty().WithMessage("La moneda es obligatoria.")
            .Length(3).WithMessage("La moneda debe ser un código ISO de 3 caracteres.");
    }
}

public class SaveTripClosureTypeValidator : AbstractValidator<SaveTripClosureTypeDto>
{
    public SaveTripClosureTypeValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("El código de tipo de cierre es obligatorio.")
            .MaximumLength(30).WithMessage("El código no puede exceder 30 caracteres.");
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre de tipo de cierre es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre no puede exceder 150 caracteres.");
    }
}

public class CalculateTripProfitabilityRequestValidator : AbstractValidator<CalculateTripProfitabilityRequestDto>
{
    public CalculateTripProfitabilityRequestValidator()
    {
        RuleFor(x => x.TripFolio)
            .NotEmpty().WithMessage("El folio de viaje es obligatorio.")
            .Matches(@"^[A-Z0-9\-]+$").WithMessage("El folio de viaje tiene formato inválido.");
        RuleFor(x => x.CustomerName)
            .NotEmpty().WithMessage("El nombre del cliente es obligatorio.");
        RuleFor(x => x.Origin)
            .NotEmpty().WithMessage("El origen es obligatorio.");
        RuleFor(x => x.Destination)
            .NotEmpty().WithMessage("El destino es obligatorio.");
        RuleFor(x => x.TotalDistanceKm)
            .GreaterThan(0).WithMessage("La distancia total en km debe ser mayor a cero.");
        RuleFor(x => x.FreightRevenue)
            .GreaterThanOrEqualTo(0).WithMessage("El ingreso por flete no puede ser negativo.");
        RuleFor(x => x.DieselFuelCost)
            .GreaterThanOrEqualTo(0).WithMessage("El costo de combustible no puede ser negativo.");
        RuleFor(x => x.TollCost)
            .GreaterThanOrEqualTo(0).WithMessage("El costo de peajes no puede ser negativo.");
        RuleFor(x => x.DriverPayrollCost)
            .GreaterThanOrEqualTo(0).WithMessage("El costo de nómina de operador no puede ser negativo.");
    }
}

public class RegisterTripClosureRequestValidator : AbstractValidator<RegisterTripClosureRequestDto>
{
    public RegisterTripClosureRequestValidator()
    {
        RuleFor(x => x.TripProfitabilityId)
            .GreaterThan(0).WithMessage("El identificador del análisis de rentabilidad es inválido.");
        RuleFor(x => x.ClosureTypeId)
            .GreaterThan(0).WithMessage("El identificador del tipo de cierre es obligatorio.");
        RuleFor(x => x.ClosureNotes)
            .NotEmpty().WithMessage("Las notas u observaciones de cierre son obligatorias.")
            .MaximumLength(500).WithMessage("Las notas de cierre no pueden superar 500 caracteres.");
    }
}

public class AuditTripFinancialsRequestValidator : AbstractValidator<AuditTripFinancialsRequestDto>
{
    public AuditTripFinancialsRequestValidator()
    {
        RuleFor(x => x.TripProfitabilityId)
            .GreaterThan(0).WithMessage("El identificador del análisis de rentabilidad es inválido.");
        RuleFor(x => x.AuditorNotes)
            .NotEmpty().WithMessage("Las notas de auditoría financiera son obligatorias.")
            .MaximumLength(500).WithMessage("Las notas de auditoría no pueden superar 500 caracteres.");
    }
}
