using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators
{
    public class CreateBulkFuelStorageTankValidator : AbstractValidator<CreateBulkFuelStorageTankRequest>
    {
        public CreateBulkFuelStorageTankValidator()
        {
            RuleFor(x => x.TankCode).NotEmpty().MaximumLength(50).WithMessage("El código del tanque es requerido.");
            RuleFor(x => x.TankName).NotEmpty().MaximumLength(150).WithMessage("El nombre descriptivo del tanque es requerido.");
            RuleFor(x => x.YardLocation).NotEmpty().MaximumLength(150).WithMessage("El patio de ubicación es requerido.");
            RuleFor(x => x.FuelType).NotEmpty().MaximumLength(50).WithMessage("El tipo de combustible debe ser especificado.");
            RuleFor(x => x.NominalCapacityLiters).GreaterThan(0).WithMessage("La capacidad nominal debe ser mayor a cero.");
            RuleFor(x => x.SafeOperationalCapacityLiters).GreaterThan(0).LessThanOrEqualTo(x => x.NominalCapacityLiters)
                .WithMessage("La capacidad operativa no puede superar la capacidad nominal del tanque.");
            RuleFor(x => x.CurrentVolumeLiters).GreaterThanOrEqualTo(0)
                .WithMessage("El volumen actual no puede ser negativo.");
        }
    }

    public class CreateBulkFuelReceptionValidator : AbstractValidator<CreateBulkFuelReceptionRequest>
    {
        public CreateBulkFuelReceptionValidator()
        {
            RuleFor(x => x.StorageTankId).GreaterThan(0).WithMessage("Debe seleccionarse un tanque de almacenamiento válido.");
            RuleFor(x => x.VendorName).NotEmpty().MaximumLength(200).WithMessage("El nombre del proveedor es obligatorio.");
            RuleFor(x => x.InvoicedLiters).GreaterThan(0).WithMessage("Los litros facturados deben ser mayores a cero.");
            RuleFor(x => x.InvoicedUnitPriceMxn).GreaterThan(0).WithMessage("El precio unitario de adquisición debe ser mayor a cero.");
            RuleFor(x => x.GrossWeightKg).GreaterThanOrEqualTo(x => x.TareWeightKg)
                .WithMessage("El peso bruto en báscula debe ser mayor o igual a la tara del camión.");
            RuleFor(x => x.ProbeVolumeAfterDischargeLiters).GreaterThanOrEqualTo(x => x.ProbeVolumeBeforeDischargeLiters)
                .WithMessage("La lectura de sonda posterior a la descarga debe ser mayor o igual a la inicial.");
        }
    }

    public class CreateFuelDispensaryPumpValidator : AbstractValidator<CreateFuelDispensaryPumpRequest>
    {
        public CreateFuelDispensaryPumpValidator()
        {
            RuleFor(x => x.StorageTankId).GreaterThan(0).WithMessage("Debe asociarse a un tanque de almacenamiento.");
            RuleFor(x => x.DispensaryCode).NotEmpty().MaximumLength(50).WithMessage("El código de la bomba/dispensario es obligatorio.");
            RuleFor(x => x.DispensaryName).NotEmpty().MaximumLength(150).WithMessage("El nombre o bahía del dispensario es obligatorio.");
            RuleFor(x => x.InitialMechanicalTotalizerLiters).GreaterThanOrEqualTo(0)
                .WithMessage("El totalizador mecánico inicial debe ser mayor o igual a cero.");
            RuleFor(x => x.InitialElectronicTotalizerLiters).GreaterThanOrEqualTo(0)
                .WithMessage("El totalizador electrónico inicial debe ser mayor o igual a cero.");
        }
    }

    public class CalibrateDispensaryPumpValidator : AbstractValidator<CalibrateDispensaryPumpRequest>
    {
        public CalibrateDispensaryPumpValidator()
        {
            RuleFor(x => x.DispensaryPumpId).GreaterThan(0).WithMessage("Debe especificarse el ID del dispensario a calibrar.");
            RuleFor(x => x.CalibrationCertificateFolio).NotEmpty().WithMessage("El folio del dictamen de calibración es obligatorio.");
            RuleFor(x => x.NewLeadSealFolio).NotEmpty().WithMessage("El folio del nuevo precinto de plomo es obligatorio.");
            RuleFor(x => x.VerifierTechnicianName).NotEmpty().WithMessage("El nombre del técnico o unidad verificadora es obligatorio.");
        }
    }

    public class CreateYardFuelDispensationValidator : AbstractValidator<CreateYardFuelDispensationRequest>
    {
        public CreateYardFuelDispensationValidator()
        {
            RuleFor(x => x.StorageTankId).GreaterThan(0).WithMessage("Tanque de almacenamiento inválido.");
            RuleFor(x => x.DispensaryPumpId).GreaterThan(0).WithMessage("Dispensario de patio inválido.");
            RuleFor(x => x.TractorId).GreaterThan(0).WithMessage("Debe especificarse el tractocamión o unidad receptora.");
            RuleFor(x => x.TractorCode).NotEmpty().WithMessage("El número económico de la unidad es obligatorio.");
            RuleFor(x => x.OperatorName).NotEmpty().WithMessage("El nombre del operador es obligatorio.");
            RuleFor(x => x.LitersToDispense).GreaterThan(0).WithMessage("Los litros a despachar deben ser mayores a cero.");
        }
    }

    public class CreateBulkFuelTransferValidator : AbstractValidator<CreateBulkFuelTransferRequest>
    {
        public CreateBulkFuelTransferValidator()
        {
            RuleFor(x => x.SourceTankId).GreaterThan(0).WithMessage("Debe seleccionarse el tanque de origen.");
            RuleFor(x => x.TargetTankId).GreaterThan(0).WithMessage("Debe seleccionarse el tanque de destino.");
            RuleFor(x => x.SourceTankId).NotEqual(x => x.TargetTankId).WithMessage("El tanque de origen y destino deben ser diferentes.");
            RuleFor(x => x.TransferredLitersSent).GreaterThan(0).WithMessage("El volumen de litros enviados debe ser mayor a cero.");
            RuleFor(x => x.DriverName).NotEmpty().WithMessage("El nombre del chofer de traslado es obligatorio.");
        }
    }

    public class ExecuteAnnex30ReconciliationValidator : AbstractValidator<ExecuteAnnex30ReconciliationRequest>
    {
        public ExecuteAnnex30ReconciliationValidator()
        {
            RuleFor(x => x.StorageTankId).GreaterThan(0).WithMessage("Debe especificarse el tanque para la conciliación.");
            RuleFor(x => x.PhysicalVeederRootClosingLiters).GreaterThanOrEqualTo(0)
                .WithMessage("El volumen físico de cierre de la sonda Veeder-Root no puede ser negativo.");
        }
    }
}
