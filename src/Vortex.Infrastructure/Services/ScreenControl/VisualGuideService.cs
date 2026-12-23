using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Common.Storage;
using Vortex.Application.Features.Authorization;
using Vortex.Application.Features.ScreenControl;
using Vortex.Application.Features.ScreenControl.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services.ScreenControl;

public partial class VisualGuideService : IVisualGuideService
{
    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".png", ".jpg", ".jpeg", ".webp"
    };

    private const long MaxAssetBytes = 10 * 1024 * 1024;

    private readonly VortexDbContext _db;
    private readonly IPermissionService _permissionService;
    private readonly IScreenControlService _screenControlService;
    private readonly IFileStorageService _fileStorage;

    public VisualGuideService(
        VortexDbContext db,
        IPermissionService permissionService,
        IScreenControlService screenControlService,
        IFileStorageService fileStorage)
    {
        _db = db;
        _permissionService = permissionService;
        _screenControlService = screenControlService;
        _fileStorage = fileStorage;
    }

    public async Task<Result<IReadOnlyList<ScreenVisualGuideDto>>> GetApprovedGuidesForScreenAsync(
        int userId,
        int companyId,
        string screenKey,
        bool isSuperAdmin,
        IReadOnlyCollection<string> roles,
        CancellationToken ct = default)
    {
        var flags = await _screenControlService.GetEffectiveFlagsAsync(companyId, ct);
        if (flags.IsSuccess && !flags.Value.VisualGuidesEnabled && !isSuperAdmin)
        {
            return Result<IReadOnlyList<ScreenVisualGuideDto>>.Failure(
                "Las guías visuales están deshabilitadas para esta empresa.",
                "FEATURE_DISABLED");
        }

        var access = await AuthorizeScreenAndResolveRankAsync(userId, companyId, screenKey, isSuperAdmin, roles, ct);
        if (!access.IsSuccess)
        {
            return Result<IReadOnlyList<ScreenVisualGuideDto>>.Failure(access.Error, access.ErrorCode);
        }

        var guides = await _db.ScreenVisualGuides
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Include(g => g.ScreenManifest)
            .Include(g => g.Steps)
            .Where(g => !g.IsDeleted
                && g.IsActive
                && g.ApprovalStatus == VisualGuideApprovalStatuses.Approved
                && (g.CompanyId == 0 || g.CompanyId == companyId)
                && g.ScreenManifest != null
                && !g.ScreenManifest.IsDeleted
                && g.ScreenManifest.ScreenKey == screenKey)
            .OrderByDescending(g => g.CompanyId)
            .ThenBy(g => g.GuideCode)
            .ToListAsync(ct);

        var merged = guides
            .GroupBy(g => g.GuideCode, StringComparer.OrdinalIgnoreCase)
            .Select(grp => grp.FirstOrDefault(x => x.CompanyId == companyId) ?? grp.First())
            .Select(g => MapDto(g, access.Value))
            .ToList();

        return Result<IReadOnlyList<ScreenVisualGuideDto>>.Success(merged);
    }

    public async Task<Result<ScreenVisualGuideDto>> GetGuideByCodeForUserAsync(
        int userId,
        int companyId,
        string guideCode,
        bool isSuperAdmin,
        IReadOnlyCollection<string> roles,
        CancellationToken ct = default)
    {
        var flags = await _screenControlService.GetEffectiveFlagsAsync(companyId, ct);
        if (flags.IsSuccess && !flags.Value.VisualGuidesEnabled && !isSuperAdmin)
        {
            return Result<ScreenVisualGuideDto>.Failure(
                "Las guías visuales están deshabilitadas para esta empresa.",
                "FEATURE_DISABLED");
        }

        var guide = await LoadGuideByCodeAsync(companyId, guideCode, approvedOnly: true, ct);
        if (guide == null || guide.ScreenManifest == null)
        {
            return Result<ScreenVisualGuideDto>.Failure($"Guía visual '{guideCode}' no encontrada.", "NOT_FOUND");
        }

        var access = await AuthorizeScreenAndResolveRankAsync(
            userId, companyId, guide.ScreenManifest.ScreenKey, isSuperAdmin, roles, ct);
        if (!access.IsSuccess)
        {
            return Result<ScreenVisualGuideDto>.Failure(access.Error, access.ErrorCode);
        }

        return Result<ScreenVisualGuideDto>.Success(MapDto(guide, access.Value));
    }

    public async Task<Result<(Stream Stream, string ContentType, string FileName)>> OpenGuideAssetForUserAsync(
        int userId,
        int companyId,
        int guideId,
        bool isSuperAdmin,
        IReadOnlyCollection<string> roles,
        CancellationToken ct = default)
    {
        var guide = await _db.ScreenVisualGuides
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Include(g => g.ScreenManifest)
            .FirstOrDefaultAsync(g => !g.IsDeleted && g.Id == guideId && (g.CompanyId == 0 || g.CompanyId == companyId), ct);

        if (guide == null || guide.ScreenManifest == null)
        {
            return Result<(Stream, string, string)>.Failure($"Guía visual #{guideId} no encontrada.", "NOT_FOUND");
        }

        var access = await AuthorizeScreenAndResolveRankAsync(
            userId, companyId, guide.ScreenManifest.ScreenKey, isSuperAdmin, roles, ct);
        if (!access.IsSuccess)
        {
            return Result<(Stream, string, string)>.Failure(access.Error, access.ErrorCode);
        }

        if (!isSuperAdmin && guide.ApprovalStatus != VisualGuideApprovalStatuses.Approved)
        {
            return Result<(Stream, string, string)>.Failure("La guía visual aún no está aprobada.", "NOT_FOUND");
        }

        string safeFileName = Path.GetFileName(guide.AssetObjectKey);
        if (string.IsNullOrWhiteSpace(safeFileName))
        {
            return Result<(Stream, string, string)>.Failure("Asset de guía inválido.", "NOT_FOUND");
        }

        Stream? stream = await _fileStorage.DownloadAsync(guide.AssetBucket, guide.AssetObjectKey, ct);
        if (stream == null)
        {
            string localPath = Path.Combine(ResolveLocalAssetDirectory(), safeFileName);
            if (File.Exists(localPath))
            {
                stream = File.OpenRead(localPath);
            }
        }

        if (stream == null)
        {
            return Result<(Stream, string, string)>.Failure(
                $"Captura aún no generada para '{guide.ScreenManifest.ScreenKey}'.",
                "NOT_FOUND");
        }

        return Result<(Stream, string, string)>.Success((stream, ResolveImageMime(safeFileName), safeFileName));
    }

    private async Task<Result<int>> AuthorizeScreenAndResolveRankAsync(
        int userId,
        int companyId,
        string screenKey,
        bool isSuperAdmin,
        IReadOnlyCollection<string> roles,
        CancellationToken ct)
    {
        if (isSuperAdmin)
        {
            return Result<int>.Success(ScreenSensitivityLevels.GetRank(ScreenSensitivityLevels.Restricted));
        }

        var manifest = await _db.ScreenManifests
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(m => !m.IsDeleted && m.ScreenKey == screenKey, ct);

        var viewPerm = await _permissionService.HasPermissionAsync(userId, companyId, screenKey, "view", ct);
        var permMatrixRes = await _permissionService.GetUserPermissionsAsync(userId, companyId, ct);
        var permMatrix = (permMatrixRes != null && permMatrixRes.IsSuccess) ? permMatrixRes.Value : null;

        bool hasDirectView = (viewPerm != null && viewPerm.IsSuccess && viewPerm.Value)
            || (permMatrix?.HasPermission(screenKey, "view") ?? false);
        bool hasNodeView = manifest?.MenuNodeId is int nodeId
            && (permMatrix?.HasNodePermission(nodeId, "view") ?? false);

        if (!hasDirectView && !hasNodeView)
        {
            return Result<int>.Failure($"Acceso denegado a guías de '{screenKey}'.", "AUTH-403");
        }

        if (manifest == null || !manifest.IsActive)
        {
            return Result<int>.Failure($"No existe manifiesto activo para '{screenKey}'.", "NOT_FOUND");
        }

        bool canUpdate = (permMatrix?.HasPermission(screenKey, "update") ?? false)
            || (manifest.MenuNodeId is int updNode && (permMatrix?.HasNodePermission(updNode, "update") ?? false));
        bool canExecute = (permMatrix?.HasPermission(screenKey, "execute") ?? false)
            || (manifest.MenuNodeId is int execNode && (permMatrix?.HasNodePermission(execNode, "execute") ?? false));

        string level = ScreenSensitivityResolver.ResolveMaxSensitivity(false, roles, canExecute, canUpdate);
        int callerRank = ScreenSensitivityLevels.GetRank(level);
        int floorRank = ScreenSensitivityLevels.GetRank(manifest.MinSensitivityLevel);
        if (callerRank < floorRank)
        {
            return Result<int>.Failure(
                $"Nivel de sensibilidad insuficiente ({level}) para guías de '{screenKey}' (requiere {manifest.MinSensitivityLevel}).",
                "SENSITIVITY_DENIED");
        }

        return Result<int>.Success(callerRank);
    }

    private async Task<ScreenVisualGuide?> LoadGuideByCodeAsync(int companyId, string guideCode, bool approvedOnly, CancellationToken ct)
    {
        var matches = await _db.ScreenVisualGuides
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Include(g => g.ScreenManifest)
            .Include(g => g.Steps)
            .Where(g => !g.IsDeleted
                && g.IsActive
                && (!approvedOnly || g.ApprovalStatus == VisualGuideApprovalStatuses.Approved)
                && (g.CompanyId == 0 || g.CompanyId == companyId)
                && g.GuideCode == guideCode)
            .OrderByDescending(g => g.CompanyId)
            .ToListAsync(ct);

        return matches.FirstOrDefault(g => g.CompanyId == companyId) ?? matches.FirstOrDefault();
    }

    private static ScreenVisualGuideDto MapDto(ScreenVisualGuide g, int callerRank)
    {
        var activeSteps = g.Steps.Where(s => !s.IsDeleted).OrderBy(s => s.StepOrder).ToList();
        var visibleSteps = activeSteps
            .Where(s => ScreenSensitivityLevels.GetRank(s.SensitivityLevel) <= callerRank)
            .Select(s => new ScreenVisualGuideStepDto(
                s.Id, s.StepOrder, s.DomTargetId, s.TitleEs, s.TitleEn,
                s.InstructionEs, s.InstructionEn,
                s.HotspotXPercent, s.HotspotYPercent, s.HotspotWidthPercent, s.HotspotHeightPercent,
                ScreenSensitivityLevels.Normalize(s.SensitivityLevel)))
            .ToList();

        return new ScreenVisualGuideDto(
            g.Id,
            g.ScreenManifestId,
            g.ScreenManifest?.ScreenKey ?? string.Empty,
            g.ScreenManifest?.TitleEs ?? string.Empty,
            g.CompanyId,
            g.GuideCode,
            g.TitleEs,
            g.TitleEn,
            g.SummaryEs,
            g.SummaryEn,
            $"/api/v1/navigation/screen-control/guides/{g.Id}/asset",
            g.AssetObjectKey,
            g.ViewportWidth,
            g.ViewportHeight,
            g.ApprovalStatus,
            g.ApprovedBy,
            g.ApprovedAtUtc,
            activeSteps.Count - visibleSteps.Count,
            visibleSteps);
    }

    private static string ResolveLocalAssetDirectory()
    {
        var dir = new DirectoryInfo(Directory.GetCurrentDirectory());
        while (dir != null)
        {
            if (Directory.Exists(Path.Combine(dir.FullName, "docs")) &&
                Directory.Exists(Path.Combine(dir.FullName, "src")))
            {
                return Path.Combine(dir.FullName, "docs", "visual-guides", "assets");
            }
            dir = dir.Parent;
        }
        return Path.Combine(AppContext.BaseDirectory, "visual-guides", "assets");
    }

    private static string ResolveImageMime(string fileName) =>
        Path.GetExtension(fileName).ToLowerInvariant() switch
        {
            ".jpg" or ".jpeg" => "image/jpeg",
            ".webp" => "image/webp",
            _ => "image/png"
        };
}
