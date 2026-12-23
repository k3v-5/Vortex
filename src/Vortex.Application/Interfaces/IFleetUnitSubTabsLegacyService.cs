using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public interface IFleetUnitSubTabsLegacyService
{
    Task<Result<UnitLegacyExtendedProfileDto>> GetUnitLegacyExtendedProfileAsync(
        int companyId, int unitId, CancellationToken ct = default);

    Task<Result<UnitLegacyExtendedProfileDto>> SaveUnitLegacyExtendedProfileAsync(
        SaveUnitLegacyExtendedProfileRequest request, string user, CancellationToken ct = default);

    Task<Result<UnitLegacyExtendedProfileDto>> ToggleUnitWorkshopStatusAsync(
        ToggleUnitWorkshopStatusRequest request, string user, CancellationToken ct = default);

    Task<Result<UnitLegacyExtendedProfileDto>> ReactivateBajaUnitLegacyAsync(
        int companyId, int unitId, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<UnitTollCardDto>>> ListUnitTollCardsAsync(
        int companyId, int unitId, CancellationToken ct = default);

    Task<Result<UnitTollCardDto>> SaveUnitTollCardAsync(
        SaveUnitTollCardRequest request, string user, CancellationToken ct = default);

    Task<Result<string>> DeleteUnitTollCardAsync(
        int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<UnitAdditionalInsuranceDto>>> ListUnitAdditionalInsurancesAsync(
        int companyId, int unitId, CancellationToken ct = default);

    Task<Result<UnitAdditionalInsuranceDto>> SaveUnitAdditionalInsuranceAsync(
        SaveUnitAdditionalInsuranceRequest request, string user, CancellationToken ct = default);

    Task<Result<string>> DeleteUnitAdditionalInsuranceAsync(
        int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<UnitGpsDeviceDetailDto>>> ListUnitGpsDetailsAsync(
        int companyId, int unitId, CancellationToken ct = default);

    Task<Result<UnitGpsDeviceDetailDto>> SaveUnitGpsDeviceDetailAsync(
        SaveUnitGpsDeviceDetailRequest request, string user, CancellationToken ct = default);

    Task<Result<string>> DeleteUnitGpsDeviceDetailAsync(
        int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<UnitSatCargoProductDto>>> ListUnitSatCargoProductsAsync(
        int companyId, int unitId, CancellationToken ct = default);

    Task<Result<UnitSatCargoProductDto>> SaveUnitSatCargoProductAsync(
        SaveUnitSatCargoProductRequest request, string user, CancellationToken ct = default);

    Task<Result<string>> DeleteUnitSatCargoProductAsync(
        int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<UnitPerformanceCategoryRateDto>>> ListUnitPerformanceRatesAsync(
        int companyId, int unitId, CancellationToken ct = default);

    Task<Result<UnitPerformanceCategoryRateDto>> SaveUnitPerformanceRateAsync(
        SaveUnitPerformanceCategoryRateRequest request, string user, CancellationToken ct = default);

    Task<Result<string>> DeleteUnitPerformanceRateAsync(
        int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<UnitTravelExpensePolicyDto>>> ListUnitExpensePoliciesAsync(
        int companyId, string? filter = null, CancellationToken ct = default);

    Task<Result<UnitTravelExpensePolicyDto>> GetUnitExpensePolicyByUnitAsync(
        int companyId, int unitId, CancellationToken ct = default);

    Task<Result<IReadOnlyList<UnitTravelExpensePolicyHistoryDto>>> ListUnitExpensePolicyHistoryAsync(
        int companyId, int? unitId = null, int? policyId = null, CancellationToken ct = default);

    Task<Result<UnitTravelExpensePolicyDto>> SaveUnitExpensePolicyAsync(
        SaveUnitTravelExpensePolicyRequest request, string user, CancellationToken ct = default);

    Task<Result<string>> DeleteUnitExpensePolicyAsync(
        int companyId, int policyId, string user, CancellationToken ct = default);
}
