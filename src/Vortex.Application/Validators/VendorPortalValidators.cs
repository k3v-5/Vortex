using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class CreateVendorPortalAccountValidator : AbstractValidator<CreateVendorPortalAccountRequest>
{
    public CreateVendorPortalAccountValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
        RuleFor(x => x.VendorId).GreaterThan(0).WithMessage("El identificador del proveedor es obligatorio.");
        RuleFor(x => x.UserName).NotEmpty().MaximumLength(100).WithMessage("El nombre de usuario es obligatorio (máx 100 caracteres).");
        RuleFor(x => x.Password).NotEmpty().MinimumLength(6).WithMessage("La contraseña temporal debe tener al menos 6 caracteres.");
        RuleFor(x => x.ContactEmail).EmailAddress().When(x => !string.IsNullOrEmpty(x.ContactEmail)).WithMessage("Formato de correo electrónico inválido.");
    }
}

public class UploadComplianceDocumentValidator : AbstractValidator<UploadComplianceDocumentRequest>
{
    public UploadComplianceDocumentValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
        RuleFor(x => x.VendorId).GreaterThan(0).WithMessage("El identificador del proveedor es obligatorio.");
        RuleFor(x => x.DocumentType).NotEmpty().MaximumLength(50).WithMessage("El tipo de documento es obligatorio.");
        RuleFor(x => x.FileName).NotEmpty().MaximumLength(200).WithMessage("El nombre del archivo es obligatorio.");
        RuleFor(x => x.FileUrl).NotEmpty().WithMessage("La URL o ruta de almacenamiento del archivo es obligatoria.");
    }
}

public class ScheduleDockAppointmentValidator : AbstractValidator<ScheduleDockAppointmentRequest>
{
    public ScheduleDockAppointmentValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
        RuleFor(x => x.YardLocationId).GreaterThan(0).WithMessage("El patio de destino es obligatorio.");
        RuleFor(x => x.VendorId).GreaterThan(0).WithMessage("El identificador del proveedor es obligatorio.");
        RuleFor(x => x.AppointmentType).NotEmpty().WithMessage("El tipo de cita de muelle es obligatorio.");
        RuleFor(x => x.ScheduledStartUtc).NotEmpty().WithMessage("La fecha y hora de inicio programada es obligatoria.");
        RuleFor(x => x.ScheduledEndUtc).GreaterThan(x => x.ScheduledStartUtc).WithMessage("La hora de término debe ser posterior al inicio.");
        RuleFor(x => x.VehiclePlates).NotEmpty().MaximumLength(30).WithMessage("Las placas del vehículo son obligatorias.");
        RuleFor(x => x.DriverName).NotEmpty().MaximumLength(150).WithMessage("El nombre del operador es obligatorio.");
    }
}

public class SubmitPreInvoiceValidator : AbstractValidator<SubmitPreInvoiceRequest>
{
    public SubmitPreInvoiceValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
        RuleFor(x => x.VendorId).GreaterThan(0).WithMessage("El identificador del proveedor es obligatorio.");
        RuleFor(x => x.Uuid).NotEmpty().Length(36).WithMessage("El UUID (Folio Fiscal SAT) debe tener exactamente 36 caracteres.");
        RuleFor(x => x.FolioFactura).NotEmpty().MaximumLength(30).WithMessage("El folio de la factura es obligatorio.");
        RuleFor(x => x.Total).GreaterThan(0).WithMessage("El importe total de la factura debe ser mayor a cero.");
        RuleFor(x => x.Currency).NotEmpty().MaximumLength(10).WithMessage("La moneda es obligatoria.");
        RuleFor(x => x.XmlContent).NotEmpty().WithMessage("El contenido XML del CFDI es obligatorio para pre-validación.");
        RuleFor(x => x.PdfUrl).NotEmpty().WithMessage("El archivo PDF de la factura es obligatorio.");
    }
}

public class AddSubmissionObservationValidator : AbstractValidator<AddSubmissionObservationRequest>
{
    public AddSubmissionObservationValidator()
    {
        RuleFor(x => x.SubmissionId).GreaterThan(0).WithMessage("El identificador de pre-factura es obligatorio.");
        RuleFor(x => x.Subject).NotEmpty().MaximumLength(200).WithMessage("El asunto del comentario es obligatorio.");
        RuleFor(x => x.Comment).NotEmpty().MaximumLength(1000).WithMessage("El contenido de la observación es obligatorio.");
    }
}
