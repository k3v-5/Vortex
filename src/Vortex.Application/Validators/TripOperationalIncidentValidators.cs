using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class CreateTripOperationalIncidentValidator : AbstractValidator<CreateTripOperationalIncidentDto>
{
    public CreateTripOperationalIncidentValidator()
    {
        RuleFor(x => x.AssignmentOrderId)
            .GreaterThan(0).WithMessage("El identificador de la orden de asignación / viaje debe ser mayor a 0.");

        RuleFor(x => x.AssignmentOrderFolio)
            .NotEmpty().WithMessage("El folio de la orden de asignación es obligatorio.")
            .MaximumLength(50).WithMessage("El folio de orden de asignación no puede exceder 50 caracteres.");

        RuleFor(x => x.UnitEconomicNumber)
            .NotEmpty().WithMessage("El número económico de la unidad es obligatorio.")
            .MaximumLength(50).WithMessage("El económico no puede exceder 50 caracteres.");

        RuleFor(x => x.OperatorFullName)
            .NotEmpty().WithMessage("El nombre del operador es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre del operador no puede exceder 150 caracteres.");

        RuleFor(x => x.CustomerName)
            .NotEmpty().WithMessage("El nombre del cliente es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre del cliente no puede exceder 150 caracteres.");

        RuleFor(x => x.IncidentLocation)
            .NotEmpty().WithMessage("La ubicación del incidente en carretera es obligatoria.")
            .MaximumLength(250).WithMessage("La ubicación no puede exceder 250 caracteres.");

        RuleFor(x => x.IncidentTypeCode)
            .NotEmpty().WithMessage("La tipificación de la incidencia es obligatoria.");

        RuleFor(x => x.EstimatedDelayMinutes)
            .GreaterThanOrEqualTo(0).WithMessage("Los minutos de retraso proyectado no pueden ser negativos.");

        RuleFor(x => x.EstimatedEconomicCost)
            .GreaterThanOrEqualTo(0).WithMessage("El costo económico estimado no puede ser negativo.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("La descripción detallada del evento es obligatoria.")
            .MinimumLength(5).WithMessage("La descripción debe contener al menos 5 caracteres.");
    }
}

public class UpdateTripOperationalIncidentStatusValidator : AbstractValidator<UpdateTripOperationalIncidentStatusDto>
{
    public UpdateTripOperationalIncidentStatusValidator()
    {
        RuleFor(x => x.IncidentId)
            .GreaterThan(0).WithMessage("El ID de la incidencia debe ser válido.");

        RuleFor(x => x.NewStatus)
            .NotEmpty().WithMessage("El nuevo estatus es obligatorio.")
            .Must(s => s == "ABIERTA" || s == "EN_INVESTIGACION" || s == "DICTAMINADA" || s == "RESUELTA" || s == "CONCILIADA_CLIENTE" || s == "CANCELADA")
            .WithMessage("Estatus inválido. Valores permitidos: ABIERTA, EN_INVESTIGACION, DICTAMINADA, RESUELTA, CONCILIADA_CLIENTE, CANCELADA.");
    }
}

public class ResolveTripOperationalIncidentValidator : AbstractValidator<ResolveTripOperationalIncidentDto>
{
    public ResolveTripOperationalIncidentValidator()
    {
        RuleFor(x => x.IncidentId)
            .GreaterThan(0).WithMessage("El ID de la incidencia debe ser válido.");

        RuleFor(x => x.ResolutionSummary)
            .NotEmpty().WithMessage("El resumen de resolución y cierre es obligatorio.")
            .MinimumLength(5).WithMessage("El resumen de resolución debe contener al menos 5 caracteres.");

        RuleFor(x => x.RootCauseCategory)
            .NotEmpty().WithMessage("La categoría de causa raíz es obligatoria.");
    }
}

public class CreateCustomerIncidentNotificationValidator : AbstractValidator<CreateCustomerIncidentNotificationDto>
{
    public CreateCustomerIncidentNotificationValidator()
    {
        RuleFor(x => x.IncidentId)
            .GreaterThan(0).WithMessage("El identificador de la incidencia debe ser válido.");

        RuleFor(x => x.CustomerName)
            .NotEmpty().WithMessage("El nombre del cliente es obligatorio.");

        RuleFor(x => x.CustomerContactEmail)
            .NotEmpty().WithMessage("El correo electrónico de contacto es obligatorio.")
            .EmailAddress().WithMessage("El formato del correo electrónico de contacto es inválido.");

        RuleFor(x => x.NotificationMethod)
            .NotEmpty().WithMessage("El método de notificación es obligatorio.");

        RuleFor(x => x.RescheduledDeliveryEtaUtc)
            .GreaterThanOrEqualTo(x => x.OriginalDeliveryEtaUtc)
            .WithMessage("La fecha estimada reprogramada de entrega no puede ser anterior a la cita original.");

        RuleFor(x => x.JustificationReason)
            .NotEmpty().WithMessage("El motivo de justificación de la excepción es obligatorio.")
            .MinimumLength(5).WithMessage("El motivo de justificación debe contener al menos 5 caracteres.");
    }
}

public class AcknowledgeCustomerNotificationValidator : AbstractValidator<AcknowledgeCustomerNotificationDto>
{
    public AcknowledgeCustomerNotificationValidator()
    {
        RuleFor(x => x.NotificationId)
            .GreaterThan(0).WithMessage("El ID de la notificación debe ser válido.");

        RuleFor(x => x.AcknowledgmentStatus)
            .NotEmpty().WithMessage("El estatus de acuse del cliente es obligatorio.")
            .Must(s => s == "PENDIENTE_ACUSE" || s == "ACUSADO_RECIBIDO" || s == "EXCEPCION_ACEPTADA_SIN_PENALIZACION" || s == "CONTROVERSIA_ABIERTA")
            .WithMessage("Estatus de acuse no válido.");

        RuleFor(x => x.AcknowledgedByContact)
            .NotEmpty().WithMessage("El nombre del contacto que acusa recibo es obligatorio.");
    }
}

public class CreateCustomerSlaIncidentValidator : AbstractValidator<CreateCustomerSlaIncidentDto>
{
    public CreateCustomerSlaIncidentValidator()
    {
        RuleFor(x => x.CustomerId)
            .GreaterThan(0).WithMessage("El identificador del cliente debe ser válido.");

        RuleFor(x => x.CustomerName)
            .NotEmpty().WithMessage("El nombre del cliente es obligatorio.");

        RuleFor(x => x.IncidentTypeCode)
            .NotEmpty().WithMessage("El código del tipo de incidencia pactada es obligatorio.");

        RuleFor(x => x.AllowedGracePeriodMinutes)
            .GreaterThanOrEqualTo(0).WithMessage("Los minutos de tolerancia de gracia no pueden ser negativos.");

        RuleFor(x => x.PenaltyPerHourExcessAmount)
            .GreaterThanOrEqualTo(0).WithMessage("El monto de penalización por hora de exceso no puede ser negativo.");

        RuleFor(x => x.MaxPenaltyCapAmount)
            .GreaterThanOrEqualTo(0).WithMessage("El tope máximo de penalización no puede ser negativo.");
    }
}

public class CreateTripIncidentTypeCatalogValidator : AbstractValidator<CreateTripIncidentTypeCatalogDto>
{
    public CreateTripIncidentTypeCatalogValidator()
    {
        RuleFor(x => x.TypeCode)
            .NotEmpty().WithMessage("La clave del tipo de incidencia es obligatoria.")
            .MaximumLength(50).WithMessage("La clave no puede exceder 50 caracteres.");

        RuleFor(x => x.TypeName)
            .NotEmpty().WithMessage("El nombre descriptivo es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre no puede exceder 150 caracteres.");

        RuleFor(x => x.Category)
            .NotEmpty().WithMessage("La categoría de la incidencia es obligatoria.");

        RuleFor(x => x.DefaultSeverityLevel)
            .NotEmpty().WithMessage("El nivel de severidad por defecto es obligatorio.")
            .Must(s => s == "BAJA" || s == "MEDIA" || s == "ALTA" || s == "CRITICA")
            .WithMessage("Severidad permitida: BAJA, MEDIA, ALTA, CRITICA.");
    }
}
