namespace Vortex.Domain.Policies;

public interface ISystemAdministrationPolicy
{
    int CompanyId { get; }
    string StrategyName { get; }
    int PasswordRecoveryTokenExpiryMinutes { get; }
    int InactivitySessionTimeoutMinutes { get; }
    int MaxAssignedProfilesPerUser { get; }
    int DefaultPonderationPointsPerScreen { get; }
    bool RequireAcknowledgmentForNotices { get; }
    bool EnforceStrictSegregationOfDuties { get; }
    bool EnableDetailedNavigationAudit { get; }
    bool CanUserModifyProfile(string targetProfileLevel, string userProfileLevel);
}
