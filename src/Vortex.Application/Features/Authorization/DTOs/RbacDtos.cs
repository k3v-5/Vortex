using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.Authorization.DTOs;

public record SystemUserSummaryDto(
    int Id,
    string Username,
    string Email,
    string FullName,
    int DefaultCompanyId,
    string DefaultCompanyName,
    bool IsSuperAdmin,
    bool IsActive,
    bool IsLockedOut,
    DateTime? LastLoginAtUtc,
    IReadOnlyList<string> AssignedRoles,
    IReadOnlyList<int> AssignedCompanyIds
);

public record SystemUserDetailDto(
    int Id,
    string Username,
    string Email,
    string FullName,
    int DefaultCompanyId,
    string DefaultCompanyName,
    bool IsSuperAdmin,
    bool IsActive,
    bool IsLockedOut,
    DateTime? LockoutEndUtc,
    DateTime? LastLoginAtUtc,
    DateTime CreatedAtUtc,
    IReadOnlyList<UserCompanyAccessItemDto> CompanyAccesses,
    IReadOnlyList<UserRoleAssignmentDto> RoleAssignments
);

public record UserCompanyAccessItemDto(
    int Id,
    int UserId,
    int CompanyId,
    string CompanyName,
    string CompanyTaxId,
    bool IsActive
);

public record UserRoleAssignmentDto(
    int Id,
    int UserId,
    int RoleId,
    string RoleCode,
    string RoleName,
    int? CompanyId,
    string? CompanyName
);

public record UserRoleAssignmentInputDto(
    int RoleId,
    int? CompanyId = null
);

public record CreateSystemUserCommand(
    string Username,
    string Email,
    string FullName,
    string Password,
    int DefaultCompanyId,
    bool IsSuperAdmin = false,
    List<int>? CompanyIds = null,
    List<UserRoleAssignmentInputDto>? Roles = null
);

public record UpdateSystemUserCommand(
    string Email,
    string FullName,
    int DefaultCompanyId,
    bool IsSuperAdmin,
    bool IsActive
);

public record AdminResetUserPasswordCommand(
    string NewPassword
);

public record AssignUserCompaniesCommand(
    List<int> CompanyIds
);

public record AssignUserRolesCommand(
    List<UserRoleAssignmentInputDto> Roles
);

public record SecurityRoleDto(
    int Id,
    string Code,
    string NameEn,
    string NameEs,
    string? Description,
    bool IsActive,
    int PermissionsCount,
    int AssignedUsersCount
);

public record CreateSecurityRoleCommand(
    string Code,
    string NameEn,
    string NameEs,
    string? Description = null
);

public record RolePermissionDto(
    int Id,
    int RoleId,
    int MenuNodeId,
    string MenuNodeCode,
    string MenuNodeTitle,
    string Domain,
    string? CanonicalScreenKey,
    int? CompanyId,
    bool CanView,
    bool CanCreate,
    bool CanUpdate,
    bool CanDelete,
    bool CanExport,
    bool CanExecute
);

public record RolePermissionUpdateItemDto(
    int MenuNodeId,
    int? CompanyId,
    bool CanView,
    bool CanCreate,
    bool CanUpdate,
    bool CanDelete,
    bool CanExport,
    bool CanExecute
);

public record UpdateRolePermissionsCommand(
    List<RolePermissionUpdateItemDto> Permissions
);

public record NavigationNodeHierarchyDto(
    int Id,
    string Code,
    int? ParentId,
    string TitleEn,
    string TitleEs,
    string Icon,
    string? CanonicalScreenKey,
    string? RoutePath,
    int DisplayOrder,
    string Domain,
    bool IsActive
);
