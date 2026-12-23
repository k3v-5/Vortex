using System.Linq;
using Vortex.Application.Dtos;
using FluentValidation;

namespace Vortex.Application.Validators;

public class CreateMobileTelephonyDeviceDtoValidator : AbstractValidator<CreateMobileTelephonyDeviceDto>
{
    private static readonly string[] ValidDeviceTypes = { "SMARTPHONE", "TABLET", "RUGGED_TERMINAL", "GPS_DONGLE" };

    public CreateMobileTelephonyDeviceDtoValidator()
    {
        RuleFor(x => x.Brand)
            .NotEmpty().WithMessage("La marca del dispositivo es obligatoria.")
            .MaximumLength(50).WithMessage("La marca no puede exceder 50 caracteres.");

        RuleFor(x => x.Model)
            .NotEmpty().WithMessage("El modelo del dispositivo es obligatorio.")
            .MaximumLength(50).WithMessage("El modelo no puede exceder 50 caracteres.");

        RuleFor(x => x.Imei)
            .NotEmpty().WithMessage("El código IMEI de 15 dígitos es obligatorio.")
            .Length(15).WithMessage("El código IMEI debe tener exactamente 15 dígitos numéricos.")
            .Matches("^[0-9]{15}$").WithMessage("El código IMEI solo debe contener caracteres numéricos.");

        RuleFor(x => x.SerialNumber)
            .NotEmpty().WithMessage("El número de serie es obligatorio.")
            .MaximumLength(50).WithMessage("El número de serie no puede exceder 50 caracteres.");

        RuleFor(x => x.CommercialValue)
            .GreaterThanOrEqualTo(0m).WithMessage("El valor comercial del equipo debe ser mayor o igual a cero.");

        RuleFor(x => x.BatteryHealthPercentage)
            .InclusiveBetween(1, 100).WithMessage("El porcentaje de salud de batería debe estar entre 1% y 100%.");

        RuleFor(x => x.DeviceType)
            .Must(t => ValidDeviceTypes.Contains(t.ToUpperInvariant()))
            .WithMessage("El tipo de dispositivo debe ser SMARTPHONE, TABLET, RUGGED_TERMINAL o GPS_DONGLE.");
    }
}

public class UpdateMobileTelephonyDeviceDtoValidator : AbstractValidator<UpdateMobileTelephonyDeviceDto>
{
    public UpdateMobileTelephonyDeviceDtoValidator()
    {
        RuleFor(x => x.Brand)
            .NotEmpty().WithMessage("La marca es obligatoria.")
            .MaximumLength(50);

        RuleFor(x => x.Model)
            .NotEmpty().WithMessage("El modelo es obligatorio.")
            .MaximumLength(50);

        RuleFor(x => x.CommercialValue)
            .GreaterThanOrEqualTo(0m);

        RuleFor(x => x.BatteryHealthPercentage)
            .InclusiveBetween(1, 100);
    }
}

public class CreateMobileTelephonySimChipDtoValidator : AbstractValidator<CreateMobileTelephonySimChipDto>
{
    public CreateMobileTelephonySimChipDtoValidator()
    {
        RuleFor(x => x.SimCardIccid)
            .NotEmpty().WithMessage("El número de serie SIM (ICCID) es obligatorio.")
            .Length(18, 22).WithMessage("El ICCID de la tarjeta SIM debe tener entre 18 y 22 dígitos.")
            .Matches("^[0-9]+$").WithMessage("El ICCID solo debe contener dígitos numéricos.");

        RuleFor(x => x.PhoneNumber)
            .NotEmpty().WithMessage("El número telefónico de 10 dígitos es obligatorio.")
            .Length(10).WithMessage("El número celular debe tener exactamente 10 dígitos.")
            .Matches("^[0-9]{10}$").WithMessage("El número celular solo debe contener dígitos numéricos.");

        RuleFor(x => x.CarrierCompany)
            .NotEmpty().WithMessage("La compañía proveedora del servicio celular es obligatoria.")
            .MaximumLength(50);

        RuleFor(x => x.BillingCutoffDay)
            .InclusiveBetween(1, 31).WithMessage("El día de corte debe estar entre el día 1 y 31 del mes.");
    }
}

public class UpdateMobileTelephonySimChipDtoValidator : AbstractValidator<UpdateMobileTelephonySimChipDto>
{
    public UpdateMobileTelephonySimChipDtoValidator()
    {
        RuleFor(x => x.BillingCutoffDay)
            .InclusiveBetween(1, 31).WithMessage("El día de corte debe estar entre el día 1 y 31 del mes.");
    }
}

public class CreateMobileTelephonyDataPlanDtoValidator : AbstractValidator<CreateMobileTelephonyDataPlanDto>
{
    public CreateMobileTelephonyDataPlanDtoValidator()
    {
        RuleFor(x => x.PlanName)
            .NotEmpty().WithMessage("El nombre comercial del plan tarifario es obligatorio.")
            .MaximumLength(100);

        RuleFor(x => x.MonthlyRentPrice)
            .GreaterThanOrEqualTo(0m).WithMessage("La renta mensual debe ser mayor o igual a cero.");
    }
}

public class UpdateMobileTelephonyDataPlanDtoValidator : AbstractValidator<UpdateMobileTelephonyDataPlanDto>
{
    public UpdateMobileTelephonyDataPlanDtoValidator()
    {
        RuleFor(x => x.PlanName)
            .NotEmpty().WithMessage("El nombre del plan tarifario es obligatorio.")
            .MaximumLength(100);

        RuleFor(x => x.MonthlyRentPrice)
            .GreaterThanOrEqualTo(0m);
    }
}

public class CreateMobileTelephonyAssignmentDtoValidator : AbstractValidator<CreateMobileTelephonyAssignmentDto>
{
    public CreateMobileTelephonyAssignmentDtoValidator()
    {
        RuleFor(x => x)
            .Must(x => x.DeviceId.HasValue || x.SimChipId.HasValue)
            .WithMessage("Debe seleccionarse al menos un dispositivo o un chip celular para la asignación.");

        RuleFor(x => x)
            .Must(x => x.EmployeeId.HasValue || (x.AssignedToThirdParty && !string.IsNullOrWhiteSpace(x.ThirdPartySpecification)) || x.UtilityVehicleId.HasValue)
            .WithMessage("Debe especificar un empleado/operador, un vehículo utilitario o un tercero autorizado receptor.");
    }
}

public class ReportLossOrDamageDtoValidator : AbstractValidator<ReportLossOrDamageDto>
{
    private static readonly string[] ValidStatuses = { "EXTRAVIADO_ROBADO", "DANADO_REPARACION" };

    public ReportLossOrDamageDtoValidator()
    {
        RuleFor(x => x.Status)
            .Must(s => ValidStatuses.Contains(s.ToUpperInvariant()))
            .WithMessage("El estatus del reporte debe ser EXTRAVIADO_ROBADO o DANADO_REPARACION.");

        RuleFor(x => x.EmployeeMonthlySalary)
            .GreaterThanOrEqualTo(0m).WithMessage("El salario mensual del empleado debe ser mayor o igual a cero.");
    }
}

public class CreateMobileTelephonyCorporateAccountDtoValidator : AbstractValidator<CreateMobileTelephonyCorporateAccountDto>
{
    public CreateMobileTelephonyCorporateAccountDtoValidator()
    {
        RuleFor(x => x.AccountNumber)
            .NotEmpty().WithMessage("El número de cuenta corporativa es obligatorio.")
            .MaximumLength(50);

        RuleFor(x => x.CarrierName)
            .NotEmpty().WithMessage("El nombre del proveedor de telefonía es obligatorio.")
            .MaximumLength(50);

        RuleFor(x => x.CreditLimitAmount)
            .GreaterThanOrEqualTo(0m);
    }
}

public class CreateMobileTelephonyAccessoryDtoValidator : AbstractValidator<CreateMobileTelephonyAccessoryDto>
{
    public CreateMobileTelephonyAccessoryDtoValidator()
    {
        RuleFor(x => x.AccessoryType)
            .NotEmpty().WithMessage("El tipo de accesorio es obligatorio.")
            .MaximumLength(50);

        RuleFor(x => x.Brand)
            .NotEmpty().WithMessage("La marca es obligatoria.")
            .MaximumLength(50);

        RuleFor(x => x.CommercialValue)
            .GreaterThanOrEqualTo(0m);
    }
}
