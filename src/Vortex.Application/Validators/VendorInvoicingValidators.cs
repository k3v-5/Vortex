using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class RegisterVendorInvoiceValidator : AbstractValidator<RegisterVendorInvoiceRequest>
{
    public RegisterVendorInvoiceValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El ID de empresa debe ser mayor a 0.");
        RuleFor(x => x.InvoiceFolio).NotEmpty().MaximumLength(40).WithMessage("El folio de factura del proveedor es obligatorio.");
        RuleFor(x => x.FiscalUuid).NotEmpty().Length(36).WithMessage("El UUID fiscal SAT debe contener exactamente 36 caracteres.");
        RuleFor(x => x.VendorRfc).NotEmpty().MinimumLength(12).MaximumLength(13).WithMessage("El RFC del proveedor debe tener 12 o 13 caracteres.");
        RuleFor(x => x.VendorLegalName).NotEmpty().MaximumLength(200).WithMessage("La razón social del proveedor es obligatoria.");
        RuleFor(x => x.TotalAmount).GreaterThan(0).WithMessage("El importe total de la factura debe ser mayor a 0.");
        RuleFor(x => x.SubtotalAmount).GreaterThanOrEqualTo(0).WithMessage("El subtotal debe ser mayor o igual a 0.");
    }
}

public class ValidateVendorInvoiceSatValidator : AbstractValidator<ValidateVendorInvoiceSatRequest>
{
    public ValidateVendorInvoiceSatValidator()
    {
        RuleFor(x => x.InvoiceId).GreaterThan(0).WithMessage("El ID de la factura es obligatorio.");
    }
}

public class AuthorizeVendorInvoiceValidator : AbstractValidator<AuthorizeVendorInvoiceRequest>
{
    public AuthorizeVendorInvoiceValidator()
    {
        RuleFor(x => x.InvoiceId).GreaterThan(0).WithMessage("El ID de la factura es obligatorio.");
        RuleFor(x => x.AuthorizerUsername).NotEmpty().MaximumLength(100).WithMessage("El usuario autorizador es obligatorio.");
    }
}

public class BatchPostVendorInvoicesValidator : AbstractValidator<BatchPostVendorInvoicesRequest>
{
    public BatchPostVendorInvoicesValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El ID de empresa debe ser mayor a 0.");
        RuleFor(x => x.InvoiceIds).NotEmpty().WithMessage("Debe especificar al menos una factura para contabilización.");
        RuleFor(x => x.PostedByUsername).NotEmpty().MaximumLength(100).WithMessage("El usuario que contabiliza es obligatorio.");
        RuleFor(x => x.AccountingPeriodCode).NotEmpty().MaximumLength(20).WithMessage("El periodo contable es obligatorio.");
    }
}

public class AttachVendorCarrierComplementValidator : AbstractValidator<AttachVendorCarrierComplementRequest>
{
    public AttachVendorCarrierComplementValidator()
    {
        RuleFor(x => x.InvoiceId).GreaterThan(0).WithMessage("El ID de la factura es obligatorio.");
        RuleFor(x => x.VehicleTractorPlate).NotEmpty().MaximumLength(20).WithMessage("La placa del vehículo/tractor es obligatoria.");
        RuleFor(x => x.OriginLocationAddress).NotEmpty().MaximumLength(250).WithMessage("El origen de la ruta es obligatorio.");
        RuleFor(x => x.DestinationLocationAddress).NotEmpty().MaximumLength(250).WithMessage("El destino de la ruta es obligatorio.");
    }
}
