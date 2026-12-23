using FluentValidation;
using Vortex.Application.Features.TripSettlements.DTOs;

namespace Vortex.Application.Features.TripSettlements.Validators;

public class CreatePartnerTripSettlementRequestValidator : AbstractValidator<CreatePartnerTripSettlementRequest>
{
    public CreatePartnerTripSettlementRequestValidator()
    {
        RuleFor(x => x.PartnerId)
            .GreaterThan(0)
            .WithMessage("Debe seleccionar un socio comercial o permisionario válido.");

        RuleFor(x => x.PartnerName)
            .NotEmpty()
            .WithMessage("El nombre del socio no puede estar vacío.");

        RuleFor(x => x.Trips)
            .NotEmpty()
            .WithMessage("La liquidación debe incluir al menos un viaje completado.");

        RuleForEach(x => x.Trips).ChildRules(trip =>
        {
            trip.RuleFor(t => t.TripId)
                .GreaterThan(0)
                .WithMessage("El identificador del viaje debe ser mayor a cero.");

            trip.RuleFor(t => t.FreightAmount)
                .GreaterThan(0)
                .WithMessage("El importe de flete debe ser mayor a cero.");

            trip.RuleFor(t => t.PartnerCommissionRate)
                .InclusiveBetween(0.01m, 1.00m)
                .WithMessage("El porcentaje de comisión del socio debe estar entre 1% y 100%.");
        });
    }
}

public class AuthorizePartnerTripSettlementRequestValidator : AbstractValidator<AuthorizePartnerTripSettlementRequest>
{
    public AuthorizePartnerTripSettlementRequestValidator()
    {
        RuleFor(x => x.SettlementId)
            .GreaterThan(0)
            .WithMessage("El identificador de la liquidación debe ser válido.");

        RuleFor(x => x.UserId)
            .GreaterThan(0)
            .WithMessage("El identificador del usuario autorizador es obligatorio.");

        RuleFor(x => x.UserRole)
            .NotEmpty()
            .WithMessage("El rol del usuario autorizador es obligatorio.");

        RuleFor(x => x.Decision)
            .Must(d => d == "AUTORIZADA" || d == "RECHAZADA" || d == "DESAUTORIZADA")
            .WithMessage("La decisión debe ser 'AUTORIZADA', 'RECHAZADA' o 'DESAUTORIZADA'.");
    }
}

public class CreateCargoLasherReceiptRequestValidator : AbstractValidator<CreateCargoLasherReceiptRequest>
{
    public CreateCargoLasherReceiptRequestValidator()
    {
        RuleFor(x => x.LasherWorkerName)
            .NotEmpty()
            .WithMessage("El nombre del amarrador o maniobrista es obligatorio.");

        RuleFor(x => x.GrossPayAmount)
            .GreaterThan(0)
            .WithMessage("El importe bruto por maniobra debe ser mayor a cero.");

        RuleFor(x => x.OperationType)
            .NotEmpty()
            .WithMessage("El tipo de maniobra es obligatorio.");
    }
}

public class GenerateTreasuryLayoutRequestValidator : AbstractValidator<GenerateTreasuryLayoutRequest>
{
    public GenerateTreasuryLayoutRequestValidator()
    {
        RuleFor(x => x.BankEntity)
            .NotEmpty()
            .WithMessage("La entidad bancaria del layout es obligatoria.");

        RuleFor(x => x.SourceIds)
            .NotEmpty()
            .WithMessage("Debe seleccionar al menos un registro de liquidación o recibo para dispersar.");
    }
}

public class UpsertCargoLasherConceptRequestValidator : AbstractValidator<UpsertCargoLasherConceptRequest>
{
    public UpsertCargoLasherConceptRequestValidator()
    {
        RuleFor(x => x.ConceptName)
            .NotEmpty()
            .WithMessage("Debes escribir una descripción o concepto para poder guardar.");

        RuleFor(x => x.ConceptCode)
            .NotEmpty()
            .WithMessage("El código del concepto es obligatorio.");

        RuleFor(x => x.StandardRate)
            .GreaterThanOrEqualTo(0)
            .WithMessage("La tarifa estándar no puede ser negativa.");
    }
}
