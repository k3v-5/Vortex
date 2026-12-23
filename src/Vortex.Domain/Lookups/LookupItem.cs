namespace Vortex.Domain.Lookups;

public record LookupItem
{
    public required string Id { get; init; }
    public string? Code { get; init; }
    public required string Description { get; init; }
    public bool IsActive { get; init; } = true;
    public IReadOnlyDictionary<string, object?> Metadata { get; init; } = new Dictionary<string, object?>();
}

public record LookupDefinition
{
    public required string Key { get; init; }
    public required string DisplayName { get; init; }
    public required string StoredProcedureName { get; init; }
    public string? DescriptionColumn { get; init; } = "Descripcion";
    public string? IdColumn { get; init; } = "ID";
    public string? CodeColumn { get; init; } = "Codigo";
    public IReadOnlyList<string> VisibleColumns { get; init; } = Array.Empty<string>();
    public bool RequiresCompanyId { get; init; } = true;
    public IReadOnlyDictionary<string, object?> DefaultParameters { get; init; } = new Dictionary<string, object?>();
}
