using Vortex.Common.Results;
using Vortex.Domain.Lookups;

namespace Vortex.Application.Features.Lookups.DTOs;

public record LookupQueryRequest
{
    public required string LookupKey { get; init; }
    public string? Filter { get; init; }
    public int? CompanyId { get; init; }
    public int Limit { get; init; } = 50;
}

public record LookupItemDto
{
    public required string Id { get; init; }
    public string? Code { get; init; }
    public required string Description { get; init; }
    public IReadOnlyDictionary<string, object?> AdditionalData { get; init; } = new Dictionary<string, object?>();
}

public record LookupMetadataDto
{
    public required string Key { get; init; }
    public required string Title { get; init; }
    public IReadOnlyList<LookupColumnDto> Columns { get; init; } = Array.Empty<LookupColumnDto>();
}

public record LookupColumnDto(string Field, string Header, int? Width = null);
