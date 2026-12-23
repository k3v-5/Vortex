using FluentValidation;
using Vortex.Application.Features.PodDocumentControl.Dtos;

namespace Vortex.Application.Features.PodDocumentControl.Validators;

public class CreateOrUpdatePackagePayloadValidator : AbstractValidator<CreateOrUpdatePackagePayload>
{
    public CreateOrUpdatePackagePayloadValidator()
    {
        RuleFor(x => x.TripFolio)
            .NotEmpty().WithMessage("El folio de la bitácora o viaje es obligatorio.")
            .MaximumLength(50).WithMessage("El folio de la bitácora no debe exceder 50 caracteres.");

        RuleFor(x => x.ClientId)
            .GreaterThan(0).WithMessage("El identificador de cliente debe ser válido.");

        RuleFor(x => x.ClientName)
            .NotEmpty().WithMessage("La razón social o nombre del cliente es obligatoria.")
            .MaximumLength(150).WithMessage("El nombre del cliente no debe exceder 150 caracteres.");

        RuleFor(x => x.DriverName)
            .NotEmpty().WithMessage("El nombre del operador es obligatorio.");

        RuleFor(x => x.TractorNumber)
            .NotEmpty().WithMessage("El número económico del tractocamión es obligatorio.");
    }
}

public class UploadProofDocumentPayloadValidator : AbstractValidator<UploadProofDocumentPayload>
{
    public UploadProofDocumentPayloadValidator()
    {
        RuleFor(x => x.FileName)
            .NotEmpty().WithMessage("El nombre de archivo es obligatorio.")
            .MaximumLength(250).WithMessage("El nombre de archivo no debe exceder 250 caracteres.");

        RuleFor(x => x.FileExtension)
            .NotEmpty().WithMessage("La extensión del archivo es obligatoria.");

        RuleFor(x => x.StorageUri)
            .NotEmpty().WithMessage("La URI o ruta de almacenamiento del documento es obligatoria.");

        RuleFor(x => x.Sha256Checksum)
            .NotEmpty().WithMessage("El hash de integridad Integridad es obligatorio.")
            .Length(64).WithMessage("El hash Integridad debe tener exactamente 64 caracteres hexadecimales.");
    }
}

public class ValidateProofDocumentPayloadValidator : AbstractValidator<ValidateProofDocumentPayload>
{
    public ValidateProofDocumentPayloadValidator()
    {
        RuleFor(x => x.ValidatedBy)
            .NotEmpty().WithMessage("El usuario auditor que dictamina el documento es obligatorio.");
    }
}

public class ReleasePackageForBillingPayloadValidator : AbstractValidator<ReleasePackageForBillingPayload>
{
    public ReleasePackageForBillingPayloadValidator()
    {
        RuleFor(x => x.ReleasedBy)
            .NotEmpty().WithMessage("El usuario que autoriza la liberación para facturación es obligatorio.");
    }
}

public class ConfigureClientRequirementPayloadValidator : AbstractValidator<ConfigureClientRequirementPayload>
{
    public ConfigureClientRequirementPayloadValidator()
    {
        RuleFor(x => x.ClientId)
            .GreaterThan(0).WithMessage("El identificador de cliente es obligatorio.");

        RuleFor(x => x.ClientName)
            .NotEmpty().WithMessage("El nombre del cliente es obligatorio.");

        RuleFor(x => x.RequirementName)
            .NotEmpty().WithMessage("El nombre del requisito documental es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre del requisito no debe exceder 150 caracteres.");

        RuleFor(x => x.PhysicalCopiesCount)
            .GreaterThanOrEqualTo(0).WithMessage("El número de copias físicas debe ser mayor o igual a 0.");
    }
}

public class ManageAttachmentGroupPayloadValidator : AbstractValidator<ManageAttachmentGroupPayload>
{
    public ManageAttachmentGroupPayloadValidator()
    {
        RuleFor(x => x.GroupCode)
            .NotEmpty().WithMessage("El código del grupo de adjuntos es obligatorio.")
            .MaximumLength(20).WithMessage("El código no debe exceder 20 caracteres.");

        RuleFor(x => x.GroupName)
            .NotEmpty().WithMessage("El nombre del grupo es obligatorio.")
            .MaximumLength(100).WithMessage("El nombre del grupo no debe exceder 100 caracteres.");
    }
}
