using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class CreateTripAdvanceRequestValidator : AbstractValidator<CreateTripAdvanceRequestDto>
{
    public CreateTripAdvanceRequestValidator()
    {
        RuleFor(x => x.AssignmentOrderId)
            .GreaterThan(0).WithMessage("El identificador de la orden de asignación es obligatorio.");

        RuleFor(x => x.AssignmentOrderFolio)
            .NotEmpty().WithMessage("El folio de la orden de asignación es obligatorio.");

        RuleFor(x => x.OperatorEmployeeId)
            .GreaterThan(0).WithMessage("El operador asignado es obligatorio.");

        RuleFor(x => x.OperatorName)
            .NotEmpty().WithMessage("El nombre del operador es obligatorio.")
            .MaximumLength(150);

        RuleFor(x => x.UnitEconomicNumber)
            .NotEmpty().WithMessage("El número económico de la unidad es obligatorio.")
            .MaximumLength(30);

        RuleFor(x => x.RouteName)
            .NotEmpty().WithMessage("La ruta del viaje es obligatoria.")
            .MaximumLength(150);

        RuleFor(x => x.Currency)
            .NotEmpty().WithMessage("La moneda es obligatoria.")
            .Must(c => c == "MXN" || c == "USD").WithMessage("La moneda debe ser MXN o USD.");

        RuleFor(x => x.ExchangeRate)
            .GreaterThan(0).WithMessage("El tipo de cambio debe ser mayor a cero.");

        RuleFor(x => x)
            .Must(x => (x.TollCashAmount + x.EmergencyFuelAmount + x.MealsAndLodgingAmount + 
                        x.MinorManeuversAmount + x.MechanicalTireRepairAmount + x.CityTransitPermitsAmount) > 0)
            .WithMessage("Debe presupuestarse al menos un concepto de anticipo con importe mayor a cero.");
    }
}

public class AuthorizeTripAdvanceRequestValidator : AbstractValidator<AuthorizeTripAdvanceRequestDto>
{
    public AuthorizeTripAdvanceRequestValidator()
    {
        RuleFor(x => x.AuthorizedAmount)
            .GreaterThan(0).WithMessage("El importe autorizado debe ser mayor a cero.");

        RuleFor(x => x.AuthorizedBy)
            .NotEmpty().WithMessage("El usuario autorizador es obligatorio.")
            .MaximumLength(100);
    }
}

public class CreateTripAdvancePresetRateValidator : AbstractValidator<CreateTripAdvancePresetRateDto>
{
    public CreateTripAdvancePresetRateValidator()
    {
        RuleFor(x => x.PresetCode)
            .NotEmpty().WithMessage("La clave de tarifa prestablecida es obligatoria.")
            .MaximumLength(50);

        RuleFor(x => x.RouteOrigin)
            .NotEmpty().WithMessage("El origen de la ruta es obligatorio.")
            .MaximumLength(100);

        RuleFor(x => x.RouteDestination)
            .NotEmpty().WithMessage("El destino de la ruta es obligatorio.")
            .MaximumLength(100);

        RuleFor(x => x.VehicleConfiguration)
            .NotEmpty().WithMessage("La configuración vehicular es obligatoria.");

        RuleFor(x => x)
            .Must(x => (x.SuggestedTollsCash + x.SuggestedEmergencyFuel + x.SuggestedMealsAndLodging + 
                        x.SuggestedManeuversAndScale + x.SuggestedMiscellaneous) > 0)
            .WithMessage("El importe total sugerido de la tarifa debe ser mayor a cero.");
    }
}

public class RegisterElectronicDisbursementValidator : AbstractValidator<RegisterElectronicDisbursementDto>
{
    public RegisterElectronicDisbursementValidator()
    {
        RuleFor(x => x.TripAdvanceRequestId)
            .GreaterThan(0).WithMessage("El identificador del anticipo es obligatorio.");

        RuleFor(x => x.DisbursementMethod)
            .NotEmpty().WithMessage("El método de dispersión es obligatorio.");

        RuleFor(x => x.ProviderOrBankName)
            .NotEmpty().WithMessage("La entidad bancaria o proveedor de tarjeta es obligatorio.");

        RuleFor(x => x.RecipientClabeOrCard)
            .NotEmpty().WithMessage("La tarjeta o cuenta CLABE de destino es obligatoria.");

        RuleFor(x => x.DisbursedAmount)
            .GreaterThan(0).WithMessage("El importe a dispersar debe ser mayor a cero.");

        RuleFor(x => x.DisbursedBy)
            .NotEmpty().WithMessage("El usuario de tesorería que ejecuta la dispersión es obligatorio.");
    }
}

public class RegisterExpenseVoucherValidator : AbstractValidator<RegisterExpenseVoucherDto>
{
    public RegisterExpenseVoucherValidator()
    {
        RuleFor(x => x.TripAdvanceRequestId)
            .GreaterThan(0).WithMessage("El identificador del anticipo es obligatorio.");

        RuleFor(x => x.ExpenseCategory)
            .NotEmpty().WithMessage("La categoría del gasto es obligatoria.");

        RuleFor(x => x.TotalAmount)
            .GreaterThan(0).WithMessage("El importe total del comprobante debe ser mayor a cero.");

        When(x => x.IsFiscalCfdi, () =>
        {
            RuleFor(x => x.CfdiUuid)
                .NotEmpty().WithMessage("El UUID fiscal es obligatorio para comprobantes CFDI.")
                .Length(36).WithMessage("El UUID del CFDI debe constar exactamente de 36 caracteres.");

            RuleFor(x => x.VendorRfc)
                .NotEmpty().WithMessage("El RFC del emisor del CFDI es obligatorio.");
        });
    }
}

public class ReviewExpenseVoucherValidator : AbstractValidator<ReviewExpenseVoucherDto>
{
    public ReviewExpenseVoucherValidator()
    {
        RuleFor(x => x.ReviewStatus)
            .NotEmpty().WithMessage("El estatus del dictamen es obligatorio.")
            .Must(s => s == "APROBADO_AUDITORIA" || s == "OBJETADO_RECHAZADO")
            .WithMessage("El estatus debe ser APROBADO_AUDITORIA u OBJETADO_RECHAZADO.");

        RuleFor(x => x.ReviewedBy)
            .NotEmpty().WithMessage("El usuario auditor es obligatorio.");

        When(x => x.ReviewStatus == "OBJETADO_RECHAZADO", () =>
        {
            RuleFor(x => x.ObjectionReason)
                .NotEmpty().WithMessage("Debe detallarse el motivo de objeción o rechazo del gasto.");
        });
    }
}
