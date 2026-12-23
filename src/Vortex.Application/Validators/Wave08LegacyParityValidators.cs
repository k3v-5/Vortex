using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public sealed class TerminateWorkerWave08RequestValidator : AbstractValidator<TerminateWorkerWave08Request>
{
    public TerminateWorkerWave08RequestValidator()
    {
        RuleFor(x => x.EmployeeId).GreaterThan(0);
        RuleFor(x => x.TerminationCauseId).GreaterThan(0);
    }
}

public sealed class BulkEnrollSavingsWorkersWave08RequestValidator : AbstractValidator<BulkEnrollSavingsWorkersWave08Request>
{
    public BulkEnrollSavingsWorkersWave08RequestValidator()
    {
        RuleFor(x => x.SavingsCycleId).GreaterThan(0);
        RuleFor(x => x.DefaultDeductionAmount).GreaterThanOrEqualTo(0m);
    }
}

public sealed class QuickCreateBillingBeneficiaryWave08RequestValidator : AbstractValidator<QuickCreateBillingBeneficiaryWave08Request>
{
    public QuickCreateBillingBeneficiaryWave08RequestValidator()
    {
        RuleFor(x => x.LegalName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.TaxId).NotEmpty().MaximumLength(20);
    }
}

public sealed class PettyCashTaxesComputeWave08RequestValidator : AbstractValidator<PettyCashTaxesComputeWave08Request>
{
    public PettyCashTaxesComputeWave08RequestValidator()
    {
        RuleFor(x => x.PettyCashTransactionId).GreaterThan(0);
        RuleFor(x => x.Subtotal).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.VatRate).InclusiveBetween(0m, 1m);
    }
}

public sealed class CancelCreditNoteWave08RequestValidator : AbstractValidator<CancelCreditNoteWave08Request>
{
    public CancelCreditNoteWave08RequestValidator()
    {
        RuleFor(x => x.CreditNoteId).GreaterThan(0);
        RuleFor(x => x.CancellationReasonCode).NotEmpty().MaximumLength(10);
    }
}

public sealed class CancelCfdiWave08RequestValidator : AbstractValidator<CancelCfdiWave08Request>
{
    public CancelCfdiWave08RequestValidator()
    {
        RuleFor(x => x.CfdiDocumentId).GreaterThan(0);
        RuleFor(x => x.CancellationReasonCode).NotEmpty().MaximumLength(10);
    }
}

public sealed class CaptureWorkOrderTaskDatesWave08RequestValidator : AbstractValidator<CaptureWorkOrderTaskDatesWave08Request>
{
    public CaptureWorkOrderTaskDatesWave08RequestValidator()
    {
        RuleFor(x => x.WorkOrderId).GreaterThan(0);
        RuleFor(x => x.WorkOrderTaskId).GreaterThan(0);
    }
}

public sealed class FinalizeTripRouteWave08RequestValidator : AbstractValidator<FinalizeTripRouteWave08Request>
{
    public FinalizeTripRouteWave08RequestValidator()
    {
        RuleFor(x => x.AssignmentOrderId).GreaterThan(0);
    }
}

public sealed class UpdateVinDirectionWave08RequestValidator : AbstractValidator<UpdateVinDirectionWave08Request>
{
    public UpdateVinDirectionWave08RequestValidator()
    {
        RuleFor(x => x.VinIds).NotEmpty();
        RuleFor(x => x.DealershipCode).NotEmpty().MaximumLength(40);
        RuleFor(x => x.DealershipName).NotEmpty().MaximumLength(150);
    }
}

public sealed class QuickCreateTrailerUnitWave08RequestValidator : AbstractValidator<QuickCreateTrailerUnitWave08Request>
{
    public QuickCreateTrailerUnitWave08RequestValidator()
    {
        RuleFor(x => x.EconomicNumber).NotEmpty().MaximumLength(40);
        RuleFor(x => x.SubTypeCode).NotEmpty().MaximumLength(40);
    }
}
