using System;
using FluentValidation;
using Vortex.Application.Features.FixedAssets.Dtos;

namespace Vortex.Application.Features.FixedAssets.Validators;

public class CreateOrUpdateAssetValidator : AbstractValidator<CreateOrUpdateAssetPayload>
{
    public CreateOrUpdateAssetValidator()
    {
        RuleFor(x => x.AssetCode)
            .NotEmpty().WithMessage("El código del activo es mandatorio.")
            .MaximumLength(50).WithMessage("El código del activo no puede exceder 50 caracteres.");

        RuleFor(x => x.EconomicNumber)
            .NotEmpty().WithMessage("El número económico de la unidad es mandatorio.")
            .MaximumLength(50).WithMessage("El número económico no puede exceder 50 caracteres.");

        RuleFor(x => x.SerialVinNumber)
            .NotEmpty().WithMessage("El número de serie / VIN es mandatorio.")
            .Length(17).WithMessage("El VIN vehicular debe tener exactamente 17 caracteres.");

        RuleFor(x => x.Brand)
            .NotEmpty().WithMessage("La marca es mandatoria.");

        RuleFor(x => x.Model)
            .NotEmpty().WithMessage("El modelo es mandatorio.");

        RuleFor(x => x.ModelYear)
            .InclusiveBetween(1980, 2035).WithMessage("El año modelo debe ser válido.");

        RuleFor(x => x.AcquisitionCost)
            .GreaterThan(0).WithMessage("El costo de adquisición debe ser mayor a cero.");

        RuleFor(x => x.Currency)
            .NotEmpty().WithMessage("La moneda es mandatoria.")
            .Must(c => c == "MXN" || c == "USD").WithMessage("La moneda debe ser MXN o USD.");
    }
}

public class CreateAssetCategoryValidator : AbstractValidator<CreateAssetCategoryPayload>
{
    public CreateAssetCategoryValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("El código de categoría es mandatorio.")
            .MaximumLength(20).WithMessage("El código de categoría no puede exceder 20 caracteres.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre de la categoría es mandatorio.")
            .MaximumLength(100).WithMessage("El nombre de la categoría no puede exceder 100 caracteres.");

        RuleFor(x => x.AnnualDepreciationRatePercent)
            .InclusiveBetween(0.1m, 100.0m).WithMessage("La tasa anual de depreciación debe estar entre 0.1% y 100%.");
    }
}

public class IngestTelemetryPositionValidator : AbstractValidator<IngestTelemetryPositionPayload>
{
    public IngestTelemetryPositionValidator()
    {
        RuleFor(x => x.AssetId)
            .GreaterThan(0).WithMessage("El ID del activo telemático es requerido.");

        RuleFor(x => x.Latitude)
            .InclusiveBetween(-90.0m, 90.0m).WithMessage("La latitud GPS debe estar en el rango válido [-90, 90].");

        RuleFor(x => x.Longitude)
            .InclusiveBetween(-180.0m, 180.0m).WithMessage("La longitud GPS debe estar en el rango válido [-180, 180].");

        RuleFor(x => x.SpeedKmh)
            .GreaterThanOrEqualTo(0).WithMessage("La velocidad telemática no puede ser negativa.");

        RuleFor(x => x.TelematicsProvider)
            .NotEmpty().WithMessage("El proveedor telemático es mandatorio.");
    }
}

public class RegisterAssetInvoiceValidator : AbstractValidator<RegisterAssetInvoicePayload>
{
    public RegisterAssetInvoiceValidator()
    {
        RuleFor(x => x.InvoiceFolio)
            .NotEmpty().WithMessage("El folio de factura es mandatorio.")
            .MaximumLength(50).WithMessage("El folio de factura no puede exceder 50 caracteres.");

        RuleFor(x => x.FiscalUuid)
            .NotEmpty().WithMessage("El UUID fiscal / folio fiscal es mandatorio.");

        RuleFor(x => x.BeneficiaryName)
            .NotEmpty().WithMessage("El nombre del beneficiario / cliente / proveedor es mandatorio.");

        RuleFor(x => x.BeneficiaryTaxId)
            .NotEmpty().WithMessage("El RFC o Tax ID del beneficiario es mandatorio.");

        RuleFor(x => x.TotalAmount)
            .GreaterThan(0).WithMessage("El total de la factura de activo debe ser mayor a cero.");
    }
}

public class CalculateAssetDepreciationValidator : AbstractValidator<CalculateAssetDepreciationPayload>
{
    public CalculateAssetDepreciationValidator()
    {
        RuleFor(x => x.AssetId)
            .GreaterThan(0).WithMessage("El activo seleccionado es requerido.");

        RuleFor(x => x.FiscalYear)
            .InclusiveBetween(2000, 2050).WithMessage("El ejercicio fiscal debe ser válido.");

        RuleFor(x => x.FiscalMonth)
            .InclusiveBetween(1, 12).WithMessage("El mes fiscal debe estar entre 1 y 12.");
    }
}
