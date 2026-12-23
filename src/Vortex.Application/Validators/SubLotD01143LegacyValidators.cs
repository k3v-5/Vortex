using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

// L740 Validators
public class LinkLeaseUnitToInvoiceLegacyRequestValidator : AbstractValidator<LinkLeaseUnitToInvoiceLegacyRequest>
{
    public LinkLeaseUnitToInvoiceLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.VendorInvoiceId).GreaterThan(0);
        RuleFor(x => x.UnitId).GreaterThan(0);
        RuleFor(x => x.LeaseAmount).GreaterThan(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class UnlinkLeaseUnitsFromInvoiceLegacyRequestValidator : AbstractValidator<UnlinkLeaseUnitsFromInvoiceLegacyRequest>
{
    public UnlinkLeaseUnitsFromInvoiceLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.VendorInvoiceId).GreaterThan(0);
        RuleFor(x => x.UnitIds).NotEmpty().WithMessage("Debe seleccionar al menos una unidad.");
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class SendLeaseInvoiceToCxPLegacyRequestValidator : AbstractValidator<SendLeaseInvoiceToCxPLegacyRequest>
{
    public SendLeaseInvoiceToCxPLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.VendorInvoiceId).GreaterThan(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

// L741 Validators
public class LinkFuelLoadToTripBitacorasLegacyRequestValidator : AbstractValidator<LinkFuelLoadToTripBitacorasLegacyRequest>
{
    public LinkFuelLoadToTripBitacorasLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.FuelLoadingEventId).GreaterThan(0);
        RuleFor(x => x.TripAssignmentIds).NotEmpty().WithMessage("Debe seleccionar al menos una bitácora para poder conciliar.");
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class UnlinkFuelLoadTripBitacorasLegacyRequestValidator : AbstractValidator<UnlinkFuelLoadTripBitacorasLegacyRequest>
{
    public UnlinkFuelLoadTripBitacorasLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.FuelLoadingEventId).GreaterThan(0);
        RuleFor(x => x.LinkRecordIds).NotEmpty().WithMessage("Debe seleccionar al menos una bitácora para poder eliminar.");
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

// L742 Validators
public class UpdateFuelLoadLitersOrPriceLegacyRequestValidator : AbstractValidator<UpdateFuelLoadLitersOrPriceLegacyRequest>
{
    public UpdateFuelLoadLitersOrPriceLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.FuelLoadingEventId).GreaterThan(0);
        RuleFor(x => x.NewLiters).GreaterThan(0).WithMessage("Favor de Capturar los litros mayor a 0.");
        RuleFor(x => x.NewUnitPrice).GreaterThan(0).When(x => x.NewUnitPrice.HasValue);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class LinkFuelLoadsToCxPLegacyRequestValidator : AbstractValidator<LinkFuelLoadsToCxPLegacyRequest>
{
    public LinkFuelLoadsToCxPLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.CxPInvoiceId).GreaterThan(0);
        RuleFor(x => x.FuelLoadingEventIds).NotEmpty();
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class UnlinkFuelLoadsFromCxPLegacyRequestValidator : AbstractValidator<UnlinkFuelLoadsFromCxPLegacyRequest>
{
    public UnlinkFuelLoadsFromCxPLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.CxPInvoiceId).GreaterThan(0);
        RuleFor(x => x.FuelLoadingEventIds).NotEmpty();
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

// L743 Validators
public class UpdateFuelInvoiceCommissionLegacyRequestValidator : AbstractValidator<UpdateFuelInvoiceCommissionLegacyRequest>
{
    public UpdateFuelInvoiceCommissionLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.VendorInvoiceId).GreaterThan(0);
        RuleFor(x => x.DiscountAmount).GreaterThanOrEqualTo(0);
        RuleFor(x => x.CommissionAmount).GreaterThanOrEqualTo(0);
        RuleFor(x => x.CommissionVatAmount).GreaterThanOrEqualTo(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class LinkFuelLoadsToVendorInvoiceLegacyRequestValidator : AbstractValidator<LinkFuelLoadsToVendorInvoiceLegacyRequest>
{
    public LinkFuelLoadsToVendorInvoiceLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.VendorInvoiceId).GreaterThan(0);
        RuleFor(x => x.FuelLoadingEventIds).NotEmpty();
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class UnlinkFuelLoadsFromVendorInvoiceLegacyRequestValidator : AbstractValidator<UnlinkFuelLoadsFromVendorInvoiceLegacyRequest>
{
    public UnlinkFuelLoadsFromVendorInvoiceLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.VendorInvoiceId).GreaterThan(0);
        RuleFor(x => x.FuelLoadingEventIds).NotEmpty();
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class SendFuelInvoiceReconciliationToCxPLegacyRequestValidator : AbstractValidator<SendFuelInvoiceReconciliationToCxPLegacyRequest>
{
    public SendFuelInvoiceReconciliationToCxPLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.VendorInvoiceId).GreaterThan(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

// L744 Validators
public class LinkOrUnlinkTollTicketsInvoiceLegacyRequestValidator : AbstractValidator<LinkOrUnlinkTollTicketsInvoiceLegacyRequest>
{
    public LinkOrUnlinkTollTicketsInvoiceLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.VendorInvoiceId).GreaterThan(0);
        RuleFor(x => x.ActionType).Must(a => a == "Inserta" || a == "Elimina")
            .WithMessage("La acción debe ser 'Inserta' o 'Elimina'.");
        RuleFor(x => x.IaveTagTransactionIds).NotEmpty().WithMessage("Debe seleccionar al menos una caseta.");
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class SendTollInvoiceToCxPLegacyRequestValidator : AbstractValidator<SendTollInvoiceToCxPLegacyRequest>
{
    public SendTollInvoiceToCxPLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.VendorInvoiceId).GreaterThan(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

// L745 Validators
public class ReconcileIaveWithInvoiceBatchLegacyRequestValidator : AbstractValidator<ReconcileIaveWithInvoiceBatchLegacyRequest>
{
    public ReconcileIaveWithInvoiceBatchLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.VendorInvoiceId).GreaterThan(0);
        RuleFor(x => x.IaveTagTransactionIds).NotEmpty().WithMessage("Debe seleccionar al menos un cruce IAVE.");
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class UnlinkIaveFromInvoiceLegacyRequestValidator : AbstractValidator<UnlinkIaveFromInvoiceLegacyRequest>
{
    public UnlinkIaveFromInvoiceLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.VendorInvoiceId).GreaterThan(0);
        RuleFor(x => x.IaveTagTransactionIds).NotEmpty();
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class ImportIaveExcelToInvoiceLegacyRequestValidator : AbstractValidator<ImportIaveExcelToInvoiceLegacyRequest>
{
    public ImportIaveExcelToInvoiceLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.VendorInvoiceId).GreaterThan(0);
        RuleFor(x => x.Rows).NotEmpty().WithMessage("Debe incluir al menos una fila del archivo Excel.");
        RuleForEach(x => x.Rows).ChildRules(r =>
        {
            r.RuleFor(i => i.TagNumber).NotEmpty().MaximumLength(60);
            r.RuleFor(i => i.VehicleUnitNumber).NotEmpty().MaximumLength(40);
            r.RuleFor(i => i.CrossingAmount).GreaterThan(0);
        });
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class SendIaveInvoiceToCxPLegacyRequestValidator : AbstractValidator<SendIaveInvoiceToCxPLegacyRequest>
{
    public SendIaveInvoiceToCxPLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.VendorInvoiceId).GreaterThan(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}
