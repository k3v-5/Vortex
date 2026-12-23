using System;
using System.Linq;
using Vortex.Application.Dtos;
using FluentValidation;

namespace Vortex.Application.Validators
{
    public class CreateWeightDimensionAuditValidator : AbstractValidator<CreateWeightDimensionAuditRequest>
    {
        public CreateWeightDimensionAuditValidator()
        {
            RuleFor(x => x.UnitId)
                .GreaterThan(0)
                .WithMessage("El identificador de la unidad tractocamión es obligatorio.");

            RuleFor(x => x.EconomicNumber)
                .NotEmpty()
                .WithMessage("El número económico de la unidad es requerido.");

            RuleFor(x => x.ConfigurationCode)
                .NotEmpty()
                .WithMessage("La configuración vehicular SCT (ej. T3-S2, T3-S2-R4) es obligatoria.");

            RuleFor(x => x.RoadClassification)
                .NotEmpty()
                .Must(rc => new[] { "ET", "A", "B", "C", "D" }.Contains(rc.ToUpperInvariant()))
                .WithMessage("La clasificación del camino debe ser ET, A, B, C o D según la NOM-012.");

            RuleFor(x => x.ActualGrossWeightKg)
                .GreaterThan(0)
                .WithMessage("El peso bruto medido en báscula debe ser mayor a cero.");

            RuleFor(x => x.TotalWidthMeters)
                .InclusiveBetween(1.0m, 2.60m)
                .WithMessage("El ancho total del vehículo no puede exceder los 2.60 metros conforme a la NOM-012.");

            RuleFor(x => x.TotalHeightMeters)
                .InclusiveBetween(1.0m, 4.25m)
                .WithMessage("La altura total del vehículo no puede exceder los 4.25 metros conforme a la NOM-012.");
        }
    }

    public class CreateInspectionValidator : AbstractValidator<CreateInspectionRequest>
    {
        public CreateInspectionValidator()
        {
            RuleFor(x => x.UnitId)
                .GreaterThan(0)
                .WithMessage("El identificador de la unidad es requerido.");

            RuleFor(x => x.EconomicNumber)
                .NotEmpty()
                .WithMessage("El número económico de la unidad es obligatorio.");

            RuleFor(x => x.InspectorName)
                .NotEmpty()
                .WithMessage("El nombre del inspector o supervisor técnico es obligatorio.");

            RuleFor(x => x.OdometerKm)
                .GreaterThanOrEqualTo(0)
                .WithMessage("El odómetro no puede ser negativo.");

            RuleFor(x => x.Items)
                .NotNull()
                .Must(items => items != null && items.Count > 0)
                .WithMessage("La inspección físico-mecánica debe incluir al menos un punto de revisión de sistemas.");
        }
    }

    public class RegisterDriverDutyStatusValidator : AbstractValidator<RegisterDriverDutyStatusRequest>
    {
        public RegisterDriverDutyStatusValidator()
        {
            RuleFor(x => x.OperatorId)
                .GreaterThan(0)
                .WithMessage("El identificador del operador es obligatorio.");

            RuleFor(x => x.OperatorName)
                .NotEmpty()
                .WithMessage("El nombre del operador es requerido.");

            RuleFor(x => x.UnitId)
                .GreaterThan(0)
                .WithMessage("El identificador de la unidad asignada es obligatorio.");

            RuleFor(x => x.DutyStatus)
                .NotEmpty()
                .Must(status => new[] { "OFF_DUTY", "SLEEPER_BERTH", "DRIVING", "ON_DUTY_NOT_DRIVING" }.Contains(status.ToUpperInvariant()))
                .WithMessage("El estatus de servicio del conductor debe ser OFF_DUTY, SLEEPER_BERTH, DRIVING o ON_DUTY_NOT_DRIVING.");

            RuleFor(x => x.DurationMinutes)
                .GreaterThanOrEqualTo(0)
                .WithMessage("La duración del evento en minutos debe ser mayor o igual a cero.");
        }
    }

    public class RegisterSctPermitValidator : AbstractValidator<RegisterSctPermitRequest>
    {
        public RegisterSctPermitValidator()
        {
            RuleFor(x => x.PermitFolio)
                .NotEmpty()
                .WithMessage("El número de folio del permiso o autorización es obligatorio.");

            RuleFor(x => x.PermitType)
                .NotEmpty()
                .WithMessage("El tipo de permiso SICT es requerido.");

            RuleFor(x => x.IssuedByAuthority)
                .NotEmpty()
                .WithMessage("La autoridad emisora (SICT, DGAF, UVA) es obligatoria.");

            RuleFor(x => x.ExpirationDateUtc)
                .GreaterThan(x => x.IssuedDateUtc)
                .WithMessage("La fecha de vencimiento del permiso debe ser posterior a la fecha de emisión.");
        }
    }
}
