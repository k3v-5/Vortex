using FluentValidation;
using Vortex.Application.Features.VendorAccountsPayableMatching.Dtos;
using Vortex.Common;
using Vortex.Common.Validation;

namespace Vortex.Application.Features.VendorAccountsPayableMatching.Validators
{
    public class CreateVendorPayableInvoiceValidator : AbstractValidator<CreateVendorPayableInvoiceRequest>
    {
        public CreateVendorPayableInvoiceValidator()
        {
            RuleFor(x => x.VendorRfc)
                .NotEmpty().WithMessage("El RFC del proveedor es obligatorio.")
                .Length(12, 13).WithMessage("El RFC debe tener entre 12 y 13 caracteres.")
                .Must(rfc => TaxValidationHelper.IsValidRfc(rfc)).WithMessage("El formato del RFC no es válido según las reglas del SAT.");

            RuleFor(x => x.VendorName)
                .NotEmpty().WithMessage("La razón social del proveedor es obligatoria.")
                .MaximumLength(250).WithMessage("La razón social no debe exceder 250 caracteres.");

            RuleFor(x => x.InvoiceFolio)
                .NotEmpty().WithMessage("El folio de la factura de proveedor es obligatorio.")
                .MaximumLength(50).WithMessage("El folio no debe exceder 50 caracteres.");

            RuleFor(x => x.TotalAmount)
                .GreaterThan(0).WithMessage("El importe total de la factura debe ser mayor a cero.");

            RuleFor(x => x.ExchangeRate)
                .GreaterThan(0).WithMessage("El tipo de cambio debe ser estrictamente positivo.");

            RuleFor(x => x.Currency)
                .NotEmpty().WithMessage("La moneda es obligatoria.")
                .MaximumLength(10).WithMessage("El código de divisa no debe exceder 10 caracteres.");
        }
    }

    public class ApplyPaymentToInvoiceValidator : AbstractValidator<ApplyPaymentToInvoiceRequest>
    {
        public ApplyPaymentToInvoiceValidator()
        {
            RuleFor(x => x.InvoiceId)
                .GreaterThan(0).WithMessage("El identificador de la factura es obligatorio.");

            RuleFor(x => x.AppliedAmount)
                .GreaterThan(0).WithMessage("El monto a pagar debe ser estrictamente positivo.");

            RuleFor(x => x.PaymentReference)
                .NotEmpty().WithMessage("La referencia bancaria o folio de pago es obligatorio.")
                .MaximumLength(100).WithMessage("La referencia no debe exceder 100 caracteres.");
        }
    }

    public class CreateCustomerNettingValidator : AbstractValidator<CreateCustomerNettingRequest>
    {
        public CreateCustomerNettingValidator()
        {
            RuleFor(x => x.VendorPayableInvoiceId)
                .GreaterThan(0).WithMessage("El ID de la factura CXP a compensar es obligatorio.");

            RuleFor(x => x.CustomerReceivableInvoiceId)
                .GreaterThan(0).WithMessage("El ID de la factura CXC de cliente es obligatorio.");

            RuleFor(x => x.NettingAmount)
                .GreaterThan(0).WithMessage("El importe de neteo debe ser mayor a cero.");

            RuleFor(x => x.CustomerFolio)
                .NotEmpty().WithMessage("El folio de factura de cliente es obligatorio.");

            RuleFor(x => x.CustomerRfc)
                .NotEmpty().WithMessage("El RFC del cliente es obligatorio.")
                .Must(rfc => TaxValidationHelper.IsValidRfc(rfc)).WithMessage("El RFC del cliente debe cumplir con el formato SAT.");
        }
    }

    public class LinkTripToInvoiceValidator : AbstractValidator<LinkTripToInvoiceRequest>
    {
        public LinkTripToInvoiceValidator()
        {
            RuleFor(x => x.InvoiceId)
                .GreaterThan(0).WithMessage("El ID de la factura es obligatorio.");

            RuleFor(x => x.TripId)
                .GreaterThan(0).WithMessage("El ID del viaje u orden de asignación es obligatorio.");

            RuleFor(x => x.AllocatedAmount)
                .GreaterThan(0).WithMessage("El monto asignado al viaje debe ser mayor a cero.");

            RuleFor(x => x.TripFolio)
                .NotEmpty().WithMessage("El folio del viaje es obligatorio.");
        }
    }
}
