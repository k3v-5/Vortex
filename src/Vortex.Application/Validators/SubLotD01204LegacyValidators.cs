using System;
using System.Linq;
using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class BatchPrintPoliciesLegacyRequestValidator
    : AbstractValidator<BatchPrintPoliciesLegacyRequest>
{
    public BatchPrintPoliciesLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.JournalEntryIds)
            .NotEmpty()
            .WithMessage("Debe seleccionar por lo menos una póliza");
    }
}

public class BatchSettlementOperationLegacyRequestValidator
    : AbstractValidator<BatchSettlementOperationLegacyRequest>
{
    private static readonly string[] AllowedModes = { "STAMP", "CANCEL", "REFRESH_SAT", "REGENERATE_PDF", "EXPORT_ZIP" };

    public BatchSettlementOperationLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.SettlementIds)
            .NotEmpty()
            .WithMessage(x => string.Equals(x.ActionMode, "CANCEL", StringComparison.OrdinalIgnoreCase)
                ? "Seleccione al menos una liquidación para cancelar"
                : "No fue seleccionado ningun archivo!.");
        RuleFor(x => x.ActionMode)
            .NotEmpty()
            .Must(m => AllowedModes.Contains(m.Trim().ToUpperInvariant()))
            .WithMessage("Acción de liquidación inválida.");
    }
}

public class BatchStampPositiveNegativeLegacyRequestValidator
    : AbstractValidator<BatchStampPositiveNegativeLegacyRequest>
{
    public BatchStampPositiveNegativeLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.Items).NotEmpty().WithMessage("Seleccione al menos una liquidación para timbrar.");
        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.RecordId).GreaterThan(0);
            item.RuleFor(i => i.OriginKind)
                .NotEmpty()
                .Must(k => string.Equals(k, "LI", StringComparison.OrdinalIgnoreCase) || string.Equals(k, "GE", StringComparison.OrdinalIgnoreCase))
                .WithMessage("El origen debe ser LI o GE.");
        });
    }
}
