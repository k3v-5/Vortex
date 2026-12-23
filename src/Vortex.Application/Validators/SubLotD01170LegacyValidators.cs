using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

// =================================================================================================
// Sub-lot D-01.170 FluentValidation Validators (PARITY_MATRIX L902-L907)
// =================================================================================================

public class SavePendingDeliverySupportDocLegacyRequestValidator : AbstractValidator<SavePendingDeliverySupportDocLegacyRequest>
{
    public SavePendingDeliverySupportDocLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.SupportDocumentId).GreaterThan(0);
        RuleFor(x => x.BitacoraFolio).NotEmpty().MaximumLength(40);
        RuleFor(x => x.UnitEconomicNumber).NotEmpty().MaximumLength(40);
        RuleFor(x => x.DocumentTypeName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.PendingDocumentCount).GreaterThanOrEqualTo(0);
    }
}

public class SaveFleetWarrantyClaimLegacyRequestValidator : AbstractValidator<SaveFleetWarrantyClaimLegacyRequest>
{
    public SaveFleetWarrantyClaimLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.ClaimFolio).NotEmpty().MaximumLength(40);
        RuleFor(x => x.VehicleVin).NotEmpty().MaximumLength(40);
        RuleFor(x => x.OemManufacturer).NotEmpty().MaximumLength(100);
        RuleFor(x => x.ModelYear).InclusiveBetween(1980, 2100);
        RuleFor(x => x.CurrentKm).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.MileageLimitKm).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.ClaimedAmount).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.ApprovedAmount).GreaterThanOrEqualTo(0m).LessThanOrEqualTo(x => x.ClaimedAmount);
    }
}

public class SavePurchaseOrderMonitorLegacyRequestValidator : AbstractValidator<SavePurchaseOrderMonitorLegacyRequest>
{
    public SavePurchaseOrderMonitorLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.PurchaseOrderFolio).NotEmpty().MaximumLength(40);
        RuleFor(x => x.ProductCode).NotEmpty().MaximumLength(40);
        RuleFor(x => x.ProductName).NotEmpty().MaximumLength(180);
        RuleFor(x => x.SupplierName).NotEmpty().MaximumLength(180);
        RuleFor(x => x.OrderedQuantity).GreaterThan(0m);
        RuleFor(x => x.ReceivedQuantity).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.UnitCostAmount).GreaterThanOrEqualTo(0m);
    }
}

public class SaveYardServiceMonitorLegacyRequestValidator : AbstractValidator<SaveYardServiceMonitorLegacyRequest>
{
    public SaveYardServiceMonitorLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.YardName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.VehicleVin).NotEmpty().MaximumLength(40);
        RuleFor(x => x.ServiceCode).NotEmpty().MaximumLength(40);
        RuleFor(x => x.ServiceTypeName).NotEmpty().MaximumLength(120);
        RuleFor(x => x.FrequencyKm).GreaterThan(0m);
        RuleFor(x => x.CurrentKm).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.Quantity).GreaterThan(0m);
        RuleFor(x => x.UnitPrice).GreaterThanOrEqualTo(0m);
    }
}

public class SaveVendorInvoiceStatusMonitorLegacyRequestValidator : AbstractValidator<SaveVendorInvoiceStatusMonitorLegacyRequest>
{
    public SaveVendorInvoiceStatusMonitorLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.InternalFolio).NotEmpty().MaximumLength(40);
        RuleFor(x => x.InvoiceFolio).NotEmpty().MaximumLength(50);
        RuleFor(x => x.VendorId).GreaterThan(0);
        RuleFor(x => x.VendorRfc).NotEmpty().MinimumLength(12).MaximumLength(13);
        RuleFor(x => x.VendorLegalName).NotEmpty().MaximumLength(180);
        RuleFor(x => x.TotalAmount).GreaterThan(0m);
        RuleFor(x => x.OutstandingBalance).GreaterThanOrEqualTo(0m).LessThanOrEqualTo(x => x.TotalAmount);
    }
}
