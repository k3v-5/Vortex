using System.Collections.Generic;

namespace Vortex.Application.Features.Identity.DTOs;

public record UserInfoResponseDto
{
    public int Id { get; init; }
    public string Username { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string FullName { get; init; } = string.Empty;
    public int ActiveCompanyId { get; init; }
    public bool IsSuperAdmin { get; init; }
    public IReadOnlyList<string> Roles { get; init; } = new List<string>();
}
