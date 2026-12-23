using System.Collections.Generic;

namespace Vortex.Application.Features.Navigation;

public record MenuNodeDto(
    int Id,
    string Code,
    int? ParentId,
    string Title,
    string TitleEn,
    string TitleEs,
    string Icon,
    string? CanonicalScreenKey,
    string? RoutePath,
    int DisplayOrder,
    string Domain,
    List<MenuNodeDto> Children
);

public record UserAccessibleCompanyDto(
    int CompanyId,
    string BusinessName,
    string TradeName,
    string CompanyCode,
    bool IsCurrent
);

public record CurrentUserContextDto(
    int UserId,
    string Username,
    string FullName,
    string Email,
    int CurrentCompanyId,
    string CurrentCompanyName,
    bool IsSuperAdmin,
    List<string> Roles,
    List<UserAccessibleCompanyDto> AccessibleCompanies
);

public interface IDynamicMenuNavigationService
{
    Task<List<MenuNodeDto>> GetUserMenuAsync(int userId, int companyId, string language = "en", CancellationToken cancellationToken = default);
    Task<CurrentUserContextDto> GetUserContextAsync(int userId, int currentCompanyId, CancellationToken cancellationToken = default);
}
