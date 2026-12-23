namespace Vortex.Domain.Policies;

public interface IImssFiscalAuditPolicy
{
        decimal SbcVarianceThresholdMxn { get; }

        bool RequireStrictTaxIdValidation { get; }

        bool EnforceAnnualAdjustmentDeadline { get; }

        int MaximumAllowedLayoutColumns { get; }

        bool RequirePacSignatureVerificationOnIngest { get; }

        int MaxDaysToReconcileSatCancellation { get; }
}
