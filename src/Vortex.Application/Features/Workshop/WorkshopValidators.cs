using System;
using FluentValidation;

namespace Vortex.Application.Features.Workshop;

public class CreateMaintenanceRoutinePlanRequestValidator : AbstractValidator<CreateMaintenanceRoutinePlanRequest>
{
    public CreateMaintenanceRoutinePlanRequestValidator()
    {
        RuleFor(x => x.RoutineCode).NotEmpty().MaximumLength(30);
        RuleFor(x => x.RoutineName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.VehicleTargetType).NotEmpty().MaximumLength(50);
        RuleFor(x => x.EveryKilometers).GreaterThanOrEqualTo(0);
        RuleFor(x => x.EstimatedStandardCost).GreaterThanOrEqualTo(0);
        RuleFor(x => x.EstimatedDurationMinutes).GreaterThan(0);
    }
}

public class CreateWorkshopStandardTaskRequestValidator : AbstractValidator<CreateWorkshopStandardTaskRequest>
{
    public CreateWorkshopStandardTaskRequestValidator()
    {
        RuleFor(x => x.TaskCode).NotEmpty().MaximumLength(30);
        RuleFor(x => x.TaskName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.SpecialtyCategory).NotEmpty().MaximumLength(60);
        RuleFor(x => x.StandardMinutes).GreaterThan(0);
        RuleFor(x => x.StandardLaborRatePerHour).GreaterThanOrEqualTo(0);
    }
}

public class UpdateWorkshopStandardTaskRequestValidator : AbstractValidator<UpdateWorkshopStandardTaskRequest>
{
    public UpdateWorkshopStandardTaskRequestValidator()
    {
        RuleFor(x => x.TaskCode).NotEmpty().MaximumLength(30);
        RuleFor(x => x.TaskName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.SpecialtyCategory).NotEmpty().MaximumLength(60);
        RuleFor(x => x.StandardMinutes).GreaterThan(0);
        RuleFor(x => x.StandardLaborRatePerHour).GreaterThanOrEqualTo(0);
    }
}

public class CreateWorkshopAppointmentRequestValidator : AbstractValidator<CreateWorkshopAppointmentRequest>
{
    public CreateWorkshopAppointmentRequestValidator()
    {
        RuleFor(x => x.UnitId).GreaterThan(0);
        RuleFor(x => x.EconomicNumber).NotEmpty().MaximumLength(30);
        RuleFor(x => x.WorkshopFacilityId).GreaterThan(0);
        RuleFor(x => x.WorkshopName).NotEmpty().MaximumLength(120);
        RuleFor(x => x.BayAssigned).NotEmpty().MaximumLength(40);
        RuleFor(x => x.ScheduledDateTimeUtc).NotEmpty();
    }
}

public class CreateExternalWorkshopOrderRequestValidator : AbstractValidator<CreateExternalWorkshopOrderRequest>
{
    public CreateExternalWorkshopOrderRequestValidator()
    {
        RuleFor(x => x.UnitId).GreaterThan(0);
        RuleFor(x => x.EconomicNumber).NotEmpty().MaximumLength(30);
        RuleFor(x => x.VendorSupplierId).GreaterThan(0);
        RuleFor(x => x.VendorSupplierName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.VendorRfc).NotEmpty().Length(12, 13);
        RuleFor(x => x.FailureDescription).NotEmpty().MaximumLength(500);
        RuleFor(x => x.QuotedAmount).GreaterThanOrEqualTo(0);
    }
}

public class AuthorizeExternalWorkshopOrderRequestValidator : AbstractValidator<AuthorizeExternalWorkshopOrderRequest>
{
    public AuthorizeExternalWorkshopOrderRequestValidator()
    {
        RuleFor(x => x.AuthorizedAmount).GreaterThan(0);
        RuleFor(x => x.AuthorizedByUser).NotEmpty().MaximumLength(80);
    }
}

public class StartWorkshopTaskTimeLogRequestValidator : AbstractValidator<StartWorkshopTaskTimeLogRequest>
{
    public StartWorkshopTaskTimeLogRequestValidator()
    {
        RuleFor(x => x.WorkOrderId).GreaterThan(0);
        RuleFor(x => x.WorkOrderFolio).NotEmpty().MaximumLength(40);
        RuleFor(x => x.WorkshopStandardTaskId).GreaterThan(0);
        RuleFor(x => x.MechanicEmployeeId).GreaterThan(0);
        RuleFor(x => x.MechanicName).NotEmpty().MaximumLength(150);
    }
}
