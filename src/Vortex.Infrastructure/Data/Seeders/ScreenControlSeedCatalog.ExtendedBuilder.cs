using System;
using System.Collections.Generic;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data;

internal static partial class ScreenControlSeedCatalog
{
    internal sealed record ExtendedScreenSeed(
        int MenuNodeId,
        string ModuleCode,
        string ScreenKey,
        string RoutePath,
        string TitleEs,
        string TitleEn,
        string PurposeEs,
        string PurposeEn,
        string RequiredPermission,
        string Sensitivity,
        string RuleCode,
        string RuleTitleEs,
        string RuleTitleEn,
        string RuleDescEs,
        string RuleDescEn,
        string PrimaryFieldKey,
        string PrimaryFieldLabelEs,
        string PrimaryFieldLabelEn,
        string PrimaryFieldType,
        string PrimaryValidationExpr,
        string PrimaryHelpEs,
        string PrimaryHelpEn,
        string SecondaryFieldKey,
        string SecondaryFieldLabelEs,
        string SecondaryFieldLabelEn,
        string SecondaryFieldType,
        bool SecondaryFieldRequired,
        string? SecondaryValidationExpr,
        string SecondarySensitivity,
        string SecondaryHelpEs,
        string SecondaryHelpEn,
        string StatusFieldKey,
        string StatusLabelEs,
        string StatusLabelEn,
        string StatusValues,
        string ExpectedErrorMessageEs,
        string ExpectedErrorMessageEn);

    internal static ScreenManifest BuildExtendedManifest(ExtendedScreenSeed s)
    {
        string prefix = s.ScreenKey.ToLowerInvariant();
        string normSens = ScreenSensitivityLevels.Normalize(s.Sensitivity);
        string secSens = ScreenSensitivityLevels.Normalize(s.SecondarySensitivity);

        var fields = new List<ScreenFieldSpec>
        {
            new()
            {
                FieldKey = s.PrimaryFieldKey,
                DomTargetId = $"{prefix}.{s.PrimaryFieldKey}",
                LabelEs = s.PrimaryFieldLabelEs,
                LabelEn = s.PrimaryFieldLabelEn,
                DataType = s.PrimaryFieldType,
                IsRequired = true,
                ValidationRuleExpr = s.PrimaryValidationExpr,
                HelpTextEs = s.PrimaryHelpEs,
                HelpTextEn = s.PrimaryHelpEn,
                SensitivityLevel = normSens,
                DisplayOrder = 1,
                CreatedBy = "SYSTEM"
            },
            new()
            {
                FieldKey = s.SecondaryFieldKey,
                DomTargetId = $"{prefix}.{s.SecondaryFieldKey}",
                LabelEs = s.SecondaryFieldLabelEs,
                LabelEn = s.SecondaryFieldLabelEn,
                DataType = s.SecondaryFieldType,
                IsRequired = s.SecondaryFieldRequired,
                ValidationRuleExpr = s.SecondaryValidationExpr,
                HelpTextEs = s.SecondaryHelpEs,
                HelpTextEn = s.SecondaryHelpEn,
                SensitivityLevel = secSens,
                DisplayOrder = 2,
                CreatedBy = "SYSTEM"
            },
            new()
            {
                FieldKey = s.StatusFieldKey,
                DomTargetId = $"{prefix}.{s.StatusFieldKey}",
                LabelEs = s.StatusLabelEs,
                LabelEn = s.StatusLabelEn,
                DataType = "enum",
                IsRequired = true,
                ValidationRuleExpr = s.StatusValues,
                HelpTextEs = $"Flujo operativo permitido en {s.TitleEs}: {s.StatusValues}.",
                HelpTextEn = $"Allowed workflow states in {s.TitleEn}: {s.StatusValues}.",
                SensitivityLevel = ScreenSensitivityLevels.Internal,
                DisplayOrder = 3,
                CreatedBy = "SYSTEM"
            }
        };

        var actions = BuildActionsForScreenType(s, prefix);

        var rules = new List<ScreenBusinessRuleBinding>
        {
            Rule(
                s.RuleCode,
                s.RuleTitleEs,
                s.RuleTitleEn,
                s.RuleDescEs,
                s.RuleDescEn,
                s.ExpectedErrorMessageEs,
                s.ExpectedErrorMessageEn)
        };

        var manifest = CreateManifest(
            s.MenuNodeId,
            s.ModuleCode,
            s.ScreenKey,
            s.RoutePath,
            s.TitleEs,
            s.TitleEn,
            s.PurposeEs,
            s.PurposeEn,
            s.RequiredPermission,
            normSens,
            fields,
            actions,
            rules);
        manifest.Version = "1.1.0";
        return manifest;
    }

    private static List<ScreenActionSpec> BuildActionsForScreenType(ExtendedScreenSeed s, string prefix)
    {
        if (s.ScreenKey.EndsWith("Browser", StringComparison.OrdinalIgnoreCase)
            || s.ScreenKey.EndsWith("Lookup", StringComparison.OrdinalIgnoreCase))
        {
            return
            [
                ActionSpec("view", $"{prefix}.grid", $"Consultar {s.TitleEs}", $"View {s.TitleEn}", "VIEW", 1),
                ActionSpec("filter", $"{prefix}.btnFilter", $"Filtrar {s.TitleEs}", $"Filter {s.TitleEn}", "VIEW", 2),
                ActionSpec("export", $"{prefix}.btnExport", $"Exportar {s.TitleEs}", $"Export {s.TitleEn}", "EXPORT", 3)
            ];
        }

        if (s.ScreenKey.EndsWith("Process", StringComparison.OrdinalIgnoreCase))
        {
            return
            [
                ActionSpec("view", $"{prefix}.grid", $"Consultar {s.TitleEs}", $"View {s.TitleEn}", "VIEW", 1),
                ActionSpec("execute", $"{prefix}.btnExecute", $"Ejecutar {s.TitleEs}", $"Execute {s.TitleEn}", "EXECUTE", 2),
                ActionSpec("export", $"{prefix}.btnExport", $"Exportar Bitácora de {s.TitleEs}", $"Export {s.TitleEn} Log", "EXPORT", 3)
            ];
        }

        if (s.ScreenKey.EndsWith("Report", StringComparison.OrdinalIgnoreCase)
            || s.ScreenKey.EndsWith("Dashboard", StringComparison.OrdinalIgnoreCase))
        {
            return
            [
                ActionSpec("view", $"{prefix}.panel", $"Visualizar {s.TitleEs}", $"View {s.TitleEn}", "VIEW", 1),
                ActionSpec("generate", $"{prefix}.btnGenerate", $"Generar {s.TitleEs}", $"Generate {s.TitleEn}", "EXECUTE", 2),
                ActionSpec("export", $"{prefix}.btnExport", $"Exportar {s.TitleEs}", $"Export {s.TitleEn}", "EXPORT", 3)
            ];
        }

        return
        [
            ActionSpec("view", $"{prefix}.grid", $"Consultar {s.TitleEs}", $"View {s.TitleEn}", "VIEW", 1),
            ActionSpec("create", $"{prefix}.btnCreate", $"Registrar en {s.TitleEs}", $"Create in {s.TitleEn}", "CREATE", 2),
            ActionSpec("update", $"{prefix}.btnUpdate", $"Actualizar {s.TitleEs}", $"Update {s.TitleEn}", "UPDATE", 3),
            ActionSpec("export", $"{prefix}.btnExport", $"Exportar {s.TitleEs}", $"Export {s.TitleEn}", "EXPORT", 4)
        ];
    }
}
