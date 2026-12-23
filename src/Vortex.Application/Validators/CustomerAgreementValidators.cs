using System;
using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class CreateCustomerCommercialAgreementDtoValidator : AbstractValidator<CreateCustomerCommercialAgreementDto>
{
    public CreateCustomerCommercialAgreementDtoValidator()
    {
        RuleFor(x => x.CustomerId)
            .GreaterThan(0).WithMessage("El identificador del cliente debe ser un entero positivo.");

        RuleFor(x => x.CustomerName)
            .NotEmpty().WithMessage("La razón social o nombre comercial del cliente es obligatoria.")
            .MaximumLength(200).WithMessage("El nombre del cliente no debe exceder 200 caracteres.");

        RuleFor(x => x.CustomerRfc)
            .NotEmpty().WithMessage("El RFC del cliente es obligatorio.")
            .Length(12, 13).WithMessage("El RFC debe contener entre 12 y 13 caracteres alfanuméricos.");

        RuleFor(x => x.EffectiveStartDate)
            .NotEmpty().WithMessage("La fecha de inicio de vigencia es obligatoria.");

        RuleFor(x => x.ExpirationDate)
            .GreaterThan(x => x.EffectiveStartDate)
            .WithMessage("La fecha de vencimiento debe ser posterior a la fecha de inicio.");

        RuleFor(x => x.Currency)
            .Must(c => c == "MXN" || c == "USD")
            .WithMessage("La divisa del convenio debe ser MXN o USD.");

        RuleFor(x => x.BillingCycleDays)
            .InclusiveBetween(1, 180).WithMessage("Los días de crédito/ciclo de facturación deben estar entre 1 y 180 días.");

        RuleFor(x => x.CreditLimitMxn)
            .GreaterThanOrEqualTo(0).WithMessage("El límite de crédito no puede ser negativo.");
    }
}

public class AuthorizeCustomerCommercialAgreementDtoValidator : AbstractValidator<AuthorizeCustomerCommercialAgreementDto>
{
    public AuthorizeCustomerCommercialAgreementDtoValidator()
    {
        RuleFor(x => x.AgreementId)
            .GreaterThan(0).WithMessage("El identificador del convenio es obligatorio.");

        RuleFor(x => x.AuthorizerUsername)
            .NotEmpty().WithMessage("El nombre del usuario autorizador es obligatorio.")
            .MaximumLength(60).WithMessage("El usuario autorizador no debe superar 60 caracteres.");
    }
}

public class CreateAgreementRouteTariffDtoValidator : AbstractValidator<CreateAgreementRouteTariffDto>
{
    public CreateAgreementRouteTariffDtoValidator()
    {
        RuleFor(x => x.AgreementId)
            .GreaterThan(0).WithMessage("El identificador del convenio es obligatorio.");

        RuleFor(x => x.RouteCode)
            .NotEmpty().WithMessage("El código de ruta es obligatorio.")
            .MaximumLength(50).WithMessage("El código de ruta no debe superar 50 caracteres.");

        RuleFor(x => x.OriginName)
            .NotEmpty().WithMessage("El origen de la ruta es obligatorio.")
            .MaximumLength(120).WithMessage("El origen no debe superar 120 caracteres.");

        RuleFor(x => x.DestinationName)
            .NotEmpty().WithMessage("El destino de la ruta es obligatorio.")
            .MaximumLength(120).WithMessage("El destino no debe superar 120 caracteres.");

        RuleFor(x => x.DistanceKm)
            .GreaterThan(0).WithMessage("La distancia en kilómetros debe ser mayor a cero.");

        RuleFor(x => x.BaseFreightRate)
            .GreaterThan(0).WithMessage("La tarifa base de flete debe ser un monto positivo.");

        RuleFor(x => x.FuelSurchargePercentage)
            .InclusiveBetween(0, 100).WithMessage("El porcentaje de sobrecargo por combustible (FSC) debe estar entre 0% y 100%.");

        RuleFor(x => x.EmptyReturnPercentage)
            .InclusiveBetween(0, 100).WithMessage("El porcentaje de retorno en vacío debe estar entre 0% y 100%.");

        RuleFor(x => x.DirectOperatingCostMxn)
            .GreaterThanOrEqualTo(0).WithMessage("El costo operativo directo no puede ser negativo.");

        RuleFor(x => x.EquipmentCategory)
            .NotEmpty().WithMessage("La categoría de equipo (caja seca, refrigerado, full) es obligatoria.");
    }
}

public class CreatePartnerCarrierAgreementDtoValidator : AbstractValidator<CreatePartnerCarrierAgreementDto>
{
    public CreatePartnerCarrierAgreementDtoValidator()
    {
        RuleFor(x => x.PartnerId)
            .GreaterThan(0).WithMessage("El identificador del aliado transportista debe ser positivo.");

        RuleFor(x => x.PartnerName)
            .NotEmpty().WithMessage("El nombre del aliado es obligatorio.")
            .MaximumLength(200).WithMessage("El nombre del aliado no debe superar 200 caracteres.");

        RuleFor(x => x.PartnerRfc)
            .NotEmpty().WithMessage("El RFC del aliado es obligatorio.")
            .Length(12, 13).WithMessage("El RFC del aliado debe contener entre 12 y 13 caracteres.");

        RuleFor(x => x.AgreementType)
            .NotEmpty().WithMessage("El tipo de convenio de aliado es obligatorio.");

        RuleFor(x => x.CommissionPercentage)
            .InclusiveBetween(0, 50).WithMessage("La comisión institucional debe oscilar entre 0% y 50%.");

        RuleFor(x => x.RetentionPercentage)
            .InclusiveBetween(0, 20).WithMessage("La retención fiscal debe oscilar entre 0% y 20%.");

        RuleFor(x => x.MaxAdvancePercentage)
            .InclusiveBetween(0, 100).WithMessage("El porcentaje máximo de anticipo debe estar entre 0% y 100%.");

        RuleFor(x => x.PaymentTermDays)
            .InclusiveBetween(0, 90).WithMessage("El plazo de pago debe situarse entre 0 y 90 días.");
    }
}

public class CreateDifferentialRateTariffDtoValidator : AbstractValidator<CreateDifferentialRateTariffDto>
{
    public CreateDifferentialRateTariffDtoValidator()
    {
        RuleFor(x => x.AgreementId)
            .GreaterThan(0).WithMessage("El identificador del convenio es obligatorio.");

        RuleFor(x => x.RouteTariffId)
            .GreaterThan(0).WithMessage("El identificador de la tarifa de ruta es obligatorio.");

        RuleFor(x => x.MinWeightTons)
            .GreaterThanOrEqualTo(0).WithMessage("El peso mínimo en toneladas no puede ser negativo.");

        RuleFor(x => x.MaxWeightTons)
            .GreaterThan(x => x.MinWeightTons).WithMessage("El peso máximo debe superar el peso mínimo.");

        RuleFor(x => x.DifferentialRatePerKm)
            .GreaterThanOrEqualTo(0).WithMessage("La tasa diferencial por kilómetro no puede ser negativa.");

        RuleFor(x => x.ActiveToDate)
            .GreaterThanOrEqualTo(x => x.ActiveFromDate).WithMessage("La fecha de fin de vigencia debe ser posterior o igual a la de inicio.");
    }
}

public class CreateB1FreightSettlementDtoValidator : AbstractValidator<CreateB1FreightSettlementDto>
{
    public CreateB1FreightSettlementDtoValidator()
    {
        RuleFor(x => x.PartnerAgreementId)
            .GreaterThan(0).WithMessage("El identificador del convenio del aliado es obligatorio.");

        RuleFor(x => x.PartnerId)
            .GreaterThan(0).WithMessage("El identificador del aliado es obligatorio.");

        RuleFor(x => x.PartnerName)
            .NotEmpty().WithMessage("El nombre del aliado es obligatorio.");

        RuleFor(x => x.WaybillFolio)
            .NotEmpty().WithMessage("El folio de la carta porte / embarque es obligatorio.");

        RuleFor(x => x.SubtotalMxn)
            .GreaterThan(0).WithMessage("El subtotal del flete debe ser un monto positivo.");

        RuleFor(x => x.IvaPercentage)
            .InclusiveBetween(0, 30).WithMessage("La tasa de IVA debe estar entre 0% y 30%.");

        RuleFor(x => x.RetentionPercentage)
            .InclusiveBetween(0, 20).WithMessage("La tasa de retención debe estar entre 0% y 20%.");

        RuleFor(x => x.DieselAdvanceMxn)
            .GreaterThanOrEqualTo(0).WithMessage("El anticipo de diésel no puede ser negativo.");

        RuleFor(x => x.TollAdvanceMxn)
            .GreaterThanOrEqualTo(0).WithMessage("El anticipo de casetas no puede ser negativo.");
    }
}

public class AuthorizeB1SettlementDtoValidator : AbstractValidator<AuthorizeB1SettlementDto>
{
    public AuthorizeB1SettlementDtoValidator()
    {
        RuleFor(x => x.SettlementId)
            .GreaterThan(0).WithMessage("El identificador de liquidación es obligatorio.");

        RuleFor(x => x.AuthorizerUsername)
            .NotEmpty().WithMessage("El usuario autorizador es obligatorio.");

        RuleFor(x => x.CxPInvoiceUuid)
            .NotEmpty().WithMessage("El UUID / Folio fiscal de la factura de cuentas por pagar (CXP) es obligatorio.");
    }
}
