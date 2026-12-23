using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public sealed class RecordTripLogRealTimestampLegacyRequestValidator
    : AbstractValidator<RecordTripLogRealTimestampLegacyRequest>
{
    public RecordTripLogRealTimestampLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("CompanyId debe ser mayor a 0.");
        RuleFor(x => x.TrackingId).GreaterThan(0).WithMessage("TrackingId debe ser mayor a 0.");
        RuleFor(x => x.EventType)
            .NotEmpty()
            .Must(t => t.Trim().ToUpperInvariant() is "LLEGADA" or "SALIDA")
            .WithMessage("EventType debe ser 'LLEGADA' o 'SALIDA'.");
    }
}

public sealed class SaveOperatorAnnualTaxCalculationsLegacyRequestValidator
    : AbstractValidator<SaveOperatorAnnualTaxCalculationsLegacyRequest>
{
    public SaveOperatorAnnualTaxCalculationsLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("CompanyId debe ser mayor a 0.");
        RuleFor(x => x.AdjustmentIds)
            .NotNull()
            .NotEmpty()
            .WithMessage("¡Debe seleccionar por lo menos un trabajador, para guardar Cálculo!");
        RuleFor(x => x.QueryToken)
            .NotEmpty()
            .WithMessage("El token de consulta es obligatorio.");
    }
}
