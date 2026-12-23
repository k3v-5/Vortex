using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class SavePricingSystemParameterValueLegacyRequestValidator : AbstractValidator<SavePricingSystemParameterValueLegacyRequest>
{
    public SavePricingSystemParameterValueLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.PricingSystemParameterId).GreaterThan(0);
        RuleFor(x => x.Value).GreaterThan(0m).WithMessage("Ingrese un valor mayor a 0");
        RuleFor(x => x.Reference).MaximumLength(250);
    }
}

public class SavePricingTariffPerKmLegacyRequestValidator : AbstractValidator<SavePricingTariffPerKmLegacyRequest>
{
    public SavePricingTariffPerKmLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.TripTypeId).GreaterThan(0);
        RuleFor(x => x.CargoTypeId).GreaterThan(0);
        RuleFor(x => x.TripModalityId).GreaterThan(0);
        RuleFor(x => x.PricePerKm).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.DriverPayPerKm).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.FixedPay).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.PercentagePay).InclusiveBetween(0m, 100m);
    }
}

public class ProcessVendorInvoicesBatchLegacyRequestValidator : AbstractValidator<ProcessVendorInvoicesBatchLegacyRequest>
{
    public ProcessVendorInvoicesBatchLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.VendorTaxInvoiceIds).NotNull().Must(ids => ids.Count > 0)
            .WithMessage("No se seleccionó ninguna factura para procesar.");
    }
}
