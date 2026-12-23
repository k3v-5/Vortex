import React from 'react';
import { usePermissions, ScreenPermissionContext } from '../../hooks/usePermissions';
import { useVortexI18n, useVortexTheme } from '../vortex';
import { VortexErrorState } from '../vortex/VortexCoreComponents';

export interface PermissionGuardProps {
  screenKey: string;
  children: React.ReactNode;
  fallback?: React.ReactNode;
}

export const PermissionGuard: React.FC<PermissionGuardProps> = ({
  screenKey,
  children,
  fallback,
}) => {
  const { tokens } = useVortexTheme();
  const { t } = useVortexI18n();
  const permissions = usePermissions(screenKey);

  if (!permissions.canView) {
    if (fallback) {
      return <>{fallback}</>;
    }

    return (
      <div className="p-6 max-w-4xl mx-auto my-8">
        <VortexErrorState
          code="AUTH-403"
          title={t('auth.accessDenied', 'Acceso Denegado')}
          message={t(
            'auth.noScreenPermission',
            'No cuentas con permiso para acceder a esta pantalla. Contacta al administrador.'
          )}
          tokens={tokens}
        />
      </div>
    );
  }

  return (
    <ScreenPermissionContext.Provider value={{ screenKey, permissions }}>
      {children}
    </ScreenPermissionContext.Provider>
  );
};
