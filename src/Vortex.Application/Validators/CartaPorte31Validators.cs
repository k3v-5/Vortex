using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class CreateCartaPorteComprobanteDtoValidator : AbstractValidator<CreateCartaPorteComprobanteDto>
{
    public CreateCartaPorteComprobanteDtoValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa emisora es obligatoria.");
        RuleFor(x => x.TipoComprobante).Must(t => t == "I" || t == "T").WithMessage("El tipo de comprobante debe ser 'I' (Ingreso) o 'T' (Traslado).");
        RuleFor(x => x.CustomerId).GreaterThan(0).WithMessage("El cliente es obligatorio.");
        RuleFor(x => x.CustomerRfc).NotEmpty().Length(12, 13).WithMessage("El RFC del cliente debe tener entre 12 y 13 caracteres.");
        RuleFor(x => x.CustomerLegalName).NotEmpty().MaximumLength(250).WithMessage("La razón social del cliente es obligatoria.");
        RuleFor(x => x.OriginLocationName).NotEmpty().MaximumLength(200).WithMessage("El origen del traslado es obligatorio.");
        RuleFor(x => x.DestinationLocationName).NotEmpty().MaximumLength(200).WithMessage("El destino del traslado es obligatorio.");
        RuleFor(x => x.TotalDistanceKm).GreaterThanOrEqualTo(0).WithMessage("La distancia total debe ser mayor o igual a cero.");
        RuleFor(x => x.TotalWeightKg).GreaterThan(0).WithMessage("El peso total debe ser mayor a 0 kg.");
        RuleFor(x => x.TractorUnitCode).NotEmpty().WithMessage("El tractocamión económico es obligatorio.");
        RuleFor(x => x.TractorLicensePlate).NotEmpty().WithMessage("La placa del tractocamión es obligatoria.");
        RuleFor(x => x.DriverFullName).NotEmpty().WithMessage("El nombre del operador conductor es obligatorio.");
        RuleFor(x => x.DriverFederalLicense).NotEmpty().WithMessage("La licencia federal del operador es obligatoria.");
        RuleFor(x => x.CivilLiabilityInsurer).NotEmpty().WithMessage("La aseguradora de responsabilidad civil es obligatoria según la SCT.");
        RuleFor(x => x.CivilLiabilityPolicyNumber).NotEmpty().WithMessage("El número de póliza de responsabilidad civil es obligatorio.");
        RuleFor(x => x.Subtotal).GreaterThanOrEqualTo(0).WithMessage("El subtotal debe ser mayor o igual a cero.");
    }
}

public class UpdateCartaPorteStatusDtoValidator : AbstractValidator<UpdateCartaPorteStatusDto>
{
    public UpdateCartaPorteStatusDtoValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0).WithMessage("El ID del comprobante es obligatorio.");
        RuleFor(x => x.NewStatus).IsInEnum().WithMessage("El nuevo estatus debe ser válido.");
        RuleFor(x => x.UpdatedByUser).NotEmpty().WithMessage("El usuario que actualiza es obligatorio.");
    }
}

public class AddCartaPorteLocationDtoValidator : AbstractValidator<AddCartaPorteLocationDto>
{
    public AddCartaPorteLocationDtoValidator()
    {
        RuleFor(x => x.CartaPorteComprobanteId).GreaterThan(0).WithMessage("El ID del comprobante es obligatorio.");
        RuleFor(x => x.LocationName).NotEmpty().MaximumLength(200).WithMessage("El nombre de la ubicación es obligatorio.");
        RuleFor(x => x.RfcRemitenteDestinatario).NotEmpty().Length(12, 13).WithMessage("El RFC de remitente/destinatario debe tener 12 o 13 caracteres.");
        RuleFor(x => x.PostalCode).NotEmpty().Length(5).WithMessage("El código postal debe tener exactamente 5 dígitos.");
        RuleFor(x => x.State).NotEmpty().WithMessage("El estado es obligatorio.");
        RuleFor(x => x.City).NotEmpty().WithMessage("La ciudad o localidad es obligatoria.");
        RuleFor(x => x.StreetAddress).NotEmpty().WithMessage("La dirección o calle es obligatoria.");
        RuleFor(x => x.DistanceKmFromPrevious).GreaterThanOrEqualTo(0).WithMessage("La distancia debe ser mayor o igual a cero.");
    }
}

public class AddCartaPorteStretchDtoValidator : AbstractValidator<AddCartaPorteStretchDto>
{
    public AddCartaPorteStretchDtoValidator()
    {
        RuleFor(x => x.CartaPorteComprobanteId).GreaterThan(0).WithMessage("El ID del comprobante es obligatorio.");
        RuleFor(x => x.OriginLocationName).NotEmpty().WithMessage("El origen del tramo es obligatorio.");
        RuleFor(x => x.DestinationLocationName).NotEmpty().WithMessage("El destino del tramo es obligatorio.");
        RuleFor(x => x.DistanceKm).GreaterThan(0).WithMessage("La distancia del tramo debe ser mayor a 0 km.");
        RuleFor(x => x.ExpectedTollCostMxn).GreaterThanOrEqualTo(0).WithMessage("El costo de casetas esperado debe ser mayor o igual a cero.");
    }
}

public class AddCartaPorteGoodItemDtoValidator : AbstractValidator<AddCartaPorteGoodItemDto>
{
    public AddCartaPorteGoodItemDtoValidator()
    {
        RuleFor(x => x.CartaPorteComprobanteId).GreaterThan(0).WithMessage("El ID del comprobante es obligatorio.");
        RuleFor(x => x.SatProductServiceCode).NotEmpty().Length(8).WithMessage("La clave de producto o servicio SAT debe contener exactamente 8 dígitos.");
        RuleFor(x => x.Description).NotEmpty().MaximumLength(300).WithMessage("La descripción de la mercancía es obligatoria.");
        RuleFor(x => x.Quantity).GreaterThan(0).WithMessage("La cantidad debe ser mayor a 0.");
        RuleFor(x => x.SatUnitCode).NotEmpty().WithMessage("La clave de unidad SAT es obligatoria.");
        RuleFor(x => x.WeightKg).GreaterThan(0).WithMessage("El peso en kg de la mercancía debe ser mayor a 0.");
        RuleFor(x => x.PackagingTypeSat).NotEmpty().WithMessage("La clave de embalaje SAT es obligatoria.");
        When(x => x.IsHazardousMaterial, () =>
        {
            RuleFor(x => x.HazMatCode).NotEmpty().WithMessage("Para mercancías peligrosas, el código ONU HazMat es obligatorio.");
        });
    }
}

public class StampCartaPorteDtoValidator : AbstractValidator<StampCartaPorte31Dto>
{
    public StampCartaPorteDtoValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0).WithMessage("El ID del comprobante a timbrar es obligatorio.");
        RuleFor(x => x.StampedByUser).NotEmpty().WithMessage("El usuario que ejecuta el timbrado es obligatorio.");
    }
}

public class CancelCartaPorteDtoValidator : AbstractValidator<CancelCartaPorte31Dto>
{
    public CancelCartaPorteDtoValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0).WithMessage("El ID del comprobante a cancelar es obligatorio.");
        RuleFor(x => x.CancellationReasonCode).Must(c => c == "01" || c == "02" || c == "03" || c == "04")
            .WithMessage("El motivo de cancelación SAT debe ser '01', '02', '03' o '04'.");
        When(x => x.CancellationReasonCode == "01", () =>
        {
            RuleFor(x => x.ReplacementUuid).NotEmpty().WithMessage("Para motivo de cancelación '01', el UUID de sustitución es obligatorio.");
        });
        RuleFor(x => x.CancelledByUser).NotEmpty().WithMessage("El usuario que cancela es obligatorio.");
    }
}

public class ReorderCartaPorteStretchesDtoValidator : AbstractValidator<ReorderCartaPorteStretchesDto>
{
    public ReorderCartaPorteStretchesDtoValidator()
    {
        RuleFor(x => x.CartaPorteComprobanteId).GreaterThan(0).WithMessage("El ID del comprobante es obligatorio.");
        RuleFor(x => x.StretchIdsInOrder).NotEmpty().WithMessage("La lista ordenada de IDs de tramos no puede estar vacía.");
    }
}
