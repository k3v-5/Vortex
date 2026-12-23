using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

// L788 Validators
public class SaveCommercialSalesAgreementBrowseLegacyRequestValidator : AbstractValidator<SaveCommercialSalesAgreementBrowseLegacyRequest>
{
    public SaveCommercialSalesAgreementBrowseLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.AgreementCode).NotEmpty().MaximumLength(60);
        RuleFor(x => x.AgreementName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.BusinessUnitName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.ClientName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.OriginName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.DestinationName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.CargoType).NotEmpty().MaximumLength(80);
        RuleFor(x => x.FreightCost).GreaterThanOrEqualTo(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class DeleteCommercialSalesAgreementBrowseLegacyRequestValidator : AbstractValidator<DeleteCommercialSalesAgreementBrowseLegacyRequest>
{
    public DeleteCommercialSalesAgreementBrowseLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.AgreementId).GreaterThan(0);
        RuleFor(x => x.DeletionReason).NotEmpty().MaximumLength(500);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

// L789 Validators
public class UpsertVehicleRouteTariffConfigLegacyRequestValidator : AbstractValidator<UpsertVehicleRouteTariffConfigLegacyRequest>
{
    public UpsertVehicleRouteTariffConfigLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.VehicleCategory).NotEmpty().MaximumLength(80);
        RuleFor(x => x.TripType).NotEmpty().MaximumLength(80);
        RuleFor(x => x.CargoType).NotEmpty().MaximumLength(80);
        RuleFor(x => x.Modality).NotEmpty().MaximumLength(80);
        RuleFor(x => x.ClientName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.PricePerKm).GreaterThanOrEqualTo(0);
        RuleFor(x => x.TripRate).GreaterThanOrEqualTo(0);
        RuleFor(x => x.VehicleUnitRate).GreaterThanOrEqualTo(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class BulkUpdateVehicleRouteTariffLegacyRequestValidator : AbstractValidator<BulkUpdateVehicleRouteTariffLegacyRequest>
{
    public BulkUpdateVehicleRouteTariffLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.ClientName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.PricePerKm).GreaterThanOrEqualTo(0);
        RuleFor(x => x.TripRate).GreaterThanOrEqualTo(0);
        RuleFor(x => x.VehicleUnitRate).GreaterThanOrEqualTo(0);
        RuleFor(x => x.OtherCharge).GreaterThanOrEqualTo(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

// L790 Validators
public class SaveFreightCostQuotationLegacyRequestValidator : AbstractValidator<SaveFreightCostQuotationLegacyRequest>
{
    public SaveFreightCostQuotationLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.ClientId).GreaterThan(0);
        RuleFor(x => x.ClientName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.FreightAmount).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Kilometers).GreaterThanOrEqualTo(0);
        RuleFor(x => x.TractorYieldKmPerLiter).GreaterThanOrEqualTo(0);
        RuleFor(x => x.DieselPricePerLiter).GreaterThanOrEqualTo(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class AddFreightCostQuotationSegmentLegacyRequestValidator : AbstractValidator<AddFreightCostQuotationSegmentLegacyRequest>
{
    public AddFreightCostQuotationSegmentLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.QuotationId).GreaterThan(0);
        RuleFor(x => x.OriginLocationId).GreaterThan(0);
        RuleFor(x => x.OriginName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.DestinationLocationId).GreaterThan(0);
        RuleFor(x => x.DestinationName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

// L791 Validators
public class SaveCrmSalesQuotationLegacyRequestValidator : AbstractValidator<SaveCrmSalesQuotationLegacyRequest>
{
    public SaveCrmSalesQuotationLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.CrmClientId).GreaterThan(0);
        RuleFor(x => x.ClientName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.CurrencyCode).NotEmpty().MaximumLength(20);
        RuleFor(x => x.ExchangeRate).GreaterThan(0);
        RuleFor(x => x.Description).NotEmpty().MaximumLength(500);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class AddCrmSalesQuotationLineLegacyRequestValidator : AbstractValidator<AddCrmSalesQuotationLineLegacyRequest>
{
    public AddCrmSalesQuotationLineLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.QuotationId).GreaterThan(0);
        RuleFor(x => x.ConceptId).GreaterThan(0);
        RuleFor(x => x.ConceptName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.UnitPrice).GreaterThanOrEqualTo(0);
        RuleFor(x => x.IvaRatePercent).InclusiveBetween(0, 100);
        RuleFor(x => x.RetentionRatePercent).InclusiveBetween(0, 100);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

// L792 Validator
public class UpsertWarehouseCriticalStockItemLegacyRequestValidator : AbstractValidator<UpsertWarehouseCriticalStockItemLegacyRequest>
{
    public UpsertWarehouseCriticalStockItemLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.WarehouseCode).NotEmpty().MaximumLength(60);
        RuleFor(x => x.WarehouseName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.ProductFamily).NotEmpty().MaximumLength(120);
        RuleFor(x => x.ProductCode).NotEmpty().MaximumLength(60);
        RuleFor(x => x.ProductName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.CurrentStock).GreaterThanOrEqualTo(0);
        RuleFor(x => x.MinStock).GreaterThanOrEqualTo(0);
        RuleFor(x => x.MaxStock).GreaterThanOrEqualTo(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

// L793 Validator
public class UpsertVendorPortalAccountLegacyRequestValidator : AbstractValidator<UpsertVendorPortalAccountLegacyRequest>
{
    public UpsertVendorPortalAccountLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.SupplierId).GreaterThan(0);
        RuleFor(x => x.SupplierName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.PortalUsername).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Password).NotEmpty().MinimumLength(6).MaximumLength(120);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}
