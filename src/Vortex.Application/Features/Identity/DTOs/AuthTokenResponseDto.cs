namespace Vortex.Application.Features.Identity.DTOs;

public record AuthTokenResponseDto
{
    public string AccessToken { get; init; } = string.Empty;
    public string RefreshToken { get; init; } = string.Empty;
    public string RefreshStrategy { get; init; } = "body";
    public int ExpiresIn { get; init; } = 900;
    public string TokenType { get; init; } = "Bearer";
    public UserInfoResponseDto User { get; init; } = new();
}
