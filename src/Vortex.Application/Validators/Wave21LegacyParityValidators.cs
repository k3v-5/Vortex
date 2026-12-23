using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public sealed class CommercialBillingGroupOrRuleWave21RequestValidator : AbstractValidator<CommercialBillingGroupOrRuleWave21Request>
{
    public CommercialBillingGroupOrRuleWave21RequestValidator()
    {
        RuleFor(x => x.ActionType).NotEmpty().MaximumLength(30);
        RuleFor(x => x.RecordId).NotNull().GreaterThan(0)
            .When(x => string.Equals(x.ActionType, "DELETE", StringComparison.OrdinalIgnoreCase))
            .WithMessage("Debe Seleccionar un registro a eliminar!.");
        RuleFor(x => x.Code).NotEmpty().MaximumLength(60);
    }
}

public sealed class FleetOdometerUnitStatusTeamWave21RequestValidator : AbstractValidator<FleetOdometerUnitStatusTeamWave21Request>
{
    public FleetOdometerUnitStatusTeamWave21RequestValidator()
    {
        RuleFor(x => x.ActionType).NotEmpty().MaximumLength(40);
        RuleFor(x => x.SelectedRecordId).NotNull().GreaterThan(0)
            .When(x => string.Equals(x.ActionType, "DELETE_STATUS", StringComparison.OrdinalIgnoreCase))
            .WithMessage("Debe Seleccionar un registro a eliminar!.");
    }
}

public sealed class TireAssignmentInspectionWave21RequestValidator : AbstractValidator<TireAssignmentInspectionWave21Request>
{
    public TireAssignmentInspectionWave21RequestValidator()
    {
        RuleFor(x => x.UnitId).GreaterThan(0);
        RuleFor(x => x.TireSerialCode).NotEmpty().MaximumLength(60);
    }
}

public sealed class SavingsFundWorkerContributionWave21RequestValidator : AbstractValidator<SavingsFundWorkerContributionWave21Request>
{
    public SavingsFundWorkerContributionWave21RequestValidator()
    {
        RuleFor(x => x.WorkerId).GreaterThan(0);
        RuleFor(x => x.ContributionAmount).GreaterThan(0m);
    }
}

public sealed class TreasuryAdvancesPaymentsBalanceWave21RequestValidator : AbstractValidator<TreasuryAdvancesPaymentsBalanceWave21Request>
{
    public TreasuryAdvancesPaymentsBalanceWave21RequestValidator()
    {
        RuleFor(x => x.BankAccountId).GreaterThan(0);
        RuleFor(x => x.Amount).GreaterThan(0m);
        RuleFor(x => x.ReferenceFolio).NotEmpty().MaximumLength(80);
    }
}

public sealed class InvoiceBeneficiaryStampingWave21RequestValidator : AbstractValidator<InvoiceBeneficiaryStampingWave21Request>
{
    public InvoiceBeneficiaryStampingWave21RequestValidator()
    {
        RuleFor(x => x.BeneficiaryId).GreaterThan(0);
        RuleFor(x => x.BeneficiaryName).NotEmpty().MaximumLength(150);
    }
}
