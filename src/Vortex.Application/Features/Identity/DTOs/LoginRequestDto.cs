namespace Vortex.Application.Features.Identity.DTOs;

public record LoginRequestDto
{
    public string Username { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
    public int? CompanyId { get; init; }
}
