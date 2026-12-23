using System;
using Vortex.Application.Dtos;
using FluentValidation;

namespace Vortex.Application.Validators
{
    public class CreateTollBoothValidator : AbstractValidator<CreateTollBoothRequest>
    {
        public CreateTollBoothValidator()
        {
            RuleFor(x => x.BoothCode)
                .NotEmpty().WithMessage("El código de la caseta es obligatorio.")
                .MaximumLength(50).WithMessage("El código no puede exceder 50 caracteres.");

            RuleFor(x => x.BoothName)
                .NotEmpty().WithMessage("El nombre de la caseta es obligatorio.")
                .MaximumLength(150).WithMessage("El nombre no puede exceder 150 caracteres.");

            RuleFor(x => x.HighwayRoute)
                .NotEmpty().WithMessage("La ruta o autopista es obligatoria.");

            RuleFor(x => x.RateAxles5)
                .GreaterThanOrEqualTo(0).WithMessage("La tarifa de 5 ejes debe ser mayor o igual a cero.");

            RuleFor(x => x.RateAxles6)
                .GreaterThan(0).WithMessage("La tarifa de 6 ejes (T3-S2 estándar) debe ser mayor a cero.");
        }
    }

    public class RegisterVehicleTollTagValidator : AbstractValidator<RegisterVehicleTollTagRequest>
    {
        public RegisterVehicleTollTagValidator()
        {
            RuleFor(x => x.UnitId)
                .GreaterThan(0).WithMessage("Debe especificar una unidad vehicular válida.");

            RuleFor(x => x.EconomicNumber)
                .NotEmpty().WithMessage("El número económico de la unidad es obligatorio.");

            RuleFor(x => x.TagProvider)
                .NotEmpty().WithMessage("El proveedor del tag es obligatorio (IAVE, TELEVIA, PASE, etc.).");

            RuleFor(x => x.TagCardNumber)
                .NotEmpty().WithMessage("El número de tarjeta o tag RFID es obligatorio.")
                .MaximumLength(100).WithMessage("El número de tag no puede exceder 100 caracteres.");
        }
    }

    public class RecordTollCrossingValidator : AbstractValidator<RecordTollCrossingRequest>
    {
        public RecordTollCrossingValidator()
        {
            RuleFor(x => x.TagCardNumber)
                .NotEmpty().WithMessage("El número de tag es obligatorio.");

            RuleFor(x => x.EconomicNumber)
                .NotEmpty().WithMessage("El número económico de la unidad es obligatorio.");

            RuleFor(x => x.BoothCode)
                .NotEmpty().WithMessage("El código de la caseta es obligatorio.");

            RuleFor(x => x.ChargedAmount)
                .GreaterThanOrEqualTo(0).WithMessage("El monto cobrado no puede ser negativo.");

            RuleFor(x => x.BilledAxlesCount)
                .GreaterThan(0).WithMessage("El número de ejes cobrados debe ser mayor a cero.");
        }
    }

    public class CreateManeuverVoucherValidator : AbstractValidator<CreateManeuverVoucherRequest>
    {
        public CreateManeuverVoucherValidator()
        {
            RuleFor(x => x.EconomicNumber)
                .NotEmpty().WithMessage("El número económico es obligatorio.");

            RuleFor(x => x.OperatorName)
                .NotEmpty().WithMessage("El nombre del operador es obligatorio.");

            RuleFor(x => x.ManeuverType)
                .NotEmpty().WithMessage("El tipo de maniobra es obligatorio.");

            RuleFor(x => x.LocationFacilityName)
                .NotEmpty().WithMessage("El lugar o rampa de la maniobra es obligatorio.");

            RuleFor(x => x.TotalAmount)
                .GreaterThan(0).WithMessage("El importe total de la maniobra debe ser mayor a cero.");
        }
    }

    public class RunTollInvoiceReconciliationValidator : AbstractValidator<RunTollInvoiceReconciliationRequest>
    {
        public RunTollInvoiceReconciliationValidator()
        {
            RuleFor(x => x.TagProvider)
                .NotEmpty().WithMessage("El proveedor de telepeaje es obligatorio.");

            RuleFor(x => x.SupplierInvoiceFolio)
                .NotEmpty().WithMessage("El folio de la factura del proveedor es obligatorio.");

            RuleFor(x => x.SupplierInvoiceUuid)
                .NotEmpty().WithMessage("El UUID fiscal de la factura es obligatorio.")
                .Length(36).WithMessage("El UUID del CFDI debe contener exactamente 36 caracteres.");

            RuleFor(x => x.PeriodEndDateUtc)
                .GreaterThanOrEqualTo(x => x.PeriodStartDateUtc)
                .WithMessage("La fecha final del periodo debe ser posterior o igual a la inicial.");

            RuleFor(x => x.TotalInvoiceAmount)
                .GreaterThan(0).WithMessage("El monto facturado del periodo debe ser mayor a cero.");
        }
    }
}
