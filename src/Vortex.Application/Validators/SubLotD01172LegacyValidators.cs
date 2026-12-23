using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

// =================================================================================================
// Sub-lot D-01.172 FluentValidation Validators (PARITY_MATRIX L914-L919)
// =================================================================================================

public class SavePettyCashReplenishmentRequestLegacyRequestValidator : AbstractValidator<SavePettyCashReplenishmentRequestLegacyRequest>
{
    public SavePettyCashReplenishmentRequestLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.MovementFolio).NotEmpty().MaximumLength(40);
        RuleFor(x => x.PettyCashBoxName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.ApplicantName).NotEmpty().MaximumLength(140);
        RuleFor(x => x.VerifiedAmount).GreaterThan(0m);
    }
}

public class SubmitPettyCashReplenishmentRequestsLegacyRequestValidator : AbstractValidator<SubmitPettyCashReplenishmentRequestsLegacyRequest>
{
    public SubmitPettyCashReplenishmentRequestsLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.MovementIds)
            .NotEmpty()
            .WithMessage("No se generó ninguna solicitud porque no seleccionó movimientos.");
        RuleFor(x => x.PaymentMethod).NotEmpty().MaximumLength(40);
    }
}

public class SavePettyCashReplenishmentReleaseLegacyRequestValidator : AbstractValidator<SavePettyCashReplenishmentReleaseLegacyRequest>
{
    public SavePettyCashReplenishmentReleaseLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.ReplenishmentFolio).NotEmpty().MaximumLength(40);
        RuleFor(x => x.PettyCashBoxName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.BeneficiaryName).NotEmpty().MaximumLength(140);
        RuleFor(x => x.Amount).GreaterThan(0m);
    }
}

public class SaveBankLedgerMovementLegacyRequestValidator : AbstractValidator<SaveBankLedgerMovementLegacyRequest>
{
    public SaveBankLedgerMovementLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.AccountCode).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Concept).NotEmpty().MaximumLength(180);
        RuleFor(x => x.WithdrawalAmount).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.DepositAmount).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.MovementDirection).Must(d => d == -1 || d == 1);
    }
}

public class AttachBankStatementPdfLegacyRequestValidator : AbstractValidator<AttachBankStatementPdfLegacyRequest>
{
    public AttachBankStatementPdfLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.AccountCode).NotEmpty().MaximumLength(50);
        RuleFor(x => x.FileName)
            .NotEmpty()
            .Must(f => f.Trim().EndsWith(".pdf", System.StringComparison.OrdinalIgnoreCase))
            .WithMessage("Solo se permiten archivos PDF para el estado de cuenta bancario.");
    }
}

public class SaveInternalYardHostlerMovementLegacyRequestValidator : AbstractValidator<SaveInternalYardHostlerMovementLegacyRequest>
{
    public SaveInternalYardHostlerMovementLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.Folio).NotEmpty().MaximumLength(40);
        RuleFor(x => x.YardName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.TrailerOrContainerCode).NotEmpty().MaximumLength(40);
        RuleFor(x => x.OriginSpot).NotEmpty().MaximumLength(40);
        RuleFor(x => x.DestinationSpot)
            .NotEmpty()
            .MaximumLength(40)
            .Must((req, dest) => !string.Equals(req.OriginSpot.Trim(), dest.Trim(), System.StringComparison.OrdinalIgnoreCase))
            .WithMessage("El cajón destino debe ser diferente al cajón origen.");
    }
}

public class SaveInternationalTransferLegLegacyRequestValidator : AbstractValidator<SaveInternationalTransferLegLegacyRequest>
{
    public SaveInternationalTransferLegLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.OrderId).GreaterThan(0);
        RuleFor(x => x.OriginLocalityId).GreaterThan(0);
        RuleFor(x => x.DestinationLocalityId)
            .GreaterThan(0)
            .NotEqual(x => x.OriginLocalityId)
            .WithMessage("La localidad destino del tramo transfer debe ser distinta al origen.");
        RuleFor(x => x.TransferSegmentId).GreaterThan(0);
    }
}
