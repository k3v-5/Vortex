namespace Vortex.Domain.Screens;

public sealed record CanonicalScreenDefinition(
    string Key,
    string StandardName,
    string Domain,
    string FunctionalType,
    string? LegacyScreen = null,
    string? StoredProcedure = null,
    IReadOnlyList<string>? Aliases = null,
    string? StandardStoredProcedure = null,
    string? LegacyStoredProcedure = null,
    string? ModernEntity = null)
{
    public IReadOnlyList<string> Aliases { get; init; } = Aliases ?? Array.Empty<string>();
    public string? StandardStoredProcedure { get; init; } = StandardStoredProcedure ?? (StoredProcedure != null && StoredProcedure.StartsWith("usp_", StringComparison.OrdinalIgnoreCase) ? StoredProcedure : null);
    public string? LegacyStoredProcedure { get; init; } = LegacyStoredProcedure ?? (StoredProcedure != null && !StoredProcedure.StartsWith("usp_", StringComparison.OrdinalIgnoreCase) ? StoredProcedure : null);
}
