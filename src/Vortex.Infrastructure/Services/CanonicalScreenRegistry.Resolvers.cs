using System.Text.RegularExpressions;
using Vortex.Application.Contracts;
using Vortex.Application.Features.Screens.Services;
using Vortex.Common.Results;
using Vortex.Domain.Screens;

namespace Vortex.Infrastructure.Services;

public sealed partial class CanonicalScreenRegistry
{
    private void IndexLegacyScreen(string legacyScreen, string standardName)
    {
        var clean = legacyScreen.Trim().TrimStart('/', '\\');
        IndexAlias(clean, standardName);

        var withoutExt = Path.GetFileNameWithoutExtension(clean);
        if (!string.Equals(withoutExt, clean, StringComparison.OrdinalIgnoreCase))
        {
            IndexAlias(withoutExt, standardName);
        }

        var kebab = ToKebabCase(withoutExt);
        if (!string.Equals(kebab, withoutExt, StringComparison.OrdinalIgnoreCase))
        {
            IndexAlias(kebab, standardName);
        }

        var alphanumeric = Regex.Replace(withoutExt, @"[^a-zA-Z0-9]", "").ToLowerInvariant();
        if (!string.IsNullOrEmpty(alphanumeric))
        {
            _aliasToStandardName.TryAdd(alphanumeric, standardName);
        }
    }

    private void IndexAlias(string alias, string standardName)
    {
        if (string.IsNullOrWhiteSpace(alias)) return;

        var clean = alias.Trim();
        _aliasToStandardName.TryAdd(clean, standardName);

        if (clean.EndsWith(".aspx", StringComparison.OrdinalIgnoreCase) ||
            clean.EndsWith(".ascx", StringComparison.OrdinalIgnoreCase))
        {
            var noExt = Path.GetFileNameWithoutExtension(clean);
            _aliasToStandardName.TryAdd(noExt, standardName);
            var kebab = ToKebabCase(noExt);
            _aliasToStandardName.TryAdd(kebab, standardName);
        }
    }

    public bool TryGetDefinition(string input, out CanonicalScreenDefinition? definition)
    {
        definition = null;
        if (string.IsNullOrWhiteSpace(input)) return false;

        var clean = input.Trim().TrimStart('/', '\\');
        var queryIdx = clean.IndexOf('?');
        if (queryIdx >= 0) clean = clean.Substring(0, queryIdx);
        var hashIdx = clean.IndexOf('#');
        if (hashIdx >= 0) clean = clean.Substring(0, hashIdx);
        clean = clean.TrimEnd('/', '\\');

        if (string.IsNullOrWhiteSpace(clean)) return false;

        if (_definitionsByStandardName.TryGetValue(clean, out definition))
            return true;

        if (_definitionsByKey.TryGetValue(clean, out definition))
            return true;

        if (_definitionsBySp.TryGetValue(clean, out definition))
            return true;

        var bare = ExtractBareProcedureName(clean);
        if (!string.IsNullOrEmpty(bare) && !string.Equals(bare, clean, StringComparison.OrdinalIgnoreCase))
        {
            if (_definitionsBySp.TryGetValue(bare, out definition))
                return true;
            if (_definitionsByStandardName.TryGetValue(bare, out definition))
                return true;
            if (_definitionsByKey.TryGetValue(bare, out definition))
                return true;
        }

        if (_keyToStandardName.TryGetValue(clean, out var stdNameFromKey) &&
            _definitionsByStandardName.TryGetValue(stdNameFromKey, out definition))
            return true;

        if (_aliasToStandardName.TryGetValue(clean, out var stdNameFromAlias))
        {
            if (_definitionsByStandardName.TryGetValue(stdNameFromAlias, out definition))
                return true;
            if (_definitionsByKey.TryGetValue(stdNameFromAlias, out definition))
                return true;
            if (!string.Equals(stdNameFromAlias, clean, StringComparison.OrdinalIgnoreCase) &&
                TryGetDefinition(stdNameFromAlias, out definition))
                return true;
        }

        if (clean.EndsWith(".aspx", StringComparison.OrdinalIgnoreCase) ||
            clean.EndsWith(".ascx", StringComparison.OrdinalIgnoreCase))
        {
            var noExt = Path.GetFileNameWithoutExtension(clean);
            if (TryGetDefinition(noExt, out definition))
                return true;

            var kebab = ToKebabCase(noExt);
            if (TryGetDefinition(kebab, out definition))
                return true;
        }

        var kebabCandidate = ToKebabCase(clean);
        if (!string.Equals(kebabCandidate, clean, StringComparison.OrdinalIgnoreCase) &&
            _aliasToStandardName.TryGetValue(kebabCandidate, out var stdNameFromKebab) &&
            _definitionsByStandardName.TryGetValue(stdNameFromKebab, out definition))
            return true;

        var alphanumeric = Regex.Replace(clean, @"[^a-zA-Z0-9]", "").ToLowerInvariant();
        if (!string.IsNullOrEmpty(alphanumeric) &&
            _aliasToStandardName.TryGetValue(alphanumeric, out var stdNameFromAlpha) &&
            _definitionsByStandardName.TryGetValue(stdNameFromAlpha, out definition))
            return true;

        return false;
    }

    public Result<ScreenResolutionDto> Resolve(string screenKeyOrStandardName)
    {
        if (string.IsNullOrWhiteSpace(screenKeyOrStandardName))
        {
            return Result<ScreenResolutionDto>.Failure("El identificador de pantalla no puede ser nulo o vacío.", "INVALID_SCREEN_IDENTIFIER");
        }

        if (TryGetDefinition(screenKeyOrStandardName, out var def) && def != null)
        {
            return Result<ScreenResolutionDto>.Success(new ScreenResolutionDto(
                PrimaryKey: def.Key,
                StandardName: def.StandardName,
                Domain: def.Domain,
                FunctionalType: def.FunctionalType,
                Found: true));
        }

        return Result<ScreenResolutionDto>.Failure(
            $"No se pudo resolver la pantalla canónica para '{screenKeyOrStandardName}'.",
            "SCREEN_NOT_FOUND");
    }

    public string ResolvePrimaryKey(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return string.Empty;

        if (TryResolvePrimaryKey(input, out var primaryKey))
            return primaryKey;

        return input;
    }

    public bool TryResolvePrimaryKey(string input, out string primaryKey)
    {
        primaryKey = string.Empty;
        if (TryGetDefinition(input, out var def) && def != null)
        {
            primaryKey = def.Key;
            return true;
        }
        return false;
    }

    public bool TryResolveStandardName(string input, out string standardName)
    {
        standardName = string.Empty;
        if (TryGetDefinition(input, out var def) && def != null)
        {
            standardName = def.StandardName;
            return true;
        }
        return false;
    }

    #region ISqlProcedureResolver Implementation

    public string ResolveCanonicalProcedureName(string procedureNameOrLegacy)
    {
        if (string.IsNullOrWhiteSpace(procedureNameOrLegacy))
            return string.Empty;

        var bare = ExtractBareProcedureName(procedureNameOrLegacy);
        if (string.IsNullOrWhiteSpace(bare))
            return string.Empty;

        if (_legacyToCanonicalSp.TryGetValue(bare, out var canonical))
            return canonical;

        if (_definitionsBySp.TryGetValue(bare, out var def) && !string.IsNullOrWhiteSpace(def.StandardStoredProcedure))
            return def.StandardStoredProcedure;

        return bare;
    }

    public string ResolveLegacyProcedureName(string procedureNameOrCanonical)
    {
        if (string.IsNullOrWhiteSpace(procedureNameOrCanonical))
            return string.Empty;

        var bare = ExtractBareProcedureName(procedureNameOrCanonical);
        if (string.IsNullOrWhiteSpace(bare))
            return string.Empty;

        if (_canonicalToLegacySp.TryGetValue(bare, out var legacy) && IsValidProcedureName(legacy))
            return legacy;

        if (_definitionsBySp.TryGetValue(bare, out var def) && !string.IsNullOrWhiteSpace(def.LegacyStoredProcedure) && IsValidProcedureName(def.LegacyStoredProcedure))
            return def.LegacyStoredProcedure;

        return bare;
    }

    public bool TryResolveCanonical(string input, out string canonicalProcedureName)
    {
        canonicalProcedureName = string.Empty;
        if (string.IsNullOrWhiteSpace(input))
            return false;

        var bare = ExtractBareProcedureName(input);
        if (string.IsNullOrWhiteSpace(bare))
            return false;

        if (_legacyToCanonicalSp.TryGetValue(bare, out var canonical))
        {
            canonicalProcedureName = canonical;
            return true;
        }

        if (_definitionsBySp.TryGetValue(bare, out var def) && !string.IsNullOrWhiteSpace(def.StandardStoredProcedure))
        {
            canonicalProcedureName = def.StandardStoredProcedure;
            return true;
        }

        if (bare.StartsWith("usp_", StringComparison.OrdinalIgnoreCase) ||
            bare.StartsWith("udf_", StringComparison.OrdinalIgnoreCase) ||
            bare.StartsWith("tvf_", StringComparison.OrdinalIgnoreCase) ||
            bare.StartsWith("trg_", StringComparison.OrdinalIgnoreCase) ||
            bare.StartsWith("vw_", StringComparison.OrdinalIgnoreCase))
        {
            canonicalProcedureName = bare;
            return true;
        }

        return false;
    }

    public bool TryResolveLegacy(string input, out string legacyProcedureName)
    {
        legacyProcedureName = string.Empty;
        if (string.IsNullOrWhiteSpace(input))
            return false;

        var bare = ExtractBareProcedureName(input);
        if (string.IsNullOrWhiteSpace(bare))
            return false;

        if (_canonicalToLegacySp.TryGetValue(bare, out var legacy) && IsValidProcedureName(legacy))
        {
            legacyProcedureName = legacy;
            return true;
        }

        if (_definitionsBySp.TryGetValue(bare, out var def) && !string.IsNullOrWhiteSpace(def.LegacyStoredProcedure) && IsValidProcedureName(def.LegacyStoredProcedure))
        {
            legacyProcedureName = def.LegacyStoredProcedure;
            return true;
        }

        return false;
    }

    #endregion
}
