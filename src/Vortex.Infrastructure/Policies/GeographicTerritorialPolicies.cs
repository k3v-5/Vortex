using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultGeographicTerritorialPolicy : IGeographicTerritorialPolicy
{
    public string GetDefaultCountryCode(int companyId) => "MEX";

    public bool RequirePreciseCoordinatesForDeliveryAddresses(int companyId) => false;

    public bool RequireExecutiveApprovalForCorridorSwitch(int companyId) => false;

    public int GetGeofenceToleranceRadiusMeters(int companyId) => 300;

    public bool EnforceSepomexSettlementValidation(int companyId) => false;

    public bool RequireAllTerrainSuspensionForSevereSoils(int companyId) => false;
}

public class StrictProfileGeographicTerritorialPolicy : IGeographicTerritorialPolicy
{
    public string GetDefaultCountryCode(int companyId) => "MEX";

    public bool RequirePreciseCoordinatesForDeliveryAddresses(int companyId) => true;

    public bool RequireExecutiveApprovalForCorridorSwitch(int companyId) => true;

    public int GetGeofenceToleranceRadiusMeters(int companyId) => 100;

    public bool EnforceSepomexSettlementValidation(int companyId) => true;

    public bool RequireAllTerrainSuspensionForSevereSoils(int companyId) => true;
}
