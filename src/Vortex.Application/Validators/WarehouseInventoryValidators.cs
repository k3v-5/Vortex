using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class CreateWarehouseStoreValidator : AbstractValidator<CreateWarehouseStoreDto>
{
    public CreateWarehouseStoreValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.Code).NotEmpty().MaximumLength(20).WithMessage("El código de almacén es obligatorio (máx 20 caracteres).");
        RuleFor(x => x.Name).NotEmpty().MaximumLength(150).WithMessage("El nombre del almacén es obligatorio (máx 150 caracteres).");
        RuleFor(x => x.StorageCapacityM3).GreaterThanOrEqualTo(0).WithMessage("La capacidad de almacenamiento no puede ser negativa.");
    }
}

public class CreateWarehouseStockItemValidator : AbstractValidator<CreateWarehouseStockItemDto>
{
    public CreateWarehouseStockItemValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.WarehouseStoreId).GreaterThan(0).WithMessage("El almacén es obligatorio.");
        RuleFor(x => x.ProductCode).NotEmpty().MaximumLength(50).WithMessage("El código del producto es obligatorio.");
        RuleFor(x => x.Description).NotEmpty().MaximumLength(200).WithMessage("La descripción del producto es obligatoria.");
        RuleFor(x => x.InitialStock).GreaterThanOrEqualTo(0).WithMessage("El stock inicial no puede ser negativo.");
        RuleFor(x => x.MinimumStock).GreaterThanOrEqualTo(0).WithMessage("El stock mínimo no puede ser negativo.");
        RuleFor(x => x.MaximumStock).GreaterThanOrEqualTo(x => x.MinimumStock).WithMessage("El stock máximo debe ser mayor o igual al stock mínimo.");
        RuleFor(x => x.UnitCost).GreaterThanOrEqualTo(0).WithMessage("El costo unitario no puede ser negativo.");
    }
}

public class CreateWarehouseInboundReceiptValidator : AbstractValidator<CreateWarehouseInboundReceiptDto>
{
    public CreateWarehouseInboundReceiptValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.WarehouseStoreId).GreaterThan(0).WithMessage("El almacén receptor es obligatorio.");
        RuleFor(x => x.ReceiptFolio).NotEmpty().WithMessage("El folio de recepción es obligatorio.");
        RuleFor(x => x.SupplierRfc).NotEmpty().WithMessage("El RFC del proveedor es obligatorio.");
        RuleFor(x => x.ReceivedByEmployeeName).NotEmpty().WithMessage("El nombre del empleado receptor es obligatorio.");
        RuleFor(x => x.ExchangeRate).GreaterThan(0).WithMessage("El tipo de cambio debe ser mayor a cero.");
        RuleFor(x => x.Items).NotEmpty().WithMessage("Debe incluir al menos una partida recibida.");
        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.ProductCode).NotEmpty().WithMessage("El código del producto es obligatorio.");
            item.RuleFor(i => i.QuantityReceived).GreaterThan(0).WithMessage("La cantidad recibida debe ser mayor a cero.");
            item.RuleFor(i => i.UnitCost).GreaterThanOrEqualTo(0).WithMessage("El costo unitario no puede ser negativo.");
        });
    }
}

public class CreateWarehouseOutboundDispatchValidator : AbstractValidator<CreateWarehouseOutboundDispatchDto>
{
    public CreateWarehouseOutboundDispatchValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.WarehouseStoreId).GreaterThan(0).WithMessage("El almacén de origen es obligatorio.");
        RuleFor(x => x.DispatchFolio).NotEmpty().WithMessage("El folio de salida es obligatorio.");
        RuleFor(x => x.RequestedByEmployeeName).NotEmpty().WithMessage("El empleado solicitante es obligatorio.");
        RuleFor(x => x.DispatchedByEmployeeName).NotEmpty().WithMessage("El empleado que despacha es obligatorio.");
        RuleFor(x => x.Items).NotEmpty().WithMessage("Debe incluir al menos una partida a despachar.");
        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.ProductCode).NotEmpty().WithMessage("El código del producto es obligatorio.");
            item.RuleFor(i => i.QuantityDispatched).GreaterThan(0).WithMessage("La cantidad a despachar debe ser mayor a cero.");
        });
    }
}

public class CreatePhysicalInventoryAuditValidator : AbstractValidator<CreatePhysicalInventoryAuditDto>
{
    public CreatePhysicalInventoryAuditValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.WarehouseStoreId).GreaterThan(0).WithMessage("El almacén a auditar es obligatorio.");
        RuleFor(x => x.AuditFolio).NotEmpty().WithMessage("El folio de auditoría es obligatorio.");
        RuleFor(x => x.AuditorEmployeeName).NotEmpty().WithMessage("El nombre del auditor responsable es obligatorio.");
    }
}

public class ReconcilePhysicalAuditValidator : AbstractValidator<ReconcilePhysicalAuditDto>
{
    public ReconcilePhysicalAuditValidator()
    {
        RuleFor(x => x.PhysicalInventoryAuditId).GreaterThan(0).WithMessage("El ID de la auditoría física es obligatorio.");
        RuleFor(x => x.AuthorizedByUser).NotEmpty().WithMessage("El usuario que concilia/autoriza es obligatorio.");
        RuleFor(x => x.CountedItems).NotEmpty().WithMessage("Debe registrar al menos un conteo físico para conciliar.");
        RuleForEach(x => x.CountedItems).ChildRules(item =>
        {
            item.RuleFor(i => i.ProductCode).NotEmpty().WithMessage("El código del producto es obligatorio.");
            item.RuleFor(i => i.CountedPhysicalStock).GreaterThanOrEqualTo(0).WithMessage("El conteo físico no puede ser negativo.");
        });
    }
}
