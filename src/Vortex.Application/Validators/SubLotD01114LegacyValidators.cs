using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public sealed class SaveVacationNonTakenPayrollRequestValidator : AbstractValidator<SaveVacationNonTakenPayrollRequest>
{
    public SaveVacationNonTakenPayrollRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.EmployeeId).GreaterThan(0).WithMessage("Trabajador requerido.");
        RuleFor(x => x.DaysPaid).GreaterThan(0).WithMessage("Los días a pagar deben ser mayores a 0.");
        RuleFor(x => x.PaymentDateUtc).NotEqual(default(System.DateTime)).WithMessage("Favor de capturar una fecha de pago válida.");
    }
}

public sealed class SaveFuelVoucherLegacyRequestValidator : AbstractValidator<SaveFuelVoucherLegacyRequest>
{
    public SaveFuelVoucherLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.VoucherDateUtc).NotEqual(default(System.DateTime)).WithMessage("Fecha de vale requerida.");
        RuleFor(x => x.DieselLiters).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.UreaLiters).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.GasLiters).GreaterThanOrEqualTo(0m);
        RuleFor(x => x).Must(x => x.DieselLiters > 0m || x.UreaLiters > 0m || x.GasLiters > 0m)
            .WithMessage("Debe capturar litros válidos para al menos un combustible (Diésel, Urea o Gas).");
    }
}

public sealed class SaveFuelVoucherV2LegacyRequestValidator : AbstractValidator<SaveFuelVoucherV2LegacyRequest>
{
    public SaveFuelVoucherV2LegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.VoucherDateUtc).NotEqual(default(System.DateTime)).WithMessage("Fecha de vale requerida.");
        RuleFor(x => x.DieselLiters).GreaterThan(0m).WithMessage("Los litros de diésel deben ser mayores a cero.");
    }
}

public sealed class SaveExternalFuelVoucherLegacyRequestValidator : AbstractValidator<SaveExternalFuelVoucherLegacyRequest>
{
    public SaveExternalFuelVoucherLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.OwnerPartnerId).GreaterThan(0).WithMessage("Debe seleccionar un propietario.");
        RuleFor(x => x.VoucherDateUtc).NotEqual(default(System.DateTime)).WithMessage("Fecha de vale requerida.");
        RuleFor(x => x).Must(x => x.DieselLiters > 0m || x.UreaLiters > 0m || x.GasLiters > 0m)
            .WithMessage("Debe capturar litros para Diésel, Urea o Gas.");
    }
}

public sealed class SaveFieldManeuverVoucherLegacyRequestValidator : AbstractValidator<SaveFieldManeuverVoucherLegacyRequest>
{
    public SaveFieldManeuverVoucherLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.VendorId).GreaterThan(0).WithMessage("Proveedor requerido.");
        RuleFor(x => x.DriverEmployeeId).GreaterThan(0).WithMessage("Operador requerido.");
        RuleFor(x => x.Amount).GreaterThan(0m).WithMessage("El importe de la maniobra debe ser mayor a cero.");
    }
}

public sealed class SaveYardContainerManeuverVoucherRequestValidator : AbstractValidator<SaveYardContainerManeuverVoucherRequest>
{
    public SaveYardContainerManeuverVoucherRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.BookingReference).NotEmpty().WithMessage("La referencia booking es obligatoria.");
        RuleFor(x => x.ContainerNumber).NotEmpty().WithMessage("El número de contenedor es obligatorio.");
        RuleFor(x => x.VendorId).GreaterThan(0).WithMessage("Proveedor requerido.");
    }
}
