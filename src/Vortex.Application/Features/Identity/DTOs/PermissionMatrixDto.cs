using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.Identity.DTOs;

public record PermissionMatrixDto
{
    public bool CanView { get; init; }
    public bool CanCreate { get; init; }
    public bool CanUpdate { get; init; }
    public bool CanDelete { get; init; }
    public bool CanExport { get; init; }
    public bool CanExecute { get; init; }

    public int UserId { get; init; }
    public int CompanyId { get; init; }
    public bool IsSuperAdmin { get; init; }
    public IReadOnlyDictionary<string, PermissionMatrixDto> Screens { get; init; } = new Dictionary<string, PermissionMatrixDto>(StringComparer.OrdinalIgnoreCase);
    public IReadOnlyDictionary<int, PermissionMatrixDto> Nodes { get; init; } = new Dictionary<int, PermissionMatrixDto>();

    public bool HasPermission(string permission)
    {
        if (string.IsNullOrWhiteSpace(permission)) return false;
        return permission.Trim().ToLowerInvariant() switch
        {
            "view" => CanView,
            "create" => CanCreate,
            "update" => CanUpdate,
            "delete" => CanDelete,
            "export" => CanExport,
            "execute" => CanExecute,
            _ => false
        };
    }

    public bool HasPermission(string screenKey, string permission)
    {
        if (string.IsNullOrWhiteSpace(screenKey)) return false;
        if (Screens.TryGetValue(screenKey, out var screen))
        {
            return screen.HasPermission(permission);
        }
        return false;
    }

    public bool HasNodePermission(int menuNodeId, string permission)
    {
        if (Nodes.TryGetValue(menuNodeId, out var node))
        {
            return node.HasNodePermissionDirect(permission);
        }
        return false;
    }

    private bool HasNodePermissionDirect(string permission) => HasPermission(permission);
}

