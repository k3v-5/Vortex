using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data;

public partial class DataSeederService
{
    private sealed record CapturedHotspotJson(
        int StepOrder,
        string DomTargetId,
        string TitleEs,
        string TitleEn,
        string InstructionEs,
        string InstructionEn,
        decimal HotspotXPercent,
        decimal HotspotYPercent,
        decimal HotspotWidthPercent,
        decimal HotspotHeightPercent,
        string SensitivityLevel);

    private sealed record CapturedGuideJson(
        string ScreenKey,
        List<CapturedHotspotJson> Hotspots);

    /// <summary>
    /// Seeds idempotently 1 baseline APPROVED ScreenVisualGuide for each controlled ScreenManifest,
    /// preferring verified Playwright DOM coordinates when docs/visual-guides/captured_hotspots.json is present.
    /// </summary>
    private async Task SeedVisualGuidesAsync(CancellationToken ct)
    {
        var manifests = await _context.ScreenManifests
            .IgnoreQueryFilters()
            .Include(m => m.Fields)
            .Include(m => m.Actions)
            .Where(m => !m.IsDeleted)
            .ToListAsync(ct);

        if (manifests.Count == 0)
            return;

        var existingGuideManifestIds = (await _context.ScreenVisualGuides
            .IgnoreQueryFilters()
            .Where(g => g.CompanyId == 0 && !g.IsDeleted)
            .Select(g => g.ScreenManifestId)
            .ToListAsync(ct))
            .ToHashSet();

        var capturedByScreen = LoadCapturedHotspotsLookup();
        var toAdd = new List<ScreenVisualGuide>();

        foreach (var manifest in manifests)
        {
            if (existingGuideManifestIds.Contains(manifest.Id))
                continue;

            string guideCode = $"GUIDE_{manifest.ScreenKey.Replace('.', '_').ToUpperInvariant()}";
            var steps = capturedByScreen.TryGetValue(manifest.ScreenKey, out var measured) && measured.Count > 0
                ? BuildCapturedSteps(manifest, measured)
                : BuildBaselineSteps(manifest);

            toAdd.Add(new ScreenVisualGuide
            {
                ScreenManifestId = manifest.Id,
                CompanyId = 0,
                GuideCode = guideCode,
                TitleEs = $"Guía Visual · {manifest.TitleEs}",
                TitleEn = $"Visual Guide · {manifest.TitleEn}",
                SummaryEs = manifest.PurposeEs,
                SummaryEn = manifest.PurposeEn,
                AssetBucket = "visual-guides",
                AssetObjectKey = $"{manifest.ScreenKey}.png",
                ViewportWidth = 1440,
                ViewportHeight = 900,
                ApprovalStatus = VisualGuideApprovalStatuses.Approved,
                ApprovedBy = "SYSTEM",
                ApprovedAtUtc = DateTime.UtcNow,
                IsActive = true,
                CreatedBy = "SYSTEM",
                Steps = steps
            });
        }

        if (toAdd.Count > 0)
        {
            await _context.ScreenVisualGuides.AddRangeAsync(toAdd, ct);
            await _context.SaveChangesAsync(ct);
        }
    }

    private static List<ScreenVisualGuideStep> BuildCapturedSteps(ScreenManifest manifest, List<CapturedHotspotJson> measured)
    {
        var steps = measured
            .OrderBy(h => h.StepOrder)
            .Select(h => new ScreenVisualGuideStep
            {
                StepOrder = h.StepOrder,
                DomTargetId = h.DomTargetId,
                TitleEs = h.TitleEs,
                TitleEn = h.TitleEn,
                InstructionEs = h.InstructionEs,
                InstructionEn = h.InstructionEn,
                HotspotXPercent = h.HotspotXPercent,
                HotspotYPercent = h.HotspotYPercent,
                HotspotWidthPercent = h.HotspotWidthPercent,
                HotspotHeightPercent = h.HotspotHeightPercent,
                SensitivityLevel = ScreenSensitivityLevels.Normalize(h.SensitivityLevel),
                CreatedBy = "SYSTEM"
            })
            .ToList();

        int nextOrder = steps.Count > 0 ? steps.Max(s => s.StepOrder) + 1 : 1;
        foreach (var field in manifest.Fields
            .Where(f => !f.IsDeleted && ScreenSensitivityLevels.GetRank(f.SensitivityLevel) >= 2)
            .OrderBy(f => f.DisplayOrder))
        {
            steps.Add(new ScreenVisualGuideStep
            {
                StepOrder = nextOrder++,
                DomTargetId = field.DomTargetId,
                TitleEs = field.LabelEs,
                TitleEn = field.LabelEn,
                InstructionEs = !string.IsNullOrWhiteSpace(field.HelpTextEs)
                    ? field.HelpTextEs!
                    : $"Capture «{field.LabelEs}» dentro del formulario{(field.IsRequired ? " (obligatorio)." : ".")}",
                InstructionEn = !string.IsNullOrWhiteSpace(field.HelpTextEn)
                    ? field.HelpTextEn!
                    : $"Enter '{field.LabelEn}' inside the form{(field.IsRequired ? " (required)." : ".")}",
                HotspotXPercent = 0m,
                HotspotYPercent = 0m,
                HotspotWidthPercent = 0m,
                HotspotHeightPercent = 0m,
                SensitivityLevel = ScreenSensitivityLevels.Normalize(field.SensitivityLevel),
                CreatedBy = "SYSTEM"
            });
        }

        return steps;
    }

    private static List<ScreenVisualGuideStep> BuildBaselineSteps(ScreenManifest manifest)
    {
        var steps = new List<ScreenVisualGuideStep>();
        int order = 1;

        foreach (var action in manifest.Actions.Where(a => !a.IsDeleted).OrderBy(a => a.DisplayOrder).Take(2))
        {
            steps.Add(new ScreenVisualGuideStep
            {
                StepOrder = order++,
                DomTargetId = action.DomTargetId,
                TitleEs = action.LabelEs,
                TitleEn = action.LabelEn,
                InstructionEs = $"Utilice la acción «{action.LabelEs}» en la barra de herramientas para operar este módulo.",
                InstructionEn = $"Use the '{action.LabelEn}' toolbar action to operate this module.",
                HotspotXPercent = 0m,
                HotspotYPercent = 0m,
                HotspotWidthPercent = 0m,
                HotspotHeightPercent = 0m,
                SensitivityLevel = ScreenSensitivityLevels.Public,
                CreatedBy = "SYSTEM"
            });
        }

        foreach (var field in manifest.Fields.Where(f => !f.IsDeleted).OrderBy(f => f.DisplayOrder))
        {
            string helpEs = !string.IsNullOrWhiteSpace(field.HelpTextEs)
                ? field.HelpTextEs!
                : $"Capture «{field.LabelEs}»{(field.IsRequired ? " (obligatorio)." : ".")}";
            string helpEn = !string.IsNullOrWhiteSpace(field.HelpTextEn)
                ? field.HelpTextEn!
                : $"Enter '{field.LabelEn}'{(field.IsRequired ? " (required)." : ".")}";

            steps.Add(new ScreenVisualGuideStep
            {
                StepOrder = order++,
                DomTargetId = field.DomTargetId,
                TitleEs = field.LabelEs,
                TitleEn = field.LabelEn,
                InstructionEs = helpEs,
                InstructionEn = helpEn,
                HotspotXPercent = 0m,
                HotspotYPercent = 0m,
                HotspotWidthPercent = 0m,
                HotspotHeightPercent = 0m,
                SensitivityLevel = ScreenSensitivityLevels.Normalize(field.SensitivityLevel),
                CreatedBy = "SYSTEM"
            });
        }

        return steps;
    }

    private static Dictionary<string, List<CapturedHotspotJson>> LoadCapturedHotspotsLookup()
    {
        var result = new Dictionary<string, List<CapturedHotspotJson>>(StringComparer.OrdinalIgnoreCase);
        try
        {
            var dir = new DirectoryInfo(Directory.GetCurrentDirectory());
            string? filePath = null;
            while (dir != null)
            {
                var candidate = Path.Combine(dir.FullName, "docs", "visual-guides", "captured_hotspots.json");
                if (File.Exists(candidate))
                {
                    filePath = candidate;
                    break;
                }
                dir = dir.Parent;
            }
            if (filePath == null) return result;

            var items = JsonSerializer.Deserialize<List<CapturedGuideJson>>(
                File.ReadAllText(filePath),
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            if (items == null) return result;

            foreach (var item in items.Where(x => !string.IsNullOrWhiteSpace(x.ScreenKey)))
            {
                result[item.ScreenKey] = item.Hotspots ?? [];
            }
        }
        catch (Exception ex) when (ex is IOException or JsonException)
        {
            // Non-blocking: baseline steps still seed cleanly without measured overlays
        }
        return result;
    }
}
