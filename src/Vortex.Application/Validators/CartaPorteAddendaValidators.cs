using System;
using Vortex.Application.Dtos;
using FluentValidation;

namespace Vortex.Application.Validators;

public class CreateCartaPorteDocumentValidator : AbstractValidator<CreateCartaPorteDocumentDto>
{
    public CreateCartaPorteDocumentValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de la empresa debe ser mayor a 0.");
        RuleFor(x => x.Series).NotEmpty().MaximumLength(20).WithMessage("La serie del comprobante es obligatoria.");
        RuleFor(x => x.Folio).NotEmpty().MaximumLength(30).WithMessage("El folio del comprobante es obligatorio.");
        RuleFor(x => x.CustomerBusinessName).NotEmpty().MaximumLength(250).WithMessage("La razón social del cliente es obligatoria.");
        RuleFor(x => x.CustomerRfc)
            .NotEmpty()
            .Matches(@"^[A-Z&Ñ]{3,4}[0-9]{2}(0[1-9]|1[0-2])(0[1-9]|[12][0-9]|3[01])[A-Z0-9]{2}[0-9A]$")
            .WithMessage("El RFC del cliente no cumple con el formato fiscal oficial del SAT.");
        RuleFor(x => x.TotalFreightAmount).GreaterThanOrEqualTo(0).WithMessage("El importe total de flete no puede ser negativo.");
        RuleFor(x => x.VehicleLicensePlate).NotEmpty().WithMessage("La placa del vehículo es obligatoria para la Carta Porte.");
        RuleFor(x => x.DriverFullName).NotEmpty().WithMessage("El nombre del operador es obligatorio.");
        RuleFor(x => x.DriverRfc)
            .NotEmpty()
            .Matches(@"^[A-Z&Ñ]{4}[0-9]{6}[A-Z0-9]{3}$")
            .WithMessage("El RFC del chofer debe tener formato válido de Persona Física.");
    }
}

public class AddCargoItemValidator : AbstractValidator<AddCargoItemDto>
{
    public AddCargoItemValidator()
    {
        RuleFor(x => x.CartaPorteDocumentId).GreaterThan(0).WithMessage("El ID de la Carta Porte es obligatorio.");
        RuleFor(x => x.SatProductServiceCode)
            .NotEmpty()
            .Length(8)
            .Matches(@"^[0-9]{8}$")
            .WithMessage("La clave de producto SAT debe ser numérica de 8 dígitos (c_ClaveProdServCP).");
        RuleFor(x => x.Description).NotEmpty().MaximumLength(500).WithMessage("La descripción de la mercancía es obligatoria.");
        RuleFor(x => x.Quantity).GreaterThan(0).WithMessage("La cantidad debe ser mayor a cero.");
        RuleFor(x => x.WeightInKg).GreaterThan(0).WithMessage("El peso en kilogramos debe ser mayor a 0 kg.");
        
        When(x => x.IsHazardousMaterial, () =>
        {
            RuleFor(x => x.HazardousMaterialKey)
                .NotEmpty()
                .WithMessage("Para materiales peligrosos debe indicarse la clave de material peligroso NOM-002-SCT.");
            RuleFor(x => x.PackagingTypeKey)
                .NotEmpty()
                .WithMessage("Para materiales peligrosos debe especificarse el tipo de embalaje SAT.");
        });
    }
}

public class AddLocationStopValidator : AbstractValidator<AddLocationStopDto>
{
    public AddLocationStopValidator()
    {
        RuleFor(x => x.CartaPorteDocumentId).GreaterThan(0).WithMessage("El ID de la Carta Porte es obligatorio.");
        RuleFor(x => x.LocationIdSat).NotEmpty().Matches(@"^(OR|DE|PA)[0-9]{6}$").WithMessage("El ID de ubicación SAT debe seguir el patrón OR000001 / DE000001.");
        RuleFor(x => x.SenderReceiverRfc)
            .NotEmpty()
            .Matches(@"^[A-Z&Ñ]{3,4}[0-9]{2}(0[1-9]|1[0-2])(0[1-9]|[12][0-9]|3[01])[A-Z0-9]{2}[0-9A]$")
            .WithMessage("El RFC del remitente/destinatario debe ser válido.");
        RuleFor(x => x.PostalCode).NotEmpty().Length(5).Matches(@"^[0-9]{5}$").WithMessage("El código postal debe ser numérico de 5 dígitos.");
        RuleFor(x => x.StateCodeSat).NotEmpty().Length(3).WithMessage("El código del estado SAT debe tener 3 caracteres (ej. NLE, MEX, TAM).");
    }
}

public class AttachCorporateAddendaValidator : AbstractValidator<AttachCorporateAddendaDto>
{
    public AttachCorporateAddendaValidator()
    {
        RuleFor(x => x.CartaPorteDocumentId).GreaterThan(0).WithMessage("El ID de la Carta Porte es obligatorio.");
        RuleFor(x => x.VendorNumber).NotEmpty().WithMessage("El número de proveedor del cliente es obligatorio en la addenda.");
        RuleFor(x => x.PurchaseOrderNumber).NotEmpty().WithMessage("La orden de compra (P.O.) es obligatoria en la addenda.");
    }
}

public class CancelCartaPorteValidator : AbstractValidator<CancelCartaPorteDto>
{
    public CancelCartaPorteValidator()
    {
        RuleFor(x => x.CartaPorteDocumentId).GreaterThan(0).WithMessage("El ID de la Carta Porte es obligatorio.");
        RuleFor(x => x.CancellationReasonCode)
            .NotEmpty()
            .Must(x => x == "01" || x == "02" || x == "03" || x == "04")
            .WithMessage("El motivo de cancelación SAT debe ser 01, 02, 03 o 04.");
        RuleFor(x => x.CancelledBy).NotEmpty().WithMessage("El usuario que cancela es obligatorio.");

        When(x => x.CancellationReasonCode == "01", () =>
        {
            RuleFor(x => x.ReplacementUuid)
                .NotEmpty()
                .Length(36)
                .Matches(@"^[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}$")
                .WithMessage("Para motivo de cancelación 01, el UUID del comprobante que sustituye es obligatorio.");
        });
    }
}

public class ValidateThirdPartyCartaPorteValidator : AbstractValidator<ValidateThirdPartyCartaPorteDto>
{
    public ValidateThirdPartyCartaPorteValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El ID de la empresa es obligatorio.");
        RuleFor(x => x.ProviderRfc)
            .NotEmpty()
            .Matches(@"^[A-Z&Ñ]{3,4}[0-9]{2}(0[1-9]|1[0-2])(0[1-9]|[12][0-9]|3[01])[A-Z0-9]{2}[0-9A]$")
            .WithMessage("El RFC del transportista emisor debe ser válido ante el SAT.");
        RuleFor(x => x.SatUuid)
            .NotEmpty()
            .Length(36)
            .Matches(@"^[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}$")
            .WithMessage("El UUID del CFDI debe ser un GUID estándar de 36 caracteres.");
        RuleFor(x => x.SubtotalFreight).GreaterThan(0).WithMessage("El subtotal del flete debe ser mayor a cero.");
        RuleFor(x => x.VatRetained4).GreaterThanOrEqualTo(0).WithMessage("La retención del 4% de IVA no puede ser negativa.");
    }
}
