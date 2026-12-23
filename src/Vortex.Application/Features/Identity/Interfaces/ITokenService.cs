using System.Collections.Generic;
using System.Security.Claims;
using Vortex.Domain.Entities;

namespace Vortex.Application.Features.Identity.Interfaces;

public interface ITokenService
{
    string GenerateAccessToken(SystemUser user, int companyId, IEnumerable<string> roles);
    string GenerateRefreshToken();
    ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
}
