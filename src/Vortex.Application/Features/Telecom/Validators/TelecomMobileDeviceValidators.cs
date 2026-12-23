using FluentValidation;
using Vortex.Application.Features.Telecom.DTOs;

namespace Vortex.Application.Features.Telecom.Validators;

public class CreateOrUpdateTelecomAccountValidator : AbstractValidator<CreateOrUpdateTelecomAccountPayload>
{
    public CreateOrUpdateTelecomAccountValidator()
    {
        RuleFor(x => x.AccountNumber).NotEmpty().WithMessage("El número de cuenta es obligatorio.").MaximumLength(50);
        RuleFor(x => x.CarrierName).NotEmpty().WithMessage("El proveedor de telecomunicaciones es obligatorio.").MaximumLength(50);
    }
}

public class CreateOrUpdateTelecomDataPlanValidator : AbstractValidator<CreateOrUpdateTelecomDataPlanPayload>
{
    public CreateOrUpdateTelecomDataPlanValidator()
    {
        RuleFor(x => x.TelecomAccountId).GreaterThan(0).WithMessage("Debe asociarse a una cuenta de telecomunicaciones válida.");
        RuleFor(x => x.PlanName).NotEmpty().WithMessage("El nombre del plan de datos es obligatorio.").MaximumLength(100);
        RuleFor(x => x.MonthlyRentPrice).GreaterThanOrEqualTo(0).WithMessage("El precio de renta mensual debe ser mayor o igual a cero.");
        RuleFor(x => x.IncludedDataGigabytes).GreaterThanOrEqualTo(0).WithMessage("Los GB incluidos deben ser mayores o iguales a cero.");
    }
}

public class CreateOrUpdateTelecomMobileDeviceValidator : AbstractValidator<CreateOrUpdateTelecomMobileDevicePayload>
{
    public CreateOrUpdateTelecomMobileDeviceValidator()
    {
        RuleFor(x => x.Imei).NotEmpty().WithMessage("El IMEI del dispositivo móvil es obligatorio.").Length(14, 18).WithMessage("El IMEI debe tener entre 14 y 18 dígitos.");
        RuleFor(x => x.Brand).NotEmpty().WithMessage("La marca es obligatoria.").MaximumLength(50);
        RuleFor(x => x.Model).NotEmpty().WithMessage("El modelo es obligatorio.").MaximumLength(50);
        RuleFor(x => x.PurchaseCost).GreaterThanOrEqualTo(0).WithMessage("El costo de compra no puede ser negativo.");
    }
}

public class CreateOrUpdateTelecomSimCardValidator : AbstractValidator<CreateOrUpdateTelecomSimCardPayload>
{
    public CreateOrUpdateTelecomSimCardValidator()
    {
        RuleFor(x => x.TelecomAccountId).GreaterThan(0).WithMessage("Debe seleccionarse una cuenta telefónica válida.");
        RuleFor(x => x.PhoneNumber).NotEmpty().WithMessage("El número telefónico es obligatorio.").Length(10, 15).WithMessage("El número telefónico debe tener entre 10 y 15 dígitos.");
        RuleFor(x => x.IccidSimNumber).NotEmpty().WithMessage("El número de serie SIM/ICCID es obligatorio.").MaximumLength(50);
        RuleFor(x => x.BillingCutDay).InclusiveBetween(1, 31).WithMessage("El día de corte debe estar entre 1 y 31.");
    }
}

public class AssignTelecomTerminalValidator : AbstractValidator<AssignTelecomTerminalPayload>
{
    public AssignTelecomTerminalValidator()
    {
        RuleFor(x => x.MobileDeviceId).GreaterThan(0).WithMessage("Debe seleccionarse un equipo móvil para asignación.");
        RuleFor(x => x.SimCardId).GreaterThan(0).WithMessage("Debe seleccionarse una tarjeta SIM activa.");
        RuleFor(x => x.WorkerFullName).NotEmpty().WithMessage("El nombre del trabajador responsable es obligatorio.");
    }
}

public class ReturnTelecomTerminalValidator : AbstractValidator<ReturnTelecomTerminalPayload>
{
    public ReturnTelecomTerminalValidator()
    {
        RuleFor(x => x.AssignmentId).GreaterThan(0).WithMessage("Debe especificarse el folio de asignación a devolver.");
    }
}

public class ConfigureTelecomMobileAppAccessValidator : AbstractValidator<ConfigureTelecomMobileAppAccessPayload>
{
    public ConfigureTelecomMobileAppAccessValidator()
    {
        RuleFor(x => x.WorkerId).GreaterThan(0).WithMessage("Debe especificarse el ID del trabajador.");
        RuleFor(x => x.WorkerNumber).NotEmpty().WithMessage("El número de trabajador es obligatorio.");
        RuleFor(x => x.AppUsername).NotEmpty().WithMessage("El nombre de usuario para la app móvil es obligatorio.");
    }
}
