namespace Vortex.Application.Features.Authorization.DTOs;

/// <summary>
/// Request DTO for querying user permission evaluation.
/// </summary>
public record PermissionCheckRequestDto
{
    public int UserId { get; init; }
    public int CompanyId { get; init; }
    public string? ScreenKey { get; init; }
    public int? MenuNodeId { get; init; }
    public string Permission { get; init; } = string.Empty;
}
