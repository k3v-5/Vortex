import React from 'react';
import { Plus } from 'lucide-react';
import { PortalUserAccessDto } from '../../types/modular-engine';
import {
  useVortexTheme,
  VortexBlockShell,
  VortexButton,
  VortexDataTable,
  VortexDataTableColumn,
  VortexEmptyState,
 useVortexI18n, } from '../../components/vortex';

interface CommercialPortalUsersTabProps {
  portalUsers: PortalUserAccessDto[];
  columns: VortexDataTableColumn<PortalUserAccessDto>[];
  selectedAccountId: number | undefined;
  onNewUser: () => void;
}

export const CommercialPortalUsersTab: React.FC<CommercialPortalUsersTabProps> = ({
  portalUsers,
  columns,
  selectedAccountId,
  onNewUser,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();

  return (
    <VortexBlockShell
      title={t('Gestión de Credenciales y Accesos a Portales B2B')}
      subtitle={t('Altas, bajas, control de roles (Facturación, Logística, Finanzas) y autenticación multifactor (MFA)')}
    >
      <div className="space-y-4">
        <div className="flex justify-between items-center">
          <span className="text-sm" style={{ color: tokens.textMuted }}>
            {portalUsers.length} usuarios registrados en la cuenta
          </span>
          <VortexButton
            variant="primary"
            onClick={onNewUser}
            disabled={!selectedAccountId}
          >
            <Plus className="w-3.5 h-3.5 mr-1" /> Nuevo Usuario Portal
          </VortexButton>
        </div>

        {portalUsers.length === 0 ? (
          <VortexEmptyState
            title="No hay usuarios registrados"
            description="No se han configurado credenciales de portal B2B para esta cuenta."
          />
        ) : (
          <VortexDataTable
            columns={columns}
            data={portalUsers}
            emptyMessage="No hay usuarios registrados para esta cuenta."
          />
        )}
      </div>
    </VortexBlockShell>
  );
};
