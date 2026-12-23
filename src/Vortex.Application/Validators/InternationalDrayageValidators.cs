using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class CreateDrayageTransferTripDtoValidator : AbstractValidator<CreateDrayageTransferTripDto>
{
    public CreateDrayageTransferTripDtoValidator()
    {
        RuleFor(x => x.TransferType)
            .NotEmpty().WithMessage("El tipo de movimiento transfer es obligatorio.")
            .Must(t => t is "EXPORTACION" or "IMPORTACION" or "CRUCE_LOCAL" or "REEMBARQUE" or "RETORNO_VACIO")
            .WithMessage("Tipo de movimiento transfer inválido.");

        RuleFor(x => x.Requestor)
            .NotEmpty().WithMessage("El nombre de quien solicita el transfer es obligatorio.")
            .MaximumLength(150).WithMessage("El solicitante no puede superar 150 caracteres.");

        RuleFor(x => x.CargoType)
            .NotEmpty().WithMessage("El tipo de carga es obligatorio (CARGADA, VACIA, HAZMAT, SOBREDIMENSIONADA).");

        RuleFor(x => x.TrailerEconomicNumber)
            .NotEmpty().WithMessage("El número económico del remolque/caja es obligatorio.");

        RuleFor(x => x.CustomerId)
            .GreaterThan(0).WithMessage("El cliente asociado debe ser válido.");

        RuleFor(x => x.RateAmount)
            .GreaterThanOrEqualTo(0).WithMessage("La tarifa de flete/transfer debe ser mayor o igual a 0.");

        RuleFor(x => x.ExchangeRate)
            .GreaterThan(0).WithMessage("El tipo de cambio debe ser mayor a 0.");
    }
}

public class UpdateDrayageTransferTripStatusDtoValidator : AbstractValidator<UpdateDrayageTransferTripStatusDto>
{
    public UpdateDrayageTransferTripStatusDtoValidator()
    {
        RuleFor(x => x.NewStatus)
            .NotEmpty().WithMessage("El nuevo estatus es obligatorio.")
            .Must(s => s is "PENDIENTE" or "EN_TRANSITO" or "EN_MODULO_ADUANAL" or "DESADUANADO_VERDE" or "RECONOCIMIENTO_ROJO" or "CRUCE_EXITOSO" or "CANCELADO" or "FALSO_FLETE")
            .WithMessage("Estatus operativo de cruce inválido.");
    }
}

public class CreateInterchangeContractTirDtoValidator : AbstractValidator<CreateInterchangeContractTirDto>
{
    public CreateInterchangeContractTirDtoValidator()
    {
        RuleFor(x => x.InterchangeType)
            .NotEmpty().WithMessage("El tipo de intercambio (ENTREGA / RECEPCION) es obligatorio.");

        RuleFor(x => x.BoxOwnerName)
            .NotEmpty().WithMessage("La línea o propietario del equipo (Swift, JB Hunt, Schneider, etc.) es obligatoria.");

        RuleFor(x => x.TrailerEconomicNumber)
            .NotEmpty().WithMessage("El número económico del remolque es obligatorio.");

        RuleFor(x => x.InterchangeYardLocation)
            .NotEmpty().WithMessage("El patio de intercambio es obligatorio.");

        RuleFor(x => x.CtpatSecuritySealNumber1)
            .NotEmpty().WithMessage("El número de sello de seguridad Seguridad/ISO 17712 es obligatorio.");

        RuleFor(x => x.DailyDemurrageChargeUsd)
            .GreaterThanOrEqualTo(0).WithMessage("La cuota de demora diaria debe ser mayor o igual a 0.");
    }
}

public class CreateCustomsPedimentoRegistrationDtoValidator : AbstractValidator<CreateCustomsPedimentoRegistrationDto>
{
    public CreateCustomsPedimentoRegistrationDtoValidator()
    {
        RuleFor(x => x.PedimentoNumber)
            .NotEmpty().WithMessage("El número de pedimento es obligatorio.")
            .Matches(@"^[0-9\s]{15,21}$").WithMessage("El pedimento debe contener entre 15 y 21 caracteres numéricos según estándar SAT.");

        RuleFor(x => x.CustomsKey)
            .NotEmpty().WithMessage("La clave de pedimento (A1, IN, RT, AF, etc.) es obligatoria.");

        RuleFor(x => x.CustomsPortCode)
            .NotEmpty().WithMessage("La clave de aduana (240, 430, 800, etc.) es obligatoria.");

        RuleFor(x => x.CommercialValueUsd)
            .GreaterThanOrEqualTo(0).WithMessage("El valor comercial en USD debe ser mayor o igual a 0.");
    }
}

public class CreateCrossBorderBridgeTollRecordDtoValidator : AbstractValidator<CreateCrossBorderBridgeTollRecordDto>
{
    public CreateCrossBorderBridgeTollRecordDtoValidator()
    {
        RuleFor(x => x.BridgeName)
            .NotEmpty().WithMessage("El puente internacional es obligatorio.");

        RuleFor(x => x.CrossingDirection)
            .NotEmpty().WithMessage("El sentido de cruce (NORTHBOUND / SOUTHBOUND) es obligatorio.");

        RuleFor(x => x.TollCostUsd)
            .GreaterThan(0).WithMessage("El costo de peaje en USD debe ser mayor a 0.");

        RuleFor(x => x.AxlesCount)
            .InclusiveBetween(2, 9).WithMessage("El número de ejes debe estar entre 2 y 9.");
    }
}

public class GenerateInternationalInvoiceDtoValidator : AbstractValidator<GenerateInternationalInvoiceDto>
{
    public GenerateInternationalInvoiceDtoValidator()
    {
        RuleFor(x => x.DrayageTransferTripId)
            .GreaterThan(0).WithMessage("El viaje de cruce transfer a facturar es obligatorio.");

        RuleFor(x => x.CustomerId)
            .GreaterThan(0).WithMessage("El cliente receptor es obligatorio.");

        RuleFor(x => x.BaseRateUsd)
            .GreaterThan(0).WithMessage("La tarifa base en USD debe ser mayor a 0.");

        RuleFor(x => x.ExchangeRate)
            .GreaterThan(0).WithMessage("El tipo de cambio debe ser mayor a 0.");
    }
}
