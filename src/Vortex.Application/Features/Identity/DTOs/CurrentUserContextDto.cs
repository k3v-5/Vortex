using System.Collections.Generic;

namespace Vortex.Application.Features.Identity.DTOs;

public record CurrentUserContextDto
{
    public UserInfoResponseDto User { get; init; } = new();
    public CompanyDto ActiveCompany { get; init; } = new();
    public IReadOnlyList<CompanyDto> AvailableCompanies { get; init; } = new List<CompanyDto>();
    public IReadOnlyList<string> Roles { get; init; } = new List<string>();
    public Dictionary<string, PermissionMatrixDto> Permissions { get; init; } = new();
}
