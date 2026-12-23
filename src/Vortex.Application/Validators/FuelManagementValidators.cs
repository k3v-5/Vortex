using System;
using Vortex.Application.Dtos;
using FluentValidation;

namespace Vortex.Application.Validators
{
    public class CreateFuelStorageTankValidator : AbstractValidator<CreateFuelStorageTankRequest>
    {
        public CreateFuelStorageTankValidator()
        {
            RuleFor(x => x.TankCode)
                .NotEmpty().WithMessage("El código del tanque es obligatorio.")
                .MaximumLength(30).WithMessage("El código del tanque no debe exceder 30 caracteres.");

            RuleFor(x => x.TankName)
                .NotEmpty().WithMessage("El nombre del tanque es obligatorio.")
                .MaximumLength(100).WithMessage("El nombre del tanque no debe exceder 100 caracteres.");

            RuleFor(x => x.YardLocationId)
                .GreaterThan(0).WithMessage("Debe especificar un patio logístico válido.");

            RuleFor(x => x.TotalCapacityLiters)
                .GreaterThan(0).WithMessage("La capacidad total debe ser mayor a 0 litros.");

            RuleFor(x => x.SafetyMinimumLiters)
                .GreaterThanOrEqualTo(0).WithMessage("El mínimo de seguridad no puede ser negativo.")
                .LessThan(x => x.TotalCapacityLiters).WithMessage("El mínimo de seguridad debe ser menor a la capacidad total.");
        }
    }

    public class UpdateTankTelemetryValidator : AbstractValidator<UpdateTankTelemetryRequest>
    {
        public UpdateTankTelemetryValidator()
        {
            RuleFor(x => x.CurrentVolumeLiters)
                .GreaterThanOrEqualTo(0).WithMessage("El volumen medido no puede ser negativo.");

            RuleFor(x => x.WaterHeightMm)
                .GreaterThanOrEqualTo(0).WithMessage("El nivel de agua en fondo no puede ser negativo.");
        }
    }

    public class CreateYardTankRefillValidator : AbstractValidator<CreateYardTankRefillRequest>
    {
        public CreateYardTankRefillValidator()
        {
            RuleFor(x => x.TankId)
                .GreaterThan(0).WithMessage("Debe seleccionar un tanque destino.");

            RuleFor(x => x.VendorId)
                .GreaterThan(0).WithMessage("Debe especificar el proveedor mayorista de combustible.");

            RuleFor(x => x.InvoiceFolio)
                .NotEmpty().WithMessage("El folio de factura / remisión es obligatorio.");

            RuleFor(x => x.DeliveryPipaPlate)
                .NotEmpty().WithMessage("Las placas de la pipa de entrega son obligatorias.");

            RuleFor(x => x.LitersInvoiced)
                .GreaterThan(0).WithMessage("Los litros facturados deben ser mayores a 0.");

            RuleFor(x => x.LitersAfterRefill)
                .GreaterThanOrEqualTo(x => x.LitersBeforeRefill)
                .WithMessage("La lectura de sonda posterior a la descarga debe ser mayor o igual a la inicial.");

            RuleFor(x => x.TotalAmount)
                .GreaterThan(0).WithMessage("El importe total debe ser mayor a 0.");
        }
    }

    public class DispenseFuelTransactionValidator : AbstractValidator<DispenseFuelTransactionRequest>
    {
        public DispenseFuelTransactionValidator()
        {
            RuleFor(x => x.TankId)
                .GreaterThan(0).WithMessage("Debe indicar el tanque de origen.");

            RuleFor(x => x.UnitId)
                .GreaterThan(0).WithMessage("Debe indicar la unidad de flota receptora.");

            RuleFor(x => x.OperatorId)
                .GreaterThan(0).WithMessage("Debe indicar el operador que recibe la carga.");

            RuleFor(x => x.LitersDispensed)
                .GreaterThan(0).WithMessage("Los litros despachados deben ser mayores a cero.");

            RuleFor(x => x.OdometerKm)
                .GreaterThanOrEqualTo(0).WithMessage("El odómetro no puede ser negativo.");
        }
    }

    public class CreateRouteFuelVoucherValidator : AbstractValidator<CreateRouteFuelVoucherRequest>
    {
        public CreateRouteFuelVoucherValidator()
        {
            RuleFor(x => x.UnitId)
                .GreaterThan(0).WithMessage("Debe indicar la unidad de destino.");

            RuleFor(x => x.OperatorId)
                .GreaterThan(0).WithMessage("Debe indicar el operador asignado.");

            RuleFor(x => x.AuthorizedLiters)
                .GreaterThan(0).WithMessage("Los litros autorizados deben ser mayores a cero.");

            RuleFor(x => x.MaxAuthorizedAmount)
                .GreaterThan(0).WithMessage("El importe máximo autorizado debe ser mayor a cero.");
        }
    }

    public class ConfirmRouteFuelVoucherValidator : AbstractValidator<ConfirmRouteFuelVoucherRequest>
    {
        public ConfirmRouteFuelVoucherValidator()
        {
            RuleFor(x => x.ConfirmedLiters)
                .GreaterThan(0).WithMessage("Los litros confirmados deben ser mayores a cero.");

            RuleFor(x => x.ConfirmedTotalAmount)
                .GreaterThan(0).WithMessage("El importe confirmado debe ser mayor a cero.");

            RuleFor(x => x.ConfirmedInvoiceFolio)
                .NotEmpty().WithMessage("El folio de factura/ticket es obligatorio.");
        }
    }

    public class RunFuelReconciliationValidator : AbstractValidator<RunFuelReconciliationRequest>
    {
        public RunFuelReconciliationValidator()
        {
            RuleFor(x => x.VendorId)
                .GreaterThan(0).WithMessage("Debe indicar el proveedor de combustible a conciliar.");

            RuleFor(x => x.PeriodEndDateUtc)
                .GreaterThanOrEqualTo(x => x.PeriodStartDateUtc)
                .WithMessage("La fecha fin del periodo debe ser mayor o igual a la fecha de inicio.");

            RuleFor(x => x.TotalInvoicedAmount)
                .GreaterThanOrEqualTo(0).WithMessage("El importe facturado no puede ser negativo.");
        }
    }
}
