using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.ScreenControl.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services.ScreenControl;

public partial class VisualGuideService
{
    public async Task<Result<IReadOnlyList<ScreenVisualGuideDto>>> ListGuidesForAdminAsync(
        int companyId,
        string? screenKey,
        CancellationToken ct = default)
    {
        var query = _db.ScreenVisualGuides
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Include(g => g.ScreenManifest)
            .Include(g => g.Steps)
            .Where(g => !g.IsDeleted && (g.CompanyId == 0 || g.CompanyId == companyId));

        if (!string.IsNullOrWhiteSpace(screenKey))
        {
            string trimmed = screenKey.Trim();
            query = query.Where(g => g.ScreenManifest != null && g.ScreenManifest.ScreenKey == trimmed);
        }

        var items = await query
            .OrderBy(g => g.ScreenManifest != null ? g.ScreenManifest.MenuNodeId : int.MaxValue)
            .ThenByDescending(g => g.CompanyId)
            .ThenBy(g => g.GuideCode)
            .ToListAsync(ct);

        return Result<IReadOnlyList<ScreenVisualGuideDto>>.Success(
            items.Select(g => MapDto(g, callerRank: 3)).ToList());
    }

    public async Task<Result<ScreenVisualGuideDto>> UpsertGuideAsync(
        int companyId,
        string screenKey,
        UpsertVisualGuideRequest request,
        string actorUsername,
        CancellationToken ct = default)
    {
        var manifest = await _db.ScreenManifests
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(m => !m.IsDeleted && m.ScreenKey == screenKey, ct);

        if (manifest == null)
        {
            return Result<ScreenVisualGuideDto>.Failure($"Manifiesto '{screenKey}' no encontrado.", "NOT_FOUND");
        }

        var guide = await _db.ScreenVisualGuides
            .IgnoreQueryFilters()
            .Include(g => g.Steps)
            .FirstOrDefaultAsync(g => g.ScreenManifestId == manifest.Id
                && g.CompanyId == companyId
                && g.GuideCode == request.GuideCode.Trim(), ct);

        if (guide == null)
        {
            guide = new ScreenVisualGuide
            {
                ScreenManifestId = manifest.Id,
                CompanyId = companyId,
                GuideCode = request.GuideCode.Trim(),
                CreatedBy = actorUsername
            };
            await _db.ScreenVisualGuides.AddAsync(guide, ct);
        }

        guide.IsDeleted = false;
        guide.TitleEs = request.TitleEs.Trim();
        guide.TitleEn = request.TitleEn.Trim();
        guide.SummaryEs = request.SummaryEs.Trim();
        guide.SummaryEn = string.IsNullOrWhiteSpace(request.SummaryEn) ? request.SummaryEs.Trim() : request.SummaryEn.Trim();
        guide.AssetBucket = "visual-guides";
        guide.AssetObjectKey = string.IsNullOrWhiteSpace(request.AssetObjectKey)
            ? $"{manifest.ScreenKey}.png"
            : Path.GetFileName(request.AssetObjectKey.Trim());
        guide.ViewportWidth = request.ViewportWidth;
        guide.ViewportHeight = request.ViewportHeight;
        guide.ApprovalStatus = string.IsNullOrWhiteSpace(request.ApprovalStatus)
            ? VisualGuideApprovalStatuses.Draft
            : request.ApprovalStatus.Trim().ToUpperInvariant();
        if (guide.ApprovalStatus == VisualGuideApprovalStatuses.Approved)
        {
            guide.ApprovedBy = actorUsername;
            guide.ApprovedAtUtc = DateTime.UtcNow;
        }
        guide.IsActive = true;
        guide.UpdatedBy = actorUsername;

        SyncSteps(guide, request.Steps, actorUsername);
        await _db.SaveChangesAsync(ct);
        guide.ScreenManifest = manifest;

        return Result<ScreenVisualGuideDto>.Success(MapDto(guide, callerRank: 3));
    }

    public async Task<Result<ScreenVisualGuideDto>> SetGuideApprovalAsync(
        int companyId,
        int guideId,
        string approvalStatus,
        string actorUsername,
        CancellationToken ct = default)
    {
        var guide = await _db.ScreenVisualGuides
            .IgnoreQueryFilters()
            .Include(g => g.ScreenManifest)
            .Include(g => g.Steps)
            .FirstOrDefaultAsync(g => !g.IsDeleted && g.Id == guideId && (g.CompanyId == 0 || g.CompanyId == companyId), ct);

        if (guide == null)
        {
            return Result<ScreenVisualGuideDto>.Failure($"Guía visual #{guideId} no encontrada.", "NOT_FOUND");
        }

        string normalized = approvalStatus.Trim().ToUpperInvariant();
        guide.ApprovalStatus = normalized;
        if (normalized == VisualGuideApprovalStatuses.Approved)
        {
            guide.ApprovedBy = actorUsername;
            guide.ApprovedAtUtc = DateTime.UtcNow;
        }
        guide.UpdatedBy = actorUsername;

        await _db.SaveChangesAsync(ct);
        return Result<ScreenVisualGuideDto>.Success(MapDto(guide, callerRank: 3));
    }

    public async Task<Result<string>> UploadGuideAssetAsync(
        int companyId,
        string screenKey,
        Stream fileStream,
        string fileName,
        string contentType,
        string actorUsername,
        CancellationToken ct = default)
    {
        string ext = Path.GetExtension(fileName);
        if (string.IsNullOrWhiteSpace(ext) || !AllowedExtensions.Contains(ext))
        {
            return Result<string>.Failure($"Extensión de imagen no permitida: '{ext}'.", "VALIDATION_ERROR");
        }

        using var ms = new MemoryStream();
        await fileStream.CopyToAsync(ms, ct);
        if (ms.Length == 0 || ms.Length > MaxAssetBytes)
        {
            return Result<string>.Failure("Tamaño de imagen inválido (debe ser entre 1B y 10MB).", "VALIDATION_ERROR");
        }

        string safeKey = $"{screenKey.Trim()}{ext.ToLowerInvariant()}";
        byte[] bytes = ms.ToArray();

        await using (var uploadStream = new MemoryStream(bytes, writable: false))
        {
            await _fileStorage.UploadAsync("visual-guides", safeKey, uploadStream, string.IsNullOrWhiteSpace(contentType) ? ResolveImageMime(safeKey) : contentType, ct: ct);
        }

        string localDir = ResolveLocalAssetDirectory();
        Directory.CreateDirectory(localDir);
        string localPath = Path.Combine(localDir, safeKey);
        await File.WriteAllBytesAsync(localPath, bytes, ct);

        return Result<string>.Success(safeKey);
    }

    private static void SyncSteps(ScreenVisualGuide guide, IReadOnlyList<UpsertVisualGuideStepItem> items, string actor)
    {
        var incomingOrders = items.Select(s => s.StepOrder).ToHashSet();
        foreach (var existing in guide.Steps.Where(s => !s.IsDeleted && !incomingOrders.Contains(s.StepOrder)))
        {
            existing.IsDeleted = true;
            existing.DeletedAtUtc = DateTime.UtcNow;
            existing.DeletedBy = actor;
        }

        foreach (var item in items.OrderBy(i => i.StepOrder))
        {
            var existing = guide.Steps.FirstOrDefault(s => s.StepOrder == item.StepOrder);
            if (existing == null)
            {
                existing = new ScreenVisualGuideStep { StepOrder = item.StepOrder, CreatedBy = actor };
                guide.Steps.Add(existing);
            }

            existing.IsDeleted = false;
            existing.DeletedAtUtc = null;
            existing.DeletedBy = null;
            existing.DomTargetId = item.DomTargetId.Trim();
            existing.TitleEs = item.TitleEs.Trim();
            existing.TitleEn = string.IsNullOrWhiteSpace(item.TitleEn) ? item.TitleEs.Trim() : item.TitleEn.Trim();
            existing.InstructionEs = item.InstructionEs.Trim();
            existing.InstructionEn = string.IsNullOrWhiteSpace(item.InstructionEn) ? item.InstructionEs.Trim() : item.InstructionEn.Trim();
            existing.HotspotXPercent = item.HotspotXPercent;
            existing.HotspotYPercent = item.HotspotYPercent;
            existing.HotspotWidthPercent = item.HotspotWidthPercent;
            existing.HotspotHeightPercent = item.HotspotHeightPercent;
            existing.SensitivityLevel = ScreenSensitivityLevels.Normalize(item.SensitivityLevel);
            existing.UpdatedBy = actor;
        }
    }
}
