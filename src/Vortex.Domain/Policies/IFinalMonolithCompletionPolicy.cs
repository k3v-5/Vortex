namespace Vortex.Domain.Policies;

public interface IFinalMonolithCompletionPolicy
{
    int CompanyId { get; }
    int MaxIncidentResolutionHours { get; }
    decimal CriticalIncidentEscalationDamageMxn { get; }
    bool RequiresPhotoEvidenceForCriticalChecklist { get; }
    long MaxDigitalEvidenceFileSizeBytes { get; }
    decimal MaxTravelAdvanceConsolidationMxn { get; }
    bool EnforceStrictHazmatValidation { get; }
}
