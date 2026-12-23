using System.Text.RegularExpressions;
using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

// L764 Validator
public class SaveUserDynamicWebControlRuleLegacyRequestValidator : AbstractValidator<SaveUserDynamicWebControlRuleLegacyRequest>
{
    public SaveUserDynamicWebControlRuleLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.TargetUserId).GreaterThan(0).WithMessage("Selecciona un usuario para continuar.");
        RuleFor(x => x.TargetUserLogin).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Module).NotEmpty().MaximumLength(120);
        RuleFor(x => x.ComponentType).NotEmpty().MaximumLength(80);
        RuleFor(x => x.ComponentId).NotEmpty().MaximumLength(120);
        RuleFor(x => x.ComponentProperty).NotEmpty().MaximumLength(80);
        RuleFor(x => x.PropertyDataType)
            .Must(t => t == "string" || t == "boolean")
            .WithMessage("El tipo de propiedad debe ser 'string' o 'boolean'.");
        RuleFor(x => x.ComponentValue)
            .Must(v => bool.TryParse(v, out _))
            .When(x => x.PropertyDataType == "boolean")
            .WithMessage("Para propiedades booleanas, el valor debe ser true o false.");
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

// L765 Validator (legacy regex ^[a-zA-Z0-9\s\-_\|\.áéíóúÁÉÍÓÚñÑ]+$ & max 200 chars)
public class SaveCompanyDownloadFileNamePolicyLegacyRequestValidator : AbstractValidator<SaveCompanyDownloadFileNamePolicyLegacyRequest>
{
    private static readonly Regex AllowedFileNameRegex = new(@"^[a-zA-Z0-9\s\-_\|\.áéíóúÁÉÍÓÚñÑ]+$", RegexOptions.Compiled);

    public SaveCompanyDownloadFileNamePolicyLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
        ApplyPatternRules(RuleFor(x => x.InvoiceFileName));
        ApplyPatternRules(RuleFor(x => x.CreditNoteFileName));
        ApplyPatternRules(RuleFor(x => x.DebitNoteFileName));
        ApplyPatternRules(RuleFor(x => x.PaymentsFileName));
        ApplyPatternRules(RuleFor(x => x.ActiveBillingReportFileName));
        RuleForEach(x => x.DynamicDocuments).ChildRules(doc =>
        {
            doc.RuleFor(d => d.DocumentId).GreaterThan(0);
            doc.RuleFor(d => d.DocumentName).NotEmpty().MaximumLength(150);
            ApplyPatternRules(doc.RuleFor(d => d.FileNamePattern));
        }).When(x => x.DynamicDocuments != null);
    }

    private static void ApplyPatternRules<T>(IRuleBuilderInitial<T, string?> rule)
    {
        rule.Must(v => string.IsNullOrWhiteSpace(v) || v.Trim().Length <= 200)
            .WithMessage("supera la longitud máxima de 200 caracteres.")
            .Must(v => string.IsNullOrWhiteSpace(v) || AllowedFileNameRegex.IsMatch(v.Trim()))
            .WithMessage("contiene caracteres no permitidos (solo letras, números, espacios, -, _, ., |).");
    }
}

// L766 Validator
public class ConfirmFuelChargeLegacyRequestValidator : AbstractValidator<ConfirmFuelChargeLegacyRequest>
{
    public ConfirmFuelChargeLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.VoucherId).GreaterThan(0).WithMessage("El vale no existe");
        RuleFor(x => x.FuelType)
            .NotEmpty()
            .Must(t => t.ToUpperInvariant() is "DIESEL" or "UREA" or "GAS")
            .WithMessage("Tipo de combustible inválido (DIESEL, UREA o GAS).");
        RuleFor(x => x.UnitNumber).NotEmpty().MaximumLength(60);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

// L767 Validators
public class UpsertWorkshopAppointmentConfirmationLegacyRequestValidator : AbstractValidator<UpsertWorkshopAppointmentConfirmationLegacyRequest>
{
    public UpsertWorkshopAppointmentConfirmationLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.AppointmentFolio).NotEmpty().MaximumLength(60);
        RuleFor(x => x.UnitNumber).NotEmpty().MaximumLength(60);
        RuleFor(x => x.WorkshopName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class ProcessWorkshopAppointmentConfirmationsLegacyRequestValidator : AbstractValidator<ProcessWorkshopAppointmentConfirmationsLegacyRequest>
{
    public ProcessWorkshopAppointmentConfirmationsLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.AppointmentIds).NotEmpty().WithMessage("Seleccione al menos una cita para confirmar");
        RuleFor(x => x.Action)
            .NotEmpty()
            .Must(a => a.Trim().ToUpperInvariant() is "CONFIRMAR" or "RECHAZAR")
            .WithMessage("Acción inválida. Debe ser CONFIRMAR o RECHAZAR.");
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

// L768 Validators
public class UpsertMixturePreparationLegacyRequestValidator : AbstractValidator<UpsertMixturePreparationLegacyRequest>
{
    public UpsertMixturePreparationLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.MixtureFolio).NotEmpty().MaximumLength(60);
        RuleFor(x => x.FormulaPreparer).NotEmpty().MaximumLength(150);
        RuleFor(x => x.ScheduledQuantity).GreaterThan(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class FinalizeMixturePreparationLegacyRequestValidator : AbstractValidator<FinalizeMixturePreparationLegacyRequest>
{
    public FinalizeMixturePreparationLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.MixtureId).GreaterThan(0);
        RuleFor(x => x.ConfirmedQuantity).GreaterThan(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

// L769 Validator
public class UpsertSupplierPaymentConfirmationLegacyRequestValidator : AbstractValidator<UpsertSupplierPaymentConfirmationLegacyRequest>
{
    public UpsertSupplierPaymentConfirmationLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.SupplierName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.InvoiceNumber).NotEmpty().MaximumLength(60);
        RuleFor(x => x.Subtotal).GreaterThanOrEqualTo(0);
        RuleFor(x => x.TotalAmount).GreaterThanOrEqualTo(0);
        RuleFor(x => x.PaidAmount).GreaterThanOrEqualTo(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}
