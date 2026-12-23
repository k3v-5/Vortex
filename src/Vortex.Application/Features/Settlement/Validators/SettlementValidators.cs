using Vortex.Application.Features.Settlement.DTOs;
using FluentValidation;

namespace Vortex.Application.Features.Settlement.Validators;

public class CreateTripSettlementValidator : AbstractValidator<CreateTripSettlementRequest>
{
    public CreateTripSettlementValidator()
    {
        RuleFor(x => x.CompanyId)
            .GreaterThan(0).WithMessage("La empresa asociada es obligatoria.");

        RuleFor(x => x.AssignmentOrderId)
            .GreaterThan(0).WithMessage("La orden de asignación de viaje es obligatoria.");

        RuleFor(x => x.OperatorId)
            .GreaterThan(0).WithMessage("El operador es obligatorio.");

        RuleFor(x => x.UnitId)
            .GreaterThan(0).WithMessage("La unidad tractocamión es obligatoria.");

        RuleFor(x => x.InitialOdometerKm)
            .GreaterThanOrEqualTo(0m).WithMessage("El odómetro inicial no puede ser negativo.");

        RuleFor(x => x.FinalOdometerKm)
            .GreaterThanOrEqualTo(x => x.InitialOdometerKm)
            .WithMessage("El odómetro final debe ser mayor o igual al odómetro inicial.");

        RuleFor(x => x.BaseFreightAmount)
            .GreaterThanOrEqualTo(0m).WithMessage("El importe base de flete no puede ser negativo.");
    }
}

public class AddSettlementExpenseValidator : AbstractValidator<AddSettlementExpenseRequest>
{
    private static readonly string[] ValidExpenseTypes =
        ["CASETA_PEAJE", "MANIOBRA", "PENSION", "BASCULA", "VIATICO", "OTRO"];

    public AddSettlementExpenseValidator()
    {
        RuleFor(x => x.ExpenseType)
            .Must(t => ValidExpenseTypes.Contains(t?.ToUpperInvariant()))
            .WithMessage($"El tipo de gasto debe ser uno de: {string.Join(", ", ValidExpenseTypes)}.");

        RuleFor(x => x.Amount)
            .GreaterThan(0m).WithMessage("El importe del gasto comprobado debe ser mayor a cero.");
    }
}

public class AddSettlementAdvanceValidator : AbstractValidator<AddSettlementAdvanceRequest>
{
    private static readonly string[] ValidPaymentMethods =
        ["TRANSFERENCIA", "EFECTIVO", "TARJETA_OPERADOR", "VALE"];

    public AddSettlementAdvanceValidator()
    {
        RuleFor(x => x.Amount)
            .GreaterThan(0m).WithMessage("El importe del anticipo debe ser mayor a cero.");

        RuleFor(x => x.PaymentMethod)
            .Must(m => ValidPaymentMethods.Contains(m?.ToUpperInvariant()))
            .WithMessage($"El método de pago debe ser uno de: {string.Join(", ", ValidPaymentMethods)}.");
    }
}

public class CreateFuelLoadValidator : AbstractValidator<CreateFuelLoadRequest>
{
    private static readonly string[] ValidSourceTypes =
        ["AUTOCONSUMO_PATIO", "ESTACION_CONVENIO", "VALE_EFECTIVO"];

    public CreateFuelLoadValidator()
    {
        RuleFor(x => x.CompanyId)
            .GreaterThan(0).WithMessage("La empresa asociada es obligatoria.");

        RuleFor(x => x.UnitId)
            .GreaterThan(0).WithMessage("La unidad vehicular es obligatoria.");

        RuleFor(x => x.OperatorId)
            .GreaterThan(0).WithMessage("El operador es obligatorio.");

        RuleFor(x => x.OdometerKm)
            .GreaterThanOrEqualTo(0m).WithMessage("El odómetro de la carga no puede ser negativo.");

        RuleFor(x => x.Liters)
            .GreaterThan(0m).WithMessage("La cantidad de litros cargados debe ser mayor a cero.");

        RuleFor(x => x.PricePerLiter)
            .GreaterThan(0m).WithMessage("El precio por litro debe ser mayor a cero.");

        RuleFor(x => x.SourceType)
            .Must(s => ValidSourceTypes.Contains(s?.ToUpperInvariant()))
            .WithMessage($"El origen de carga debe ser uno de: {string.Join(", ", ValidSourceTypes)}.");
    }
}
