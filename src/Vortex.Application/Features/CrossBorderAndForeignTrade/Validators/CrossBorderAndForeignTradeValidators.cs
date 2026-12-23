using Vortex.Application.Features.CrossBorderAndForeignTrade.DTOs;
using FluentValidation;

namespace Vortex.Application.Features.CrossBorderAndForeignTrade.Validators;

public class CreateCustomsDeclarationRequestValidator : AbstractValidator<CreateCustomsDeclarationRequest>
{
    public CreateCustomsDeclarationRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
        RuleFor(x => x.DeclarationNumber).NotEmpty().WithMessage("El número de pedimento es obligatorio.")
            .MaximumLength(20).WithMessage("El número de pedimento no puede exceder 20 caracteres.");
        RuleFor(x => x.CustomsOfficeCode).NotEmpty().WithMessage("La clave de aduana SAT es obligatoria.")
            .MaximumLength(10).WithMessage("La clave de aduana no puede exceder 10 caracteres.");
        RuleFor(x => x.CustomsBrokerPatent).NotEmpty().WithMessage("La patente aduanal es obligatoria.")
            .MaximumLength(10).WithMessage("La patente aduanal no puede exceder 10 caracteres.");
        RuleFor(x => x.OperationType).NotEmpty().WithMessage("El tipo de operación (IMPORT/EXPORT) es obligatorio.");
        RuleFor(x => x.CustomsRegimeCode).NotEmpty().WithMessage("El régimen aduanero (A1, IN, etc.) es obligatorio.");
        RuleFor(x => x.ExchangeRate).GreaterThan(0).WithMessage("El tipo de cambio debe ser mayor a 0.");
        RuleFor(x => x.TotalUsdValue).GreaterThanOrEqualTo(0).WithMessage("El valor en USD debe ser mayor o igual a 0.");
        RuleFor(x => x.TotalCustomsValueMxn).GreaterThanOrEqualTo(0).WithMessage("El valor aduana en MXN debe ser mayor o igual a 0.");
    }
}

public class UpdateCustomsDeclarationStatusRequestValidator : AbstractValidator<UpdateCustomsDeclarationStatusRequest>
{
    public UpdateCustomsDeclarationStatusRequestValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0).WithMessage("El identificador del pedimento es obligatorio.");
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
        RuleFor(x => x.NewStatus).NotEmpty().WithMessage("El nuevo estatus del pedimento es obligatorio.");
    }
}

public class CreateTariffClassificationRequestValidator : AbstractValidator<CreateTariffClassificationRequest>
{
    public CreateTariffClassificationRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
        RuleFor(x => x.TariffFractionCode).NotEmpty().WithMessage("La fracción arancelaria es requerida.")
            .MaximumLength(15).WithMessage("La fracción arancelaria no puede exceder 15 caracteres.");
        RuleFor(x => x.SatProductServiceCode).NotEmpty().WithMessage("La clave de producto o servicio SAT es requerida.");
        RuleFor(x => x.SatUnitCode).NotEmpty().WithMessage("La clave de unidad de medida SAT es requerida.");
        RuleFor(x => x.CommercialDescription).NotEmpty().WithMessage("La descripción comercial arancelaria es requerida.")
            .MaximumLength(300).WithMessage("La descripción no puede exceder 300 caracteres.");
        RuleFor(x => x.ImportDutyPercent).GreaterThanOrEqualTo(0).WithMessage("El arancel de importación debe ser mayor o igual a 0.");
        RuleFor(x => x.ExportDutyPercent).GreaterThanOrEqualTo(0).WithMessage("El arancel de exportación debe ser mayor o igual a 0.");
    }
}

public class CreateForeignTradeInvoiceRequestValidator : AbstractValidator<CreateForeignTradeInvoiceRequest>
{
    public CreateForeignTradeInvoiceRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
        RuleFor(x => x.InvoiceFolio).NotEmpty().WithMessage("El folio de factura comercial es requerido.")
            .MaximumLength(50).WithMessage("El folio no puede exceder 50 caracteres.");
        RuleFor(x => x.CustomerTaxId).NotEmpty().WithMessage("El RFC o US Tax ID del cliente es obligatorio.")
            .MaximumLength(50).WithMessage("El Tax ID no puede exceder 50 caracteres.");
        RuleFor(x => x.CustomerName).NotEmpty().WithMessage("El nombre o razón social del cliente es requerido.")
            .MaximumLength(200).WithMessage("El nombre del cliente no puede exceder 200 caracteres.");
        RuleFor(x => x.OperationType).NotEmpty().WithMessage("El tipo de operación exterior es requerido.");
        RuleFor(x => x.IncotermCode).NotEmpty().WithMessage("El Incoterm es requerido.")
            .Length(3).WithMessage("El Incoterm debe contener exactamente 3 letras (ej. CIF, FOB, DDP, DAP, FCA).");
        RuleFor(x => x.ExchangeRate).GreaterThan(0).WithMessage("El tipo de cambio debe ser estrictamente mayor a 0.");
        RuleFor(x => x.TotalAmountUsd).GreaterThan(0).WithMessage("El importe total en USD debe ser mayor a 0.");
    }
}

public class StampForeignTradeInvoiceRequestValidator : AbstractValidator<StampForeignTradeInvoiceRequest>
{
    public StampForeignTradeInvoiceRequestValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0).WithMessage("El identificador de factura es obligatorio.");
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
        RuleFor(x => x.FiscalUuid).NotEmpty().WithMessage("El UUID fiscal asignado por el PAC/SAT es requerido.")
            .MaximumLength(50).WithMessage("El UUID no puede exceder 50 caracteres.");
    }
}

public class CreateCarrierInterchangeRequestValidator : AbstractValidator<CreateCarrierInterchangeRequest>
{
    public CreateCarrierInterchangeRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
        RuleFor(x => x.InterchangeFolio).NotEmpty().WithMessage("El folio de boleta de intercambio es requerido.");
        RuleFor(x => x.EquipmentNumber).NotEmpty().WithMessage("El número de equipo (remolque/chasis) es obligatorio.");
        RuleFor(x => x.EquipmentType).NotEmpty().WithMessage("El tipo de equipo es obligatorio.");
        RuleFor(x => x.EquipmentOwnerCarrier).NotEmpty().WithMessage("El transportista propietario es requerido.");
        RuleFor(x => x.InterchangeType).NotEmpty().WithMessage("El tipo de intercambio (INBOUND/OUTBOUND) es obligatorio.");
        RuleFor(x => x.BridgePortOfEntry).NotEmpty().WithMessage("El puerto fronterizo / puente internacional es requerido.");
    }
}

public class RecordInterchangeDamageRequestValidator : AbstractValidator<RecordInterchangeDamageRequest>
{
    public RecordInterchangeDamageRequestValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0).WithMessage("El identificador de la boleta de intercambio es obligatorio.");
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
        RuleFor(x => x.DamageCount).GreaterThanOrEqualTo(0).WithMessage("El conteo de daños debe ser mayor o igual a 0.");
        RuleFor(x => x.Status).NotEmpty().WithMessage("El nuevo estatus de la boleta es obligatorio.");
    }
}

public class CreateCustomsBrokerAgencyRequestValidator : AbstractValidator<CreateCustomsBrokerAgencyRequest>
{
    public CreateCustomsBrokerAgencyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
        RuleFor(x => x.AgencyCode).NotEmpty().WithMessage("El código de agencia aduanal es requerido.");
        RuleFor(x => x.AgencyTradeName).NotEmpty().WithMessage("El nombre comercial de la agencia es requerido.");
        RuleFor(x => x.LegalName).NotEmpty().WithMessage("La razón social de la agencia es requerida.");
        RuleFor(x => x.TaxId).NotEmpty().WithMessage("El RFC / Tax ID es requerido.");
        RuleFor(x => x.PatentNumber).NotEmpty().WithMessage("El número de patente aduanal es requerido.")
            .MaximumLength(20).WithMessage("La patente aduanal no puede exceder 20 caracteres.");
        RuleFor(x => x.PrincipalBrokerName).NotEmpty().WithMessage("El nombre del agente aduanal titular es obligatorio.");
        RuleFor(x => x.BorderCrossingPort).NotEmpty().WithMessage("El puerto fronterizo principal es requerido.");
        RuleFor(x => x.CreditLimitUsd).GreaterThanOrEqualTo(0).WithMessage("El límite de crédito debe ser mayor o igual a 0.");
    }
}

public class ApplyReceivablePaymentRequestValidator : AbstractValidator<ApplyReceivablePaymentRequest>
{
    public ApplyReceivablePaymentRequestValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0).WithMessage("El identificador de la cuenta por cobrar es obligatorio.");
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
        RuleFor(x => x.PaymentAmountUsd).GreaterThan(0).WithMessage("El importe abonado en USD debe ser estrictamente mayor a 0.");
        RuleFor(x => x.PaymentDateUtc).NotEmpty().WithMessage("La fecha del abono es requerida.");
    }
}

public class CalculateExchangeRateRequestValidator : AbstractValidator<CalculateExchangeRateRequest>
{
    public CalculateExchangeRateRequestValidator()
    {
        RuleFor(x => x.AmountInUsd).GreaterThan(0).WithMessage("El monto en USD debe ser mayor a 0.");
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
    }
}
