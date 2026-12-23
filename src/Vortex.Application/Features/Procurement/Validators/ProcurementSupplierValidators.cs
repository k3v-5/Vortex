using FluentValidation;
using Vortex.Application.Features.Procurement.DTOs;

namespace Vortex.Application.Features.Procurement.Validators;

public class CreateOrUpdateSupplierPriceListRequestValidator : AbstractValidator<CreateOrUpdateSupplierPriceListRequest>
{
    public CreateOrUpdateSupplierPriceListRequestValidator()
    {
        RuleFor(x => x.ListCode)
            .NotEmpty().WithMessage("El código de lista de precios es obligatorio.")
            .MaximumLength(50).WithMessage("El código no puede exceder 50 caracteres.");

        RuleFor(x => x.SupplierId)
            .GreaterThan(0).WithMessage("Debe seleccionar un proveedor válido.");

        RuleFor(x => x.SupplierName)
            .NotEmpty().WithMessage("La razón social del proveedor es obligatoria.")
            .MaximumLength(200);

        RuleFor(x => x.StartDate)
            .NotEmpty().WithMessage("La fecha de inicio de vigencia es obligatoria.");

        RuleFor(x => x.EndDate)
            .GreaterThan(x => x.StartDate).WithMessage("La fecha de fin debe ser posterior a la fecha de inicio.");

        RuleFor(x => x.DefaultDiscountPercent)
            .InclusiveBetween(0, 70).WithMessage("El porcentaje de descuento debe situarse entre 0% y 70%.");
    }
}

public class CreateOrUpdatePriceListItemRequestValidator : AbstractValidator<CreateOrUpdatePriceListItemRequest>
{
    public CreateOrUpdatePriceListItemRequestValidator()
    {
        RuleFor(x => x.PriceListId)
            .GreaterThan(0).WithMessage("Debe especificar la lista de precios destino.");

        RuleFor(x => x.SupplyItemCode)
            .NotEmpty().WithMessage("El código de insumo o refacción es obligatorio.")
            .MaximumLength(50);

        RuleFor(x => x.SupplyItemName)
            .NotEmpty().WithMessage("El nombre del insumo es obligatorio.")
            .MaximumLength(200);

        RuleFor(x => x.BaseListPrice)
            .GreaterThan(0).WithMessage("El precio base de lista debe ser mayor a cero.");

        RuleFor(x => x.DiscountPercent)
            .InclusiveBetween(0, 70).WithMessage("El descuento debe situarse entre 0% y 70%.");
    }
}

public class CreateOrUpdateSupplyItemRequestValidator : AbstractValidator<CreateOrUpdateSupplyItemRequest>
{
    public CreateOrUpdateSupplyItemRequestValidator()
    {
        RuleFor(x => x.ItemCode)
            .NotEmpty().WithMessage("El código de insumo es obligatorio.")
            .MaximumLength(50);

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("La descripción del insumo es obligatoria.")
            .MaximumLength(200);

        RuleFor(x => x.Category)
            .NotEmpty().WithMessage("La categoría de refacción o consumible es obligatoria.")
            .MaximumLength(50);

        RuleFor(x => x.UnitOfMeasure)
            .NotEmpty().WithMessage("La unidad de medida es requerida.")
            .MaximumLength(20);

        RuleFor(x => x.AverageCost)
            .GreaterThanOrEqualTo(0).WithMessage("El costo promedio no puede ser negativo.");
    }
}

public class CreateSupplyRequisitionRequestValidator : AbstractValidator<CreateSupplyRequisitionRequest>
{
    public CreateSupplyRequisitionRequestValidator()
    {
        RuleFor(x => x.RequisitionFolio)
            .NotEmpty().WithMessage("El folio de requisición es obligatorio.")
            .MaximumLength(50);

        RuleFor(x => x.RequestedByWorkerName)
            .NotEmpty().WithMessage("El nombre del trabajador solicitante es obligatorio.")
            .MaximumLength(200);

        RuleFor(x => x.Department)
            .NotEmpty().WithMessage("El área o departamento solicitante es obligatorio.");

        RuleFor(x => x.Priority)
            .NotEmpty().WithMessage("La prioridad de requisición es obligatoria.");

        RuleFor(x => x.RequiredDate)
            .NotEmpty().WithMessage("La fecha requerida para entrega de insumos es obligatoria.");
    }
}

public class AuthorizeRequisitionRequestValidator : AbstractValidator<AuthorizeRequisitionRequest>
{
    public AuthorizeRequisitionRequestValidator()
    {
        RuleFor(x => x.RequisitionId)
            .GreaterThan(0).WithMessage("El ID de requisición es obligatorio.");

        RuleFor(x => x.AuthorizedBy)
            .NotEmpty().WithMessage("Debe identificarse el usuario o supervisor que emite el dictamen.")
            .MaximumLength(100);
    }
}

public class CreateDirectWarehouseReceiptRequestValidator : AbstractValidator<CreateDirectWarehouseReceiptRequest>
{
    public CreateDirectWarehouseReceiptRequestValidator()
    {
        RuleFor(x => x.ReceiptFolio)
            .NotEmpty().WithMessage("El folio de entrada de almacén es obligatorio.")
            .MaximumLength(50);

        RuleFor(x => x.SupplierId)
            .GreaterThan(0).WithMessage("Debe asociarse a un proveedor registrado.");

        RuleFor(x => x.SupplierName)
            .NotEmpty().WithMessage("La razón social del proveedor es obligatoria.")
            .MaximumLength(200);

        RuleFor(x => x.WarehouseName)
            .NotEmpty().WithMessage("El almacén receptor es obligatorio.");

        RuleFor(x => x.ReferenceDocumentNumber)
            .NotEmpty().WithMessage("El número de ticket, remisión o factura de compra es obligatorio.")
            .MaximumLength(100);

        RuleFor(x => x.TotalAmount)
            .GreaterThan(0).WithMessage("El importe total de la entrada debe ser mayor a cero.");

        RuleFor(x => x.ReasonForDirectEntry)
            .NotEmpty().WithMessage("El motivo de recepción directa es obligatorio.")
            .MaximumLength(200);

        RuleFor(x => x.ReceivedByWorkerName)
            .NotEmpty().WithMessage("El nombre del colaborador que recibe en almacén es obligatorio.");
    }
}

public class MatchSupplierInvoiceRequestValidator : AbstractValidator<MatchSupplierInvoiceRequest>
{
    public MatchSupplierInvoiceRequestValidator()
    {
        RuleFor(x => x.FiscalUuid)
            .NotEmpty().WithMessage("El UUID fiscal (folio SAT) es obligatorio.")
            .Length(36).WithMessage("El UUID fiscal debe tener exactamente 36 caracteres.");

        RuleFor(x => x.SupplierRfc)
            .NotEmpty().WithMessage("El RFC emisor del proveedor es obligatorio.")
            .MaximumLength(20);

        RuleFor(x => x.SupplierName)
            .NotEmpty().WithMessage("La razón social del proveedor es requerida.")
            .MaximumLength(200);

        RuleFor(x => x.Total)
            .GreaterThan(0).WithMessage("El total facturado debe ser superior a cero.");
    }
}

public class BulkImportSupplierPriceListRequestValidator : AbstractValidator<BulkImportSupplierPriceListRequest>
{
    public BulkImportSupplierPriceListRequestValidator()
    {
        RuleFor(x => x.SupplierId)
            .GreaterThan(0).WithMessage("Debe seleccionar un proveedor válido.");

        RuleFor(x => x.Items)
            .Must(i => i != null && i.Count > 0)
            .WithMessage("Ocurrio un error al cargar archivo, intente nuevamente por favor!");

        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.SupplyItemCode).Must(c => !string.IsNullOrWhiteSpace(c)).WithMessage("El código de insumo o refacción es obligatorio.");
            item.RuleFor(i => i.SupplyItemName).Must(n => !string.IsNullOrWhiteSpace(n)).WithMessage("El nombre del insumo es obligatorio.");
            item.RuleFor(i => i.BaseListPrice).GreaterThan(0).WithMessage("El precio base de lista debe ser mayor a cero.");
            item.RuleFor(i => i.DiscountPercent).InclusiveBetween(0, 70).WithMessage("El descuento debe situarse entre 0% y 70%.");
        });
    }
}
