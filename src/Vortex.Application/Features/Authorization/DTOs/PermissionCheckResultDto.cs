namespace Vortex.Application.Features.Authorization.DTOs;

/// <summary>
/// Result DTO for permission evaluation responses.
/// </summary>
public record PermissionCheckResultDto
{
    public bool IsGranted { get; init; }
    public string? Reason { get; init; }
    public string ScreenKey { get; init; } = string.Empty;
    public int? MenuNodeId { get; init; }
    public string Permission { get; init; } = string.Empty;
}
