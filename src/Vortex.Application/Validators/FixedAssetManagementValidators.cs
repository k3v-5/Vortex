using FluentValidation;
using Vortex.Application.Dtos;
using Vortex.Common;
using Vortex.Common.Validation;

namespace Vortex.Application.Validators;

public class CreateFixedAssetTypeValidator : AbstractValidator<CreateFixedAssetTypeRequest>
{
    public CreateFixedAssetTypeValidator()
    {
        RuleFor(x => x.AssetTypeCode)
            .NotEmpty().WithMessage("El código del tipo de activo es obligatorio.")
            .MaximumLength(50).WithMessage("El código no puede exceder 50 caracteres.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre descriptivo es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre no puede exceder 150 caracteres.");

        RuleFor(x => x.AnnualDepreciationPercentage)
            .GreaterThan(0).WithMessage("El porcentaje anual de depreciación debe ser mayor a 0.")
            .LessThanOrEqualTo(100).WithMessage("El porcentaje anual de depreciación no puede exceder 100%.");

        RuleFor(x => x.UsefulLifeMonths)
            .GreaterThan(0).WithMessage("La vida útil estimada en meses debe ser mayor a 0.");
    }
}

public class CreateFixedAssetInvoiceConceptValidator : AbstractValidator<CreateFixedAssetInvoiceConceptRequest>
{
    public CreateFixedAssetInvoiceConceptValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("La clave del concepto de activo es obligatoria.")
            .MaximumLength(50).WithMessage("La clave no puede exceder 50 caracteres.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre del concepto es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre no puede exceder 150 caracteres.");
    }
}

public class CreateFixedAssetDisposalInvoiceValidator : AbstractValidator<CreateFixedAssetDisposalInvoiceRequest>
{
    public CreateFixedAssetDisposalInvoiceValidator()
    {
        RuleFor(x => x.AssetId)
            .GreaterThan(0).WithMessage("Debe seleccionar un activo fijo válido para enajenar.");

        RuleFor(x => x.BuyerRfc)
            .NotEmpty().WithMessage("El RFC del comprador es obligatorio.")
            .Must(TaxValidationHelper.IsValidRfc).WithMessage("El RFC del comprador no cumple con el formato fiscal oficial del SAT.");

        RuleFor(x => x.BuyerName)
            .NotEmpty().WithMessage("La razón social o nombre del comprador es obligatorio.")
            .MaximumLength(250).WithMessage("El nombre no puede exceder 250 caracteres.");

        RuleFor(x => x.Currency)
            .Must(c => c == "MXN" || c == "USD").WithMessage("La moneda debe ser 'MXN' o 'USD'.");

        RuleFor(x => x.ExchangeRate)
            .GreaterThan(0).WithMessage("El tipo de cambio debe ser mayor a 0.");

        RuleFor(x => x.SalePrice)
            .GreaterThan(0).WithMessage("El precio de venta del activo debe ser mayor a 0.");
    }
}

public class RegisterFixedAssetAcquisitionInvoiceValidator : AbstractValidator<RegisterFixedAssetAcquisitionInvoiceRequest>
{
    public RegisterFixedAssetAcquisitionInvoiceValidator()
    {
        RuleFor(x => x.ProviderInvoiceFolio)
            .NotEmpty().WithMessage("El folio de factura del proveedor es obligatorio.")
            .MaximumLength(50).WithMessage("El folio no puede exceder 50 caracteres.");

        RuleFor(x => x.ProviderRfc)
            .NotEmpty().WithMessage("El RFC del proveedor es obligatorio.")
            .Must(TaxValidationHelper.IsValidRfc).WithMessage("El RFC del proveedor no cumple con el formato fiscal oficial del SAT.");

        RuleFor(x => x.ProviderName)
            .NotEmpty().WithMessage("La razón social del proveedor es obligatoria.")
            .MaximumLength(250).WithMessage("La razón social no puede exceder 250 caracteres.");

        RuleFor(x => x.TotalAmount)
            .GreaterThan(0).WithMessage("El importe total de la factura de activo debe ser mayor a 0.");

        RuleFor(x => x.Currency)
            .Must(c => c == "MXN" || c == "USD").WithMessage("La moneda debe ser 'MXN' o 'USD'.");
    }
}

public class GenerateMonthlyDepreciationValidator : AbstractValidator<GenerateMonthlyDepreciationRequest>
{
    public GenerateMonthlyDepreciationValidator()
    {
        RuleFor(x => x.FiscalYear)
            .InclusiveBetween(2020, 2035).WithMessage("El ejercicio contable debe encontrarse entre 2020 y 2035.");

        RuleFor(x => x.FiscalPeriodMonth)
            .InclusiveBetween(1, 12).WithMessage("El periodo contable mensual debe estar entre 1 y 12.");
    }
}
