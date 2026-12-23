using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class EmailOutboxFilterRequestValidator : AbstractValidator<EmailOutboxFilterRequest>
{
    public EmailOutboxFilterRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a 0.");
    }
}

public class AttachFileToEmailRequestValidator : AbstractValidator<AttachFileToEmailRequest>
{
    public AttachFileToEmailRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a 0.");
        RuleFor(x => x.EmailId).GreaterThan(0).WithMessage("El identificador de correo debe ser mayor a 0.");
        RuleFor(x => x.AttachmentFileName).NotEmpty().MaximumLength(250).WithMessage("El nombre del archivo adjunto es obligatorio.");
        RuleFor(x => x.AttachmentFileType).NotEmpty().MaximumLength(50).WithMessage("El tipo de archivo es obligatorio.");
        RuleFor(x => x.AttachmentFileSize).GreaterThan(0).WithMessage("El tamaño del archivo debe ser mayor a 0 bytes.");
    }
}

public class MarkEmailAsReadRequestValidator : AbstractValidator<MarkEmailAsReadRequest>
{
    public MarkEmailAsReadRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a 0.");
        RuleFor(x => x.EmailId).GreaterThan(0).WithMessage("El identificador de correo debe ser mayor a 0.");
        RuleFor(x => x.ReadBy).NotEmpty().MaximumLength(100).WithMessage("El usuario que marca como leído es obligatorio.");
    }
}

public class BeneficiaryPortfolioFilterRequestValidator : AbstractValidator<BeneficiaryPortfolioFilterRequest>
{
    public BeneficiaryPortfolioFilterRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a 0.");
    }
}

public class UpdateBeneficiaryCreditTermsRequestValidator : AbstractValidator<UpdateBeneficiaryCreditTermsRequest>
{
    public UpdateBeneficiaryCreditTermsRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a 0.");
        RuleFor(x => x.BeneficiaryId).GreaterThan(0).WithMessage("El identificador de beneficiario debe ser mayor a 0.");
        RuleFor(x => x.CreditLimit).GreaterThanOrEqualTo(0).WithMessage("El límite de crédito no puede ser negativo.");
        RuleFor(x => x.CreditDays).GreaterThanOrEqualTo(0).WithMessage("Los días de crédito no pueden ser negativos.");
    }
}

public class BeneficiaryAttachmentFilterRequestValidator : AbstractValidator<BeneficiaryAttachmentFilterRequest>
{
    public BeneficiaryAttachmentFilterRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a 0.");
    }
}

public class UploadBeneficiaryAttachmentRequestValidator : AbstractValidator<UploadBeneficiaryAttachmentRequest>
{
    public UploadBeneficiaryAttachmentRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a 0.");
        RuleFor(x => x.BeneficiaryId).GreaterThan(0).WithMessage("El identificador de beneficiario debe ser mayor a 0.");
        RuleFor(x => x.DocumentType).NotEmpty().MaximumLength(100).WithMessage("El tipo de documento es obligatorio.");
        RuleFor(x => x.DocumentName).NotEmpty().MaximumLength(200).WithMessage("El nombre del documento es obligatorio.");
        RuleFor(x => x.FileName).NotEmpty().MaximumLength(250).WithMessage("El nombre físico del archivo es obligatorio.");
        RuleFor(x => x.FileExtension).NotEmpty().MaximumLength(20).WithMessage("La extensión del archivo es obligatoria.");
        RuleFor(x => x.StoragePath).NotEmpty().MaximumLength(500).WithMessage("La ruta de almacenamiento es obligatoria.");
        RuleFor(x => x.UploadedBy).NotEmpty().MaximumLength(100).WithMessage("El usuario de carga es obligatorio.");
    }
}

public class VerifyBeneficiaryAttachmentRequestValidator : AbstractValidator<VerifyBeneficiaryAttachmentRequest>
{
    public VerifyBeneficiaryAttachmentRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a 0.");
        RuleFor(x => x.AttachmentId).GreaterThan(0).WithMessage("El identificador de adjunto debe ser mayor a 0.");
        RuleFor(x => x.VerifiedBy).NotEmpty().MaximumLength(100).WithMessage("El usuario verificador es obligatorio.");
    }
}

public class TripCancellationAuditFilterRequestValidator : AbstractValidator<TripCancellationAuditFilterRequest>
{
    public TripCancellationAuditFilterRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a 0.");
    }
}

public class CancelTripWithAuditRequestValidator : AbstractValidator<CancelTripWithAuditRequest>
{
    public CancelTripWithAuditRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a 0.");
        RuleFor(x => x.TripId).GreaterThan(0).WithMessage("El identificador del viaje debe ser mayor a 0.");
        RuleFor(x => x.TripFolio).NotEmpty().MaximumLength(50).WithMessage("El folio del viaje es obligatorio.");
        RuleFor(x => x.CancellationReasonCode).NotEmpty().MaximumLength(50).WithMessage("El código de motivo de cancelación es obligatorio.");
        RuleFor(x => x.CancellationReasonDescription).NotEmpty().MaximumLength(250).WithMessage("La descripción de la cancelación es obligatoria.");
        RuleFor(x => x.CancelledBy).NotEmpty().MaximumLength(100).WithMessage("El usuario que cancela es obligatorio.");
    }
}

public class EcmDownloadLogFilterRequestValidator : AbstractValidator<EcmDownloadLogFilterRequest>
{
    public EcmDownloadLogFilterRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a 0.");
    }
}

public class RegisterEcmEngineDownloadRecordRequestValidator : AbstractValidator<RegisterEcmEngineDownloadRecordRequest>
{
    public RegisterEcmEngineDownloadRecordRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a 0.");
        RuleFor(x => x.UnitId).GreaterThan(0).WithMessage("El identificador de unidad debe ser mayor a 0.");
        RuleFor(x => x.UnitNumber).NotEmpty().MaximumLength(50).WithMessage("El número económico de la unidad es obligatorio.");
    }
}

public class EldHoursOfServiceFilterRequestValidator : AbstractValidator<EldHoursOfServiceFilterRequest>
{
    public EldHoursOfServiceFilterRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a 0.");
    }
}

public class RegisterEldDutyEventRequestValidator : AbstractValidator<RegisterEldDutyEventRequest>
{
    public RegisterEldDutyEventRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a 0.");
        RuleFor(x => x.OperatorId).GreaterThan(0).WithMessage("El identificador de operador debe ser mayor a 0.");
        RuleFor(x => x.OperatorName).NotEmpty().MaximumLength(200).WithMessage("El nombre del operador es obligatorio.");
        RuleFor(x => x.DutyStatus).NotEmpty().MaximumLength(50).WithMessage("El estado de servicio (DutyStatus) es obligatorio.");
    }
}
