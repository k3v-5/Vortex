namespace Vortex.Application.Features.ScreenViews.DTOs;

public record ScreenViewDto
{
    public int Id { get; init; }
    public int CompanyId { get; init; }
    public required string ScreenKey { get; init; }
    public required string ViewName { get; init; }
    public required string LayoutJson { get; init; }
    public bool IsDefault { get; init; }
}

public record SaveScreenViewRequest
{
    public int CompanyId { get; init; }
    public required string ScreenKey { get; init; }
    public required string ViewName { get; init; }
    public required string LayoutJson { get; init; }
    public bool IsDefault { get; init; } = true;
}
