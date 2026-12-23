using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class CreateVendorContraReceiptDtoValidator : AbstractValidator<CreateVendorContraReceiptDto>
{
    public CreateVendorContraReceiptDtoValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El ID de la empresa debe ser mayor a cero.");
        RuleFor(x => x.ContraReceiptFolio).NotEmpty().MaximumLength(50).WithMessage("El folio de contra-recibo es obligatorio (máx. 50 caracteres).");
        RuleFor(x => x.VendorRfc).NotEmpty().Length(12, 13).WithMessage("El RFC del proveedor debe tener 12 o 13 caracteres alfanuméricos.");
        RuleFor(x => x.VendorBusinessName).NotEmpty().MaximumLength(250).WithMessage("La razón social del proveedor es obligatoria.");
        RuleFor(x => x.ScheduledPaymentDateUtc).GreaterThan(DateTime.MinValue).WithMessage("La fecha programada de pago debe ser válida.");
        RuleFor(x => x.Currency).NotEmpty().Length(3).WithMessage("La divisa debe ser de 3 caracteres (ej. MXN, USD).");
        RuleFor(x => x.Invoices).NotEmpty().WithMessage("Debe incluir al menos una factura en el contra-recibo.");
        RuleForEach(x => x.Invoices).SetValidator(new AddInvoiceItemToContraReceiptDtoValidator());
    }
}

public class AddInvoiceItemToContraReceiptDtoValidator : AbstractValidator<AddInvoiceItemToContraReceiptDto>
{
    public AddInvoiceItemToContraReceiptDtoValidator()
    {
        RuleFor(x => x.InvoiceFolio).NotEmpty().MaximumLength(50).WithMessage("El folio de factura es obligatorio.");
        RuleFor(x => x.SatUuid).NotEmpty().Length(36).WithMessage("El UUID fiscal SAT debe contener 36 caracteres.");
        RuleFor(x => x.Subtotal).GreaterThan(0).WithMessage("El subtotal debe ser mayor a cero.");
        RuleFor(x => x.InvoiceDateUtc).GreaterThan(DateTime.MinValue).WithMessage("La fecha de factura debe ser válida.");
    }
}

public class RegisterVendorTaxInvoiceDtoValidator : AbstractValidator<RegisterVendorTaxInvoiceDto>
{
    public RegisterVendorTaxInvoiceDtoValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El ID de la empresa debe ser válido.");
        RuleFor(x => x.SatUuid).NotEmpty().Length(36).WithMessage("El UUID SAT debe tener 36 caracteres.");
        RuleFor(x => x.IssuerRfc).NotEmpty().Length(12, 13).WithMessage("El RFC del emisor debe tener 12 o 13 caracteres.");
        RuleFor(x => x.IssuerBusinessName).NotEmpty().MaximumLength(250).WithMessage("La razón social del emisor es obligatoria.");
        RuleFor(x => x.Subtotal).GreaterThan(0).WithMessage("El subtotal debe ser positivo.");
        RuleFor(x => x.Total).GreaterThan(0).WithMessage("El total de factura debe ser positivo.");
    }
}

public class CreateDisbursementPaymentBeneficiaryDtoValidator : AbstractValidator<CreateDisbursementPaymentBeneficiaryDto>
{
    public CreateDisbursementPaymentBeneficiaryDtoValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El ID de empresa es obligatorio.");
        RuleFor(x => x.BeneficiaryCode).NotEmpty().MaximumLength(50).WithMessage("El código del beneficiario es obligatorio.");
        RuleFor(x => x.Rfc).NotEmpty().Length(12, 13).WithMessage("El RFC del beneficiario debe tener 12 o 13 caracteres.");
        RuleFor(x => x.BusinessName).NotEmpty().MaximumLength(250).WithMessage("La razón social o nombre es obligatorio.");
        RuleFor(x => x.BankClabe).NotEmpty().Length(18).Matches(@"^\d{18}$").WithMessage("La CLABE interbancaria debe componerse exactamente de 18 dígitos numéricos.");
        RuleFor(x => x.CreditDaysDefault).GreaterThanOrEqualTo(0).WithMessage("Los días de crédito deben ser mayores o iguales a cero.");
    }
}

public class GenerateDiotBatchFileDtoValidator : AbstractValidator<GenerateDiotBatchFileDto>
{
    public GenerateDiotBatchFileDtoValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El ID de empresa es obligatorio.");
        RuleFor(x => x.FiscalYear).InclusiveBetween(2020, 2030).WithMessage("El año fiscal debe estar entre 2020 y 2030.");
        RuleFor(x => x.FiscalMonth).InclusiveBetween(1, 12).WithMessage("El mes fiscal debe estar entre 1 y 12.");
        RuleFor(x => x.GeneratedByUser).NotEmpty().WithMessage("El usuario generador es obligatorio.");
    }
}
