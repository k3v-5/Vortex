using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class CreatePodTripMasterRequestValidator : AbstractValidator<CreatePodTripMasterRequest>
{
    public CreatePodTripMasterRequestValidator()
    {
        RuleFor(x => x.CompanyId)
            .GreaterThan(0).WithMessage("El ID de la empresa debe ser mayor a 0.");

        RuleFor(x => x.AssignmentOrderId)
            .GreaterThan(0).WithMessage("La orden de asignación de viaje es obligatoria.");

        RuleFor(x => x.AssignmentOrderFolio)
            .NotEmpty().WithMessage("El folio de la orden de asignación es obligatorio.")
            .MaximumLength(40);

        RuleFor(x => x.CustomerId)
            .GreaterThan(0).WithMessage("El cliente es obligatorio.");

        RuleFor(x => x.CustomerName)
            .NotEmpty().WithMessage("El nombre o razón social del cliente es obligatorio.")
            .MaximumLength(150);

        RuleFor(x => x.DeliveryDestinationCity)
            .NotEmpty().WithMessage("La ciudad destino de entrega es obligatoria.")
            .MaximumLength(100);
    }
}

public class UploadPodDocumentFileRequestValidator : AbstractValidator<UploadPodDocumentFileRequest>
{
    public UploadPodDocumentFileRequestValidator()
    {
        RuleFor(x => x.PodTripMasterId)
            .GreaterThan(0).WithMessage("El expediente POD maestro es obligatorio.");

        RuleFor(x => x.FileName)
            .NotEmpty().WithMessage("El nombre del archivo es obligatorio.")
            .MaximumLength(200);

        RuleFor(x => x.FileStorageUri)
            .NotEmpty().WithMessage("La URI o ruta de almacenamiento del archivo es obligatoria.")
            .MaximumLength(500);

        RuleFor(x => x.FileSizeBytes)
            .GreaterThan(0).WithMessage("El tamaño del archivo debe ser mayor a cero bytes.");

        RuleFor(x => x.UploadedByUsername)
            .NotEmpty().WithMessage("El usuario que sube el archivo es obligatorio.")
            .MaximumLength(80);
    }
}

public class AuditPodDocumentFileRequestValidator : AbstractValidator<AuditPodDocumentFileRequest>
{
    public AuditPodDocumentFileRequestValidator()
    {
        RuleFor(x => x.DocumentFileId)
            .GreaterThan(0).WithMessage("El ID de documento a auditar es obligatorio.");

        RuleFor(x => x.AuditedByUsername)
            .NotEmpty().WithMessage("El usuario auditor es obligatorio.")
            .MaximumLength(80);

        RuleFor(x => x.AuditNotes)
            .NotEmpty().WithMessage("Las notas de auditoría documental son obligatorias.")
            .MaximumLength(500);
    }
}

public class RegisterPodDiscrepancyRequestValidator : AbstractValidator<RegisterPodDiscrepancyRequest>
{
    public RegisterPodDiscrepancyRequestValidator()
    {
        RuleFor(x => x.PodTripMasterId)
            .GreaterThan(0).WithMessage("El expediente POD maestro es obligatorio.");

        RuleFor(x => x.ExpectedQuantity)
            .GreaterThan(0).WithMessage("La cantidad esperada debe ser mayor a cero.");

        RuleFor(x => x.DiscrepancyNotes)
            .NotEmpty().WithMessage("Las notas de la discrepancia son obligatorias.")
            .MaximumLength(500);

        RuleFor(x => x.ReportedByUsername)
            .NotEmpty().WithMessage("El usuario reportante es obligatorio.")
            .MaximumLength(80);
    }
}

public class ResolvePodDiscrepancyRequestValidator : AbstractValidator<ResolvePodDiscrepancyRequest>
{
    public ResolvePodDiscrepancyRequestValidator()
    {
        RuleFor(x => x.DiscrepancyId)
            .GreaterThan(0).WithMessage("El ID de la discrepancia es obligatorio.");

        RuleFor(x => x.ResolutionNotes)
            .NotEmpty().WithMessage("Las notas de resolución y acuerdo son obligatorias.")
            .MaximumLength(500);

        RuleFor(x => x.ResolvedByUsername)
            .NotEmpty().WithMessage("El usuario resolutor es obligatorio.")
            .MaximumLength(80);
    }
}

public class LiberatePodForBillingRequestValidator : AbstractValidator<LiberatePodForBillingRequest>
{
    public LiberatePodForBillingRequestValidator()
    {
        RuleFor(x => x.PodTripMasterId)
            .GreaterThan(0).WithMessage("El expediente POD maestro es obligatorio.");

        RuleFor(x => x.AuditorUsername)
            .NotEmpty().WithMessage("El nombre o firma del auditor documental es obligatorio.")
            .MaximumLength(80);
    }
}
