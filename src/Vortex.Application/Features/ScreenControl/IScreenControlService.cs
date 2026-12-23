using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.ScreenControl.DTOs;
using Vortex.Common.Results;

namespace Vortex.Application.Features.ScreenControl;

/// <summary>
/// Manages per-screen control manifests, user sensitivity filtering, and hybrid per-company feature flags.
/// </summary>
public interface IScreenControlService
{
    Task<Result<EffectiveScreenManifestDto>> GetEffectiveManifestForUserAsync(
        int userId,
        int companyId,
        string screenKey,
        bool isSuperAdmin,
        IReadOnlyCollection<string> roles,
        CancellationToken ct = default);

    Task<Result<EffectiveFeatureFlagsDto>> GetEffectiveFlagsAsync(
        int companyId,
        CancellationToken ct = default);

    Task<Result<IReadOnlyList<ScreenManifestSummaryDto>>> GetAllManifestSummariesAsync(
        int companyId,
        CancellationToken ct = default);

    Task<Result<ScreenManifestDetailDto>> GetManifestDetailForAdminAsync(
        int companyId,
        string screenKey,
        CancellationToken ct = default);

    Task<Result<ScreenManifestDetailDto>> UpsertManifestAsync(
        int companyId,
        string screenKey,
        UpsertScreenManifestRequest request,
        string actorUsername,
        CancellationToken ct = default);

    Task<Result<IReadOnlyList<TenantFeatureFlagDto>>> GetFlagsForAdminAsync(
        int companyId,
        CancellationToken ct = default);

    Task<Result<TenantFeatureFlagDto>> UpsertFlagAsync(
        int targetCompanyId,
        string flagKey,
        UpsertTenantFeatureFlagRequest request,
        string actorUsername,
        CancellationToken ct = default);

    Task<Result<bool>> DeleteTenantFlagOverrideAsync(
        int companyId,
        string flagKey,
        string actorUsername,
        CancellationToken ct = default);
}
