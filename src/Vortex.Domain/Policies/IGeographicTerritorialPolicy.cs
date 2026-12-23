namespace Vortex.Domain.Policies;

public interface IGeographicTerritorialPolicy
{
        string GetDefaultCountryCode(int companyId);

        bool RequirePreciseCoordinatesForDeliveryAddresses(int companyId);

        bool RequireExecutiveApprovalForCorridorSwitch(int companyId);

        int GetGeofenceToleranceRadiusMeters(int companyId);

        bool EnforceSepomexSettlementValidation(int companyId);

        bool RequireAllTerrainSuspensionForSevereSoils(int companyId);
}
