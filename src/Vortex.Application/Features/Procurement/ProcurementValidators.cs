using System;
using FluentValidation;

namespace Vortex.Application.Features.Procurement;

public class CreatePurchaseRequisitionRequestValidator : AbstractValidator<CreatePurchaseRequisitionRequest>
{
    public CreatePurchaseRequisitionRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.RequestedByEmployeeId).GreaterThan(0).WithMessage("El colaborador solicitante es obligatorio.");
        RuleFor(x => x.RequestedByEmployeeName).NotEmpty().MaximumLength(150).WithMessage("El nombre del solicitante es requerido.");
        RuleFor(x => x.Justification).NotEmpty().MaximumLength(500).WithMessage("La justificación de la compra es requerida.");
        RuleFor(x => x.Items).NotEmpty().WithMessage("La requisición debe incluir al menos una partida.");
        RuleForEach(x => x.Items).SetValidator(new CreatePurchaseRequisitionItemRequestValidator());
    }
}

public class CreatePurchaseRequisitionItemRequestValidator : AbstractValidator<CreatePurchaseRequisitionItemRequest>
{
    public CreatePurchaseRequisitionItemRequestValidator()
    {
        RuleFor(x => x.ItemCode).NotEmpty().MaximumLength(50).WithMessage("El código del artículo es obligatorio.");
        RuleFor(x => x.Description).NotEmpty().MaximumLength(200).WithMessage("La descripción es obligatoria.");
        RuleFor(x => x.QuantityRequested).GreaterThan(0).WithMessage("La cantidad solicitada debe ser mayor a cero.");
        RuleFor(x => x.EstimatedUnitPrice).GreaterThanOrEqualTo(0).WithMessage("El precio unitario no puede ser negativo.");
    }
}

public class CreateVendorQuotationRequestValidator : AbstractValidator<CreateVendorQuotationRequest>
{
    public CreateVendorQuotationRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.PurchaseRequisitionId).GreaterThan(0).WithMessage("La requisición asociada es requerida.");
        RuleFor(x => x.VendorId).GreaterThan(0).WithMessage("El proveedor es obligatorio.");
        RuleFor(x => x.VendorName).NotEmpty().MaximumLength(150).WithMessage("El nombre del proveedor es obligatorio.");
        RuleFor(x => x.ExchangeRate).GreaterThan(0).WithMessage("El tipo de cambio debe ser mayor a cero.");
        RuleFor(x => x.Items).NotEmpty().WithMessage("La cotización debe incluir al menos una partida.");
        RuleForEach(x => x.Items).SetValidator(new CreateVendorQuotationItemRequestValidator());
    }
}

public class CreateVendorQuotationItemRequestValidator : AbstractValidator<CreateVendorQuotationItemRequest>
{
    public CreateVendorQuotationItemRequestValidator()
    {
        RuleFor(x => x.ItemCode).NotEmpty().MaximumLength(50).WithMessage("El código del artículo es obligatorio.");
        RuleFor(x => x.Description).NotEmpty().MaximumLength(200).WithMessage("La descripción es obligatoria.");
        RuleFor(x => x.Quantity).GreaterThan(0).WithMessage("La cantidad debe ser mayor a cero.");
        RuleFor(x => x.UnitPrice).GreaterThanOrEqualTo(0).WithMessage("El precio unitario no puede ser negativo.");
    }
}

public class CreateProcurementOrderRequestValidator : AbstractValidator<CreateProcurementOrderRequest>
{
    public CreateProcurementOrderRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.VendorId).GreaterThan(0).WithMessage("El proveedor es obligatorio.");
        RuleFor(x => x.VendorName).NotEmpty().MaximumLength(150).WithMessage("El nombre del proveedor es obligatorio.");
        RuleFor(x => x.ExchangeRate).GreaterThan(0).WithMessage("El tipo de cambio debe ser mayor a cero.");
        RuleFor(x => x.Items).NotEmpty().WithMessage("La orden de compra debe incluir al menos una partida.");
        RuleForEach(x => x.Items).SetValidator(new CreateProcurementOrderItemRequestValidator());
    }
}

public class CreateProcurementOrderItemRequestValidator : AbstractValidator<CreateProcurementOrderItemRequest>
{
    public CreateProcurementOrderItemRequestValidator()
    {
        RuleFor(x => x.ItemCode).NotEmpty().MaximumLength(50).WithMessage("El código del artículo es obligatorio.");
        RuleFor(x => x.Description).NotEmpty().MaximumLength(200).WithMessage("La descripción es obligatoria.");
        RuleFor(x => x.QuantityOrdered).GreaterThan(0).WithMessage("La cantidad ordenada debe ser mayor a cero.");
        RuleFor(x => x.UnitPrice).GreaterThanOrEqualTo(0).WithMessage("El precio unitario no puede ser negativo.");
    }
}

public class ApproveProcurementOrderRequestValidator : AbstractValidator<ApproveProcurementOrderRequest>
{
    public ApproveProcurementOrderRequestValidator()
    {
        RuleFor(x => x.OrderId).GreaterThan(0).WithMessage("El identificador de la orden es obligatorio.");
        RuleFor(x => x.ApprovedByUser).NotEmpty().MaximumLength(80).WithMessage("El usuario autorizador es obligatorio.");
    }
}
