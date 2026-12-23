using Vortex.Application.Features.TrafficControlAndTripTracking.DTOs;
using FluentValidation;

namespace Vortex.Application.Features.TrafficControlAndTripTracking.Validators;

public class RecordTripTrackingLogRequestValidator : AbstractValidator<RecordTripTrackingLogRequest>
{
    public RecordTripTrackingLogRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
        RuleFor(x => x.TripFolio).NotEmpty().MaximumLength(50).WithMessage("El folio de viaje es obligatorio (máx 50 caracteres).");
        RuleFor(x => x.UnitCode).NotEmpty().MaximumLength(50).WithMessage("El código de unidad es obligatorio.");
        RuleFor(x => x.EventType).NotEmpty().MaximumLength(50).WithMessage("El tipo de evento de seguimiento es obligatorio.");
        RuleFor(x => x.OdometerKm).GreaterThanOrEqualTo(0).WithMessage("El odómetro no puede ser negativo.");
        RuleFor(x => x.SpeedKmh).GreaterThanOrEqualTo(0).WithMessage("La velocidad no puede ser negativa.");
        RuleFor(x => x.FuelLevelPercent).InclusiveBetween(0, 100).WithMessage("El nivel de combustible debe situarse entre 0% y 100%.");
    }
}

public class UpdateTrafficMonitoringStatusRequestValidator : AbstractValidator<UpdateTrafficMonitoringStatusRequest>
{
    public UpdateTrafficMonitoringStatusRequestValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0).WithMessage("El identificador de ítem de tráfico es obligatorio.");
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
        RuleFor(x => x.CurrentStatus).NotEmpty().MaximumLength(50).WithMessage("El estatus operativo es obligatorio.");
        RuleFor(x => x.ProgressPercent).InclusiveBetween(0, 100).WithMessage("El porcentaje de progreso de ruta debe estar entre 0% y 100%.");
    }
}

public class CreateTripReShipmentRequestValidator : AbstractValidator<CreateTripReShipmentRequest>
{
    public CreateTripReShipmentRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
        RuleFor(x => x.Folio).NotEmpty().MaximumLength(50).WithMessage("El folio de reembarque es obligatorio.");
        RuleFor(x => x.OriginalAssignmentOrderId).GreaterThan(0).WithMessage("La orden de asignación origen es requerida.");
        RuleFor(x => x.OriginUnitCode).NotEmpty().MaximumLength(50).WithMessage("La unidad de origen es obligatoria.");
        RuleFor(x => x.TargetUnitCode).NotEmpty().MaximumLength(50).WithMessage("La unidad destino del reembarque es obligatoria.");
        RuleFor(x => x.TransferReason).NotEmpty().MaximumLength(250).WithMessage("El motivo del reembarque es obligatorio.");
        RuleFor(x => x.TargetUnitCode)
            .Must((req, target) => !target.Trim().Equals(req.OriginUnitCode?.Trim(), StringComparison.OrdinalIgnoreCase))
            .WithMessage("La unidad destino de reembarque debe ser distinta a la unidad origen.");
    }
}

public class TriggerTripAlertRequestValidator : AbstractValidator<TriggerTripAlertRequest>
{
    public TriggerTripAlertRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
        RuleFor(x => x.AlertCode).NotEmpty().MaximumLength(50).WithMessage("El código de alerta es obligatorio.");
        RuleFor(x => x.UnitCode).NotEmpty().MaximumLength(50).WithMessage("El código de unidad es requerido.");
        RuleFor(x => x.AlertCategory).NotEmpty().MaximumLength(50).WithMessage("La categoría de alerta es requerida.");
        RuleFor(x => x.AlertSeverity).NotEmpty().MaximumLength(30).WithMessage("La severidad de alerta es requerida.");
    }
}

public class AcknowledgeTrafficAlertRequestValidator : AbstractValidator<AcknowledgeTrafficAlertRequest>
{
    public AcknowledgeTrafficAlertRequestValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0).WithMessage("El identificador de alerta es obligatorio.");
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
        RuleFor(x => x.AcknowledgedBy).NotEmpty().MaximumLength(100).WithMessage("El usuario que atiende la alerta es obligatorio.");
    }
}

public class ResolveTrafficAlertRequestValidator : AbstractValidator<ResolveTrafficAlertRequest>
{
    public ResolveTrafficAlertRequestValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0).WithMessage("El identificador de alerta es obligatorio.");
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
        RuleFor(x => x.ResolvedBy).NotEmpty().MaximumLength(100).WithMessage("El usuario que resuelve la alerta es obligatorio.");
        RuleFor(x => x.ResolutionNotes).NotEmpty().MaximumLength(1000).WithMessage("Las notas de resolución y cierre de alerta son obligatorias.");
    }
}

public class CreateFleetEquipmentPlacementRequestValidator : AbstractValidator<CreateFleetEquipmentPlacementRequest>
{
    public CreateFleetEquipmentPlacementRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
        RuleFor(x => x.PlacementFolio).NotEmpty().MaximumLength(50).WithMessage("El folio de colocación es obligatorio.");
        RuleFor(x => x.CustomerId).GreaterThan(0).WithMessage("El cliente solicitante es obligatorio.");
        RuleFor(x => x.CustomerName).NotEmpty().MaximumLength(150).WithMessage("El nombre del cliente es obligatorio.");
        RuleFor(x => x.TariffAmount).GreaterThanOrEqualTo(0).WithMessage("La tarifa de colocación no puede ser negativa.");
    }
}

public class SubmitTripProofOfDeliveryRequestValidator : AbstractValidator<SubmitTripProofOfDeliveryRequest>
{
    public SubmitTripProofOfDeliveryRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
        RuleFor(x => x.TripFolio).NotEmpty().MaximumLength(50).WithMessage("El folio de viaje es obligatorio.");
        RuleFor(x => x.DocumentType).NotEmpty().MaximumLength(50).WithMessage("El tipo de documento es obligatorio.");
        RuleFor(x => x.FileStorageUri).NotEmpty().MaximumLength(500).WithMessage("La ruta del archivo digital POD es requerida.");
    }
}
