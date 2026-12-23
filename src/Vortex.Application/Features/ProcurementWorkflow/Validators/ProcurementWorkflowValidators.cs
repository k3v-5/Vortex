using FluentValidation;
using Vortex.Application.Features.ProcurementWorkflow.Dtos;

namespace Vortex.Application.Features.ProcurementWorkflow.Validators;

public class CreateProcurementWorkflowOrderRequestValidator : AbstractValidator<CreateProcurementWorkflowOrderRequest>
{
    public CreateProcurementWorkflowOrderRequestValidator()
    {
        RuleFor(x => x.VendorId).GreaterThan(0).WithMessage("El proveedor es obligatorio.");
        RuleFor(x => x.VendorName).NotEmpty().WithMessage("El nombre del proveedor es obligatorio.").MaximumLength(200);
        RuleFor(x => x.Currency).NotEmpty().MaximumLength(10);
        RuleFor(x => x.PaymentTerms).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Items).NotEmpty().WithMessage("La orden de compra debe contener al menos una partida.");
        RuleForEach(x => x.Items).SetValidator(new CreateProcurementWorkflowOrderItemRequestValidator());
    }
}

public class CreateProcurementWorkflowOrderItemRequestValidator : AbstractValidator<CreateProcurementWorkflowOrderItemRequest>
{
    public CreateProcurementWorkflowOrderItemRequestValidator()
    {
        RuleFor(x => x.PartNumber).NotEmpty().WithMessage("El número de parte es obligatorio.").MaximumLength(60);
        RuleFor(x => x.Description).NotEmpty().WithMessage("La descripción es obligatoria.").MaximumLength(200);
        RuleFor(x => x.Quantity).GreaterThan(0).WithMessage("La cantidad debe ser mayor a cero.");
        RuleFor(x => x.UnitPrice).GreaterThanOrEqualTo(0).WithMessage("El precio unitario no puede ser negativo.");
        RuleFor(x => x.VatRate).GreaterThanOrEqualTo(0).LessThanOrEqualTo(1).WithMessage("La tasa de IVA debe estar entre 0 y 1.");
    }
}

public class AuthorizePurchaseOrderRequestValidator : AbstractValidator<AuthorizePurchaseOrderRequest>
{
    public AuthorizePurchaseOrderRequestValidator()
    {
        RuleFor(x => x.ApproverUserId).GreaterThan(0).WithMessage("El ID del usuario aprobador es obligatorio.");
        RuleFor(x => x.ApproverUserName).NotEmpty().WithMessage("El nombre del aprobador es obligatorio.");
        RuleFor(x => x.Decision).Must(d => d == "APPROVED" || d == "REJECTED")
            .WithMessage("La decisión debe ser APPROVED o REJECTED.");
    }
}

public class RegisterProcurementInvoiceRequestValidator : AbstractValidator<RegisterProcurementInvoiceRequest>
{
    public RegisterProcurementInvoiceRequestValidator()
    {
        RuleFor(x => x.VendorId).GreaterThan(0).WithMessage("El proveedor es obligatorio.");
        RuleFor(x => x.VendorName).NotEmpty().WithMessage("El nombre del proveedor es obligatorio.");
        RuleFor(x => x.InvoiceFolio).NotEmpty().WithMessage("El folio de la factura es obligatorio.");
        RuleFor(x => x.Subtotal).GreaterThan(0).WithMessage("El subtotal debe ser mayor a cero.");
        RuleFor(x => x.TotalAmount).GreaterThan(0).WithMessage("El total de la factura debe ser mayor a cero.");
    }
}

public class RegisterPurchasePaymentRequestValidator : AbstractValidator<RegisterPurchasePaymentRequest>
{
    public RegisterPurchasePaymentRequestValidator()
    {
        RuleFor(x => x.InvoiceId).GreaterThan(0).WithMessage("El ID de factura es obligatorio.");
        RuleFor(x => x.InvoiceFolio).NotEmpty().WithMessage("El folio de factura es obligatorio.");
        RuleFor(x => x.PaymentAmount).GreaterThan(0).WithMessage("El monto del pago debe ser mayor a cero.");
        RuleFor(x => x.PaymentMethod).NotEmpty().WithMessage("El método de pago es obligatorio.");
    }
}

public class CreateVendorPriceListRequestValidator : AbstractValidator<CreateVendorPriceListRequest>
{
    public CreateVendorPriceListRequestValidator()
    {
        RuleFor(x => x.VendorId).GreaterThan(0).WithMessage("El proveedor es obligatorio.");
        RuleFor(x => x.VendorName).NotEmpty().WithMessage("El nombre del proveedor es obligatorio.");
        RuleFor(x => x.ListCode).NotEmpty().WithMessage("El código de lista de precios es obligatorio.");
        RuleFor(x => x.Items).NotEmpty().WithMessage("La lista debe tener al menos un artículo.");
    }
}

public class RegisterWarrantyProviderRequestValidator : AbstractValidator<RegisterWarrantyProviderRequest>
{
    public RegisterWarrantyProviderRequestValidator()
    {
        RuleFor(x => x.VendorId).GreaterThan(0).WithMessage("El proveedor es obligatorio.");
        RuleFor(x => x.VendorName).NotEmpty().WithMessage("El nombre del proveedor es obligatorio.");
        RuleFor(x => x.WarrantyPolicyFolio).NotEmpty().WithMessage("El folio de póliza de garantía es obligatorio.");
        RuleFor(x => x.MaxCoverageAmount).GreaterThan(0).WithMessage("El monto máximo de cobertura debe ser mayor a cero.");
    }
}
