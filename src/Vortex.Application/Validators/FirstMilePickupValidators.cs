using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class CreateFirstMilePickupOrderDtoValidator : AbstractValidator<CreateFirstMilePickupOrderDto>
{
    public CreateFirstMilePickupOrderDtoValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
        RuleFor(x => x.PickupFolio).NotEmpty().MaximumLength(50).WithMessage("El folio de recolección es obligatorio.");
        RuleFor(x => x.CustomerId).GreaterThan(0).WithMessage("El identificador de cliente es obligatorio.");
        RuleFor(x => x.CustomerRfc).NotEmpty().Length(12, 13).WithMessage("El RFC de cliente debe tener 12 o 13 caracteres.");
        RuleFor(x => x.CustomerBusinessName).NotEmpty().MaximumLength(250).WithMessage("La razón social del cliente es obligatoria.");
        RuleFor(x => x.OriginAddress).NotEmpty().MaximumLength(300).WithMessage("El domicilio de origen para recolección es obligatorio.");
        RuleFor(x => x.ContactPerson).NotEmpty().MaximumLength(150).WithMessage("La persona de contacto en sitio es obligatoria.");
        RuleFor(x => x.ContactPhone).NotEmpty().MaximumLength(50).WithMessage("El teléfono de contacto es obligatorio.");
        RuleFor(x => x.ServiceAgreedAmount).GreaterThanOrEqualTo(0).WithMessage("El importe convenido debe ser mayor o igual a cero.");
        RuleFor(x => x.Packages).NotEmpty().WithMessage("Debe amparar al menos un paquete o bulto en la recolección.");
        RuleForEach(x => x.Packages).SetValidator(new AddPackageToPickupDtoValidator());
    }
}

public class AddPackageToPickupDtoValidator : AbstractValidator<AddPackageToPickupDto>
{
    public AddPackageToPickupDtoValidator()
    {
        RuleFor(x => x.WaybillTrackingCode).NotEmpty().MaximumLength(50).WithMessage("El número de guía o tracking es obligatorio.");
        RuleFor(x => x.ProductDescription).NotEmpty().MaximumLength(250).WithMessage("La descripción de la mercancía es obligatoria.");
        RuleFor(x => x.QuantityPieces).GreaterThan(0).WithMessage("La cantidad de piezas debe ser mayor a cero.");
        RuleFor(x => x.GrossWeightKg).GreaterThan(0).WithMessage("El peso bruto en kilogramos debe ser mayor a cero.");
        RuleFor(x => x.LengthCm).GreaterThan(0).WithMessage("El largo en cm debe ser mayor a cero.");
        RuleFor(x => x.WidthCm).GreaterThan(0).WithMessage("El ancho en cm debe ser mayor a cero.");
        RuleFor(x => x.HeightCm).GreaterThan(0).WithMessage("El alto en cm debe ser mayor a cero.");
        RuleFor(x => x.DeclaredCommercialValue).GreaterThanOrEqualTo(0).WithMessage("El valor comercial declarado debe ser mayor o igual a cero.");
    }
}

public class CompletePickupOrderDtoValidator : AbstractValidator<CompletePickupOrderDto>
{
    public CompletePickupOrderDtoValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0).WithMessage("El identificador de la orden de recolección es obligatorio.");
        RuleFor(x => x.ReceiverSignatureName).NotEmpty().MaximumLength(150).WithMessage("El nombre de la persona que entrega/firma es obligatorio.");
        RuleFor(x => x.DigitalProofOfDeliveryPodToken).NotEmpty().MaximumLength(100).WithMessage("El token digital POD de prueba de recolección es obligatorio.");
        RuleFor(x => x.CompletedByUser).NotEmpty().MaximumLength(100).WithMessage("El usuario que completa la recolección es obligatorio.");
    }
}

public class CreateCrossDockHubConsolidationDtoValidator : AbstractValidator<CreateCrossDockHubConsolidationDto>
{
    public CreateCrossDockHubConsolidationDtoValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
        RuleFor(x => x.HubManifestFolio).NotEmpty().MaximumLength(50).WithMessage("El folio de manifiesto hub es obligatorio.");
        RuleFor(x => x.SourceHubWarehouseId).GreaterThan(0).WithMessage("El almacén hub de origen es obligatorio.");
        RuleFor(x => x.DestinationHubWarehouseId).GreaterThan(0).WithMessage("El almacén hub de destino es obligatorio.");
        RuleFor(x => x.SortingDockNumber).NotEmpty().MaximumLength(30).WithMessage("El andén de clasificación es obligatorio.");
        RuleFor(x => x.OutboundLoadingDockNumber).NotEmpty().MaximumLength(30).WithMessage("El andén de salida es obligatorio.");
        RuleFor(x => x.TotalConsolidatedPackages).GreaterThan(0).WithMessage("Debe consolidar al menos un paquete.");
        RuleFor(x => x.TotalConsolidatedWeightKg).GreaterThan(0).WithMessage("El peso total consolidado debe ser mayor a cero.");
        RuleFor(x => x.SupervisorEmployeeName).NotEmpty().MaximumLength(150).WithMessage("El nombre del supervisor responsable es obligatorio.");
    }
}

public class ReportPickupIncidentDtoValidator : AbstractValidator<ReportPickupIncidentDto>
{
    public ReportPickupIncidentDtoValidator()
    {
        RuleFor(x => x.FirstMilePickupOrderId).GreaterThan(0).WithMessage("El identificador de orden de recolección es obligatorio.");
        RuleFor(x => x.IncidentFolio).NotEmpty().MaximumLength(50).WithMessage("El folio de incidencia es obligatorio.");
        RuleFor(x => x.ReportedByDriverName).NotEmpty().MaximumLength(150).WithMessage("El nombre del operador reportante es obligatorio.");
        RuleFor(x => x.DetailedDescription).NotEmpty().MaximumLength(500).WithMessage("La descripción detallada de la incidencia es obligatoria.");
        RuleFor(x => x.DelayTimeInMinutes).GreaterThanOrEqualTo(0).WithMessage("El tiempo de demora estimado debe ser mayor o igual a cero.");
    }
}

public class CreatePickupZoneTariffAgreementDtoValidator : AbstractValidator<CreatePickupZoneTariffAgreementDto>
{
    public CreatePickupZoneTariffAgreementDtoValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
        RuleFor(x => x.AgreementCode).NotEmpty().MaximumLength(50).WithMessage("El código del convenio de zona es obligatorio.");
        RuleFor(x => x.ZoneName).NotEmpty().MaximumLength(150).WithMessage("El nombre de la zona es obligatorio.");
        RuleFor(x => x.BasePickupFee).GreaterThanOrEqualTo(0).WithMessage("La tarifa base debe ser mayor o igual a cero.");
        RuleFor(x => x.IncludedWeightBaseKg).GreaterThan(0).WithMessage("El peso base incluido debe ser mayor a cero.");
        RuleFor(x => x.PricePerExcessKg).GreaterThanOrEqualTo(0).WithMessage("El precio por kg excedente debe ser mayor o igual a cero.");
        RuleFor(x => x.FreeWaitTimeMinutes).GreaterThan(0).WithMessage("El tiempo de espera libre debe ser mayor a cero.");
        RuleFor(x => x.DetentionFeePerHour).GreaterThanOrEqualTo(0).WithMessage("La cuota por demora por hora debe ser mayor o igual a cero.");
    }
}

public class UpdateCrossDockStatusDtoValidator : AbstractValidator<UpdateCrossDockStatusDto>
{
    public UpdateCrossDockStatusDtoValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0).WithMessage("El identificador de manifiesto de cross-docking es obligatorio.");
        RuleFor(x => x.UpdatedByUser).NotEmpty().MaximumLength(100).WithMessage("El usuario que actualiza el estatus es obligatorio.");
    }
}

public class CancelFirstMilePickupDtoValidator : AbstractValidator<CancelFirstMilePickupDto>
{
    public CancelFirstMilePickupDtoValidator()
    {
        RuleFor(x => x.CancelledByUser).NotEmpty().MaximumLength(100).WithMessage("El usuario que cancela la orden es obligatorio.");
        RuleFor(x => x.Reason).NotEmpty().MaximumLength(500).WithMessage("El motivo de cancelación es obligatorio.");
    }
}

