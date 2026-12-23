using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public record UnitReadinessResult(
    bool IsReady,
    string Message,
    IReadOnlyList<string> Issues);

public record CompanyTaxComplianceResult(
    bool IsCompliant,
    string Message,
    IReadOnlyList<string> Issues);

public interface IFleetEnterprisePolicy
{
    UnitReadinessResult ValidateUnitForTrip(Unit unit, DateTime departureDate);
    CompanyTaxComplianceResult ValidateCompanyCompliance(Company company);
}
