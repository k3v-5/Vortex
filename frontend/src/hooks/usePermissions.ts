import { createContext, useContext, useMemo } from 'react';
import { useAuth } from '../contexts/AuthContext';
import { PermissionMatrixDto } from '../api/client';

export interface UserScreenPermissions {
  canView: boolean;
  canCreate: boolean;
  canUpdate: boolean;
  canDelete: boolean;
  canExport: boolean;
  canExecute: boolean;
  isSuperAdmin: boolean;
}

export interface ScreenPermissionContextValue {
  screenKey: string;
  permissions: UserScreenPermissions;
}

export const ScreenPermissionContext = createContext<ScreenPermissionContextValue | null>(null);

export function useScreenPermissionContext(): ScreenPermissionContextValue | null {
  return useContext(ScreenPermissionContext);
}

/**
 * Hook to retrieve operational RBAC permissions for a given screenKey.
 * Evaluates SuperAdmin privileges and the company's dynamic permission matrix
 * with deny-by-default fallback.
 */
export function usePermissions(screenKey?: string): UserScreenPermissions {
  const { user, permissions: permissionsMatrix } = useAuth();
  const screenContext = useContext(ScreenPermissionContext);

  const effectiveScreenKey = screenKey || screenContext?.screenKey || '';

  return useMemo<UserScreenPermissions>(() => {
    // 1. Super Admin and Platform Owner bypass (strictly exact role codes, not SECURITY_ADMIN)
    if (
      user?.isSuperAdmin ||
      user?.isPlatformOwner ||
      user?.roles?.some((r) => /^(super_?admin|platform_?owner)$/i.test(r))
    ) {
      return {
        canView: true,
        canCreate: true,
        canUpdate: true,
        canDelete: true,
        canExport: true,
        canExecute: true,
        isSuperAdmin: true,
      };
    }

    // 3. If no screenKey provided, check if context has permissions already
    if (!effectiveScreenKey) {
      if (screenContext?.permissions) {
        return screenContext.permissions;
      }
      return {
        canView: false,
        canCreate: false,
        canUpdate: false,
        canDelete: false,
        canExport: false,
        canExecute: false,
        isSuperAdmin: false,
      };
    }

    // 4. Look up screenKey in permissionsMatrix (case-insensitive lookup)
    let foundPerm: PermissionMatrixDto | undefined = permissionsMatrix[effectiveScreenKey];

    if (!foundPerm) {
      const lowerKey = effectiveScreenKey.toLowerCase();
      const matchedKey = Object.keys(permissionsMatrix).find(
        (k) => k.toLowerCase() === lowerKey
      );
      if (matchedKey) {
        foundPerm = permissionsMatrix[matchedKey];
      }
    }

    if (foundPerm) {
      return {
        canView: Boolean(foundPerm.canView),
        canCreate: Boolean(foundPerm.canCreate),
        canUpdate: Boolean(foundPerm.canUpdate),
        canDelete: Boolean(foundPerm.canDelete),
        canExport: Boolean(foundPerm.canExport),
        canExecute: Boolean(foundPerm.canExecute),
        isSuperAdmin: false,
      };
    }

    // 5. Deny by default
    return {
      canView: false,
      canCreate: false,
      canUpdate: false,
      canDelete: false,
      canExport: false,
      canExecute: false,
      isSuperAdmin: false,
    };
  }, [user, permissionsMatrix, effectiveScreenKey, screenContext]);
}

const DENY_ALL_PERMISSIONS: UserScreenPermissions = {
  canView: false,
  canCreate: false,
  canUpdate: false,
  canDelete: false,
  canExport: false,
  canExecute: false,
  isSuperAdmin: false,
};

/**
 * Resolves permissions for embedded modular components (LookupPicker, DynamicBrowserGrid, DynamicCrudModal).
 * - SuperAdmin / PlatformOwner always receive full access.
 * - If componentKey matches an explicit entry in permissionsMatrix, that entry is enforced strictly.
 * - If componentKey is a canonical screen key (Domain.Screen), missing entries remain deny-by-default.
 * - If componentKey is a non-canonical catalog/browser slug (e.g. 'unidades-tracto', 'talleres'),
 *   it inherits the enclosing <PermissionGuard>'s ScreenPermissionContext so authorized screen users
 *   are not falsely locked out of embedded pickers/grids.
 */
export function useScopedPermissions(
  componentKey?: string,
  explicitScreenKey?: string
): UserScreenPermissions {
  const { user, permissions: permissionsMatrix } = useAuth();
  const screenContext = useContext(ScreenPermissionContext);

  return useMemo<UserScreenPermissions>(() => {
    if (
      user?.isSuperAdmin ||
      user?.isPlatformOwner ||
      user?.roles?.some((r) => /^(super_?admin|platform_?owner)$/i.test(r))
    ) {
      return {
        canView: true,
        canCreate: true,
        canUpdate: true,
        canDelete: true,
        canExport: true,
        canExecute: true,
        isSuperAdmin: true,
      };
    }

    const keyToCheck = (explicitScreenKey || componentKey || '').trim();
    if (!keyToCheck) {
      return screenContext?.permissions ?? DENY_ALL_PERMISSIONS;
    }

    let foundPerm: PermissionMatrixDto | undefined = permissionsMatrix[keyToCheck];
    if (!foundPerm) {
      const lowerKey = keyToCheck.toLowerCase();
      const matchedKey = Object.keys(permissionsMatrix).find((k) => k.toLowerCase() === lowerKey);
      if (matchedKey) {
        foundPerm = permissionsMatrix[matchedKey];
      }
    }

    if (foundPerm) {
      return {
        canView: Boolean(foundPerm.canView),
        canCreate: Boolean(foundPerm.canCreate),
        canUpdate: Boolean(foundPerm.canUpdate),
        canDelete: Boolean(foundPerm.canDelete),
        canExport: Boolean(foundPerm.canExport),
        canExecute: Boolean(foundPerm.canExecute),
        isSuperAdmin: false,
      };
    }

    const requiresExplicitGrant = Boolean(explicitScreenKey?.trim()) || keyToCheck.includes('.');
    if (requiresExplicitGrant) {
      return DENY_ALL_PERMISSIONS;
    }

    return screenContext?.permissions ?? DENY_ALL_PERMISSIONS;
  }, [user, permissionsMatrix, componentKey, explicitScreenKey, screenContext]);
}
