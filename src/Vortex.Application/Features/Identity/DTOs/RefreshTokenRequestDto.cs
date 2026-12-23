namespace Vortex.Application.Features.Identity.DTOs;

public record RefreshTokenRequestDto
{
    public string RefreshToken { get; init; } = string.Empty;
    public int? CompanyId { get; init; }
}
