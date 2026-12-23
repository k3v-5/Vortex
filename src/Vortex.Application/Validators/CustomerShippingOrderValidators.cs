using System;
using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class CreateShippingOrderRequestValidator : AbstractValidator<CreateShippingOrderRequest>
{
    public CreateShippingOrderRequestValidator()
    {
        RuleFor(x => x.CustomerId)
            .GreaterThan(0).WithMessage("El identificador del cliente debe ser un entero positivo.");

        RuleFor(x => x.CustomerName)
            .NotEmpty().WithMessage("La razón social del cliente es obligatoria.")
            .MaximumLength(200).WithMessage("El nombre del cliente no debe superar 200 caracteres.");

        RuleFor(x => x.OriginLocationName)
            .NotEmpty().WithMessage("El origen de la recolección/embarque es obligatorio.")
            .MaximumLength(200).WithMessage("El origen no debe superar 200 caracteres.");

        RuleFor(x => x.DestinationLocationName)
            .NotEmpty().WithMessage("El destino final de entrega es obligatorio.")
            .MaximumLength(200).WithMessage("El destino no debe superar 200 caracteres.");

        RuleFor(x => x.ScheduledLoadingDate)
            .NotEmpty().WithMessage("La fecha programada de carga es requerida.");

        RuleFor(x => x.ScheduledDeliveryDate)
            .GreaterThanOrEqualTo(x => x.ScheduledLoadingDate)
            .WithMessage("La fecha de entrega programada debe ser posterior o igual a la fecha de carga.");

        RuleFor(x => x.TotalWeightKg)
            .GreaterThan(0).WithMessage("El peso total en kilogramos debe ser mayor a 0.");

        RuleFor(x => x.Currency)
            .Must(c => c == "MXN" || c == "USD")
            .WithMessage("La divisa debe ser MXN o USD.");

        RuleFor(x => x.CargoClassification)
            .NotEmpty().WithMessage("La clasificación de carga es obligatoria.");

        RuleFor(x => x.FreightRateAmount)
            .GreaterThanOrEqualTo(0).WithMessage("La tarifa de flete no puede ser negativa.");
    }
}

public class UpdateShippingOrderRequestValidator : AbstractValidator<UpdateShippingOrderRequest>
{
    public UpdateShippingOrderRequestValidator()
    {
        RuleFor(x => x.OriginLocationName)
            .NotEmpty().WithMessage("El origen es obligatorio.");

        RuleFor(x => x.DestinationLocationName)
            .NotEmpty().WithMessage("El destino es obligatorio.");

        RuleFor(x => x.ScheduledDeliveryDate)
            .GreaterThanOrEqualTo(x => x.ScheduledLoadingDate)
            .WithMessage("La fecha de entrega debe ser posterior o igual a la carga.");

        RuleFor(x => x.TotalWeightKg)
            .GreaterThan(0).WithMessage("El peso debe ser mayor a 0.");

        RuleFor(x => x.Status)
            .NotEmpty().WithMessage("El estatus operativo es obligatorio.");
    }
}

public class CreateCargoItemRequestValidator : AbstractValidator<CreateCargoItemRequest>
{
    public CreateCargoItemRequestValidator()
    {
        RuleFor(x => x.ProductName)
            .NotEmpty().WithMessage("La descripción del producto/mercancía es obligatoria.")
            .MaximumLength(200).WithMessage("La descripción no debe exceder 200 caracteres.");

        RuleFor(x => x.Quantity)
            .GreaterThan(0).WithMessage("La cantidad debe ser mayor a 0.");

        RuleFor(x => x.WeightKg)
            .GreaterThanOrEqualTo(0).WithMessage("El peso no puede ser negativo.");

        RuleFor(x => x.SatProductServiceCode)
            .NotEmpty().WithMessage("La clave SAT de producto/servicio Carta Porte es requerida.")
            .Length(8).WithMessage("La clave de producto SAT debe contener exactamente 8 dígitos.");

        RuleFor(x => x.SatPackagingCode)
            .NotEmpty().WithMessage("La clave de embalaje SAT es obligatoria.");

        RuleFor(x => x.UnitOfMeasure)
            .NotEmpty().WithMessage("La unidad de medida es requerida.");
    }
}

public class AssignVehicleRequestValidator : AbstractValidator<AssignVehicleRequest>
{
    public AssignVehicleRequestValidator()
    {
        RuleFor(x => x.TractorEconomicNumber)
            .NotEmpty().WithMessage("El número económico del tractocamión es obligatorio.")
            .MaximumLength(50).WithMessage("El número económico del tracto no debe superar 50 caracteres.");

        RuleFor(x => x.TrailerEconomicNumber)
            .NotEmpty().WithMessage("El número económico del remolque es obligatorio.")
            .MaximumLength(50).WithMessage("El número económico del remolque no debe superar 50 caracteres.");

        RuleFor(x => x.DriverFullName)
            .NotEmpty().WithMessage("El nombre del operador es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre del operador no debe superar 150 caracteres.");

        RuleFor(x => x.TrailerType)
            .NotEmpty().WithMessage("El tipo de remolque es requerido.");
    }
}

public class IngestEdi204RequestValidator : AbstractValidator<IngestEdi204Request>
{
    public IngestEdi204RequestValidator()
    {
        RuleFor(x => x.PartnerCode)
            .NotEmpty().WithMessage("El código del socio comercial EDI es obligatorio.");

        RuleFor(x => x.ControlNumber)
            .NotEmpty().WithMessage("El número de control de la transacción EDI es obligatorio.");

        RuleFor(x => x.RawEdiPayload)
            .NotEmpty().WithMessage("El contenido RAW de la transacción EDI 204 es obligatorio.");

        RuleFor(x => x.CustomerName)
            .NotEmpty().WithMessage("El nombre del cliente del tender EDI es obligatorio.");
    }
}

public class UploadDocumentAttachmentRequestValidator : AbstractValidator<UploadDocumentAttachmentRequest>
{
    public UploadDocumentAttachmentRequestValidator()
    {
        RuleFor(x => x.DocumentCategory)
            .NotEmpty().WithMessage("La categoría documental es obligatoria.");

        RuleFor(x => x.OriginalFileName)
            .NotEmpty().WithMessage("El nombre original del archivo es obligatorio.");

        RuleFor(x => x.FileContentBase64)
            .NotEmpty().WithMessage("El contenido del archivo codificado en Base64 es requerido.");
    }
}

public class UpsertMachinerySpecRequestValidator : AbstractValidator<UpsertMachinerySpecRequest>
{
    public UpsertMachinerySpecRequestValidator()
    {
        RuleFor(x => x.MachineryType)
            .NotEmpty().WithMessage("El tipo de maquinaria es obligatorio.");

        RuleFor(x => x.Brand)
            .NotEmpty().WithMessage("La marca es requerida.");

        RuleFor(x => x.Model)
            .NotEmpty().WithMessage("El modelo es requerido.");

        RuleFor(x => x.OperatingWeightTons)
            .GreaterThan(0).WithMessage("El peso operativo en toneladas debe ser mayor a 0.");
    }
}
