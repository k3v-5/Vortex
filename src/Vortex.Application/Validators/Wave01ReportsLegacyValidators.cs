using System;
using System.Linq;
using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class ModifyOrderBillingAmountLegacyRequestValidator
    : AbstractValidator<ModifyOrderBillingAmountLegacyRequest>
{
    public ModifyOrderBillingAmountLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.OrderId).GreaterThan(0);
        RuleFor(x => x.NewFreightRateAmount).GreaterThanOrEqualTo(0m);
    }
}

public class SaveOrderDelayObservationLegacyRequestValidator
    : AbstractValidator<SaveOrderDelayObservationLegacyRequest>
{
    public SaveOrderDelayObservationLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.OrderId).GreaterThan(0);
        RuleFor(x => x.ObservationText).NotEmpty().MaximumLength(1000);
    }
}

public class RecoverCancelledDebitNotePolicyLegacyRequestValidator
    : AbstractValidator<RecoverCancelledDebitNotePolicyLegacyRequest>
{
    public RecoverCancelledDebitNotePolicyLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.DocumentId).GreaterThan(0);
    }
}

public class BatchClientPaymentRepActionLegacyRequestValidator
    : AbstractValidator<BatchClientPaymentRepActionLegacyRequest>
{
    private static readonly string[] AllowedModes = { "STAMP", "CANCEL", "REFRESH_SAT", "REGENERATE_PDF" };

    public BatchClientPaymentRepActionLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.ComplementIds)
            .NotEmpty()
            .WithMessage(x => string.Equals(x.ActionMode, "CANCEL", StringComparison.OrdinalIgnoreCase)
                ? "¡Para Cancelar timbrado es necesario seleccionar por lo menos un Complemento de Pago!"
                : (string.Equals(x.ActionMode, "STAMP", StringComparison.OrdinalIgnoreCase)
                    ? "¡Para timbrar es necesario seleccionar por lo menos un Complemento de Pago!"
                    : "No se seleccionó ningún registro"));
        RuleFor(x => x.ActionMode)
            .NotEmpty()
            .Must(m => AllowedModes.Contains(m.Trim().ToUpperInvariant()))
            .WithMessage("Acción inválida para complemento de pago.");
    }
}
