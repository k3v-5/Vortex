using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultSystemAdministrationPolicy : ISystemAdministrationPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.StandardProfileId;
    public string StrategyName => "DefaultStandardAdministration";
    public int PasswordRecoveryTokenExpiryMinutes => 15;
    public int InactivitySessionTimeoutMinutes => 30;
    public int MaxAssignedProfilesPerUser => 3;
    public int DefaultPonderationPointsPerScreen => 5;
    public bool RequireAcknowledgmentForNotices => false;
    public bool EnforceStrictSegregationOfDuties => false;
    public bool EnableDetailedNavigationAudit => true;

    public bool CanUserModifyProfile(string targetProfileLevel, string userProfileLevel)
    {
        if (userProfileLevel == "ADMINISTRADOR") return true;
        if (userProfileLevel == "GERENCIAL" && targetProfileLevel != "ADMINISTRADOR") return true;
        return false;
    }
}

public class StrictProfileSystemAdministrationPolicy : ISystemAdministrationPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.SpecializedProfileId;
    public string StrategyName => "StrictProfileHighSecurityAdministration";
    public int PasswordRecoveryTokenExpiryMinutes => 5;
    public int InactivitySessionTimeoutMinutes => 15;
    public int MaxAssignedProfilesPerUser => 2;
    public int DefaultPonderationPointsPerScreen => 10;
    public bool RequireAcknowledgmentForNotices => true;
    public bool EnforceStrictSegregationOfDuties => true;
    public bool EnableDetailedNavigationAudit => true;

    public bool CanUserModifyProfile(string targetProfileLevel, string userProfileLevel)
    {

        return userProfileLevel == "ADMINISTRADOR";
    }
}
