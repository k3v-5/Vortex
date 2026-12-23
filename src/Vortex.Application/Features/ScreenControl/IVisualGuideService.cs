using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.ScreenControl.DTOs;
using Vortex.Common.Results;

namespace Vortex.Application.Features.ScreenControl;

/// <summary>
/// Manages interactive visual walkthrough guides, step sensitivity filtering, approval workflow, and protected image streams.
/// </summary>
public interface IVisualGuideService
{
    Task<Result<IReadOnlyList<ScreenVisualGuideDto>>> GetApprovedGuidesForScreenAsync(
        int userId,
        int companyId,
        string screenKey,
        bool isSuperAdmin,
        IReadOnlyCollection<string> roles,
        CancellationToken ct = default);

    Task<Result<ScreenVisualGuideDto>> GetGuideByCodeForUserAsync(
        int userId,
        int companyId,
        string guideCode,
        bool isSuperAdmin,
        IReadOnlyCollection<string> roles,
        CancellationToken ct = default);

    Task<Result<(Stream Stream, string ContentType, string FileName)>> OpenGuideAssetForUserAsync(
        int userId,
        int companyId,
        int guideId,
        bool isSuperAdmin,
        IReadOnlyCollection<string> roles,
        CancellationToken ct = default);

    Task<Result<IReadOnlyList<ScreenVisualGuideDto>>> ListGuidesForAdminAsync(
        int companyId,
        string? screenKey,
        CancellationToken ct = default);

    Task<Result<ScreenVisualGuideDto>> UpsertGuideAsync(
        int companyId,
        string screenKey,
        UpsertVisualGuideRequest request,
        string actorUsername,
        CancellationToken ct = default);

    Task<Result<ScreenVisualGuideDto>> SetGuideApprovalAsync(
        int companyId,
        int guideId,
        string approvalStatus,
        string actorUsername,
        CancellationToken ct = default);

    Task<Result<string>> UploadGuideAssetAsync(
        int companyId,
        string screenKey,
        Stream fileStream,
        string fileName,
        string contentType,
        string actorUsername,
        CancellationToken ct = default);
}
