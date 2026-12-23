using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class CreateDriverTripSettlementValidator : AbstractValidator<CreateDriverTripSettlementDto>
{
    public CreateDriverTripSettlementValidator()
    {
        RuleFor(x => x.OperatorEmployeeId)
            .GreaterThan(0).WithMessage("El ID del operador es obligatorio.");

        RuleFor(x => x.OperatorName)
            .NotEmpty().WithMessage("El nombre completo del operador es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre del operador no puede exceder 150 caracteres.");

        RuleFor(x => x.OperatorRfc)
            .NotEmpty().WithMessage("El RFC del operador es obligatorio.")
            .Matches(@"^[A-Z&Ñ]{3,4}[0-9]{6}[A-Z0-9]{3}$").WithMessage("El formato del RFC del operador no es válido.");

        RuleFor(x => x.SettlementType)
            .NotEmpty().WithMessage("El tipo de liquidación es obligatorio (COMISION_FLETE, KILOMETRAJE_DESTADO, etc.).");

        RuleFor(x => x.FinalOdometerKm)
            .GreaterThanOrEqualTo(x => x.InitialOdometerKm)
            .WithMessage("El odómetro final debe ser mayor o igual al odómetro inicial.");

        RuleFor(x => x.PaymentMethod)
            .NotEmpty().WithMessage("El método de pago es obligatorio (SPEI, TARJETA_MONEDERO, etc.).");
    }
}

public class AddPerceptionValidator : AbstractValidator<AddPerceptionDto>
{
    public AddPerceptionValidator()
    {
        RuleFor(x => x.DriverTripSettlementId)
            .GreaterThan(0).WithMessage("El ID de la liquidación es obligatorio.");

        RuleFor(x => x.PerceptionType)
            .NotEmpty().WithMessage("El tipo de percepción es obligatorio.");

        RuleFor(x => x.Quantity)
            .GreaterThan(0).WithMessage("La cantidad calculada debe ser mayor a 0.");

        RuleFor(x => x.UnitRate)
            .GreaterThanOrEqualTo(0).WithMessage("La tarifa o porcentaje unitario no puede ser negativo.");

        RuleFor(x => x.SatPerceptionCode)
            .NotEmpty().WithMessage("La clave SAT de percepción de nómina es obligatoria.");
    }
}

public class AddDeductionValidator : AbstractValidator<AddDeductionDto>
{
    public AddDeductionValidator()
    {
        RuleFor(x => x.DriverTripSettlementId)
            .GreaterThan(0).WithMessage("El ID de la liquidación es obligatorio.");

        RuleFor(x => x.DeductionType)
            .NotEmpty().WithMessage("El tipo de deducción es obligatorio.");

        RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage("El monto de la deducción debe ser mayor a $0.");

        RuleFor(x => x.SatDeductionCode)
            .NotEmpty().WithMessage("La clave SAT de deducción de nómina es obligatoria.");
    }
}

public class AddRouteLegPaymentValidator : AbstractValidator<AddRouteLegPaymentDto>
{
    public AddRouteLegPaymentValidator()
    {
        RuleFor(x => x.DriverTripSettlementId)
            .GreaterThan(0).WithMessage("El ID de la liquidación es obligatorio.");

        RuleFor(x => x.AssignmentOrderId)
            .GreaterThan(0).WithMessage("El ID de la orden de asignación es obligatorio.");

        RuleFor(x => x.AssignmentOrderFolio)
            .NotEmpty().WithMessage("El folio de la orden de asignación es obligatorio.");

        RuleFor(x => x.DistanceKm)
            .GreaterThan(0).WithMessage("La distancia en kilómetros del tramo debe ser mayor a 0.");

        RuleFor(x => x.FreightBilledAmount)
            .GreaterThanOrEqualTo(0).WithMessage("El flete facturado no puede ser negativo.");
    }
}

public class AuthorizeSettlementValidator : AbstractValidator<AuthorizeSettlementDto>
{
    public AuthorizeSettlementValidator()
    {
        RuleFor(x => x.AuthorizedBy)
            .NotEmpty().WithMessage("El nombre o usuario que dictamina la liquidación es obligatorio.");

        When(x => !x.IsApproved, () =>
        {
            RuleFor(x => x.RejectionReason)
                .NotEmpty().WithMessage("El motivo de rechazo de la liquidación es obligatorio.");
        });
    }
}
