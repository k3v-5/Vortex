using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultFinalMonolithCompletionPolicy : IFinalMonolithCompletionPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.StandardProfileId;
    public int MaxIncidentResolutionHours => 24;
    public decimal CriticalIncidentEscalationDamageMxn => 15000.00m;
    public bool RequiresPhotoEvidenceForCriticalChecklist => true;
    public long MaxDigitalEvidenceFileSizeBytes => 10 * 1024 * 1024; 
    public decimal MaxTravelAdvanceConsolidationMxn => 100000.00m;
    public bool EnforceStrictHazmatValidation => false;
}

public class StrictProfileFinalMonolithCompletionPolicy : IFinalMonolithCompletionPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.SpecializedProfileId;
    public int MaxIncidentResolutionHours => 4;
    public decimal CriticalIncidentEscalationDamageMxn => 8000.00m;
    public bool RequiresPhotoEvidenceForCriticalChecklist => true;
    public long MaxDigitalEvidenceFileSizeBytes => 25 * 1024 * 1024; 
    public decimal MaxTravelAdvanceConsolidationMxn => 50000.00m;
    public bool EnforceStrictHazmatValidation => true;
}
