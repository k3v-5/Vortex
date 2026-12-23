using FluentValidation;
using Vortex.Application.Features.AdvancedInventory.Dtos;

namespace Vortex.Application.Features.AdvancedInventory.Validators;

public class CreateAdvancedPhysicalAuditValidator : AbstractValidator<CreatePhysicalInventoryAuditRequest>
{
    public CreateAdvancedPhysicalAuditValidator()
    {
        RuleFor(x => x.WarehouseId).GreaterThan(0).WithMessage("El identificador de almacén debe ser válido.");
        RuleFor(x => x.WarehouseName).NotEmpty().MaximumLength(150).WithMessage("El nombre de almacén es requerido.");
        RuleFor(x => x.AuditType).Must(t => t is "TOTAL_WALL_TO_WALL" or "CYCLIC_ABC" or "SPOT_CHECK")
            .WithMessage("El tipo de auditoría debe ser TOTAL_WALL_TO_WALL, CYCLIC_ABC o SPOT_CHECK.");
    }
}

public class ReconcileAuditValidator : AbstractValidator<ReconcileAuditRequest>
{
    public ReconcileAuditValidator()
    {
        RuleFor(x => x.AuditId).GreaterThan(0).WithMessage("El ID de la sesión de inventario debe ser válido.");
    }
}

public class ApplyAuditAdjustmentValidator : AbstractValidator<ApplyAuditAdjustmentRequest>
{
    public ApplyAuditAdjustmentValidator()
    {
        RuleFor(x => x.AuditId).GreaterThan(0).WithMessage("El ID de la sesión de inventario debe ser válido.");
        RuleFor(x => x.ApprovedByUserName).NotEmpty().MaximumLength(100).WithMessage("El nombre del autorizador es requerido.");
    }
}

public class RecordPhysicalCountItemValidator : AbstractValidator<RecordPhysicalCountItemRequest>
{
    public RecordPhysicalCountItemValidator()
    {
        RuleFor(x => x.AuditId).GreaterThan(0).WithMessage("El ID de auditoría debe ser válido.");
        RuleFor(x => x.ProductId).GreaterThan(0).WithMessage("El ID del producto debe ser mayor a 0.");
        RuleFor(x => x.ProductCode).NotEmpty().MaximumLength(50).WithMessage("El código del producto es requerido.");
        RuleFor(x => x.ProductName).NotEmpty().MaximumLength(200).WithMessage("El nombre del producto es requerido.");
        RuleFor(x => x.TheoreticalQuantity).GreaterThanOrEqualTo(0).WithMessage("La existencia teórica no puede ser negativa.");
        RuleFor(x => x.PhysicalCountQuantity).GreaterThanOrEqualTo(0).WithMessage("El conteo físico no puede ser negativo.");
        RuleFor(x => x.UnitCost).GreaterThanOrEqualTo(0).WithMessage("El costo unitario no puede ser negativo.");
        RuleFor(x => x.UnitOfMeasure).NotEmpty().MaximumLength(20).WithMessage("La unidad de medida es requerida.");
    }
}

public class CreateStockTransferValidator : AbstractValidator<CreateStockTransferRequest>
{
    public CreateStockTransferValidator()
    {
        RuleFor(x => x.OriginWarehouseId).GreaterThan(0).WithMessage("El almacén origen es requerido.");
        RuleFor(x => x.DestinationWarehouseId).GreaterThan(0).WithMessage("El almacén destino es requerido.");
        RuleFor(x => x).Must(x => x.OriginWarehouseId != x.DestinationWarehouseId)
            .WithMessage("El almacén origen y destino no pueden ser el mismo.");
        RuleFor(x => x.CarrierName).NotEmpty().MaximumLength(150).WithMessage("El transportista o chofer de traslado es requerido.");
        RuleFor(x => x.SentByUserName).NotEmpty().MaximumLength(100).WithMessage("El usuario emisor es requerido.");
        RuleFor(x => x.Items).NotEmpty().WithMessage("El traspaso debe contener al menos un producto.");
        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.ProductId).GreaterThan(0).WithMessage("El producto es requerido.");
            item.RuleFor(i => i.QuantityShipped).GreaterThan(0).WithMessage("La cantidad enviada debe ser mayor a 0.");
            item.RuleFor(i => i.UnitCost).GreaterThanOrEqualTo(0).WithMessage("El costo unitario no puede ser negativo.");
        });
    }
}

public class ReceiveStockTransferValidator : AbstractValidator<ReceiveStockTransferRequest>
{
    public ReceiveStockTransferValidator()
    {
        RuleFor(x => x.TransferId).GreaterThan(0).WithMessage("El ID del traspaso debe ser válido.");
        RuleFor(x => x.ReceivedByUserName).NotEmpty().MaximumLength(100).WithMessage("El usuario receptor es requerido.");
        RuleFor(x => x.ReceivedItems).NotEmpty().WithMessage("Debe detallar los artículos recibidos.");
        RuleForEach(x => x.ReceivedItems).ChildRules(item =>
        {
            item.RuleFor(i => i.ProductId).GreaterThan(0).WithMessage("El producto recibido es requerido.");
            item.RuleFor(i => i.QuantityReceived).GreaterThanOrEqualTo(0).WithMessage("La cantidad recibida no puede ser negativa.");
        });
    }
}

public class DispatchUreaValidator : AbstractValidator<DispatchUreaRequest>
{
    public DispatchUreaValidator()
    {
        RuleFor(x => x.OriginWarehouseId).GreaterThan(0).WithMessage("El almacén/tanque emisor es requerido.");
        RuleFor(x => x.LitersDispatched).GreaterThan(0).WithMessage("Los litros despachados deben ser mayores a 0.");
        RuleFor(x => x.LiquidDensityGramsCm3).InclusiveBetween(1.00m, 1.25m)
            .WithMessage("La densidad de urea debe situarse en el rango físico operativo (1.00 - 1.25 g/cm³).");
        RuleFor(x => x.ManufacturerBatchNumber).NotEmpty().MaximumLength(50).WithMessage("El número de lote del fabricante es requerido.");
        RuleFor(x => x.UnitPricePerLiter).GreaterThan(0).WithMessage("El costo/precio por litro debe ser positivo.");
        RuleFor(x => x.OperatorOrReceiverName).NotEmpty().MaximumLength(100).WithMessage("El operador o receptor es requerido.");
    }
}

public class RunInventoryValuationValidator : AbstractValidator<RunInventoryValuationRequest>
{
    public RunInventoryValuationValidator()
    {
        RuleFor(x => x.WarehouseId).GreaterThan(0).WithMessage("El almacén es requerido.");
        RuleFor(x => x.PerformedByUserName).NotEmpty().MaximumLength(100).WithMessage("El usuario responsable es requerido.");
    }
}

public class CreateProductKitValidator : AbstractValidator<CreateProductKitRequest>
{
    public CreateProductKitValidator()
    {
        RuleFor(x => x.KitCode).NotEmpty().MaximumLength(50).WithMessage("El código del kit es requerido.");
        RuleFor(x => x.KitName).NotEmpty().MaximumLength(150).WithMessage("El nombre del kit es requerido.");
        RuleFor(x => x.MaintenanceCategory).NotEmpty().MaximumLength(50).WithMessage("La categoría de mantenimiento es requerida.");
        RuleFor(x => x.Components).NotEmpty().WithMessage("El kit debe tener al menos un componente.");
        RuleForEach(x => x.Components).ChildRules(c =>
        {
            c.RuleFor(comp => comp.ProductId).GreaterThan(0).WithMessage("El producto del componente es requerido.");
            c.RuleFor(comp => comp.RequiredQuantity).GreaterThan(0).WithMessage("La cantidad requerida debe ser mayor a 0.");
        });
    }
}

public class CreateAdjustmentReceiptValidator : AbstractValidator<CreateAdjustmentReceiptRequest>
{
    public CreateAdjustmentReceiptValidator()
    {
        RuleFor(x => x.WarehouseId).GreaterThan(0).WithMessage("El almacén es requerido.");
        RuleFor(x => x.AdjustmentType).NotEmpty().MaximumLength(50).WithMessage("El tipo de ajuste es requerido.");
        RuleFor(x => x.Reason).NotEmpty().MaximumLength(300).WithMessage("El motivo del ajuste/devolución es requerido.");
        RuleFor(x => x.TotalAmount).GreaterThanOrEqualTo(0).WithMessage("El importe total no puede ser negativo.");
    }
}

public class AttachEvidenceDocumentValidator : AbstractValidator<AttachEvidenceDocumentRequest>
{
    public AttachEvidenceDocumentValidator()
    {
        RuleFor(x => x.EntityType).NotEmpty().WithMessage("El tipo de entidad vinculada es requerido.");
        RuleFor(x => x.EntityId).GreaterThan(0).WithMessage("El ID de entidad es requerido.");
        RuleFor(x => x.FileName).NotEmpty().MaximumLength(200).WithMessage("El nombre de archivo es requerido.");
        RuleFor(x => x.FileSizeBytes).GreaterThan(0).LessThanOrEqualTo(25 * 1024 * 1024)
            .WithMessage("El tamaño del archivo debe ser mayor a 0 y menor o igual a 25 MB.");
        RuleFor(x => x.UploadedByUserName).NotEmpty().MaximumLength(100).WithMessage("El usuario que sube el archivo es requerido.");
        RuleFor(x => x.FileContentBase64).NotEmpty().WithMessage("El contenido base64 del archivo es requerido.");
    }
}

public class StockReorderSimulationValidator : AbstractValidator<StockReorderSimulationRequest>
{
    public StockReorderSimulationValidator()
    {
        RuleFor(x => x.CurrentStock).GreaterThanOrEqualTo(0).WithMessage("El stock actual no puede ser negativo.");
        RuleFor(x => x.MinimumStock).GreaterThanOrEqualTo(0).WithMessage("El stock mínimo no puede ser negativo.");
        RuleFor(x => x.MaximumStock).GreaterThan(x => x.MinimumStock).WithMessage("El stock máximo debe ser mayor al mínimo.");
        RuleFor(x => x.AverageDailyConsumption).GreaterThanOrEqualTo(0).WithMessage("El consumo diario no puede ser negativo.");
        RuleFor(x => x.SupplierLeadTimeDays).GreaterThanOrEqualTo(0).WithMessage("El tiempo de entrega del proveedor no puede ser negativo.");
    }
}

public class CaptureInventoryMarbeteRequestValidator : AbstractValidator<CaptureInventoryMarbeteRequest>
{
    public CaptureInventoryMarbeteRequestValidator()
    {
        RuleFor(x => x)
            .Must(r => r.TagNumber > 0 && !string.IsNullOrWhiteSpace(r.LocationAisleShelf) &&
                       r.PhysicalCountQuantity.HasValue && r.PhysicalCountQuantity.Value >= 0m)
            .WithMessage("Favor de colocar número de marbete, ubicación y cantidad");
    }
}
