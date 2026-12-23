using System.Linq;
using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

// L746 Validators
public class LinkManeuverVouchersToInvoiceLegacyRequestValidator : AbstractValidator<LinkManeuverVouchersToInvoiceLegacyRequest>
{
    public LinkManeuverVouchersToInvoiceLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.VendorInvoiceId).GreaterThan(0);
        RuleFor(x => x.Vouchers).NotEmpty().WithMessage("Debe seleccionar al menos un vale.");
        RuleForEach(x => x.Vouchers).ChildRules(v =>
        {
            v.RuleFor(i => i.ManeuverVoucherId).GreaterThan(0);
            v.RuleFor(i => i.ManeuverAmount).GreaterThan(0);
        });
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class UnlinkManeuverVouchersFromInvoiceLegacyRequestValidator : AbstractValidator<UnlinkManeuverVouchersFromInvoiceLegacyRequest>
{
    public UnlinkManeuverVouchersFromInvoiceLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.VendorInvoiceId).GreaterThan(0);
        RuleFor(x => x.ManeuverVoucherIds).NotEmpty().WithMessage("Debe seleccionar al menos un vale.");
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class SendManeuverInvoiceToCxPLegacyRequestValidator : AbstractValidator<SendManeuverInvoiceToCxPLegacyRequest>
{
    public SendManeuverInvoiceToCxPLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.VendorInvoiceId).GreaterThan(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

// L747 Validators
public class LinkConsignmentExitsToInvoiceLegacyRequestValidator : AbstractValidator<LinkConsignmentExitsToInvoiceLegacyRequest>
{
    public LinkConsignmentExitsToInvoiceLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.VendorInvoiceId).GreaterThan(0);
        RuleFor(x => x.Exits).NotEmpty().WithMessage("Debe seleccionar al menos una salida de almacen.");
        RuleForEach(x => x.Exits).ChildRules(e =>
        {
            e.RuleFor(i => i.WarehouseExitId).GreaterThan(0);
            e.RuleFor(i => i.Quantity).GreaterThan(0);
            e.RuleFor(i => i.ExitAmount).GreaterThan(0);
        });
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class UnlinkConsignmentExitsFromInvoiceLegacyRequestValidator : AbstractValidator<UnlinkConsignmentExitsFromInvoiceLegacyRequest>
{
    public UnlinkConsignmentExitsFromInvoiceLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.VendorInvoiceId).GreaterThan(0);
        RuleFor(x => x.WarehouseExitIds).NotEmpty().WithMessage("Debe seleccionar al menos una salida de almacen.");
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class SendConsignmentExitInvoiceToCxPLegacyRequestValidator : AbstractValidator<SendConsignmentExitInvoiceToCxPLegacyRequest>
{
    public SendConsignmentExitInvoiceToCxPLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.VendorInvoiceId).GreaterThan(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

// L748 Validators
public class LinkYardManeuverVouchersToInvoiceLegacyRequestValidator : AbstractValidator<LinkYardManeuverVouchersToInvoiceLegacyRequest>
{
    public LinkYardManeuverVouchersToInvoiceLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.VendorInvoiceId).GreaterThan(0);
        RuleFor(x => x.Vouchers).NotEmpty().WithMessage("Debe seleccionar al menos un vale.");
        RuleForEach(x => x.Vouchers).ChildRules(v =>
        {
            v.RuleFor(i => i.YardVoucherId).GreaterThan(0);
            v.RuleFor(i => i.VoucherTotalAmount).GreaterThan(0);
        });
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class UnlinkYardManeuverVouchersFromInvoiceLegacyRequestValidator : AbstractValidator<UnlinkYardManeuverVouchersFromInvoiceLegacyRequest>
{
    public UnlinkYardManeuverVouchersFromInvoiceLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.VendorInvoiceId).GreaterThan(0);
        RuleFor(x => x.YardVoucherIds).NotEmpty().WithMessage("Debe seleccionar al menos un Vale.");
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class SendYardManeuverVoucherInvoiceToCxPLegacyRequestValidator : AbstractValidator<SendYardManeuverVoucherInvoiceToCxPLegacyRequest>
{
    public SendYardManeuverVoucherInvoiceToCxPLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.VendorInvoiceId).GreaterThan(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

// L749 Validators
public class LinkPermitCarrierTripsToInvoiceLegacyRequestValidator : AbstractValidator<LinkPermitCarrierTripsToInvoiceLegacyRequest>
{
    public LinkPermitCarrierTripsToInvoiceLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.VendorInvoiceId).GreaterThan(0);
        RuleFor(x => x.Trips).NotEmpty().WithMessage("Debe seleccionar al menos un Viaje.");
        RuleForEach(x => x.Trips).ChildRules(t =>
        {
            t.RuleFor(i => i.TripBitacoraId).GreaterThan(0);
            t.RuleFor(i => i.TripTotalAmount).GreaterThan(0);
        });
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class UnlinkPermitCarrierTripsFromInvoiceLegacyRequestValidator : AbstractValidator<UnlinkPermitCarrierTripsFromInvoiceLegacyRequest>
{
    public UnlinkPermitCarrierTripsFromInvoiceLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.VendorInvoiceId).GreaterThan(0);
        RuleFor(x => x.TripBitacoraIds).NotEmpty().WithMessage("Debe seleccionar al menos un Viaje.");
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

// L750 Validators
public class SaveUserWhatsAppRuleGroupLegacyRequestValidator : AbstractValidator<SaveUserWhatsAppRuleGroupLegacyRequest>
{
    public SaveUserWhatsAppRuleGroupLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.TargetUserId).GreaterThan(0);
        RuleFor(x => x.TargetUsername).NotEmpty().MaximumLength(100);
        RuleFor(x => x.RuleCode).NotEmpty().MaximumLength(80);
        RuleFor(x => x.WhatsAppGroupId)
            .NotEmpty().WithMessage("El idGrupoWhatsApp no puede estar vacío y debe tener como máximo 100 caracteres.")
            .MaximumLength(100).WithMessage("El idGrupoWhatsApp no puede estar vacío y debe tener como máximo 100 caracteres.");
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

// L751 Validators
public class UpsertBeneficiaryCfdiXmlConfigLegacyRequestValidator : AbstractValidator<UpsertBeneficiaryCfdiXmlConfigLegacyRequest>
{
    public UpsertBeneficiaryCfdiXmlConfigLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.BeneficiaryId).GreaterThan(0);
        RuleFor(x => x.BeneficiaryName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.BeneficiaryRfc).NotEmpty().MaximumLength(20);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class ToggleBeneficiaryCfdiXmlNodeParamLegacyRequestValidator : AbstractValidator<ToggleBeneficiaryCfdiXmlNodeParamLegacyRequest>
{
    private static readonly string[] AllowedXmlParams = ["HabilitarConfiguracion", "Localidad", "Colonia"];

    public ToggleBeneficiaryCfdiXmlNodeParamLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.ConfigId).GreaterThan(0);
        RuleFor(x => x.BeneficiaryId).GreaterThan(0);
        RuleFor(x => x.ParameterName)
            .Must(p => AllowedXmlParams.Contains(p))
            .WithMessage("El parámetro debe ser HabilitarConfiguracion, Localidad o Colonia.");
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}
