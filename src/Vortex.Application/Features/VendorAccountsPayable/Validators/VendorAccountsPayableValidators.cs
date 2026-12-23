using FluentValidation;
using Vortex.Application.Features.VendorAccountsPayable.Dtos;

namespace Vortex.Application.Features.VendorAccountsPayable.Validators;

public class CreateVendorInvoiceValidator : AbstractValidator<CreateVendorInvoiceCommand>
{
    public CreateVendorInvoiceValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
        RuleFor(x => x.Folio).NotEmpty().MaximumLength(50).WithMessage("El folio de la factura de proveedor es mandatorio.");
        RuleFor(x => x.VendorName).NotEmpty().MaximumLength(200).WithMessage("La razón social del proveedor es mandatoria.");
        RuleFor(x => x.VendorRfc).NotEmpty().Length(12, 13).WithMessage("El RFC del proveedor debe tener 12 o 13 posiciones.");
        RuleFor(x => x.FiscalUuid).NotEmpty().Length(36).WithMessage("El UUID fiscal SAT debe contener exactamente 36 caracteres.");
        RuleFor(x => x.Items).NotEmpty().WithMessage("La factura debe contener al menos una partida de insumo o servicio.");
    }
}

public class AuthorizeVendorPaymentValidator : AbstractValidator<AuthorizeVendorPaymentCommand>
{
    public AuthorizeVendorPaymentValidator()
    {
        RuleFor(x => x.VendorInvoiceId).GreaterThan(0).WithMessage("El identificador de la factura es obligatorio.");
        RuleFor(x => x.AmountToAuthorize).GreaterThan(0).WithMessage("El monto a autorizar para pago debe ser mayor a cero.");
        RuleFor(x => x.AuthorizedByUser).NotEmpty().MaximumLength(150).WithMessage("El usuario que autoriza el pago es mandatorio.");
    }
}

public class ApplyNeteoValidator : AbstractValidator<ApplyNeteoCommand>
{
    public ApplyNeteoValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
        RuleFor(x => x.CustomerFreightInvoiceId).GreaterThan(0).WithMessage("La factura flete del cliente es mandatoria.");
        RuleFor(x => x.VendorInvoiceId).GreaterThan(0).WithMessage("La factura del proveedor a netear es mandatoria.");
        RuleFor(x => x.AmountToNeteo).GreaterThan(0).WithMessage("El importe a compensar debe ser mayor a cero.");
        RuleFor(x => x.AppliedByUser).NotEmpty().MaximumLength(150).WithMessage("El usuario que aplica el neteo es mandatorio.");
    }
}

public class CreateVendorAdvanceValidator : AbstractValidator<CreateVendorAdvanceCommand>
{
    public CreateVendorAdvanceValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
        RuleFor(x => x.VendorName).NotEmpty().MaximumLength(200).WithMessage("El nombre del proveedor es obligatorio.");
        RuleFor(x => x.VendorRfc).NotEmpty().Length(12, 13).WithMessage("El RFC del proveedor debe ser válido.");
        RuleFor(x => x.RequestedAmount).GreaterThan(0).WithMessage("El importe solicitado de anticipo debe ser mayor a cero.");
        RuleFor(x => x.BankName).NotEmpty().MaximumLength(100).WithMessage("El banco destino del proveedor es mandatorio.");
        RuleFor(x => x.AccountOrClabe).NotEmpty().MaximumLength(30).WithMessage("La cuenta o CLABE para dispersión es mandatoria.");
    }
}
