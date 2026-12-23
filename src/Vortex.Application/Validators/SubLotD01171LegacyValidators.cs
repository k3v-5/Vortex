using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

// =================================================================================================
// Sub-lot D-01.171 FluentValidation Validators (PARITY_MATRIX L908-L913)
// =================================================================================================

public class SavePettyCashMovementAuthLegacyRequestValidator : AbstractValidator<SavePettyCashMovementAuthLegacyRequest>
{
    public SavePettyCashMovementAuthLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.MovementFolio).NotEmpty().MaximumLength(40);
        RuleFor(x => x.PettyCashBoxName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.ApplicantName).NotEmpty().MaximumLength(140);
        RuleFor(x => x.Amount).GreaterThan(0m);
    }
}

public class BatchPettyCashDecisionLegacyRequestValidator : AbstractValidator<BatchPettyCashDecisionLegacyRequest>
{
    public BatchPettyCashDecisionLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.MovementIds)
            .NotEmpty()
            .WithMessage("No hay registros seleccionados para procesar.");
    }
}

public class SavePettyCashVoucherClearanceLegacyRequestValidator : AbstractValidator<SavePettyCashVoucherClearanceLegacyRequest>
{
    public SavePettyCashVoucherClearanceLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.MovementFolio).NotEmpty().MaximumLength(40);
        RuleFor(x => x.PettyCashBoxName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.ApplicantName).NotEmpty().MaximumLength(140);
        RuleFor(x => x.RequestedAmount).GreaterThan(0m);
        RuleFor(x => x.VerifiedAmount).GreaterThanOrEqualTo(0m);
    }
}

public class ExecutePettyCashClearanceActionLegacyRequestValidator : AbstractValidator<ExecutePettyCashClearanceActionLegacyRequest>
{
    private static readonly string[] ValidActions =
        ["ENTREGAR", "TERMINAR", "DEVOLUCION", "DESCONTAR", "DESHACER", "RECHAZAR", "ELIMINAR_POLIZA"];

    public ExecutePettyCashClearanceActionLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.RecordId).GreaterThan(0);
        RuleFor(x => x.ActionName)
            .NotEmpty()
            .Must(a => System.Array.Exists(ValidActions, v => v.Equals(a.Trim(), System.StringComparison.OrdinalIgnoreCase)))
            .WithMessage("Acción de comprobación de caja chica no válida.");
    }
}

public class SavePettyCashDeliveryConfirmationLegacyRequestValidator : AbstractValidator<SavePettyCashDeliveryConfirmationLegacyRequest>
{
    public SavePettyCashDeliveryConfirmationLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.MovementFolio).NotEmpty().MaximumLength(40);
        RuleFor(x => x.PettyCashBoxName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.BeneficiaryName).NotEmpty().MaximumLength(140);
        RuleFor(x => x.Amount).GreaterThan(0m);
    }
}

public class SavePettyCashReplenishmentHistoryLegacyRequestValidator : AbstractValidator<SavePettyCashReplenishmentHistoryLegacyRequest>
{
    public SavePettyCashReplenishmentHistoryLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.MovementFolio).NotEmpty().MaximumLength(40);
        RuleFor(x => x.PettyCashBoxName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.BeneficiaryName).NotEmpty().MaximumLength(140);
        RuleFor(x => x.Amount).GreaterThan(0m);
    }
}

public class SavePettyCashReplenishmentQueueLegacyRequestValidator : AbstractValidator<SavePettyCashReplenishmentQueueLegacyRequest>
{
    public SavePettyCashReplenishmentQueueLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.MovementFolio).NotEmpty().MaximumLength(40);
        RuleFor(x => x.PettyCashBoxName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.BeneficiaryName).NotEmpty().MaximumLength(140);
        RuleFor(x => x.Amount).GreaterThan(0m);
    }
}

public class GeneratePettyCashReplenishmentBatchLegacyRequestValidator : AbstractValidator<GeneratePettyCashReplenishmentBatchLegacyRequest>
{
    public GeneratePettyCashReplenishmentBatchLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.MovementIds)
            .NotEmpty()
            .WithMessage("No se generó ninguna reposición porque no seleccionó movimientos.");
    }
}
