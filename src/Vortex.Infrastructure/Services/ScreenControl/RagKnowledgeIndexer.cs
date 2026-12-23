using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.ScreenControl;
using Vortex.Application.Features.ScreenControl.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services.ScreenControl;

public partial class RagKnowledgeService
{
    public async Task<Result<RagIndexRunResultDto>> ReindexAsync(
        int? companyId,
        string actorUsername,
        CancellationToken ct = default)
    {
        int scopeCompanyId = companyId.GetValueOrDefault(0);
        var desired = await CollectDesiredChunksAsync(scopeCompanyId, ct);

        var existing = await _db.KnowledgeChunks
            .IgnoreQueryFilters()
            .Where(c => !c.IsDeleted && (scopeCompanyId == 0 || c.CompanyId == 0 || c.CompanyId == scopeCompanyId))
            .ToListAsync(ct);

        var existingByKey = new Dictionary<string, KnowledgeChunk>(StringComparer.OrdinalIgnoreCase);
        var duplicateExistingRows = new HashSet<KnowledgeChunk>();
        foreach (var group in existing.GroupBy(
            c => BuildCompositeKey(c.CompanyId, c.ScreenKey, c.SourceType, c.SourceKey),
            StringComparer.OrdinalIgnoreCase))
        {
            var ordered = group.OrderByDescending(c => c.IsActive).ThenByDescending(c => c.Id).ToList();
            existingByKey[group.Key] = ordered[0];
            for (int i = 1; i < ordered.Count; i++)
            {
                duplicateExistingRows.Add(ordered[i]);
            }
        }

        int inserted = 0, updated = 0, unchanged = 0, deactivated = 0;
        var seenKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        DateTime now = DateTime.UtcNow;
        string activeModelName = _embeddingProvider.ModelName;
        int activeDimensions = _embeddingProvider.Dimensions;
        var pendingEmbeds = new List<(KnowledgeChunk Entity, DesiredChunk Source, string Text)>();

        foreach (var item in desired)
        {
            string key = BuildCompositeKey(item.CompanyId, item.ScreenKey, item.SourceType, item.SourceKey);
            if (!seenKeys.Add(key))
            {
                continue;
            }
            string expectedHash = ComputeChunkContentHash(activeModelName, item);

            if (existingByKey.TryGetValue(key, out var row))
            {
                if (row.IsActive
                    && row.ContentHash == expectedHash
                    && string.Equals(row.EmbeddingModel, activeModelName, StringComparison.Ordinal)
                    && row.EmbeddingDimensions == activeDimensions
                    && !string.IsNullOrWhiteSpace(row.EmbeddingVectorJson)
                    && row.EmbeddingVectorJson != "[]")
                {
                    unchanged++;
                    continue;
                }

                string textForEmbedding = BuildEmbeddingText(item);
                ApplyChunkMetadata(row, item, expectedHash, now, actorUsername);
                pendingEmbeds.Add((row, item, textForEmbedding));
                updated++;
            }
            else
            {
                var created = new KnowledgeChunk
                {
                    CompanyId = item.CompanyId,
                    ScreenKey = item.ScreenKey,
                    SourceType = item.SourceType,
                    SourceKey = item.SourceKey,
                    CreatedBy = actorUsername
                };
                string textForEmbedding = BuildEmbeddingText(item);
                ApplyChunkMetadata(created, item, expectedHash, now, actorUsername);
                await _db.KnowledgeChunks.AddAsync(created, ct);
                pendingEmbeds.Add((created, item, textForEmbedding));
                inserted++;
            }
        }

        if (pendingEmbeds.Count > 0)
        {
            var embedResults = await _embeddingProvider.GenerateEmbeddingsBatchDetailedAsync(
                pendingEmbeds.Select(p => p.Text).ToList(),
                EmbeddingInputKind.Document,
                ct);

            for (int i = 0; i < pendingEmbeds.Count; i++)
            {
                var embResult = embedResults[i];
                pendingEmbeds[i].Entity.ContentHash = ComputeChunkContentHash(embResult.ModelName, pendingEmbeds[i].Source);
                ApplyChunkVector(pendingEmbeds[i].Entity, embResult, pendingEmbeds[i].Text);
            }
        }

        foreach (var row in existing.Where(r => r.IsActive))
        {
            string key = BuildCompositeKey(row.CompanyId, row.ScreenKey, row.SourceType, row.SourceKey);
            if (!seenKeys.Contains(key) || duplicateExistingRows.Contains(row))
            {
                row.IsActive = false;
                row.UpdatedBy = actorUsername;
                deactivated++;
            }
        }

        if (inserted > 0 || updated > 0 || deactivated > 0)
        {
            await _db.SaveChangesAsync(ct);

            if (pendingEmbeds.Count > 0 && _db.Database.IsNpgsql())
            {
                var touchedIds = pendingEmbeds.Select(p => p.Entity.Id).Where(id => id > 0).ToList();
                await PostgresVectorRagStore.SyncPgVectorsAsync(_db, touchedIds, ct);
            }
        }

        int totalActive = await _db.KnowledgeChunks
            .IgnoreQueryFilters()
            .CountAsync(c => !c.IsDeleted && c.IsActive && (scopeCompanyId == 0 || c.CompanyId == 0 || c.CompanyId == scopeCompanyId), ct);

        return Result<RagIndexRunResultDto>.Success(new RagIndexRunResultDto(
            scopeCompanyId, inserted, updated, unchanged, deactivated, totalActive, now));
    }

    private async Task<List<DesiredChunk>> CollectDesiredChunksAsync(int scopeCompanyId, CancellationToken ct)
    {
        var items = new List<DesiredChunk>();

        var manifests = await _db.ScreenManifests
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Include(m => m.Fields)
            .Include(m => m.Actions)
            .Include(m => m.BusinessRuleBindings)
            .Where(m => !m.IsDeleted && m.IsActive)
            .ToListAsync(ct);

        var permByScreen = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var floorByScreen = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        foreach (var m in manifests)
        {
            permByScreen[m.ScreenKey] = m.RequiredPermission;
            floorByScreen[m.ScreenKey] = m.MinSensitivityLevel;

            var activeActionsEs = string.Join(", ", m.Actions.Where(a => !a.IsDeleted).Select(a => $"{a.LabelEs} ({a.RequiredRbacAction})"));
            var activeActionsEn = string.Join(", ", m.Actions.Where(a => !a.IsDeleted).Select(a => $"{a.LabelEn} ({a.RequiredRbacAction})"));
            items.Add(new DesiredChunk(
                0,
                m.ScreenKey,
                RagSourceTypes.ScreenManifest,
                m.ScreenKey,
                m.RequiredPermission,
                m.MinSensitivityLevel,
                $"{m.TitleEs} ({m.ModuleCode})",
                $"{m.TitleEn} ({m.ModuleCode})",
                Truncate($"{m.PurposeEs} Ruta: {m.RoutePath}. Acciones disponibles: {activeActionsEs}.", 2300),
                Truncate($"{m.PurposeEn} Route: {m.RoutePath}. Actions: {activeActionsEn}.", 2300),
                $"Manifiesto · {m.TitleEs}",
                $"[[UI_NAV:{m.ScreenKey}|Ir a {m.TitleEs}]]",
                $"[[UI_NAV:{m.ScreenKey}|Go to {m.TitleEn}]]"));

            foreach (var f in m.Fields.Where(x => !x.IsDeleted))
            {
                items.Add(new DesiredChunk(
                    0,
                    m.ScreenKey,
                    RagSourceTypes.FieldSpec,
                    f.FieldKey,
                    m.RequiredPermission,
                    ScreenSensitivityLevels.Normalize(f.SensitivityLevel),
                    $"Campo {f.LabelEs} · {m.TitleEs}",
                    $"Field {f.LabelEn} · {m.TitleEn}",
                    Truncate(FormatHumanFieldEs(f), 2300),
                    Truncate(FormatHumanFieldEn(f), 2300),
                    $"Campo · {f.LabelEs}",
                    $"[[UI_FOCUS:{m.ScreenKey}::{f.DomTargetId}|Enfocar {f.LabelEs}]]",
                    $"[[UI_FOCUS:{m.ScreenKey}::{f.DomTargetId}|Focus {f.LabelEn}]]"));
            }

            foreach (var r in m.BusinessRuleBindings.Where(x => !x.IsDeleted && x.IsActive && (scopeCompanyId == 0 || x.CompanyId == 0 || x.CompanyId == scopeCompanyId)))
            {
                items.Add(new DesiredChunk(
                    r.CompanyId,
                    m.ScreenKey,
                    RagSourceTypes.BusinessRule,
                    r.RuleKey,
                    m.RequiredPermission,
                    m.MinSensitivityLevel,
                    $"Regla {r.FriendlyTitleEs} ({r.RuleKey})",
                    $"Rule {r.FriendlyTitleEn} ({r.RuleKey})",
                    Truncate($"{r.ExplanationEs} Error esperado: {r.ExpectedErrorMessageEs ?? "Validación bloqueante."}", 2300),
                    Truncate($"{r.ExplanationEn} Expected error: {r.ExpectedErrorMessageEn ?? "Blocking validation."}", 2300),
                    $"Regla {(r.CompanyId > 0 ? $"Empresa #{r.CompanyId}" : "Global")} · {r.RuleKey}",
                    null,
                    null));
            }
        }

        var guides = await _db.ScreenVisualGuides
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Include(g => g.ScreenManifest)
            .Include(g => g.Steps)
            .Where(g => !g.IsDeleted
                && g.IsActive
                && g.ApprovalStatus == VisualGuideApprovalStatuses.Approved
                && (scopeCompanyId == 0 || g.CompanyId == 0 || g.CompanyId == scopeCompanyId)
                && g.ScreenManifest != null)
            .ToListAsync(ct);

        foreach (var g in guides)
        {
            string screenKey = g.ScreenManifest!.ScreenKey;
            string reqPerm = g.ScreenManifest.RequiredPermission;
            string minSens = g.ScreenManifest.MinSensitivityLevel;
            var orderedSteps = g.Steps.Where(s => !s.IsDeleted).OrderBy(s => s.StepOrder).ToList();
            var stepNamesEs = string.Join(" -> ", orderedSteps.Select(s => $"{s.StepOrder}. {s.TitleEs}"));
            var stepNamesEn = string.Join(" -> ", orderedSteps.Select(s => $"{s.StepOrder}. {s.TitleEn}"));

            items.Add(new DesiredChunk(
                g.CompanyId,
                screenKey,
                RagSourceTypes.VisualGuide,
                g.GuideCode,
                reqPerm,
                minSens,
                g.TitleEs,
                g.TitleEn,
                Truncate($"{g.SummaryEs} Pasos visuales: {stepNamesEs}", 2300),
                Truncate($"{g.SummaryEn} Visual steps: {stepNamesEn}", 2300),
                $"Guía Visual · {g.GuideCode}",
                $"[[UI_GUIDE:{g.GuideCode}|Abrir {g.TitleEs}]]",
                $"[[UI_GUIDE:{g.GuideCode}|Open {g.TitleEn}]]"));
        }

        var audited = await _db.ScreenKnowledgeEntries
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(k => !k.IsDeleted && k.IsActive && (scopeCompanyId == 0 || k.CompanyId == 0 || k.CompanyId == scopeCompanyId))
            .ToListAsync(ct);

        foreach (var k in audited)
        {
            string perm = permByScreen.TryGetValue(k.ScreenKey, out var p) ? p : k.ScreenKey;
            string sens = floorByScreen.TryGetValue(k.ScreenKey, out var s) ? s : ScreenSensitivityLevels.Internal;
            string contentEs = !string.IsNullOrWhiteSpace(k.OfficialGuidanceEs) ? k.OfficialGuidanceEs : k.OfficialGuidanceEn;
            string contentEn = !string.IsNullOrWhiteSpace(k.OfficialGuidanceEn) ? k.OfficialGuidanceEn : k.OfficialGuidanceEs;

            items.Add(new DesiredChunk(
                k.CompanyId,
                k.ScreenKey,
                RagSourceTypes.AuditedKnowledge,
                k.TopicCode,
                perm,
                sens,
                $"Conocimiento Verificado · {k.QuestionPattern}",
                $"Verified Knowledge · {k.QuestionPattern}",
                Truncate(contentEs, 2300),
                Truncate(contentEn, 2300),
                $"Base Auditada · {k.TopicCode}",
                $"[[UI_NAV:{k.ScreenKey}|Ir a {k.ScreenKey}]]",
                $"[[UI_NAV:{k.ScreenKey}|Go to {k.ScreenKey}]]"));
        }

        return items;
    }
}
