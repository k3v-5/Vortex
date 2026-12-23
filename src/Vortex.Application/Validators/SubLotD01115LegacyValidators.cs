using System;
using System.Linq;
using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class SaveDieselThermoHoursLegacyRequestValidator : AbstractValidator<SaveDieselThermoHoursLegacyRequest>
{
    public SaveDieselThermoHoursLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.AssignmentOrderId).GreaterThan(0).WithMessage("Orden de asignación requerida.");
        RuleFor(x => x.TrailerEconomicNumber).NotEmpty().MaximumLength(40).WithMessage("Número económico de remolque requerido.");
        RuleFor(x => x.InitialEngineHours).GreaterThanOrEqualTo(0m).WithMessage("Las horas iniciales no pueden ser negativas.");
        RuleFor(x => x.FinalEngineHours).GreaterThanOrEqualTo(x => x.InitialEngineHours)
            .WithMessage("Las horas finales deben ser mayores o iguales a las horas iniciales.");
        RuleFor(x => x.LastSettlementEngineHours).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.LoadedLiters).GreaterThanOrEqualTo(0m).WithMessage("Los litros cargados no pueden ser negativos.");
        RuleFor(x => x.FuelUnitPrice).GreaterThanOrEqualTo(0m);
    }
}

public class UpdateThermoTripMilestoneLegacyRequestValidator : AbstractValidator<UpdateThermoTripMilestoneLegacyRequest>
{
    private static readonly string[] AllowedActions = ["CARGANDO", "DESCARGANDO", "FIN_RUTA"];

    public UpdateThermoTripMilestoneLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.AssignmentOrderId).GreaterThan(0).WithMessage("Orden de asignación requerida.");
        RuleFor(x => x.Action)
            .NotEmpty()
            .Must(a => AllowedActions.Contains(a.Trim().ToUpperInvariant()))
            .WithMessage("Acción de bitácora inválida (CARGANDO, DESCARGANDO o FIN_RUTA).");
    }
}

public class SettleDieselThermoLogsLegacyRequestValidator : AbstractValidator<SettleDieselThermoLogsLegacyRequest>
{
    public SettleDieselThermoLogsLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.SettlementId).GreaterThan(0).WithMessage("Identificador de liquidación requerido.");
        RuleFor(x => x.LogIds).NotEmpty().WithMessage("Debe seleccionar al menos un registro de termo para liquidar.");
        RuleFor(x => x.StandardExpectedLitersPerHour).GreaterThan(0m).WithMessage("El estándar de consumo (L/hr) debe ser mayor a cero.");
        RuleFor(x => x.FuelUnitPrice).GreaterThanOrEqualTo(0m);
    }
}

public class SavePneumaticValveLegacyRequestValidator : AbstractValidator<SavePneumaticValveLegacyRequest>
{
    private static readonly string[] AllowedTypes =
    [
        "ValvulaRelay",
        "ValvulaProteccionTractor",
        "ModuladorABS",
        "ValvulaFrenoEstacionamiento",
        "ValvulaNiveladora",
        "ValvulaRetencion"
    ];

    public SavePneumaticValveLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.ValveCode).NotEmpty().MaximumLength(40).WithMessage("El código de válvula es obligatorio.");
        RuleFor(x => x.ValveType)
            .NotEmpty()
            .Must(t => AllowedTypes.Contains(t.Trim(), StringComparer.OrdinalIgnoreCase))
            .WithMessage("Tipo de válvula neumática inválido.");
        RuleFor(x => x.Manufacturer).NotEmpty().MaximumLength(80).WithMessage("El fabricante es obligatorio.");
        RuleFor(x => x.PartNumber).NotEmpty().MaximumLength(80).WithMessage("El número de parte es obligatorio.");
        RuleFor(x => x.OperatingPressurePsi).InclusiveBetween(10m, 200m)
            .WithMessage("La presión operativa debe estar entre 10 y 200 PSI.");
        RuleFor(x => x.RelayCrackPressurePsi).InclusiveBetween(0m, 50m)
            .WithMessage("La presión de apertura Relay debe estar entre 0 y 50 PSI.");
    }
}

public class SaveInternalSparePartsSaleRequestValidator : AbstractValidator<SaveInternalSparePartsSaleRequest>
{
    public SaveInternalSparePartsSaleRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.WarehouseId).GreaterThan(0).WithMessage("El almacén origen es obligatorio.");
        RuleFor(x => x)
            .Must(x => (x.EmployeeId ?? 0) > 0 || (x.OwnerPartnerId ?? 0) > 0)
            .WithMessage("Debe asignar la venta a un trabajador o a un propietario/permisionario.");
    }
}

public class AddInternalSparePartsSaleItemRequestValidator : AbstractValidator<AddInternalSparePartsSaleItemRequest>
{
    public AddInternalSparePartsSaleItemRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.InternalSparePartsSaleId).GreaterThan(0).WithMessage("La venta interna es obligatoria.");
        RuleFor(x => x.PartItemId).GreaterThan(0).WithMessage("Debe seleccionar una refacción del catálogo.");
        RuleFor(x => x.Quantity).GreaterThan(0m).WithMessage("La cantidad debe ser mayor a cero.");
        RuleFor(x => x.UnitPrice).GreaterThanOrEqualTo(0m).WithMessage("El precio unitario no puede ser negativo.");
        RuleFor(x => x.MarkupPercentage).GreaterThanOrEqualTo(0m).WithMessage("El porcentaje agregado no puede ser negativo.");
    }
}

public class CloseInternalSparePartsSaleRequestValidator : AbstractValidator<CloseInternalSparePartsSaleRequest>
{
    public CloseInternalSparePartsSaleRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.InternalSparePartsSaleId).GreaterThan(0).WithMessage("Venta interna requerida.");
        RuleFor(x => x.InstallmentsCount).InclusiveBetween(1, 52).WithMessage("El número de parcialidades debe estar entre 1 y 52.");
    }
}

public class SaveValidationRuleBatchStatusLegacyRequestValidator : AbstractValidator<SaveValidationRuleBatchStatusLegacyRequest>
{
    public SaveValidationRuleBatchStatusLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.Items).NotEmpty().WithMessage("Debe incluir al menos una regla para actualizar.");
    }
}

public class UpdateCompanyParameterRuleValueLegacyRequestValidator : AbstractValidator<UpdateCompanyParameterRuleValueLegacyRequest>
{
    public UpdateCompanyParameterRuleValueLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.ValidationRuleId).GreaterThan(0).WithMessage("Identificador de regla requerido.");
        RuleFor(x => x.ParameterValue).NotNull().MaximumLength(200);
    }
}

public class SaveCustomerCreditValidationRuleRequestValidator : AbstractValidator<SaveCustomerCreditValidationRuleRequest>
{
    public SaveCustomerCreditValidationRuleRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.RuleName).NotEmpty().MaximumLength(120).WithMessage("El nombre de la validación de crédito es obligatorio.");
        RuleFor(x => x.Description).NotEmpty().MaximumLength(300).WithMessage("La descripción es obligatoria.");
    }
}

public class ValidateCustomerCreditControlLegacyRequestValidator : AbstractValidator<ValidateCustomerCreditControlLegacyRequest>
{
    public ValidateCustomerCreditControlLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.CustomerId).GreaterThan(0).WithMessage("Cliente requerido.");
        RuleFor(x => x.OrderReplicationCount).GreaterThanOrEqualTo(1).WithMessage("La cantidad de pedidos debe ser al menos 1.");
    }
}

public class SaveTravelExpenseLegacyRequestValidator : AbstractValidator<SaveTravelExpenseLegacyRequest>
{
    public SaveTravelExpenseLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.EmployeeId).GreaterThan(0).WithMessage("El trabajador solicitante es obligatorio.");
        RuleFor(x => x.ReasonId).GreaterThan(0).WithMessage("El motivo de viaje es obligatorio.");
        RuleFor(x => x.DestinationCity).NotEmpty().MaximumLength(150).WithMessage("El destino es obligatorio.");
        RuleFor(x => x.EstimatedReturnDateUtc)
            .GreaterThanOrEqualTo(x => x.RequestDateUtc)
            .WithMessage("La fecha de regreso no puede ser anterior a la fecha de solicitud.");
        RuleFor(x => x.RequestedAmount)
            .GreaterThanOrEqualTo(0m)
            .WithMessage("El importe solicitado no puede ser negativo.");
    }
}
