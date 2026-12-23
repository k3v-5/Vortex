using Vortex.Common.Results;

namespace Vortex.Application.Features.Browsers.DTOs;

public record BrowserQueryRequest
{
    public string BrowserKey { get; init; } = string.Empty;
    public int PageIndex { get; init; } = 1;
    public int PageSize { get; init; } = 25;
    public string? SortColumn { get; init; }
    public bool SortDescending { get; init; }
    public int? CompanyId { get; init; }
    public Dictionary<string, string?> Filters { get; init; } = new(StringComparer.OrdinalIgnoreCase);
}

public record BrowserMetadataDto
{
    public required string Key { get; init; }
    public required string Title { get; init; }
    public IReadOnlyList<BrowserColumnDto> Columns { get; init; } = Array.Empty<BrowserColumnDto>();
    public IReadOnlyList<BrowserFilterDto> Filters { get; init; } = Array.Empty<BrowserFilterDto>();
    public bool AllowExport { get; init; } = true;
}

public record BrowserColumnDto(
    string Field,
    string Header,
    string DataType = "string",
    string? Format = null,
    bool Sortable = true,
    string Alignment = "left");

public record BrowserFilterDto(
    string Field,
    string Label,
    string FilterType, 
    string? LookupKey = null,
    object? DefaultValue = null);
