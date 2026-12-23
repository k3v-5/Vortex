using System;
using Vortex.Application.Features.YardOperationsYms.Dtos;
using FluentValidation;

namespace Vortex.Application.Features.YardOperationsYms.Validators;

public class CreateYardTerminalValidator : AbstractValidator<CreateYardTerminalRequest>
{
    public CreateYardTerminalValidator()
    {
        RuleFor(x => x.TerminalCode)
            .NotEmpty().WithMessage("El código de terminal es obligatorio.")
            .MaximumLength(20).WithMessage("El código de terminal no puede exceder 20 caracteres.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre de la terminal es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre no puede exceder 150 caracteres.");

        RuleFor(x => x.City)
            .NotEmpty().WithMessage("La ciudad de la terminal es obligatoria.");

        RuleFor(x => x.State)
            .NotEmpty().WithMessage("El estado de la terminal es obligatorio.");

        RuleFor(x => x.TotalTractorCapacity)
            .GreaterThanOrEqualTo(0).WithMessage("La capacidad de tractocamiones no puede ser negativa.");

        RuleFor(x => x.TotalTrailerCapacity)
            .GreaterThanOrEqualTo(0).WithMessage("La capacidad de remolques no puede ser negativa.");

        RuleFor(x => x.TotalReeferSlots)
            .GreaterThanOrEqualTo(0).WithMessage("La capacidad de bahías reefer no puede ser negativa.");
    }
}

public class CreateYardZoneBlockValidator : AbstractValidator<CreateYardZoneBlockRequest>
{
    public CreateYardZoneBlockValidator()
    {
        RuleFor(x => x.TerminalId)
            .GreaterThan(0).WithMessage("Debe especificar una terminal válida.");

        RuleFor(x => x.BlockCode)
            .NotEmpty().WithMessage("El código del bloque es obligatorio.")
            .MaximumLength(20).WithMessage("El código no puede exceder 20 caracteres.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre del bloque es obligatorio.");

        RuleFor(x => x.CapacitySlots)
            .GreaterThan(0).WithMessage("La capacidad de cajones debe ser mayor a 0.");
    }
}

public class AssignBaySlotValidator : AbstractValidator<AssignBaySlotRequest>
{
    public AssignBaySlotValidator()
    {
        RuleFor(x => x.SlotId)
            .GreaterThan(0).WithMessage("Debe especificar un cajón o bahía válida.");

        RuleFor(x => x.EconomicNumber)
            .NotEmpty().WithMessage("El número económico de la unidad es obligatorio.")
            .MaximumLength(50).WithMessage("El económico no puede exceder 50 caracteres.");

        RuleFor(x => x.VehicleType)
            .NotEmpty().WithMessage("El tipo de unidad es obligatorio.");
    }
}

public class RegisterVehicleEntryValidator : AbstractValidator<RegisterVehicleEntryRequest>
{
    public RegisterVehicleEntryValidator()
    {
        RuleFor(x => x.TerminalId)
            .GreaterThan(0).WithMessage("Debe seleccionar una terminal de patio válida.");

        RuleFor(x => x.EconomicNumber)
            .NotEmpty().WithMessage("El número económico o placas es obligatorio.");

        RuleFor(x => x.VehicleType)
            .NotEmpty().WithMessage("El tipo de unidad es obligatorio (TRACTOR, TRAILER, DOLLY).");

        RuleFor(x => x.FuelLevelPercentageIn)
            .InclusiveBetween(0m, 100m).WithMessage("El nivel de combustible de ingreso debe estar entre 0% y 100%.");

        RuleFor(x => x.OdometerReadingIn)
            .GreaterThanOrEqualTo(0m).WithMessage("El odómetro no puede ser negativo.");
    }
}

public class RegisterVehicleExitValidator : AbstractValidator<RegisterVehicleExitRequest>
{
    public RegisterVehicleExitValidator()
    {
        RuleFor(x => x.StayRecordId)
            .GreaterThan(0).WithMessage("Debe indicar un folio de estancia válido.");

        RuleFor(x => x.FuelLevelPercentageOut)
            .InclusiveBetween(0m, 100m).WithMessage("El nivel de combustible de salida debe estar entre 0% y 100%.");

        RuleFor(x => x.OdometerReadingOut)
            .GreaterThanOrEqualTo(0m).WithMessage("El odómetro de salida no puede ser negativo.");
    }
}

public class CreateInternalMoveOrderValidator : AbstractValidator<CreateInternalMoveOrderRequest>
{
    public CreateInternalMoveOrderValidator()
    {
        RuleFor(x => x.StayRecordId)
            .GreaterThan(0).WithMessage("Debe especificar el registro de estancia en patio.");

        RuleFor(x => x.TargetSlotNumber)
            .NotEmpty().WithMessage("Debe especificar el cajón de destino.");

        RuleFor(x => x.YardDriverEmployeeName)
            .NotEmpty().WithMessage("El operador o maniobrista de patio asignado es obligatorio.");
    }
}

public class CompleteInternalMoveOrderValidator : AbstractValidator<CompleteInternalMoveOrderRequest>
{
    public CompleteInternalMoveOrderValidator()
    {
        RuleFor(x => x.MoveOrderId)
            .GreaterThan(0).WithMessage("Debe especificar una orden de movimiento válida.");
    }
}

public class CreateYardManeuverVoucherValidator : AbstractValidator<CreateYardManeuverVoucherRequest>
{
    public CreateYardManeuverVoucherValidator()
    {
        RuleFor(x => x.TerminalId)
            .GreaterThan(0).WithMessage("Debe especificar la terminal de patio.");

        RuleFor(x => x.ManeuverProviderName)
            .NotEmpty().WithMessage("El nombre o razón social del prestador de maniobras es obligatorio.");

        RuleFor(x => x.ManeuverType)
            .NotEmpty().WithMessage("El tipo de maniobra es obligatorio.");

        RuleFor(x => x.AgreedAmount)
            .GreaterThan(0m).WithMessage("El importe convenido de maniobra debe ser mayor a 0.");

        RuleFor(x => x.AuthorizedByUserName)
            .NotEmpty().WithMessage("Debe indicarse el usuario que autoriza el vale.");
    }
}

public class CreateYardServiceCatalogValidator : AbstractValidator<CreateYardServiceCatalogRequest>
{
    public CreateYardServiceCatalogValidator()
    {
        RuleFor(x => x.ServiceCode)
            .NotEmpty().WithMessage("El código del servicio es obligatorio.")
            .MaximumLength(20).WithMessage("El código no puede exceder 20 caracteres.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre del servicio de patio es obligatorio.");

        RuleFor(x => x.BasePrice)
            .GreaterThanOrEqualTo(0m).WithMessage("El precio base no puede ser negativo.");
    }
}

public class ExecuteYardServiceValidator : AbstractValidator<ExecuteYardServiceRequest>
{
    public ExecuteYardServiceValidator()
    {
        RuleFor(x => x.TerminalId)
            .GreaterThan(0).WithMessage("Debe indicar la terminal.");

        RuleFor(x => x.ServiceCatalogId)
            .GreaterThan(0).WithMessage("Debe seleccionar un servicio del catálogo.");

        RuleFor(x => x.TargetVehicleEconomicNumber)
            .NotEmpty().WithMessage("Debe indicar la unidad a la que se le prestó el servicio.");

        RuleFor(x => x.Quantity)
            .GreaterThan(0m).WithMessage("La cantidad debe ser mayor a 0.");
    }
}

public class CreateInventoryCheckRecordValidator : AbstractValidator<CreateInventoryCheckRecordRequest>
{
    public CreateInventoryCheckRecordValidator()
    {
        RuleFor(x => x.StayRecordId)
            .GreaterThan(0).WithMessage("Debe asociar la inspección a un registro de estancia.");

        RuleFor(x => x.InspectorName)
            .NotEmpty().WithMessage("El nombre del inspector o custodio de patio es obligatorio.");

        RuleFor(x => x.CipatPointsVerified)
            .InclusiveBetween(1, 17).WithMessage("Los puntos de verificación Seguridad deben estar entre 1 y 17.");
    }
}

public class ReconcileManeuverInvoiceValidator : AbstractValidator<ReconcileManeuverInvoiceRequest>
{
    public ReconcileManeuverInvoiceValidator()
    {
        RuleFor(x => x.ManeuverVoucherId)
            .GreaterThan(0).WithMessage("Debe especificar un vale de maniobra emitido.");

        RuleFor(x => x.VendorTaxIdRfc)
            .NotEmpty().WithMessage("El RFC del proveedor es obligatorio.")
            .Matches(@"^[A-Z&Ñ]{3,4}\d{6}[A-V1-9][A-Z0-9][0-9A]$").WithMessage("El RFC no tiene un formato fiscal válido.");

        RuleFor(x => x.InvoiceUuid)
            .NotEmpty().WithMessage("El UUID fiscal SAT es obligatorio.")
            .Length(36).WithMessage("El UUID fiscal del SAT debe contener exactamente 36 caracteres.");

        RuleFor(x => x.InvoicedAmount)
            .GreaterThan(0m).WithMessage("El importe facturado debe ser mayor a 0.");

        RuleFor(x => x.ReconciledByUserName)
            .NotEmpty().WithMessage("El usuario que concilia es obligatorio.");
    }
}
