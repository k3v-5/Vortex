using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class CreateExternalRepairWorkOrderValidator : AbstractValidator<CreateExternalRepairWorkOrderDto>
{
    public CreateExternalRepairWorkOrderValidator()
    {
        RuleFor(x => x.UnitTractorId).GreaterThan(0).WithMessage("El ID de la unidad tractocamión debe ser mayor a cero.");
        RuleFor(x => x.TractorPlate).NotEmpty().MaximumLength(30).WithMessage("La placa del tractocamión es obligatoria.");
        RuleFor(x => x.VendorId).GreaterThan(0).WithMessage("El proveedor de taller externo es obligatorio.");
        RuleFor(x => x.VendorName).NotEmpty().MaximumLength(120).WithMessage("El nombre o razón social del taller externo es obligatorio.");
        RuleFor(x => x.VendorRfc).NotEmpty().Length(12, 13).WithMessage("El RFC del taller externo debe tener entre 12 y 13 caracteres.");
        RuleFor(x => x.ServiceCategory).NotEmpty().MaximumLength(60).WithMessage("La categoría de servicio mecánico es obligatoria.");
        RuleFor(x => x.FailureDescription).NotEmpty().MinimumLength(10).MaximumLength(500).WithMessage("Debe detallar la falla mecánica con al menos 10 caracteres.");
        RuleFor(x => x.AuthorizedBudgetMxn).GreaterThan(0).WithMessage("El presupuesto inicial autorizado debe ser mayor a cero.");
        RuleFor(x => x.CurrentOdometerKm).GreaterThanOrEqualTo(0).WithMessage("El odómetro actual debe ser positivo.");
    }
}

public class AuthorizeExternalWorkOrderValidator : AbstractValidator<AuthorizeExternalWorkOrderDto>
{
    public AuthorizeExternalWorkOrderValidator()
    {
        RuleFor(x => x.WorkOrderId).GreaterThan(0).WithMessage("El ID de la orden externa es obligatorio.");
        RuleFor(x => x.ApprovedBudgetMxn).GreaterThan(0).WithMessage("El monto aprobado debe ser mayor a cero.");
        RuleFor(x => x.AuthorizedByUsername).NotEmpty().MaximumLength(80).WithMessage("El usuario autorizador es obligatorio.");
    }
}

public class CompleteExternalWorkOrderValidator : AbstractValidator<CompleteExternalWorkOrderDto>
{
    public CompleteExternalWorkOrderValidator()
    {
        RuleFor(x => x.WorkOrderId).GreaterThan(0).WithMessage("El ID de la orden externa es obligatorio.");
        RuleFor(x => x.ActualCostMxn).GreaterThan(0).WithMessage("El costo final real debe ser mayor a cero.");
        RuleFor(x => x.ReceivedByUsername).NotEmpty().MaximumLength(80).WithMessage("El usuario receptor de la unidad es obligatorio.");
        RuleFor(x => x.CompletionSummary).NotEmpty().MinimumLength(5).WithMessage("El resumen de trabajos concluidos es obligatorio.");
    }
}

public class CreateShopBayAppointmentValidator : AbstractValidator<CreateShopBayAppointmentDto>
{
    public CreateShopBayAppointmentValidator()
    {
        RuleFor(x => x.UnitTractorId).GreaterThan(0).WithMessage("El ID de la unidad es obligatorio.");
        RuleFor(x => x.TractorPlate).NotEmpty().MaximumLength(30).WithMessage("La placa de la unidad es requerida.");
        RuleFor(x => x.WorkshopId).GreaterThan(0).WithMessage("El taller receptor es obligatorio.");
        RuleFor(x => x.WorkshopName).NotEmpty().MaximumLength(120).WithMessage("El nombre del taller es obligatorio.");
        RuleFor(x => x.ScheduledDateUtc).GreaterThan(System.DateTime.UtcNow.AddMinutes(-30)).WithMessage("La fecha programada de cita no puede estar en el pasado.");
        RuleFor(x => x.EstimatedDurationHours).GreaterThan(0).LessThanOrEqualTo(72).WithMessage("La duración estimada debe estar entre 0 y 72 horas.");
        RuleFor(x => x.ReasonCategory).NotEmpty().MaximumLength(60).WithMessage("El motivo de la cita es obligatorio.");
    }
}

public class ConfirmShopBayAppointmentValidator : AbstractValidator<ConfirmShopBayAppointmentDto>
{
    public ConfirmShopBayAppointmentValidator()
    {
        RuleFor(x => x.AppointmentId).GreaterThan(0).WithMessage("El ID de la cita es obligatorio.");
        RuleFor(x => x.ConfirmedByUsername).NotEmpty().MaximumLength(80).WithMessage("El usuario que confirma la bahía es obligatorio.");
    }
}

public class ReceiveUnitAtShopBayValidator : AbstractValidator<ReceiveUnitAtShopBayDto>
{
    public ReceiveUnitAtShopBayValidator()
    {
        RuleFor(x => x.AppointmentId).GreaterThan(0).WithMessage("El ID de la cita es obligatorio.");
        RuleFor(x => x.ReceivedByMechanicUsername).NotEmpty().MaximumLength(80).WithMessage("El mecánico o jefe de patio receptor es obligatorio.");
    }
}

public class CreatePreventativeScheduleValidator : AbstractValidator<CreatePreventativeScheduleDto>
{
    public CreatePreventativeScheduleValidator()
    {
        RuleFor(x => x.UnitTractorId).GreaterThan(0).WithMessage("La unidad es requerida.");
        RuleFor(x => x.TractorPlate).NotEmpty().MaximumLength(30).WithMessage("La placa de la unidad es obligatoria.");
        RuleFor(x => x.MaintenancePlanName).NotEmpty().MaximumLength(80).WithMessage("El nombre del plan preventivo es obligatorio.");
        RuleFor(x => x.ServiceIntervalKm).GreaterThan(1000).WithMessage("El intervalo de servicio por kilometraje debe ser mayor a 1,000 km.");
        RuleFor(x => x.ServiceIntervalDays).GreaterThan(0).WithMessage("El intervalo en días debe ser mayor a cero.");
        RuleFor(x => x.CurrentOdometerKm).GreaterThanOrEqualTo(0).WithMessage("El odómetro actual debe ser positivo.");
    }
}

public class CreateMaintenanceTaskStandardValidator : AbstractValidator<CreateMaintenanceTaskStandardDto>
{
    public CreateMaintenanceTaskStandardValidator()
    {
        RuleFor(x => x.TaskCode).NotEmpty().MaximumLength(40).WithMessage("El código de la tarea es obligatorio.");
        RuleFor(x => x.TaskName).NotEmpty().MaximumLength(120).WithMessage("El nombre de la tarea es obligatorio.");
        RuleFor(x => x.VehicleSystemCode).NotEmpty().MaximumLength(60).WithMessage("El sistema vehicular es obligatorio.");
        RuleFor(x => x.StandardHours).GreaterThanOrEqualTo(0).WithMessage("Las horas estándar no pueden ser negativas.");
        RuleFor(x => x.StandardMinutes).InclusiveBetween(0, 59).WithMessage("Los minutos estándar deben estar entre 0 y 59.");
    }
}

public class CreateTaskRequiredSupplyValidator : AbstractValidator<CreateTaskRequiredSupplyDto>
{
    public CreateTaskRequiredSupplyValidator()
    {
        RuleFor(x => x.TaskId).GreaterThan(0).WithMessage("El ID de la tarea estándar es obligatorio.");
        RuleFor(x => x.PartItemCode).NotEmpty().MaximumLength(50).WithMessage("El código de refacción/parte es obligatorio.");
        RuleFor(x => x.PartDescription).NotEmpty().MaximumLength(150).WithMessage("La descripción de la parte es requerida.");
        RuleFor(x => x.StandardQuantity).GreaterThan(0).WithMessage("La cantidad requerida debe ser mayor a cero.");
        RuleFor(x => x.UnitOfMeasure).NotEmpty().MaximumLength(30).WithMessage("La unidad de medida es obligatoria.");
        RuleFor(x => x.EstimatedUnitCostMxn).GreaterThanOrEqualTo(0).WithMessage("El costo unitario estimado no puede ser negativo.");
    }
}
