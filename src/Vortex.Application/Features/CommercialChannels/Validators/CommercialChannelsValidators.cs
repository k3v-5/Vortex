using FluentValidation;
using Vortex.Application.Features.CommercialChannels.Dtos;

namespace Vortex.Application.Features.CommercialChannels.Validators;

public class CreateCommercialSalesChannelRequestValidator : AbstractValidator<CreateCommercialSalesChannelRequest>
{
    public CreateCommercialSalesChannelRequestValidator()
    {
        RuleFor(x => x.ChannelCode)
            .NotEmpty().WithMessage("El código del canal comercial es obligatorio.")
            .MaximumLength(30).WithMessage("El código del canal no debe exceder 30 caracteres.");

        RuleFor(x => x.ChannelName)
            .NotEmpty().WithMessage("El nombre del canal comercial es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre del canal no debe exceder 150 caracteres.");

        RuleFor(x => x.DefaultCommissionRatePercent)
            .GreaterThanOrEqualTo(0).WithMessage("El porcentaje de comisión no puede ser negativo.")
            .LessThanOrEqualTo(100).WithMessage("El porcentaje de comisión no puede exceder el 100%.");
    }
}

public class CreateCommercialReturnReasonRequestValidator : AbstractValidator<CreateCommercialReturnReasonRequest>
{
    public CreateCommercialReturnReasonRequestValidator()
    {
        RuleFor(x => x.ReturnTypeCode)
            .NotEmpty().WithMessage("El código del tipo de devolución es obligatorio.")
            .MaximumLength(30);

        RuleFor(x => x.ReturnTypeName)
            .NotEmpty().WithMessage("La descripción o nombre del motivo de devolución es obligatoria.")
            .MaximumLength(200);

        RuleFor(x => x.Category)
            .NotEmpty().WithMessage("La categoría de la devolución es obligatoria.");
    }
}

public class AssignAccountExecutiveRequestValidator : AbstractValidator<AssignAccountExecutiveRequest>
{
    public AssignAccountExecutiveRequestValidator()
    {
        RuleFor(x => x.ExecutiveCode)
            .NotEmpty().WithMessage("El código del ejecutivo de cuenta es obligatorio.");

        RuleFor(x => x.ExecutiveName)
            .NotEmpty().WithMessage("El nombre del ejecutivo comercial es obligatorio.");

        RuleFor(x => x.ClientId)
            .GreaterThan(0).WithMessage("Debe especificarse un cliente corporativo válido.");

        RuleFor(x => x.CommissionSplitPercent)
            .GreaterThan(0).WithMessage("El porcentaje de participación debe ser mayor a 0.")
            .LessThanOrEqualTo(100).WithMessage("El porcentaje de participación no puede exceder 100%.");
    }
}

public class RegisterCommissionAgentRequestValidator : AbstractValidator<RegisterCommissionAgentRequest>
{
    public RegisterCommissionAgentRequestValidator()
    {
        RuleFor(x => x.AgentCode)
            .NotEmpty().WithMessage("El código del comisionista es obligatorio.");

        RuleFor(x => x.AgentFullName)
            .NotEmpty().WithMessage("El nombre completo del agente externo es obligatorio.");

        RuleFor(x => x.TaxIdRfc)
            .NotEmpty().WithMessage("El RFC fiscal es obligatorio para el pago de comisiones.");
    }
}

public class CreateRemittanceRequestValidator : AbstractValidator<CreateRemittanceRequest>
{
    public CreateRemittanceRequestValidator()
    {
        RuleFor(x => x.RemittanceFolio)
            .NotEmpty().WithMessage("El folio de la remesa es obligatorio.");

        RuleFor(x => x.OriginTerminalName)
            .NotEmpty().WithMessage("La terminal origen es obligatoria.");

        RuleFor(x => x.DestinationTerminalName)
            .NotEmpty().WithMessage("La terminal destino es obligatoria.");

        RuleFor(x => x.TotalAmountMxn)
            .GreaterThan(0).WithMessage("El importe de la remesa debe ser estrictamente positivo.");
    }
}

public class AssignFuelCardRequestValidator : AbstractValidator<AssignFuelCardRequest>
{
    public AssignFuelCardRequestValidator()
    {
        RuleFor(x => x.CardNumberMasked)
            .NotEmpty().WithMessage("El número enmascarado de la tarjeta es obligatorio.");

        RuleFor(x => x.AssignedTractorPlates)
            .NotEmpty().WithMessage("Las placas del vehículo asignado son obligatorias.");

        RuleFor(x => x.MonthlySpendingLimitMxn)
            .GreaterThan(0).WithMessage("El límite mensual de combustible debe ser mayor a $0.");
    }
}

public class LogWeeklyKilometersRequestValidator : AbstractValidator<LogWeeklyKilometersRequest>
{
    public LogWeeklyKilometersRequestValidator()
    {
        RuleFor(x => x.TractorEconomicNumber)
            .NotEmpty().WithMessage("El número económico del tractocamión es obligatorio.");

        RuleFor(x => x.CalendarWeekNumber)
            .InclusiveBetween(1, 53).WithMessage("La semana del año debe estar entre 1 y 53.");

        RuleFor(x => x.EndOdometerKm)
            .GreaterThanOrEqualTo(x => x.StartOdometerKm)
            .WithMessage("El odómetro final no puede ser menor al odómetro inicial.");
    }
}

public class CreateTraineePayrollPeriodRequestValidator : AbstractValidator<CreateTraineePayrollPeriodRequest>
{
    public CreateTraineePayrollPeriodRequestValidator()
    {
        RuleFor(x => x.PeriodCode)
            .NotEmpty().WithMessage("La clave del periodo de capacitación es obligatoria.");

        RuleFor(x => x.EnrolledTraineesCount)
            .GreaterThan(0).WithMessage("Debe haber al menos un aspirante o amarrador inscrito.");

        RuleFor(x => x.TotalDisbursedPayrollMxn)
            .GreaterThanOrEqualTo(0).WithMessage("El monto de dispersión no puede ser negativo.");
    }
}
