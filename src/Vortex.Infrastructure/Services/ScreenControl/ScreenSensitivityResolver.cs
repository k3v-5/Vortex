using System;
using System.Collections.Generic;
using System.Linq;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services.ScreenControl;

/// <summary>
/// Resolves a caller's maximum confidentiality tier from identity claims and screen RBAC capabilities.
/// Uses token-aware role evaluation so subordinate roles (e.g. AUX_ADMIN, SOPORTE_ADMIN) are never over-elevated to RESTRICTED.
/// </summary>
public static class ScreenSensitivityResolver
{
    private static readonly char[] RoleTokenSeparators = ['_', '-', '.', ' ', ':', '/'];

    private static readonly HashSet<string> ExactRestrictedRoles = new(StringComparer.Ordinal)
    {
        "SUPER_ADMIN", "GLOBAL_ADMIN", "PLATFORM_OWNER", "SYSTEM_ADMIN", "MASTER_ADMIN",
        "ADMIN", "ADMINISTRADOR", "DIRECTOR", "CONTRALOR", "AUDITOR", "CFO"
    };

    private static readonly HashSet<string> RestrictedHeadTokens = new(StringComparer.Ordinal)
    {
        "ADMIN", "ADMINISTRADOR", "DIRECTOR", "CONTRALOR", "AUDITOR", "CFO"
    };

    private static readonly HashSet<string> SubordinateOrReadOnlyTokens = new(StringComparer.Ordinal)
    {
        "AUX", "AUXILIAR", "ASISTENTE", "ASSISTANT", "BECARIO", "INTERN",
        "JUNIOR", "JR", "PRACTICANTE", "VIEWER", "GUEST", "READONLY",
        "INVITADO", "CONSULTA", "SOPORTE", "SUPPORT", "TRAINEE"
    };

    private static readonly HashSet<string> PiiRoleTokens = new(StringComparer.Ordinal)
    {
        "GERENTE", "MANAGER", "HR", "RH", "NOMINA", "PAYROLL",
        "FACTURACION", "BILLING", "TESORERIA", "TREASURY", "SUPERVISOR"
    };

    private static readonly HashSet<string> BasicReadOnlyTokens = new(StringComparer.Ordinal)
    {
        "GUEST", "READONLY", "VIEWER", "INVITADO", "CONSULTA"
    };

    public static string ResolveMaxSensitivity(
        bool isSuperAdmin,
        IReadOnlyCollection<string>? roles,
        bool canExecute,
        bool canUpdate)
    {
        if (isSuperAdmin)
            return ScreenSensitivityLevels.Restricted;

        var normalizedRoles = (roles ?? Array.Empty<string>())
            .Where(r => !string.IsNullOrWhiteSpace(r))
            .Select(r => r.Trim().ToUpperInvariant())
            .ToList();

        if (normalizedRoles.Any(IsRestrictedRole))
            return ScreenSensitivityLevels.Restricted;

        if (normalizedRoles.Any(IsPiiRole))
            return ScreenSensitivityLevels.Pii;

        if (normalizedRoles.Count > 0 &&
            normalizedRoles.All(IsBasicReadOnlyRole) &&
            !canUpdate &&
            !canExecute)
        {
            return ScreenSensitivityLevels.Public;
        }

        if (canUpdate || canExecute || normalizedRoles.Count > 0)
            return ScreenSensitivityLevels.Internal;

        return ScreenSensitivityLevels.Public;
    }

    private static bool IsRestrictedRole(string normalizedRole)
    {
        if (ExactRestrictedRoles.Contains(normalizedRole))
            return true;

        var tokens = TokenizeRole(normalizedRole);
        if (tokens.Length == 0)
            return false;

        if (tokens.Any(SubordinateOrReadOnlyTokens.Contains))
            return false;

        return tokens.Any(RestrictedHeadTokens.Contains);
    }

    private static bool IsPiiRole(string normalizedRole)
    {
        var tokens = TokenizeRole(normalizedRole);
        if (tokens.Length == 0)
            return false;

        if (tokens.Any(BasicReadOnlyTokens.Contains))
            return false;

        return tokens.Any(PiiRoleTokens.Contains);
    }

    private static bool IsBasicReadOnlyRole(string normalizedRole)
    {
        var tokens = TokenizeRole(normalizedRole);
        return tokens.Length > 0 && tokens.Any(BasicReadOnlyTokens.Contains);
    }

    private static string[] TokenizeRole(string normalizedRole) =>
        normalizedRole.Split(RoleTokenSeparators, StringSplitOptions.RemoveEmptyEntries);
}
