using System.Collections.Concurrent;
using Vortex.Application.Contracts;
using Vortex.Application.Features.Screens.Services;
using Vortex.Domain.Screens;

namespace Vortex.Infrastructure.Services;

public sealed partial class CanonicalScreenRegistry : IScreenNameResolver, ISqlProcedureResolver
{
    private static readonly Lazy<CanonicalScreenRegistry> _defaultInstance =
        new(() => CreateDefaultRegistry());

    public static CanonicalScreenRegistry Default => _defaultInstance.Value;

    private readonly ConcurrentDictionary<string, CanonicalScreenDefinition> _definitionsByStandardName =
        new(StringComparer.OrdinalIgnoreCase);

    private readonly ConcurrentDictionary<string, CanonicalScreenDefinition> _definitionsByKey =
        new(StringComparer.OrdinalIgnoreCase);

    private readonly ConcurrentDictionary<string, string> _standardNameToKey =
        new(StringComparer.OrdinalIgnoreCase);

    private readonly ConcurrentDictionary<string, string> _keyToStandardName =
        new(StringComparer.OrdinalIgnoreCase);

    private readonly ConcurrentDictionary<string, string> _aliasToStandardName =
        new(StringComparer.OrdinalIgnoreCase);

    private readonly ConcurrentDictionary<string, string> _legacyToCanonicalSp =
        new(StringComparer.OrdinalIgnoreCase);

    private readonly ConcurrentDictionary<string, string> _canonicalToLegacySp =
        new(StringComparer.OrdinalIgnoreCase);

    private readonly ConcurrentDictionary<string, CanonicalScreenDefinition> _definitionsBySp =
        new(StringComparer.OrdinalIgnoreCase);

    public int Count => _definitionsByStandardName.Count;

    public CanonicalScreenRegistry()
    {
    }

    public void Register(CanonicalScreenDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentException.ThrowIfNullOrWhiteSpace(definition.Key);
        ArgumentException.ThrowIfNullOrWhiteSpace(definition.StandardName);

        _definitionsByStandardName[definition.StandardName] = definition;
        _standardNameToKey[definition.StandardName] = definition.Key;

        _definitionsByKey.TryAdd(definition.Key, definition);
        _keyToStandardName.TryAdd(definition.Key, definition.StandardName);

        if (definition.Aliases != null)
        {
            foreach (var alias in definition.Aliases)
            {
                IndexAlias(alias, definition.StandardName);
            }
        }

        if (!string.IsNullOrWhiteSpace(definition.LegacyScreen))
        {
            IndexLegacyScreen(definition.LegacyScreen, definition.StandardName);
        }

        var stdSp = definition.StandardStoredProcedure ??
                    (definition.StoredProcedure != null && definition.StoredProcedure.StartsWith("usp_", StringComparison.OrdinalIgnoreCase)
                        ? definition.StoredProcedure
                        : null);

        var legSp = definition.LegacyStoredProcedure ??
                    (definition.StoredProcedure != null && !definition.StoredProcedure.StartsWith("usp_", StringComparison.OrdinalIgnoreCase)
                        ? definition.StoredProcedure
                        : null);

        if (IsValidProcedureName(stdSp))
        {
            var bareStd = ExtractBareProcedureName(stdSp!);
            _definitionsBySp[bareStd] = definition;
            IndexAlias(bareStd, definition.StandardName);
            if (IsValidProcedureName(legSp))
            {
                var bareLeg = ExtractBareProcedureName(legSp!);
                _canonicalToLegacySp[bareStd] = bareLeg;
            }
        }

        if (IsValidProcedureName(legSp))
        {
            var bareLeg = ExtractBareProcedureName(legSp!);
            _definitionsBySp[bareLeg] = definition;
            IndexAlias(bareLeg, definition.StandardName);
            if (IsValidProcedureName(stdSp))
            {
                var bareStd = ExtractBareProcedureName(stdSp!);
                _legacyToCanonicalSp[bareLeg] = bareStd;
            }
        }

        if (IsValidProcedureName(definition.StoredProcedure))
        {
            var bareStored = ExtractBareProcedureName(definition.StoredProcedure!);
            _definitionsBySp[bareStored] = definition;
            IndexAlias(bareStored, definition.StandardName);
        }
    }

    public void RegisterProcedureMapping(string legacyStoredProcedure, string canonicalStoredProcedure)
    {
        if (!IsValidProcedureName(legacyStoredProcedure) || !IsValidProcedureName(canonicalStoredProcedure))
            return;

        var leg = ExtractBareProcedureName(legacyStoredProcedure);
        var can = ExtractBareProcedureName(canonicalStoredProcedure);

        _legacyToCanonicalSp[leg] = can;
        _canonicalToLegacySp[can] = leg;

        if (_definitionsByStandardName.TryGetValue(can, out var def) ||
            _definitionsBySp.TryGetValue(can, out def) ||
            _definitionsBySp.TryGetValue(leg, out def))
        {
            _definitionsBySp[leg] = def;
            _definitionsBySp[can] = def;
            IndexAlias(leg, def.StandardName);
            IndexAlias(can, def.StandardName);
        }
    }

    public void RegisterAlias(string alias, string primaryKeyOrStandardName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(alias);
        ArgumentException.ThrowIfNullOrWhiteSpace(primaryKeyOrStandardName);

        if (_definitionsByStandardName.TryGetValue(primaryKeyOrStandardName, out var def) ||
            _definitionsByKey.TryGetValue(primaryKeyOrStandardName, out def))
        {
            IndexAlias(alias, def.StandardName);
        }
        else if (_aliasToStandardName.TryGetValue(primaryKeyOrStandardName, out var stdName))
        {
            IndexAlias(alias, stdName);
        }
        else
        {
            IndexAlias(alias, primaryKeyOrStandardName);
        }
    }

    public static string ToKebabCase(string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return string.Empty;

        var step1 = System.Text.RegularExpressions.Regex.Replace(input, @"[_\s]+", "-");
        var step2 = System.Text.RegularExpressions.Regex.Replace(step1, @"([A-Z]+)([A-Z][a-z])", "$1-$2");
        var step3 = System.Text.RegularExpressions.Regex.Replace(step2, @"([a-z0-9])([A-Z])", "$1-$2");
        return step3.ToLowerInvariant();
    }

    public static string ExtractBareProcedureName(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return string.Empty;

        var clean = input.Trim();
        var dotIdx = clean.LastIndexOf('.');
        if (dotIdx >= 0 && dotIdx < clean.Length - 1)
        {
            clean = clean.Substring(dotIdx + 1);
        }
        clean = clean.Trim().Trim('[', ']', '"', '`').Trim();
        return clean;
    }

    public static bool IsValidProcedureName(string? name)
    {
        if (string.IsNullOrWhiteSpace(name)) return false;
        var clean = ExtractBareProcedureName(name);
        if (string.IsNullOrWhiteSpace(clean)) return false;
        if (string.Equals(clean, "Desconocido", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(clean, "None", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(clean, "N/A", StringComparison.OrdinalIgnoreCase) ||
            clean.Contains('*') || clean.Contains('?'))
        {
            return false;
        }
        return true;
    }

    public IReadOnlyList<CanonicalScreenDefinition> GetAllScreens()
    {
        return _definitionsByStandardName.Values.ToList();
    }

    public string Normalize(string procedureName)
    {
        if (string.IsNullOrWhiteSpace(procedureName))
            return string.Empty;

        return ResolveCanonicalProcedureName(procedureName);
    }
}
