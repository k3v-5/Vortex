using System;
using System.Text.RegularExpressions;
using Vortex.Application.Dtos;
using FluentValidation;

namespace Vortex.Application.Validators;

public class CreateThirdPartyCarrierValidator : AbstractValidator<CreateThirdPartyCarrierDto>
{
    private static readonly Regex RfcRegex = new(@"^[A-ZÑ&]{3,4}\d{6}[A-V1-9][A-Z\d]{2}$", RegexOptions.Compiled);

    public CreateThirdPartyCarrierValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("El código de transportista permisionario es obligatorio.")
            .MaximumLength(30).WithMessage("El código no puede exceder 30 caracteres.");

        RuleFor(x => x.BusinessName)
            .NotEmpty().WithMessage("La razón social fiscal del permisionario es obligatoria.")
            .MaximumLength(200).WithMessage("La razón social no puede exceder 200 caracteres.");

        RuleFor(x => x.TaxIdRfc)
            .NotEmpty().WithMessage("El RFC del transportista permisionario es obligatorio.")
            .Matches(RfcRegex).WithMessage("El RFC no cumple con el formato oficial del SAT (12 o 13 caracteres).");

        RuleFor(x => x.PostalCode)
            .NotEmpty().WithMessage("El código postal fiscal es obligatorio.")
            .Matches(@"^\d{5}$").WithMessage("El código postal debe contener exactamente 5 dígitos.");

        RuleFor(x => x.SctPermitType)
            .NotEmpty().WithMessage("La clave de permiso SCT es obligatoria.");

        RuleFor(x => x.SctPermitNumber)
            .NotEmpty().WithMessage("El número de permiso SCT es obligatorio.");

        RuleFor(x => x.CommissionPercentage)
            .InclusiveBetween(0.00m, 100.00m).WithMessage("La comisión debe estar entre 0% y 100%.");
    }
}

public class CreateCarrierBankAccountValidator : AbstractValidator<CreateCarrierBankAccountDto>
{
    private static readonly Regex ClabeRegex = new(@"^\d{18}$", RegexOptions.Compiled);

    public CreateCarrierBankAccountValidator()
    {
        RuleFor(x => x.ThirdPartyCarrierId)
            .GreaterThan(0).WithMessage("Debe especificar un transportista permisionario válido.");

        RuleFor(x => x.BankName)
            .NotEmpty().WithMessage("El nombre de la institución bancaria es obligatorio.");

        RuleFor(x => x.ClabeInterbancaria)
            .NotEmpty().WithMessage("La CLABE interbancaria es obligatoria.")
            .Matches(ClabeRegex).WithMessage("La CLABE interbancaria debe tener exactamente 18 dígitos numéricos.");

        RuleFor(x => x.AccountHolder)
            .NotEmpty().WithMessage("El titular de la cuenta bancaria es obligatorio.");
    }
}

public class CreateCarrierAssignedEquipmentValidator : AbstractValidator<CreateCarrierAssignedEquipmentDto>
{
    public CreateCarrierAssignedEquipmentValidator()
    {
        RuleFor(x => x.ThirdPartyCarrierId)
            .GreaterThan(0).WithMessage("Debe especificar un transportista permisionario válido.");

        RuleFor(x => x.EconomicNumber)
            .NotEmpty().WithMessage("El número económico del tractor permisionario es obligatorio.");

        RuleFor(x => x.LicensePlate)
            .NotEmpty().WithMessage("Las placas del tractocamión son obligatorias.")
            .MaximumLength(15).WithMessage("Las placas no pueden exceder 15 caracteres.");

        RuleFor(x => x.InsuranceCarrier)
            .NotEmpty().WithMessage("La aseguradora vehicular es obligatoria.");

        RuleFor(x => x.InsurancePolicyNumber)
            .NotEmpty().WithMessage("El número de póliza de seguro vehicular es obligatorio.");

        RuleFor(x => x.InsuranceExpirationDate)
            .GreaterThan(DateTime.UtcNow).WithMessage("La póliza de seguro no puede estar vencida.");

        RuleFor(x => x.DriverFullName)
            .NotEmpty().WithMessage("El nombre completo del operador del permisionario es obligatorio.");

        RuleFor(x => x.Trailer1Plate)
            .NotEmpty().WithMessage("La placa del semirremolque principal es obligatoria.");
    }
}

public class CreateSubcontractedTripAssignmentValidator : AbstractValidator<CreateSubcontractedTripAssignmentDto>
{
    public CreateSubcontractedTripAssignmentValidator()
    {
        RuleFor(x => x.ThirdPartyCarrierId)
            .GreaterThan(0).WithMessage("Debe seleccionar un transportista permisionario válido.");

        RuleFor(x => x.CarrierAssignedEquipmentId)
            .GreaterThan(0).WithMessage("Debe seleccionar el equipo vehicular y operador asignado.");

        RuleFor(x => x.AgreedFreightRate)
            .GreaterThan(0.00m).WithMessage("La tarifa de flete convenida debe ser mayor a cero.");

        RuleFor(x => x.AdvanceFuelAmount)
            .GreaterThanOrEqualTo(0.00m).WithMessage("El anticipo de diésel no puede ser negativo.");

        RuleFor(x => x.AdvanceTollAmount)
            .GreaterThanOrEqualTo(0.00m).WithMessage("El anticipo de casetas no puede ser negativo.");

        RuleFor(x => x.AdvanceCashAmount)
            .GreaterThanOrEqualTo(0.00m).WithMessage("El anticipo en efectivo no puede ser negativo.");

        RuleFor(x => x.OriginCity)
            .NotEmpty().WithMessage("La ciudad de origen es obligatoria.");

        RuleFor(x => x.DestinationCity)
            .NotEmpty().WithMessage("La ciudad de destino es obligatoria.");
    }
}

public class CreateCarrierFreightSettlementValidator : AbstractValidator<CreateCarrierFreightSettlementDto>
{
    public CreateCarrierFreightSettlementValidator()
    {
        RuleFor(x => x.SubcontractedTripAssignmentId)
            .GreaterThan(0).WithMessage("Debe indicar una asignación de viaje válida para liquidar.");

        RuleFor(x => x.ManeuversAndAccessorials)
            .GreaterThanOrEqualTo(0.00m).WithMessage("Las maniobras o conceptos adicionales no pueden ser negativos.");

        RuleFor(x => x.CargoDamageDeduction)
            .GreaterThanOrEqualTo(0.00m).WithMessage("La deducción por daños a carga no puede ser negativa.");
    }
}

public class CreateInvoiceReconciliationValidator : AbstractValidator<CreateInvoiceReconciliationDto>
{
    private static readonly Regex UuidRegex = new(@"^[a-fA-F0-9]{8}-[a-fA-F0-9]{4}-[a-fA-F0-9]{4}-[a-fA-F0-9]{4}-[a-fA-F0-9]{12}$", RegexOptions.Compiled);

    public CreateInvoiceReconciliationValidator()
    {
        RuleFor(x => x.CarrierFreightSettlementId)
            .GreaterThan(0).WithMessage("Debe especificar la liquidación de flete a conciliar.");

        RuleFor(x => x.CfdiUuid)
            .NotEmpty().WithMessage("El UUID fiscal del CFDI es obligatorio.")
            .Matches(UuidRegex).WithMessage("El UUID debe cumplir el formato canónico de 36 caracteres alfanuméricos.");

        RuleFor(x => x.InvoiceTotalAmount)
            .GreaterThan(0.00m).WithMessage("El importe total de la factura del permisionario debe ser mayor a cero.");

        RuleFor(x => x.InvoiceIvaWithheld)
            .GreaterThanOrEqualTo(0.00m).WithMessage("El IVA retenido no puede ser negativo.");
    }
}
