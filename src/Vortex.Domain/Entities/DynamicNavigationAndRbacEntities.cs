using System;
using System.Collections.Generic;
using System.Linq;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// Canonical 6-action permission taxonomy for Vortex ERP RBAC.
/// </summary>
public enum PermissionType
{
    View = 1,
    Create = 2,
    Update = 3,
    Delete = 4,
    Export = 5,
    Execute = 6
}

/// <summary>
/// String constants and validation helpers for RBAC permissions.
/// </summary>
public static class Permissions
{
    public const string View = "View";
    public const string Create = "Create";
    public const string Update = "Update";
    public const string Delete = "Delete";
    public const string Export = "Export";
    public const string Execute = "Execute";

    public static readonly IReadOnlyList<string> All = new[]
    {
        View,
        Create,
        Update,
        Delete,
        Export,
        Execute
    };

    public static bool IsValid(string? permission) =>
        !string.IsNullOrWhiteSpace(permission) &&
        All.Contains(permission, StringComparer.OrdinalIgnoreCase);

    public static PermissionType? FromString(string? permission) =>
        Enum.TryParse<PermissionType>(permission, ignoreCase: true, out var result)
            ? result
            : null;
}

/// <summary>
/// Hierarchical dynamic navigation menu node cross-referenced with catalog canonical screen keys.
/// </summary>
public class MenuNavigationNode : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public string Code { get; set; } = string.Empty;
    public int? ParentId { get; set; }
    public string TitleEn { get; set; } = string.Empty;
    public string TitleEs { get; set; } = string.Empty;
    public string Icon { get; set; } = "Layers";
    public string? CanonicalScreenKey { get; set; }

    /// <summary>
    /// Alias property providing canonical screen key reference.
    /// </summary>
    public string? ScreenKey
    {
        get => CanonicalScreenKey;
        set => CanonicalScreenKey = value;
    }

    public string? RoutePath { get; set; }
    public int DisplayOrder { get; set; } = 1;
    public string? RequiredPermission { get; set; }
    public string Domain { get; set; } = "Fleet";
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public MenuNavigationNode() { }

    public MenuNavigationNode(
        int id,
        string code,
        int? parentId,
        string titleEn,
        string titleEs,
        string icon,
        string? canonicalScreenKey,
        string? routePath,
        int displayOrder,
        string domain,
        string? requiredPermission = null,
        bool isActive = true)
    {
        Id = id;
        Code = code;
        ParentId = parentId;
        TitleEn = titleEn;
        TitleEs = titleEs;
        Icon = icon;
        CanonicalScreenKey = canonicalScreenKey;
        RoutePath = routePath;
        DisplayOrder = displayOrder;
        Domain = domain;
        RequiredPermission = requiredPermission;
        IsActive = isActive;
        CreatedAtUtc = DateTime.UtcNow;
    }
}

/// <summary>
/// Master user identity with password hash and account lockout tracking.
/// </summary>
public class SystemUser : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public int DefaultCompanyId { get; set; } = 1;
    public bool IsSuperAdmin { get; set; } = false;
    public bool IsActive { get; set; } = true;

    // Security & Lockout properties
    public int FailedLoginCount { get; set; } = 0;
    public DateTime? LockoutEndUtc { get; set; }
    public DateTime? LastLoginAtUtc { get; set; }

    public bool IsLockedOut => LockoutEndUtc.HasValue && LockoutEndUtc.Value > DateTime.UtcNow;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public SystemUser() { }

    public SystemUser(
        int id,
        string username,
        string email,
        string fullName,
        string passwordHash,
        int defaultCompanyId,
        bool isSuperAdmin = false,
        bool isActive = true,
        int failedLoginCount = 0,
        DateTime? lockoutEndUtc = null,
        DateTime? lastLoginAtUtc = null)
    {
        Id = id;
        Username = username;
        Email = email;
        FullName = fullName;
        PasswordHash = passwordHash;
        DefaultCompanyId = defaultCompanyId;
        IsSuperAdmin = isSuperAdmin;
        IsActive = isActive;
        FailedLoginCount = failedLoginCount;
        LockoutEndUtc = lockoutEndUtc;
        LastLoginAtUtc = lastLoginAtUtc;
        CreatedAtUtc = DateTime.UtcNow;
    }
}

/// <summary>
/// Security role definition.
/// </summary>
public class SecurityRole : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public string Code { get; set; } = string.Empty;
    public string NameEn { get; set; } = string.Empty;
    public string NameEs { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public SecurityRole() { }

    public SecurityRole(
        int id,
        string code,
        string nameEn,
        string nameEs,
        string? description = null,
        bool isActive = true)
    {
        Id = id;
        Code = code;
        NameEn = nameEn;
        NameEs = nameEs;
        Description = description;
        IsActive = isActive;
        CreatedAtUtc = DateTime.UtcNow;
    }
}

/// <summary>
/// User multi-company access membership.
/// </summary>
public class UserCompanyAccess : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int UserId { get; set; }
    public int CompanyId { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public UserCompanyAccess() { }

    public UserCompanyAccess(int id, int userId, int companyId, bool isActive = true)
    {
        Id = id;
        UserId = userId;
        CompanyId = companyId;
        IsActive = isActive;
        CreatedAtUtc = DateTime.UtcNow;
    }
}

/// <summary>
/// User assignment to security roles, optionally restricted to a specific company.
/// </summary>
public class UserRoleAssignment : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int UserId { get; set; }
    public int RoleId { get; set; }
    public int? CompanyId { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public UserRoleAssignment() { }

    public UserRoleAssignment(int id, int userId, int roleId, int? companyId = null)
    {
        Id = id;
        UserId = userId;
        RoleId = roleId;
        CompanyId = companyId;
        CreatedAtUtc = DateTime.UtcNow;
    }
}
