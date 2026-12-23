using FluentValidation;
using Vortex.Application.Features.Procurement.Dtos;

namespace Vortex.Application.Features.Procurement.Validators;

public class CreatePurchaseOrderAuthorizationRequestValidator : AbstractValidator<CreatePurchaseOrderAuthorizationRequest>
{
    public CreatePurchaseOrderAuthorizationRequestValidator()
    {
        RuleFor(x => x.PurchaseOrderId).GreaterThan(0).WithMessage("El ID de la orden de compra debe ser mayor a 0.");
        RuleFor(x => x.PurchaseOrderFolio).NotEmpty().WithMessage("El folio de la orden de compra es obligatorio.");
        RuleFor(x => x.SupplierId).GreaterThan(0).WithMessage("El ID del proveedor debe ser mayor a 0.");
        RuleFor(x => x.SupplierName).NotEmpty().WithMessage("La razón social del proveedor es obligatoria.");
        RuleFor(x => x.TotalAmountMxn).GreaterThan(0).WithMessage("El monto total de la orden de compra debe ser mayor a cero.");
    }
}

public class DecidePurchaseOrderAuthorizationRequestValidator : AbstractValidator<DecidePurchaseOrderAuthorizationRequest>
{
    public DecidePurchaseOrderAuthorizationRequestValidator()
    {
        RuleFor(x => x.AuthorizationId).GreaterThan(0).WithMessage("El ID de la autorización debe ser mayor a 0.");
        RuleFor(x => x.AuthorizedBy).NotEmpty().WithMessage("El usuario autorizador o dictaminador es obligatorio.");
        When(x => !x.IsApproved, () =>
        {
            RuleFor(x => x.RejectionReason).NotEmpty().WithMessage("El motivo de rechazo es obligatorio cuando no se aprueba.");
        });
    }
}

public class CreatePurchaseOrderLineItemRequestValidator : AbstractValidator<CreatePurchaseOrderLineItemRequest>
{
    public CreatePurchaseOrderLineItemRequestValidator()
    {
        RuleFor(x => x.PurchaseOrderId).GreaterThan(0).WithMessage("El ID de orden de compra debe ser mayor a 0.");
        RuleFor(x => x.ProductCode).NotEmpty().WithMessage("El código del producto o refacción es obligatorio.");
        RuleFor(x => x.Description).NotEmpty().WithMessage("La descripción de la partida es obligatoria.");
        RuleFor(x => x.Quantity).GreaterThan(0).WithMessage("La cantidad debe ser mayor a 0.");
        RuleFor(x => x.UnitPriceMxn).GreaterThan(0).WithMessage("El precio unitario debe ser mayor a 0.");
    }
}

public class LinkInvoicePurchaseOrderRequestValidator : AbstractValidator<LinkInvoicePurchaseOrderRequest>
{
    public LinkInvoicePurchaseOrderRequestValidator()
    {
        RuleFor(x => x.SupplierInvoiceId).GreaterThan(0).WithMessage("El ID de la factura de compra debe ser mayor a 0.");
        RuleFor(x => x.SupplierInvoiceFolio).NotEmpty().WithMessage("El folio de la factura de compra es obligatorio.");
        RuleFor(x => x.PurchaseOrderId).GreaterThan(0).WithMessage("El ID de la orden de compra debe ser mayor a 0.");
        RuleFor(x => x.LinkedAmountMxn).GreaterThan(0).WithMessage("El importe vinculado debe ser mayor a 0.");
        RuleFor(x => x.InvoiceTotalMxn).GreaterThan(0).WithMessage("El total de la factura debe ser mayor a 0.");
    }
}

public class CreatePaymentSchedulingBatchRequestValidator : AbstractValidator<CreatePaymentSchedulingBatchRequest>
{
    public CreatePaymentSchedulingBatchRequestValidator()
    {
        RuleFor(x => x.BatchFolio).NotEmpty().WithMessage("El folio del lote de programación es obligatorio.");
        RuleFor(x => x.BankAccountId).GreaterThan(0).WithMessage("La cuenta bancaria ordenante es obligatoria.");
        RuleFor(x => x.CurrencyCode).NotEmpty().WithMessage("El código de moneda es obligatorio.");
    }
}

public class AddPaymentSchedulingItemRequestValidator : AbstractValidator<AddPaymentSchedulingItemRequest>
{
    public AddPaymentSchedulingItemRequestValidator()
    {
        RuleFor(x => x.BatchId).GreaterThan(0).WithMessage("El ID del lote de programación debe ser mayor a 0.");
        RuleFor(x => x.SupplierInvoiceId).GreaterThan(0).WithMessage("El ID de la factura de proveedor es obligatorio.");
        RuleFor(x => x.SupplierId).GreaterThan(0).WithMessage("El ID del proveedor es obligatorio.");
        RuleFor(x => x.ScheduledAmountMxn).GreaterThan(0).WithMessage("El importe programado a pagar debe ser mayor a cero.");
    }
}

public class ExecuteMassivePaymentDisbursementRequestValidator : AbstractValidator<ExecuteMassivePaymentDisbursementRequest>
{
    public ExecuteMassivePaymentDisbursementRequestValidator()
    {
        RuleFor(x => x.BatchId).GreaterThan(0).WithMessage("El ID del lote de pago debe ser mayor a 0.");
        RuleFor(x => x.DisbursementFolio).NotEmpty().WithMessage("El folio de dispersión es obligatorio.");
        RuleFor(x => x.BankingReference).NotEmpty().WithMessage("La referencia bancaria o folio de transferencia es obligatorio.");
        RuleFor(x => x.TotalDisbursedMxn).GreaterThan(0).WithMessage("El monto total dispersado debe ser mayor a 0.");
        RuleFor(x => x.ExecutedBy).NotEmpty().WithMessage("El usuario ejecutor de tesorería es obligatorio.");
    }
}

public class CreateWarehousePurchaseRequisitionRequestValidator : AbstractValidator<CreateWarehousePurchaseRequisitionRequest>
{
    public CreateWarehousePurchaseRequisitionRequestValidator()
    {
        RuleFor(x => x.RequisitionFolio).NotEmpty().WithMessage("El folio de la requisición es obligatorio.");
        RuleFor(x => x.RequestedBy).NotEmpty().WithMessage("El solicitante de la requisición es obligatorio.");
        RuleFor(x => x.EstimatedCostMxn).GreaterThan(0).WithMessage("El costo estimado debe ser mayor a cero.");
    }
}

public class CreateGoodsReceiptConfirmationRequestValidator : AbstractValidator<CreateGoodsReceiptConfirmationRequest>
{
    public CreateGoodsReceiptConfirmationRequestValidator()
    {
        RuleFor(x => x.ReceiptFolio).NotEmpty().WithMessage("El folio de recepción física es obligatorio.");
        RuleFor(x => x.PurchaseOrderId).GreaterThan(0).WithMessage("El ID de la orden de compra debe ser mayor a 0.");
        RuleFor(x => x.WarehouseId).GreaterThan(0).WithMessage("El almacén de recepción es obligatorio.");
        RuleFor(x => x.ReceiverName).NotEmpty().WithMessage("El almacenista receptor es obligatorio.");
    }
}
