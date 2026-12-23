using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Vortex.Application.Features.ScreenControl;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services.ScreenControl;

public partial class RagKnowledgeService
{
    private sealed record DesiredChunk(
        int CompanyId,
        string ScreenKey,
        string SourceType,
        string SourceKey,
        string RequiredPermission,
        string SensitivityLevel,
        string TitleEs,
        string TitleEn,
        string ContentEs,
        string ContentEn,
        string CitationLabel,
        string? UiActionHint,
        string? UiActionHintEn = null);

    private static string BuildEmbeddingText(DesiredChunk src) =>
        $"{src.ScreenKey} {src.TitleEs} {src.ContentEs} {src.TitleEn} {src.ContentEn} {src.CitationLabel}";

    private static string ComputeChunkContentHash(string modelName, DesiredChunk item) =>
        ComputeSha256(
            $"{modelName}|{item.TitleEs}|{item.ContentEs}|{item.TitleEn}|{item.ContentEn}|{item.CitationLabel}|{item.SensitivityLevel}|{item.RequiredPermission}|{item.UiActionHint}|{item.UiActionHintEn}");

    private static void ApplyChunkMetadata(
        KnowledgeChunk target,
        DesiredChunk src,
        string contentHash,
        DateTime now,
        string actor)
    {
        target.RequiredPermission = src.RequiredPermission;
        target.SensitivityLevel = ScreenSensitivityLevels.Normalize(src.SensitivityLevel);
        target.TitleEs = Truncate(src.TitleEs, 200);
        target.TitleEn = Truncate(src.TitleEn, 200);
        target.ContentEs = Truncate(src.ContentEs, 2400);
        target.ContentEn = Truncate(src.ContentEn, 2400);
        target.CitationLabel = Truncate(src.CitationLabel, 220);
        target.UiActionHint = src.UiActionHint != null ? Truncate(src.UiActionHint, 240) : null;
        target.UiActionHintEn = src.UiActionHintEn != null ? Truncate(src.UiActionHintEn, 240) : null;
        target.ContentHash = contentHash;
        target.IndexedAtUtc = now;
        target.IsActive = true;
        target.IsDeleted = false;
        target.UpdatedBy = actor;
    }

    private static void ApplyChunkVector(
        KnowledgeChunk target,
        EmbeddingVectorResult embedResult,
        string textForEmbedding)
    {
        target.EmbeddingModel = Truncate(embedResult.ModelName, 80);
        target.EmbeddingDimensions = embedResult.Dimensions;
        target.EmbeddingVectorJson = JsonSerializer.Serialize(embedResult.Vector);
        target.SearchableTokens = Truncate(
            DeterministicLocalEmbeddingProvider.NormalizeSearchTokens(textForEmbedding),
            2000);
    }

    private static string BuildCompositeKey(int companyId, string screenKey, string sourceType, string sourceKey) =>
        $"{companyId}|{screenKey}|{sourceType}|{sourceKey}";

    private static string ComputeSha256(string raw)
    {
        byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(raw));
        return Convert.ToHexString(bytes);
    }

    private static string Truncate(string? text, int maxLen)
    {
        if (string.IsNullOrEmpty(text)) return string.Empty;
        return text.Length <= maxLen ? text : text[..maxLen];
    }

    private static string FormatHumanFieldEs(ScreenFieldSpec f)
    {
        string baseHelp = (f.HelpTextEs ?? $"Capture {f.LabelEs}").Trim().TrimEnd('.');
        string req = f.IsRequired ? "Campo obligatorio" : "Campo opcional";
        string rule = HumanizeValidationRule(f.ValidationRuleExpr, isEnglish: false);
        return string.IsNullOrWhiteSpace(rule) ? $"{baseHelp}. {req}." : $"{baseHelp}. {req}. {rule}.";
    }

    private static string FormatHumanFieldEn(ScreenFieldSpec f)
    {
        string baseHelp = (f.HelpTextEn ?? $"Enter {f.LabelEn}").Trim().TrimEnd('.');
        string req = f.IsRequired ? "Required field" : "Optional field";
        string rule = HumanizeValidationRule(f.ValidationRuleExpr, isEnglish: true);
        return string.IsNullOrWhiteSpace(rule) ? $"{baseHelp}. {req}." : $"{baseHelp}. {req}. {rule}.";
    }

    private static string HumanizeValidationRule(string? expr, bool isEnglish)
    {
        if (string.IsNullOrWhiteSpace(expr)) return string.Empty;
        var tokens = expr.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(t => !t.Equals("REQUIRED", StringComparison.OrdinalIgnoreCase))
            .Select(t => t.ToUpperInvariant() switch
            {
                "MIN>=0" => isEnglish ? "Value must be zero or positive" : "Debe ser un valor mayor o igual a 0",
                "MIN>0" => isEnglish ? "Value must be greater than zero" : "Debe ser un valor mayor a 0",
                "LEN=17" => isEnglish ? "Must contain 17 characters" : "Debe contener exactamente 17 caracteres",
                "LEN=18" => isEnglish ? "Must contain 18 digits" : "Debe contener exactamente 18 dígitos",
                "LEN=5" => isEnglish ? "Must be a 5-digit postal code" : "Debe tener 5 dígitos",
                "SAT_RFC" => isEnglish ? "Valid SAT RFC tax ID" : "Formato RFC válido ante el SAT",
                "CURP_18" => isEnglish ? "Valid 18-character CURP" : "CURP válida de 18 caracteres",
                "UNIQUE" or "UNIQUE_COMPANY" => isEnglish ? "Unique per company" : "Valor único en la empresa",
                "STATUS=AVAILABLE" => isEnglish ? "Must be in Available status" : "Debe estar en estatus Disponible",
                "STATUS=ACTIVE" => isEnglish ? "Must be in Active status" : "Debe estar en estatus Activo",
                _ when t.Contains('|') => (isEnglish ? "Allowed values: " : "Opciones válidas: ") + t.Replace('|', '/').ToLowerInvariant(),
                _ when t.Contains('=') => (isEnglish ? "Condition: " : "Condición: ") + t.Replace('=', ' ').ToLowerInvariant(),
                _ => t
            })
            .Where(s => !string.IsNullOrWhiteSpace(s))
            .ToList();
        return string.Join(". ", tokens);
    }
}
