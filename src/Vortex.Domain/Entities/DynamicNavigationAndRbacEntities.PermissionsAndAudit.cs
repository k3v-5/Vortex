using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// Screen permission matrix by role and optional company, supporting the 6 canonical permission actions.
/// </summary>
public class RoleMenuPermission : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int RoleId { get; set; }
    public int MenuNodeId { get; set; }
    public int? CompanyId { get; set; } // null = applies across all companies

    public bool CanView { get; set; } = true;
    public bool CanCreate { get; set; } = false;
    public bool CanUpdate { get; set; } = false;
    public bool CanDelete { get; set; } = false;
    public bool CanExport { get; set; } = false;
    public bool CanExecute { get; set; } = false;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public RoleMenuPermission() { }

    /// <summary>
    /// Preserves binary compatibility with existing seeding calls (e.g. DataSeederService).
    /// </summary>
    public RoleMenuPermission(int id, int roleId, int menuNodeId, bool canView = true, bool canExecute = true)
    {
        Id = id;
        RoleId = roleId;
        MenuNodeId = menuNodeId;
        CanView = canView;
        CanExecute = canExecute;
        CreatedAtUtc = DateTime.UtcNow;
    }

    /// <summary>
    /// Complete constructor for the 6-flag permission matrix.
    /// </summary>
    public RoleMenuPermission(
        int id,
        int roleId,
        int menuNodeId,
        bool canView,
        bool canCreate,
        bool canUpdate,
        bool canDelete,
        bool canExport,
        bool canExecute,
        int? companyId = null)
    {
        Id = id;
        RoleId = roleId;
        MenuNodeId = menuNodeId;
        CanView = canView;
        CanCreate = canCreate;
        CanUpdate = canUpdate;
        CanDelete = canDelete;
        CanExport = canExport;
        CanExecute = canExecute;
        CompanyId = companyId;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public bool HasPermission(PermissionType type) => type switch
    {
        PermissionType.View => CanView,
        PermissionType.Create => CanCreate,
        PermissionType.Update => CanUpdate,
        PermissionType.Delete => CanDelete,
        PermissionType.Export => CanExport,
        PermissionType.Execute => CanExecute,
        _ => false
    };

    public bool HasPermission(string permissionName) =>
        Permissions.FromString(permissionName) is { } type && HasPermission(type);
}

/// <summary>
/// Per-user permission override (grant or deny). In conflict resolution, deny wins.
/// </summary>
public class UserPermissionOverride : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int UserId { get; set; }
    public int? CompanyId { get; set; } // null = applies across all companies
    public int? MenuNodeId { get; set; } // null = applies across all menu nodes
    public string Permission { get; set; } = string.Empty; // View, Create, Update, Delete, Export, Execute
    public bool IsGranted { get; set; } // true = grant, false = deny (deny wins)

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public UserPermissionOverride() { }

    public UserPermissionOverride(
        int id,
        int userId,
        int? companyId,
        int? menuNodeId,
        string permission,
        bool isGranted)
    {
        Id = id;
        UserId = userId;
        CompanyId = companyId;
        MenuNodeId = menuNodeId;
        Permission = permission;
        IsGranted = isGranted;
        CreatedAtUtc = DateTime.UtcNow;
    }
}

/// <summary>
/// Database-driven mapping of API route prefixes to screen navigation nodes.
/// </summary>
public class ApiRoutePermissionMap : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public string RoutePrefix { get; set; } = string.Empty; // e.g. "/api/v1/assignment-orders"
    public int MenuNodeId { get; set; }
    public string? HttpMethod { get; set; } // null = all verbs, or "GET", "POST", "PUT", "DELETE", "PATCH"
    public string? RequiredPermission { get; set; } // null = infer from HTTP verb, or explicit "Export", "Execute"
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public ApiRoutePermissionMap() { }

    public ApiRoutePermissionMap(
        int id,
        string routePrefix,
        int menuNodeId,
        string? httpMethod = null,
        string? requiredPermission = null,
        bool isActive = true)
    {
        Id = id;
        RoutePrefix = routePrefix;
        MenuNodeId = menuNodeId;
        HttpMethod = httpMethod;
        RequiredPermission = requiredPermission;
        IsActive = isActive;
        CreatedAtUtc = DateTime.UtcNow;
    }
}

/// <summary>
/// Persisted rotating refresh tokens for JWT authentication sessions.
/// </summary>
public class UserRefreshToken : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int UserId { get; set; }
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAtUtc { get; set; }
    public bool IsRevoked { get; set; } = false;
    public DateTime? RevokedAtUtc { get; set; }
    public string? ReplacedByToken { get; set; }
    public string? CreatedByIp { get; set; }
    public string? RevokedByIp { get; set; }

    public bool IsExpired => DateTime.UtcNow >= ExpiresAtUtc;
    public bool IsActive => !IsRevoked && !IsExpired && !IsDeleted;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public UserRefreshToken() { }

    public UserRefreshToken(
        int id,
        int userId,
        string token,
        DateTime expiresAtUtc,
        string? createdByIp = null)
    {
        Id = id;
        UserId = userId;
        Token = token;
        ExpiresAtUtc = expiresAtUtc;
        CreatedByIp = createdByIp;
        CreatedAtUtc = DateTime.UtcNow;
    }
}

/// <summary>
/// Security audit log recording denied accesses, logins, and write mutations.
/// Uses 64-bit ID (Entity<long>) for high-volume time-series storage.
/// </summary>
public class SecurityAuditLog : Entity<long>, IAuditableEntity, ISoftDeletable
{
    public int? UserId { get; set; }
    public string? Username { get; set; }
    public int? CompanyId { get; set; }
    public string? ScreenKey { get; set; }
    public string Action { get; set; } = string.Empty;
    public string? HttpMethod { get; set; }
    public string? Route { get; set; }

    public string? RoutePath
    {
        get => Route;
        set => Route = value;
    }

    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
    public int StatusCode { get; set; }
    public string? Details { get; set; }

    public DateTime TimestampUtc { get; set; } = DateTime.UtcNow;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public SecurityAuditLog() { }

    public SecurityAuditLog(
        long id,
        int? userId,
        string? username,
        int? companyId,
        string? screenKey,
        string action,
        int statusCode,
        string? httpMethod = null,
        string? route = null,
        string? ipAddress = null,
        string? userAgent = null,
        string? details = null,
        DateTime? timestampUtc = null)
    {
        Id = id;
        UserId = userId;
        Username = username;
        CompanyId = companyId;
        ScreenKey = screenKey;
        Action = action;
        StatusCode = statusCode;
        HttpMethod = httpMethod;
        Route = route;
        IpAddress = ipAddress;
        UserAgent = userAgent;
        Details = details;
        TimestampUtc = timestampUtc ?? DateTime.UtcNow;
        CreatedAtUtc = DateTime.UtcNow;
        CreatedBy = username ?? "SYSTEM";
    }
}
