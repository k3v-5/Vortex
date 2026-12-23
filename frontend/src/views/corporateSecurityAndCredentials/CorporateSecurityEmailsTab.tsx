import React from 'react';
import {
  VortexButton,
  VortexEmptyState,
  VortexDataTable,
 useVortexI18n, } from '../../components/vortex';
import { SystemEmailNotificationMessageDto } from '../../types/modular-engine';
import { Send } from 'lucide-react';

export interface CorporateSecurityEmailsTabProps {
  emails: SystemEmailNotificationMessageDto[];
  emailColumns: any[];
  setShowEmailModal: (show: boolean) => void;
}

export const CorporateSecurityEmailsTab: React.FC<CorporateSecurityEmailsTabProps> = ({
  emails,
  emailColumns,
  setShowEmailModal,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="space-y-6">
      <div className="flex items-center justify-between">
        <div>
          <h3 className="text-lg font-semibold text-[var(--vtx-textPrimary)]">
            Bandeja de Mensajes y Notificaciones Institucionales
          </h3>
          <p className="text-xs text-[var(--vtx-textMuted)]">
            Historial de despachos SMTP, confirmaciones de correo, cartas porte y avisos globales del sistema.
          </p>
        </div>
        <VortexButton
          variant="primary"
          icon={Send}
          onClick={() => setShowEmailModal(true)}
        >
          Redactar Correo
        </VortexButton>
      </div>

      {emails.length === 0 ? (
        <VortexEmptyState
          title={t('No hay correos registrados en la bandeja')}
          description="Haga clic en 'Redactar Correo' para emitir una nueva notificación institucional."
          actionLabel="Redactar Correo"
          onAction={() => setShowEmailModal(true)}
        />
      ) : (
        <VortexDataTable
          data={emails}
          columns={emailColumns}
          emptyMessage={t('No hay correos registrados en la bandeja')}
        />
      )}
    </div>
  );
};
