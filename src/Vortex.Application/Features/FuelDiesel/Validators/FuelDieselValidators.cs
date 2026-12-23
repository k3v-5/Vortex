using FluentValidation;
using Vortex.Application.Features.FuelDiesel.DTOs;

namespace Vortex.Application.Features.FuelDiesel.Validators;

public class CreateFuelDispatchVoucherRequestValidator : AbstractValidator<CreateFuelDispatchVoucherRequest>
{
    public CreateFuelDispatchVoucherRequestValidator()
    {
        RuleFor(x => x.VehicleCode)
            .NotEmpty().WithMessage("El código de la unidad o tractocamión es obligatorio.")
            .MaximumLength(50);

        RuleFor(x => x.DriverId)
            .GreaterThan(0).WithMessage("El identificador del operador debe ser mayor a cero.");

        RuleFor(x => x.DriverFullName)
            .NotEmpty().WithMessage("El nombre del operador es obligatorio.")
            .MaximumLength(200);

        RuleFor(x => x.TripFolio)
            .NotEmpty().WithMessage("El folio de viaje es obligatorio.")
            .MaximumLength(50);

        RuleFor(x => x.RequestedLiters)
            .GreaterThan(0).WithMessage("Los litros solicitados deben ser mayores a cero.")
            .LessThanOrEqualTo(1500).WithMessage("Los litros solicitados no pueden exceder 1,500 litros por carga.");

        RuleFor(x => x.UnitPrice)
            .GreaterThan(0).WithMessage("El precio unitario de combustible debe ser mayor a cero.");

        RuleFor(x => x.OdometerReading)
            .GreaterThan(0).WithMessage("La lectura de odómetro debe ser mayor a cero.");
    }
}

public class RegisterFuelLoadingEventRequestValidator : AbstractValidator<RegisterFuelLoadingEventRequest>
{
    public RegisterFuelLoadingEventRequestValidator()
    {
        RuleFor(x => x.VehicleCode)
            .NotEmpty().WithMessage("El código de la unidad es requerido.")
            .MaximumLength(50);

        RuleFor(x => x.TripFolio)
            .NotEmpty().WithMessage("El folio de viaje es obligatorio.")
            .MaximumLength(50);

        RuleFor(x => x.LitersLoaded)
            .GreaterThan(0).WithMessage("Los litros cargados deben ser mayores a cero.")
            .LessThanOrEqualTo(2000).WithMessage("Los litros cargados no pueden superar 2,000 litros.");

        RuleFor(x => x.CostPerLiter)
            .GreaterThan(0).WithMessage("El costo por litro debe ser mayor a cero.");

        RuleFor(x => x.OdometerAtLoading)
            .GreaterThan(0).WithMessage("El odómetro en el momento de la carga debe ser positivo.");
    }
}

public class CreateGasStationRequestValidator : AbstractValidator<CreateGasStationRequest>
{
    public CreateGasStationRequestValidator()
    {
        RuleFor(x => x.StationCode)
            .NotEmpty().WithMessage("El código de estación es obligatorio.")
            .MaximumLength(50);

        RuleFor(x => x.StationName)
            .NotEmpty().WithMessage("El nombre de la estación es obligatorio.")
            .MaximumLength(200);

        RuleFor(x => x.SupplierRfc)
            .NotEmpty().WithMessage("El RFC del proveedor es obligatorio.")
            .Matches(@"^[A-Z&Ñ]{3,4}\d{6}[A-V1-9][A-Z1-9][0-9A]$")
            .WithMessage("El formato del RFC no es válido conforme al SAT.");
    }
}

public class ConciliateFuelInvoiceRequestValidator : AbstractValidator<ConciliateFuelInvoiceRequest>
{
    public ConciliateFuelInvoiceRequestValidator()
    {
        RuleFor(x => x.FuelLoadingEventId)
            .GreaterThan(0).WithMessage("El evento de carga de combustible debe ser válido.");

        RuleFor(x => x.SupplierInvoiceFolio)
            .NotEmpty().WithMessage("El folio de factura del proveedor es obligatorio.");

        RuleFor(x => x.FiscalUuid)
            .NotEmpty().WithMessage("El UUID fiscal es obligatorio.")
            .Length(36).WithMessage("El UUID fiscal debe tener exactamente 36 caracteres.");

        RuleFor(x => x.InvoicedLiters)
            .GreaterThan(0).WithMessage("Los litros facturados deben ser mayores a cero.");

        RuleFor(x => x.InvoicedAmount)
            .GreaterThan(0).WithMessage("El importe facturado debe ser mayor a cero.");

        RuleFor(x => x.ConciliatedBy)
            .NotEmpty().WithMessage("El usuario que realiza la conciliación es obligatorio.");
    }
}
