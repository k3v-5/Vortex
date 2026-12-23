using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data;

public partial class DataSeederService
{
    /// <summary>
    /// Seeds idempotently all 201 active ScreenManifests (fields, actions, rule bindings)
    /// and global default TenantFeatureFlags for hybrid per-company Copilot/RAG execution.
    /// </summary>
    private async Task SeedScreenControlCatalogAsync(CancellationToken ct)
    {
        DateTime now = DateTime.UtcNow;
        var existingGlobalFlags = await _context.TenantFeatureFlags
            .IgnoreQueryFilters()
            .Where(f => f.CompanyId == 0 && !f.IsDeleted)
            .ToListAsync(ct);

        bool hasChanges = UpgradeUncustomizedGlobalFlags(existingGlobalFlags, now);

        var existingFlagSet = new HashSet<string>(
            existingGlobalFlags.Select(f => f.FlagKey),
            StringComparer.OrdinalIgnoreCase);
        var defaultFlags = BuildDefaultGlobalFlags()
            .Where(f => !existingFlagSet.Contains(f.FlagKey))
            .ToList();

        if (defaultFlags.Count > 0)
        {
            await _context.TenantFeatureFlags.AddRangeAsync(defaultFlags, ct);
            hasChanges = true;
        }

        var allTargetManifests = ScreenControlSeedCatalog.BuildAllActiveManifests();
        var targetByKey = allTargetManifests.ToDictionary(m => m.ScreenKey, StringComparer.OrdinalIgnoreCase);

        var existingManifestHeaders = await _context.ScreenManifests
            .IgnoreQueryFilters()
            .Where(m => !m.IsDeleted)
            .Select(m => new { m.Id, m.ScreenKey, m.Version })
            .ToListAsync(ct);

        var existingManifestSet = new HashSet<string>(
            existingManifestHeaders.Select(m => m.ScreenKey),
            StringComparer.OrdinalIgnoreCase);

        var missingManifests = allTargetManifests
            .Where(m => !existingManifestSet.Contains(m.ScreenKey))
            .ToList();

        if (missingManifests.Count > 0)
        {
            await _context.ScreenManifests.AddRangeAsync(missingManifests, ct);
            hasChanges = true;
        }

        var upgradeIds = existingManifestHeaders
            .Where(m => targetByKey.TryGetValue(m.ScreenKey, out var target)
                && !string.Equals(m.Version, target.Version, StringComparison.OrdinalIgnoreCase))
            .Select(m => m.Id)
            .ToList();

        int upgradedCount = 0;
        if (upgradeIds.Count > 0)
        {
            var manifestsToUpgrade = await _context.ScreenManifests
                .IgnoreQueryFilters()
                .Include(m => m.Fields)
                .Include(m => m.Actions)
                .Include(m => m.BusinessRuleBindings)
                .Where(m => upgradeIds.Contains(m.Id))
                .ToListAsync(ct);

            foreach (var manifest in manifestsToUpgrade)
            {
                if (targetByKey.TryGetValue(manifest.ScreenKey, out var target))
                {
                    ApplyManifestUpgrade(manifest, target, now);
                    upgradedCount++;
                    hasChanges = true;
                }
            }
        }

        if (hasChanges)
        {
            await _context.SaveChangesAsync(ct);
        }

        await SeedVisualGuidesAsync(ct);
        await SeedInitialRagKnowledgeChunksAsync(missingManifests.Count > 0 || upgradedCount > 0, ct);
    }

    private static bool UpgradeUncustomizedGlobalFlags(List<TenantFeatureFlag> flags, DateTime now)
    {
        bool changed = false;
        foreach (var flag in flags)
        {
            bool isSeederOwned = (string.Equals(flag.CreatedBy, "SYSTEM", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(flag.CreatedBy, "DATA_SEEDER", StringComparison.OrdinalIgnoreCase))
                && string.IsNullOrWhiteSpace(flag.UpdatedBy);

            if (!isSeederOwned) continue;

            if (string.Equals(flag.FlagKey, "Copilot.LlmMode", StringComparison.OrdinalIgnoreCase)
                && string.Equals(flag.FlagValue, "LOCAL_RULE_ONLY", StringComparison.OrdinalIgnoreCase))
            {
                flag.FlagValue = "LOCAL_LLM";
                flag.IsEnabled = true;
                flag.UpdatedAtUtc = now;
                flag.UpdatedBy = "SYSTEM";
                changed = true;
            }
            else if (string.Equals(flag.FlagKey, "Copilot.AllowRecordLevelLookup", StringComparison.OrdinalIgnoreCase)
                && (!flag.IsEnabled || string.Equals(flag.FlagValue, "false", StringComparison.OrdinalIgnoreCase)))
            {
                flag.IsEnabled = true;
                flag.FlagValue = "true";
                flag.UpdatedAtUtc = now;
                flag.UpdatedBy = "SYSTEM";
                changed = true;
            }
        }
        return changed;
    }

    private static void ApplyManifestUpgrade(ScreenManifest existing, ScreenManifest target, DateTime now)
    {
        existing.MenuNodeId = target.MenuNodeId;
        existing.ModuleCode = target.ModuleCode;
        existing.RoutePath = target.RoutePath;
        existing.TitleEs = target.TitleEs;
        existing.TitleEn = target.TitleEn;
        existing.PurposeEs = target.PurposeEs;
        existing.PurposeEn = target.PurposeEn;
        existing.RequiredPermission = target.RequiredPermission;
        existing.MinSensitivityLevel = target.MinSensitivityLevel;
        existing.Version = target.Version;
        existing.UpdatedAtUtc = now;
        existing.UpdatedBy = "SYSTEM";

        ReconcileFields(existing, target.Fields, now);
        ReconcileActions(existing, target.Actions, now);
        ReconcileGlobalRules(existing, target.BusinessRuleBindings, now);
    }

    private static void ReconcileFields(ScreenManifest existing, ICollection<ScreenFieldSpec> targetFields, DateTime now)
    {
        var existingByKey = existing.Fields
            .GroupBy(f => f.FieldKey, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);
        var desiredKeys = targetFields.Select(f => f.FieldKey).ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var tf in targetFields)
        {
            if (existingByKey.TryGetValue(tf.FieldKey, out var ef))
            {
                ef.DomTargetId = tf.DomTargetId;
                ef.LabelEs = tf.LabelEs;
                ef.LabelEn = tf.LabelEn;
                ef.DataType = tf.DataType;
                ef.IsRequired = tf.IsRequired;
                ef.ValidationRuleExpr = tf.ValidationRuleExpr;
                ef.HelpTextEs = tf.HelpTextEs;
                ef.HelpTextEn = tf.HelpTextEn;
                ef.SensitivityLevel = tf.SensitivityLevel;
                ef.DisplayOrder = tf.DisplayOrder;
                ef.IsDeleted = false;
                ef.DeletedAtUtc = null;
                ef.DeletedBy = null;
                ef.UpdatedAtUtc = now;
                ef.UpdatedBy = "SYSTEM";
            }
            else
            {
                existing.Fields.Add(new ScreenFieldSpec
                {
                    FieldKey = tf.FieldKey,
                    DomTargetId = tf.DomTargetId,
                    LabelEs = tf.LabelEs,
                    LabelEn = tf.LabelEn,
                    DataType = tf.DataType,
                    IsRequired = tf.IsRequired,
                    ValidationRuleExpr = tf.ValidationRuleExpr,
                    HelpTextEs = tf.HelpTextEs,
                    HelpTextEn = tf.HelpTextEn,
                    SensitivityLevel = tf.SensitivityLevel,
                    DisplayOrder = tf.DisplayOrder,
                    CreatedAtUtc = now,
                    CreatedBy = "SYSTEM"
                });
            }
        }

        foreach (var ef in existing.Fields.Where(f => !f.IsDeleted && !desiredKeys.Contains(f.FieldKey)))
        {
            ef.IsDeleted = true;
            ef.DeletedAtUtc = now;
            ef.DeletedBy = "SYSTEM";
            ef.UpdatedAtUtc = now;
            ef.UpdatedBy = "SYSTEM";
        }
    }

    private static void ReconcileActions(ScreenManifest existing, ICollection<ScreenActionSpec> targetActions, DateTime now)
    {
        var existingByKey = existing.Actions
            .GroupBy(a => a.ActionKey, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);
        var desiredKeys = targetActions.Select(a => a.ActionKey).ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var ta in targetActions)
        {
            if (existingByKey.TryGetValue(ta.ActionKey, out var ea))
            {
                ea.DomTargetId = ta.DomTargetId;
                ea.LabelEs = ta.LabelEs;
                ea.LabelEn = ta.LabelEn;
                ea.RequiredRbacAction = ta.RequiredRbacAction;
                ea.PreconditionsJson = ta.PreconditionsJson;
                ea.DisplayOrder = ta.DisplayOrder;
                ea.IsDeleted = false;
                ea.DeletedAtUtc = null;
                ea.DeletedBy = null;
                ea.UpdatedAtUtc = now;
                ea.UpdatedBy = "SYSTEM";
            }
            else
            {
                existing.Actions.Add(new ScreenActionSpec
                {
                    ActionKey = ta.ActionKey,
                    DomTargetId = ta.DomTargetId,
                    LabelEs = ta.LabelEs,
                    LabelEn = ta.LabelEn,
                    RequiredRbacAction = ta.RequiredRbacAction,
                    PreconditionsJson = ta.PreconditionsJson,
                    DisplayOrder = ta.DisplayOrder,
                    CreatedAtUtc = now,
                    CreatedBy = "SYSTEM"
                });
            }
        }

        foreach (var ea in existing.Actions.Where(a => !a.IsDeleted && !desiredKeys.Contains(a.ActionKey)))
        {
            ea.IsDeleted = true;
            ea.DeletedAtUtc = now;
            ea.DeletedBy = "SYSTEM";
            ea.UpdatedAtUtc = now;
            ea.UpdatedBy = "SYSTEM";
        }
    }

    private static void ReconcileGlobalRules(ScreenManifest existing, ICollection<ScreenBusinessRuleBinding> targetRules, DateTime now)
    {
        var existingByKey = existing.BusinessRuleBindings
            .Where(r => r.CompanyId == 0)
            .GroupBy(r => r.RuleKey, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);
        var desiredKeys = targetRules.Select(r => r.RuleKey).ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var tr in targetRules)
        {
            if (existingByKey.TryGetValue(tr.RuleKey, out var er))
            {
                er.FriendlyTitleEs = tr.FriendlyTitleEs;
                er.FriendlyTitleEn = tr.FriendlyTitleEn;
                er.ExplanationEs = tr.ExplanationEs;
                er.ExplanationEn = tr.ExplanationEn;
                er.ExpectedErrorMessageEs = tr.ExpectedErrorMessageEs;
                er.ExpectedErrorMessageEn = tr.ExpectedErrorMessageEn;
                er.IsActive = true;
                er.IsDeleted = false;
                er.DeletedAtUtc = null;
                er.DeletedBy = null;
                er.UpdatedAtUtc = now;
                er.UpdatedBy = "SYSTEM";
            }
            else
            {
                existing.BusinessRuleBindings.Add(new ScreenBusinessRuleBinding
                {
                    CompanyId = 0,
                    RuleKey = tr.RuleKey,
                    FriendlyTitleEs = tr.FriendlyTitleEs,
                    FriendlyTitleEn = tr.FriendlyTitleEn,
                    ExplanationEs = tr.ExplanationEs,
                    ExplanationEn = tr.ExplanationEn,
                    ExpectedErrorMessageEs = tr.ExpectedErrorMessageEs,
                    ExpectedErrorMessageEn = tr.ExpectedErrorMessageEn,
                    IsActive = true,
                    CreatedAtUtc = now,
                    CreatedBy = "SYSTEM"
                });
            }
        }

        foreach (var er in existing.BusinessRuleBindings.Where(r => r.CompanyId == 0 && !r.IsDeleted && !desiredKeys.Contains(r.RuleKey)))
        {
            er.IsDeleted = true;
            er.DeletedAtUtc = now;
            er.DeletedBy = "SYSTEM";
            er.UpdatedAtUtc = now;
            er.UpdatedBy = "SYSTEM";
        }
    }

    private static List<TenantFeatureFlag> BuildDefaultGlobalFlags() =>
    [
        new TenantFeatureFlag
        {
            CompanyId = 0,
            FlagKey = "Copilot.LlmMode",
            IsEnabled = true,
            FlagValue = "LOCAL_LLM",
            Category = "COPILOT",
            RolloutMode = "GLOBAL",
            DescriptionEs = "Motor de inferencia del copiloto por empresa (LOCAL_RULE_ONLY, LOCAL_LLM o CLOUD_HYBRID).",
            DescriptionEn = "Per-company copilot inference engine mode (LOCAL_RULE_ONLY, LOCAL_LLM, or CLOUD_HYBRID).",
            CreatedBy = "SYSTEM"
        },
        new TenantFeatureFlag
        {
            CompanyId = 0,
            FlagKey = "Copilot.RagEnabled",
            IsEnabled = true,
            FlagValue = "true",
            Category = "RAG",
            RolloutMode = "GLOBAL",
            DescriptionEs = "Habilita recuperación semántica de manifiestos y reglas de negocio autorizadas.",
            DescriptionEn = "Enables semantic retrieval of authorized screen manifests and business rules.",
            CreatedBy = "SYSTEM"
        },
        new TenantFeatureFlag
        {
            CompanyId = 0,
            FlagKey = "Copilot.UiFocusEnabled",
            IsEnabled = true,
            FlagValue = "true",
            Category = "UI_GUIDANCE",
            RolloutMode = "GLOBAL",
            DescriptionEs = "Permite al copiloto resaltar controles y pestañas en pantalla mediante data-vtx-target.",
            DescriptionEn = "Allows the copilot to spotlight UI fields and tabs using data-vtx-target.",
            CreatedBy = "SYSTEM"
        },
        new TenantFeatureFlag
        {
            CompanyId = 0,
            FlagKey = "Copilot.VisualGuidesEnabled",
            IsEnabled = true,
            FlagValue = "true",
            Category = "UI_GUIDANCE",
            RolloutMode = "GLOBAL",
            DescriptionEs = "Habilita tarjetas visuales anotadas y recorridos guiados por pantalla.",
            DescriptionEn = "Enables annotated visual walkthrough cards and guided screen tours.",
            CreatedBy = "SYSTEM"
        },
        new TenantFeatureFlag
        {
            CompanyId = 0,
            FlagKey = "Copilot.AllowRecordLevelLookup",
            IsEnabled = true,
            FlagValue = "true",
            Category = "SECURITY",
            RolloutMode = "GLOBAL",
            DescriptionEs = "Autoriza consultas de solo lectura sobre registros operativos específicos según permisos RBAC.",
            DescriptionEn = "Authorizes read-only record-level operational lookups gated by strict RBAC permissions.",
            CreatedBy = "SYSTEM"
        },
        new TenantFeatureFlag
        {
            CompanyId = 0,
            FlagKey = "Copilot.PiiMaskingRequired",
            IsEnabled = true,
            FlagValue = "true",
            Category = "SECURITY",
            RolloutMode = "GLOBAL",
            DescriptionEs = "Enmascara automáticamente RFC, CURP, NSS, cuentas bancarias y tokens antes de enviar contexto.",
            DescriptionEn = "Automatically masks RFC, CURP, NSS, bank accounts, and tokens prior to context dispatch.",
            CreatedBy = "SYSTEM"
        }
    ];
}
