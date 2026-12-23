using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class CreateTowingEquipmentValidator : AbstractValidator<CreateTowingEquipmentRequest>
{
    public CreateTowingEquipmentValidator()
    {
        RuleFor(x => x.EquipmentCode)
            .NotEmpty().WithMessage("El número económico del equipo es obligatorio.")
            .MaximumLength(50).WithMessage("El número económico no puede superar 50 caracteres.");

        RuleFor(x => x.Brand)
            .NotEmpty().WithMessage("La marca del remolque/equipo es obligatoria.")
            .MaximumLength(100);

        RuleFor(x => x.LicensePlate)
            .NotEmpty().WithMessage("La placa del equipo es obligatoria.")
            .MaximumLength(50);

        RuleFor(x => x.AxleCount)
            .InclusiveBetween(1, 4).WithMessage("El número de ejes debe ser entre 1 y 4.");

        RuleFor(x => x.TireCount)
            .InclusiveBetween(2, 16).WithMessage("El número de neumáticos debe ser entre 2 y 16.");

        RuleFor(x => x.MinimumTireTreadDepthMm)
            .GreaterThan(0).WithMessage("La profundidad de dibujo de llantas debe ser mayor a 0 mm.");

        When(x => x.HasReeferUnit, () =>
        {
            RuleFor(x => x.ReeferModel)
                .NotEmpty().WithMessage("El modelo del termógrafo es obligatorio cuando tiene unidad de refrigeración.");
        });
    }
}

public class UpdateTowingEquipmentValidator : AbstractValidator<UpdateTowingEquipmentRequest>
{
    public UpdateTowingEquipmentValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0).WithMessage("El ID del equipo debe ser mayor a 0.");
        RuleFor(x => x.LicensePlate).NotEmpty().WithMessage("La placa es obligatoria.");
        RuleFor(x => x.CurrentKilometers).GreaterThanOrEqualTo(0).WithMessage("Los kilómetros no pueden ser negativos.");
        RuleFor(x => x.ReeferEngineHours).GreaterThanOrEqualTo(0).WithMessage("Las horas de termógrafo no pueden ser negativas.");
    }
}

public class CreateDollyCouplingValidator : AbstractValidator<CreateDollyCouplingRequest>
{
    public CreateDollyCouplingValidator()
    {
        RuleFor(x => x.DollyId).GreaterThan(0).WithMessage("El ID del Dolly es obligatorio.");
        RuleFor(x => x.LeadTrailerId).GreaterThan(0).WithMessage("El ID del Remolque Delantero (1) es obligatorio.");
        RuleFor(x => x.TrailingTrailerId).GreaterThan(0).WithMessage("El ID del Remolque Trasero (2) es obligatorio.");
        RuleFor(x => x)
            .Must(x => x.LeadTrailerId != x.TrailingTrailerId)
            .WithMessage("El remolque delantero y el remolque trasero no pueden ser el mismo equipo.");
        RuleFor(x => x.YardLocation).NotEmpty().WithMessage("El patio de acoplamiento es obligatorio.");
    }
}

public class CreateEquipmentMaintenanceOrderValidator : AbstractValidator<CreateEquipmentMaintenanceOrderRequest>
{
    public CreateEquipmentMaintenanceOrderValidator()
    {
        RuleFor(x => x.EquipmentId).GreaterThan(0).WithMessage("El ID del equipo es obligatorio.");
        RuleFor(x => x.WorkshopLocation).NotEmpty().WithMessage("La ubicación del taller es obligatoria.");
        RuleFor(x => x.ReportedDefectDescription).NotEmpty().WithMessage("La descripción del motivo o servicio es obligatoria.");
        RuleFor(x => x.EstimatedCostMxn).GreaterThanOrEqualTo(0).WithMessage("El costo estimado no puede ser negativo.");
    }
}

public class UpdateEquipmentMaintenanceOrderStatusValidator : AbstractValidator<UpdateEquipmentMaintenanceOrderStatusRequest>
{
    public UpdateEquipmentMaintenanceOrderStatusValidator()
    {
        RuleFor(x => x.OrderId).GreaterThan(0).WithMessage("El ID de la orden es obligatorio.");
        RuleFor(x => x.WorkPerformedSummary).NotEmpty().WithMessage("El resumen de trabajos ejecutados es obligatorio.");
        RuleFor(x => x.ActualLaborCostMxn).GreaterThanOrEqualTo(0);
        RuleFor(x => x.ActualSparePartsCostMxn).GreaterThanOrEqualTo(0);
        RuleFor(x => x.ActualTiresCostMxn).GreaterThanOrEqualTo(0);
    }
}

public class CreateMaintenanceTaskItemValidator : AbstractValidator<CreateMaintenanceTaskItemRequest>
{
    public CreateMaintenanceTaskItemValidator()
    {
        RuleFor(x => x.MaintenanceOrderId).GreaterThan(0).WithMessage("El ID de la orden de mantenimiento es obligatorio.");
        RuleFor(x => x.TaskCode).NotEmpty().WithMessage("El código de la tarea es obligatorio.");
        RuleFor(x => x.TaskName).NotEmpty().WithMessage("El nombre de la tarea es obligatorio.");
        RuleFor(x => x.StandardLaborMinutes).GreaterThan(0).WithMessage("Los minutos estándar deben ser mayores a 0.");
    }
}

public class RecordReeferTelemetryValidator : AbstractValidator<RecordReeferTelemetryRequest>
{
    public RecordReeferTelemetryValidator()
    {
        RuleFor(x => x.EquipmentId).GreaterThan(0).WithMessage("El ID del equipo refrigerado es obligatorio.");
        RuleFor(x => x.FuelLevelPercent)
            .InclusiveBetween(0m, 100m).WithMessage("El nivel de combustible del termógrafo debe estar entre 0% y 100%.");
    }
}

public class CreateEquipmentInspectionValidator : AbstractValidator<CreateEquipmentInspectionRequest>
{
    public CreateEquipmentInspectionValidator()
    {
        RuleFor(x => x.EquipmentId).GreaterThan(0).WithMessage("El ID del equipo es obligatorio.");
        RuleFor(x => x.InspectorName).NotEmpty().WithMessage("El nombre del inspector es obligatorio.");
        RuleFor(x => x.YardLocation).NotEmpty().WithMessage("El patio de inspección es obligatorio.");
        RuleFor(x => x.MinTreadDepthMeasuredMm).GreaterThan(0).WithMessage("La profundidad de dibujo medida debe ser mayor a 0 mm.");
    }
}
