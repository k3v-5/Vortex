using System;
using System.Text.RegularExpressions;
using Vortex.Application.Dtos;
using FluentValidation;

namespace Vortex.Application.Validators;

public class CreateTripSettlementMasterRequestValidator : AbstractValidator<CreateTripSettlementMasterRequest>
{
    public CreateTripSettlementMasterRequestValidator()
    {
        RuleFor(x => x.EmployeeId)
            .GreaterThan(0).WithMessage("El identificador del operador es obligatorio.");

        RuleFor(x => x.EmployeeNumber)
            .NotEmpty().WithMessage("El número de empleado u operador es obligatorio.")
            .MaximumLength(30).WithMessage("El número de empleado no puede exceder 30 caracteres.");

        RuleFor(x => x.EmployeeFullName)
            .NotEmpty().WithMessage("El nombre completo del operador es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre del operador no puede exceder 150 caracteres.");

        RuleFor(x => x.AssignmentOrderId)
            .GreaterThan(0).WithMessage("Debe vincular la liquidación a una orden de asignación de viaje válida.");

        RuleFor(x => x.GrossFreightBilledAmount)
            .GreaterThanOrEqualTo(0).WithMessage("El flete facturado no puede ser negativo.");

        RuleFor(x => x.LoadedDistanceKm)
            .GreaterThanOrEqualTo(0).WithMessage("La distancia cargada no puede ser negativa.");

        RuleFor(x => x.EmptyDistanceKm)
            .GreaterThanOrEqualTo(0).WithMessage("La distancia vacía no puede ser negativa.");

        RuleFor(x => x.TripEndDateUtc)
            .GreaterThanOrEqualTo(x => x.TripStartDateUtc)
            .WithMessage("La fecha de fin de viaje debe ser posterior o igual a la de inicio.");
    }
}

public class CreatePartnerSettlementRequestValidator : AbstractValidator<CreatePartnerSettlementRequest>
{
    private static readonly Regex RfcRegex = new(@"^[A-Z&Ñ]{3,4}[0-9]{6}[A-Z0-9]{3}$", RegexOptions.Compiled);

    public CreatePartnerSettlementRequestValidator()
    {
        RuleFor(x => x.PartnerVendorId)
            .GreaterThan(0).WithMessage("El identificador del socio permisionario es obligatorio.");

        RuleFor(x => x.PartnerRfc)
            .NotEmpty().WithMessage("El RFC del socio permisionario es obligatorio.")
            .Matches(RfcRegex).WithMessage("El RFC del socio permisionario no cumple con el formato oficial del SAT (12 o 13 caracteres alfanuméricos).");

        RuleFor(x => x.PartnerTradeName)
            .NotEmpty().WithMessage("La razón social o nombre comercial del socio permisionario es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre comercial no puede exceder 150 caracteres.");

        RuleFor(x => x.Trips)
            .NotEmpty().WithMessage("La liquidación de socio debe incluir al menos un viaje realizado.");

        RuleFor(x => x.PeriodEndDateUtc)
            .GreaterThanOrEqualTo(x => x.PeriodStartDateUtc)
            .WithMessage("La fecha final del periodo debe ser posterior o igual a la inicial.");
    }
}

public class AuthorizeTripSettlementRequestValidator : AbstractValidator<AuthorizeTripSettlementRequest>
{
    public AuthorizeTripSettlementRequestValidator()
    {
        RuleFor(x => x.FirstAuthorizerName)
            .NotEmpty().WithMessage("El nombre del primer autorizador es obligatorio.")
            .MaximumLength(120).WithMessage("El nombre del autorizador no puede exceder 120 caracteres.");
    }
}

public class RequestSettlementReopeningRequestValidator : AbstractValidator<RequestSettlementReopeningRequest>
{
    public RequestSettlementReopeningRequestValidator()
    {
        RuleFor(x => x.ReasonForChange)
            .NotEmpty().WithMessage("Debe especificar el motivo o justificación de la reapertura de la liquidación.")
            .MaximumLength(300).WithMessage("El motivo no puede exceder 300 caracteres.");

        RuleFor(x => x.RequestedByUsername)
            .NotEmpty().WithMessage("El usuario solicitante es obligatorio.");
    }
}
