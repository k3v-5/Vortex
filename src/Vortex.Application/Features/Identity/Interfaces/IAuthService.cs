using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.Identity.DTOs;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Identity.Interfaces;

public interface IAuthService
{
    Task<Result<AuthTokenResponseDto>> LoginAsync(LoginRequestDto request, string ipAddress, CancellationToken ct = default);
    Task<Result<AuthTokenResponseDto>> RefreshTokenAsync(RefreshTokenRequestDto request, string ipAddress, CancellationToken ct = default);
    Task<Result> LogoutAsync(string refreshToken, string ipAddress, CancellationToken ct = default);
    Task<Result<CurrentUserContextDto>> GetCurrentUserContextAsync(int userId, int companyId, CancellationToken ct = default);
}
