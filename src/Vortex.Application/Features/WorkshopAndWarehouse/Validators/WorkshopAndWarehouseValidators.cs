using FluentValidation;
using Vortex.Application.Features.WorkshopAndWarehouse.DTOs;

namespace Vortex.Application.Features.WorkshopAndWarehouse.Validators;

public class CreateWorkshopWorkOrderValidator : AbstractValidator<CreateWorkshopWorkOrderPayload>
{
    public CreateWorkshopWorkOrderValidator()
    {
        RuleFor(x => x.UnitCode)
            .NotEmpty().WithMessage("La clave de la unidad es obligatoria.")
            .MaximumLength(30).WithMessage("La clave de unidad no puede exceder 30 caracteres.");

        RuleFor(x => x.WorkOrderType)
            .NotEmpty().WithMessage("El tipo de orden de mantenimiento es obligatorio.")
            .Must(t => t == "Preventivo" || t == "Correctivo" || t == "Emergencia")
            .WithMessage("El tipo de orden debe ser Preventivo, Correctivo o Emergencia.");

        RuleFor(x => x.Priority)
            .NotEmpty().WithMessage("La prioridad es obligatoria.")
            .Must(p => p == "Baja" || p == "Media" || p == "Alta" || p == "Urgente")
            .WithMessage("La prioridad debe ser Baja, Media, Alta o Urgente.");

        RuleFor(x => x.OdometerReading)
            .GreaterThanOrEqualTo(0).WithMessage("La lectura de odómetro debe ser mayor o igual a cero.");

        RuleFor(x => x.DiagnosticNotes)
            .NotEmpty().WithMessage("Las notas de diagnóstico y fallas reportadas son obligatorias.")
            .MinimumLength(5).WithMessage("El diagnóstico debe contener al menos 5 caracteres.");
    }
}

public class CreatePartRequisitionValidator : AbstractValidator<CreatePartRequisitionPayload>
{
    public CreatePartRequisitionValidator()
    {
        RuleFor(x => x.WorkOrderId)
            .GreaterThan(0).WithMessage("El identificador de orden de trabajo es obligatorio.");

        RuleFor(x => x.ProductCode)
            .NotEmpty().WithMessage("El código del producto/refacción es obligatorio.")
            .MaximumLength(50).WithMessage("El código no puede exceder 50 caracteres.");

        RuleFor(x => x.PartDescription)
            .NotEmpty().WithMessage("La descripción de la refacción es requerida.");

        RuleFor(x => x.QuantityRequested)
            .GreaterThan(0).WithMessage("La cantidad solicitada debe ser mayor a cero.");

        RuleFor(x => x.UnitCost)
            .GreaterThanOrEqualTo(0).WithMessage("El costo unitario debe ser mayor o igual a cero.");
    }
}

public class CreateMechanicLaborActionValidator : AbstractValidator<CreateMechanicLaborActionPayload>
{
    public CreateMechanicLaborActionValidator()
    {
        RuleFor(x => x.WorkOrderId)
            .GreaterThan(0).WithMessage("El identificador de orden de trabajo es obligatorio.");

        RuleFor(x => x.MechanicName)
            .NotEmpty().WithMessage("El nombre del mecánico es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre no puede exceder 150 caracteres.");

        RuleFor(x => x.ActionDescription)
            .NotEmpty().WithMessage("La descripción de la actividad mecánica realizada es obligatoria.")
            .MinimumLength(5).WithMessage("La descripción debe tener al menos 5 caracteres.");

        RuleFor(x => x.HoursSpent)
            .GreaterThan(0).WithMessage("Las horas invertidas deben ser mayores a cero.");
    }
}

public class CreateWarehouseStorageLocationValidator : AbstractValidator<CreateWarehouseStorageLocationPayload>
{
    public CreateWarehouseStorageLocationValidator()
    {
        RuleFor(x => x.WarehouseCode)
            .NotEmpty().WithMessage("El código de la bodega es obligatorio.")
            .MaximumLength(50).WithMessage("El código de bodega no puede exceder 50 caracteres.");

        RuleFor(x => x.WarehouseName)
            .NotEmpty().WithMessage("El nombre de la bodega es obligatorio.");

        RuleFor(x => x.Aisle)
            .NotEmpty().WithMessage("El pasillo es requerido.");

        RuleFor(x => x.Rack)
            .NotEmpty().WithMessage("El rack o estante es requerido.");
    }
}

public class CreateCatalogPartProductValidator : AbstractValidator<CreateCatalogPartProductPayload>
{
    public CreateCatalogPartProductValidator()
    {
        RuleFor(x => x.PartCode)
            .NotEmpty().WithMessage("La clave de la refacción es obligatoria.")
            .MaximumLength(50).WithMessage("La clave no puede exceder 50 caracteres.");

        RuleFor(x => x.PartName)
            .NotEmpty().WithMessage("El nombre o descripción de la refacción es obligatorio.")
            .MaximumLength(200).WithMessage("El nombre no puede exceder 200 caracteres.");

        RuleFor(x => x.SatProductServiceCode)
            .NotEmpty().WithMessage("El código de producto/servicio SAT es obligatorio.")
            .Length(8).WithMessage("El código ProdServ SAT debe contener exactamente 8 dígitos.");

        RuleFor(x => x.SatUnitCode)
            .NotEmpty().WithMessage("La clave de unidad SAT es obligatoria.");

        RuleFor(x => x.UnitCost)
            .GreaterThanOrEqualTo(0).WithMessage("El costo unitario no puede ser negativo.");

        RuleFor(x => x.MinimumStock)
            .GreaterThanOrEqualTo(0).WithMessage("El stock mínimo no puede ser negativo.");
    }
}

public class CreateMaintenanceKitValidator : AbstractValidator<CreateMaintenanceKitPayload>
{
    public CreateMaintenanceKitValidator()
    {
        RuleFor(x => x.KitCode)
            .NotEmpty().WithMessage("El código del kit es obligatorio.")
            .MaximumLength(50).WithMessage("El código del kit no puede exceder 50 caracteres.");

        RuleFor(x => x.KitName)
            .NotEmpty().WithMessage("El nombre del kit es obligatorio.");

        RuleFor(x => x.MaintenanceServiceType)
            .NotEmpty().WithMessage("El tipo de servicio preventivo es obligatorio.");

        RuleFor(x => x.StandardKitCost)
            .GreaterThanOrEqualTo(0).WithMessage("El costo estándar del kit debe ser mayor o igual a cero.");
    }
}
