using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class RegisterEcmDownloadRequestValidator : AbstractValidator<RegisterEcmDownloadRequest>
{
    public RegisterEcmDownloadRequestValidator()
    {
        RuleFor(x => x.UnitId)
            .GreaterThan(0)
            .WithMessage("Debe seleccionar una unidad válida.");

        RuleFor(x => x.DriverId)
            .GreaterThan(0)
            .WithMessage("Debe seleccionar un operador válido.");

        RuleFor(x => x.EngineBrand)
            .NotEmpty()
            .WithMessage("Debe indicar la marca o tipo de computadora de motor (ej. CUMMINS_INSITE, DETROIT_DDEC).");

        RuleFor(x => x.EcmOdometrosKm)
            .GreaterThanOrEqualTo(0)
            .WithMessage("El odómetro ECM no puede ser negativo.");

        RuleFor(x => x.GpsOdometrosKm)
            .GreaterThanOrEqualTo(0)
            .WithMessage("El odómetro GPS no puede ser negativo.");

        RuleFor(x => x.TotalFuelConsumedLiters)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Los litros consumidos no pueden ser negativos.");

        RuleFor(x => x.UnitCostPerLiter)
            .GreaterThan(0)
            .WithMessage("El costo unitario por litro debe ser mayor a 0.");

        RuleFor(x => x.ExtractionCost)
            .GreaterThanOrEqualTo(0)
            .WithMessage("El costo de extracción no puede ser negativo.");
    }
}

public class ReviewEcmAuditRequestValidator : AbstractValidator<ReviewEcmAuditRequest>
{
    public ReviewEcmAuditRequestValidator()
    {
        RuleFor(x => x.RecordId)
            .GreaterThan(0)
            .WithMessage("Identificador de descarga inválido.");

        RuleFor(x => x.DecisionStatus)
            .Must(s => s is "Conciliated" or "Disputed" or "AuthorizedDeduction" or "AbsorbedByCompany")
            .WithMessage("Estatus de dictamen de auditoría no válido.");

        RuleFor(x => x.FinalDeductionAmount)
            .GreaterThanOrEqualTo(0)
            .WithMessage("El monto de deducción no puede ser negativo.");

        RuleFor(x => x.ReviewNotes)
            .NotEmpty()
            .MinimumLength(5)
            .WithMessage("Debe proporcionar notas justificativas de la revisión (mínimo 5 caracteres).");
    }
}

public class AuthorizeExtractionCostRequestValidator : AbstractValidator<AuthorizeExtractionCostRequest>
{
    public AuthorizeExtractionCostRequestValidator()
    {
        RuleFor(x => x.RecordId)
            .GreaterThan(0)
            .WithMessage("Identificador de descarga inválido.");

        RuleFor(x => x.AuthorizationNotes)
            .NotEmpty()
            .WithMessage("Debe proporcionar comentarios para el dictamen del costo de extracción.");
    }
}

public class LogCriticalEngineEventRequestValidator : AbstractValidator<LogCriticalEngineEventRequest>
{
    public LogCriticalEngineEventRequestValidator()
    {
        RuleFor(x => x.UnitId)
            .GreaterThan(0)
            .WithMessage("Unidad no válida.");

        RuleFor(x => x.DriverId)
            .GreaterThan(0)
            .WithMessage("Operador no válido.");

        RuleFor(x => x.EventType)
            .NotEmpty()
            .WithMessage("Tipo de evento telemático obligatorio.");

        RuleFor(x => x.MetricValue)
            .GreaterThanOrEqualTo(0)
            .WithMessage("El valor métrico debe ser mayor o igual a 0.");

        RuleFor(x => x.GeographicReference)
            .NotEmpty()
            .WithMessage("Debe especificar la referencia geográfica del evento.");
    }
}

public class RegisterExternalGpsHardwareRequestValidator : AbstractValidator<RegisterExternalGpsHardwareRequest>
{
    public RegisterExternalGpsHardwareRequestValidator()
    {
        RuleFor(x => x.UnitId)
            .GreaterThan(0)
            .WithMessage("Debe seleccionar una unidad.");

        RuleFor(x => x.ProviderName)
            .NotEmpty()
            .WithMessage("Debe especificar el proveedor telemático (ej. SAMSARA, OMNITRACS, MOTIVE).");

        RuleFor(x => x.SerialNumber)
            .NotEmpty()
            .WithMessage("El número de serie es obligatorio.");

        RuleFor(x => x.Imei)
            .NotEmpty()
            .Length(10, 30)
            .WithMessage("El IMEI debe tener entre 10 y 30 caracteres.");

        RuleFor(x => x.SimCardIccid)
            .NotEmpty()
            .WithMessage("El ICCID de la SIM card es obligatorio.");

        RuleFor(x => x.Carrier)
            .NotEmpty()
            .WithMessage("El operador de red celular es obligatorio.");

        RuleFor(x => x.MonthlyServiceCost)
            .GreaterThanOrEqualTo(0)
            .WithMessage("El costo mensual no puede ser negativo.");
    }
}

public class RequestHardwareReplacementRequestValidator : AbstractValidator<RequestHardwareReplacementRequest>
{
    public RequestHardwareReplacementRequestValidator()
    {
        RuleFor(x => x.UnitId)
            .GreaterThan(0)
            .WithMessage("Debe indicar la unidad afectada.");

        RuleFor(x => x.OriginalHardwareId)
            .GreaterThan(0)
            .WithMessage("Debe seleccionar el dispositivo a reponer.");

        RuleFor(x => x.FailureReason)
            .NotEmpty()
            .WithMessage("El motivo de la falla o siniestro es obligatorio.");

        RuleFor(x => x.EstimatedReplacementCost)
            .GreaterThan(0)
            .WithMessage("El costo estimado de reposición debe ser mayor a 0.");

        RuleFor(x => x.WorkshopDiagnosisNotes)
            .NotEmpty()
            .MinimumLength(10)
            .WithMessage("El dictamen técnico del taller debe contener al menos 10 caracteres.");
    }
}

public class ConfirmHardwareInstallationRequestValidator : AbstractValidator<ConfirmHardwareInstallationRequest>
{
    public ConfirmHardwareInstallationRequestValidator()
    {
        RuleFor(x => x.RequestId)
            .GreaterThan(0)
            .WithMessage("Solicitud de reposición inválida.");

        RuleFor(x => x.NewSerialNumber)
            .NotEmpty()
            .WithMessage("El nuevo número de serie es obligatorio.");

        RuleFor(x => x.NewImei)
            .NotEmpty()
            .WithMessage("El nuevo IMEI es obligatorio.");
    }
}

public class UploadEcmAttachmentRequestValidator : AbstractValidator<UploadEcmAttachmentRequest>
{
    public UploadEcmAttachmentRequestValidator()
    {
        RuleFor(x => x.DownloadRecordId)
            .GreaterThan(0)
            .WithMessage("Debe vincular a una descarga ECM válida.");

        RuleFor(x => x.FileName)
            .NotEmpty()
            .WithMessage("El nombre de archivo es obligatorio.");

        RuleFor(x => x.StoragePath)
            .NotEmpty()
            .WithMessage("La ruta de almacenamiento es obligatoria.");

        RuleFor(x => x.SizeBytes)
            .GreaterThan(0)
            .WithMessage("El tamaño del archivo debe ser mayor a 0 bytes.");
    }
}
