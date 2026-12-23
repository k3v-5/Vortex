using FluentValidation;
using Vortex.Application.Features.FleetPreventiveMaintenance.Dtos;

namespace Vortex.Application.Features.FleetPreventiveMaintenance.Validators;

public class CreateMechanicalSystemValidator : AbstractValidator<CreateMechanicalSystemDto>
{
    public CreateMechanicalSystemValidator()
    {
        RuleFor(x => x.SystemCode)
            .NotEmpty().WithMessage("El código del sistema mecánico es obligatorio.")
            .MaximumLength(50).WithMessage("El código no puede exceder 50 caracteres.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre del sistema mecánico es obligatorio.")
            .MaximumLength(200).WithMessage("El nombre no puede exceder 200 caracteres.");
    }
}

public class CreatePreventiveClassificationValidator : AbstractValidator<CreatePreventiveClassificationDto>
{
    public CreatePreventiveClassificationValidator()
    {
        RuleFor(x => x.ClassificationCode)
            .NotEmpty().WithMessage("El código de clasificación es obligatorio.")
            .MaximumLength(50).WithMessage("El código de clasificación no puede exceder 50 caracteres.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre de la clasificación es obligatorio.")
            .MaximumLength(200).WithMessage("El nombre no puede exceder 200 caracteres.");

        RuleFor(x => x.EstimatedDurationHours)
            .GreaterThan(0).WithMessage("La duración estimada debe ser mayor a 0 horas.");

        RuleFor(x => x.StandardLaborCost)
            .GreaterThanOrEqualTo(0).WithMessage("El costo de mano de obra no puede ser negativo.");
    }
}

public class CreatePreventivePlanValidator : AbstractValidator<CreatePreventivePlanDto>
{
    public CreatePreventivePlanValidator()
    {
        RuleFor(x => x.PlanCode)
            .NotEmpty().WithMessage("El código del plan preventivo es obligatorio.")
            .MaximumLength(50).WithMessage("El código del plan no puede exceder 50 caracteres.");

        RuleFor(x => x.PlanTitle)
            .NotEmpty().WithMessage("El título del plan preventivo es obligatorio.")
            .MaximumLength(200).WithMessage("El título no puede exceder 200 caracteres.");

        RuleFor(x => x.IntervalKilometers)
            .GreaterThan(0).WithMessage("El intervalo de kilómetros debe ser mayor a 0.");

        RuleFor(x => x.IntervalDays)
            .GreaterThan(0).WithMessage("El intervalo de días debe ser mayor a 0.");
    }
}

public class CreatePlanTaskValidator : AbstractValidator<CreatePlanTaskDto>
{
    public CreatePlanTaskValidator()
    {
        RuleFor(x => x.TaskCode)
            .NotEmpty().WithMessage("El código de la tarea es obligatorio.")
            .MaximumLength(50).WithMessage("El código no puede exceder 50 caracteres.");

        RuleFor(x => x.TaskName)
            .NotEmpty().WithMessage("El nombre de la tarea es obligatorio.")
            .MaximumLength(200).WithMessage("El nombre de la tarea no puede exceder 200 caracteres.");

        RuleFor(x => x.StandardHours)
            .GreaterThan(0).WithMessage("Las horas estándar deben ser mayores a 0.");
    }
}

public class CreateVehicleAssignmentValidator : AbstractValidator<CreateVehicleAssignmentDto>
{
    public CreateVehicleAssignmentValidator()
    {
        RuleFor(x => x.EconomicNumber)
            .NotEmpty().WithMessage("El número económico de la unidad es obligatorio.")
            .MaximumLength(50).WithMessage("El número económico no puede exceder 50 caracteres.");

        RuleFor(x => x.StartingOdometerKms)
            .GreaterThanOrEqualTo(0).WithMessage("El odómetro inicial no puede ser negativo.");
    }
}

public class CreateWorkshopAppointmentValidator : AbstractValidator<CreateWorkshopAppointmentDto>
{
    public CreateWorkshopAppointmentValidator()
    {
        RuleFor(x => x.EconomicNumber)
            .NotEmpty().WithMessage("El número económico de la unidad es obligatorio.");

        RuleFor(x => x.WorkshopFacilityName)
            .NotEmpty().WithMessage("El taller de destino es obligatorio.");

        RuleFor(x => x.AssignedBaySlot)
            .NotEmpty().WithMessage("La bahía o fosa asignada es obligatoria.");

        RuleFor(x => x.ScheduledStartUtc)
            .NotEmpty().WithMessage("La fecha y hora de inicio de la cita es obligatoria.");

        RuleFor(x => x.ScheduledEndUtc)
            .GreaterThan(x => x.ScheduledStartUtc)
            .WithMessage("La fecha de fin debe ser posterior a la fecha de inicio.");
    }
}

public class CreateWorkshopNoticeOfFaultValidator : AbstractValidator<CreateWorkshopNoticeOfFaultDto>
{
    public CreateWorkshopNoticeOfFaultValidator()
    {
        RuleFor(x => x.EconomicNumber)
            .NotEmpty().WithMessage("El número económico es obligatorio.");

        RuleFor(x => x.OperatorName)
            .NotEmpty().WithMessage("El nombre del operador reportante es obligatorio.");

        RuleFor(x => x.ReportedLocationDesc)
            .NotEmpty().WithMessage("La ubicación o tramo carretero reportado es obligatorio.");
    }
}

public class CreateMaintenanceBillableOrderValidator : AbstractValidator<CreateMaintenanceBillableOrderDto>
{
    public CreateMaintenanceBillableOrderValidator()
    {
        RuleFor(x => x.WorkOrderFolio)
            .NotEmpty().WithMessage("El folio de la orden de trabajo es obligatorio.");

        RuleFor(x => x.EconomicNumber)
            .NotEmpty().WithMessage("El número económico de la unidad es obligatorio.");

        RuleFor(x => x.ClientName)
            .NotEmpty().WithMessage("La razón social del cliente a facturar es obligatoria.");

        RuleFor(x => x.QuotedLaborHours)
            .GreaterThan(0).WithMessage("Las horas cotizadas deben ser mayores a 0.");

        RuleFor(x => x.LaborHourlyRate)
            .GreaterThan(0).WithMessage("La tarifa por hora debe ser mayor a 0.");
    }
}

public class AddAssociatedPartValidator : AbstractValidator<AddAssociatedPartDto>
{
    public AddAssociatedPartValidator()
    {
        RuleFor(x => x.PartNumber)
            .NotEmpty().WithMessage("El número de parte es obligatorio.");

        RuleFor(x => x.PartDescription)
            .NotEmpty().WithMessage("La descripción de la refacción es obligatoria.");

        RuleFor(x => x.Quantity)
            .GreaterThan(0).WithMessage("La cantidad debe ser mayor a 0.");

        RuleFor(x => x.UnitPriceCharged)
            .GreaterThan(0).WithMessage("El precio unitario cargado debe ser mayor a 0.");
    }
}


public class UpdateWorkshopAppointmentScheduleRequestValidator : AbstractValidator<UpdateWorkshopAppointmentScheduleRequest>
{
    public UpdateWorkshopAppointmentScheduleRequestValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0).WithMessage("El identificador de cita de mantenimiento es obligatorio.");
        RuleFor(x => x.WorkshopFacilityName).NotEmpty().WithMessage("El taller asignado es obligatorio.");
    }
}
