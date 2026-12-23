import React from 'react';
import { VendorPortalDashboardSummaryDto } from '../../types/modular-engine';
import { VortexKpiCard, useVortexTheme, useVortexI18n } from '../../components/vortex';

interface VendorPortalSummaryCardsProps {
  dashboard: VendorPortalDashboardSummaryDto | null;
}

export const VendorPortalSummaryCards: React.FC<VendorPortalSummaryCardsProps> = ({
  dashboard,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();

  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-5 gap-4">
      <VortexKpiCard
        code="VPT-ACC"
        tokens={tokens}
        title={t('Cuentas Activas')}
        value={dashboard ? String(dashboard.activeAccounts) : '0'}
        unit="Cuentas"
        delta="Proveedores en portal"
        deltaStatus="ok"
      />

      <VortexKpiCard
        code="VPT-DOC"
        tokens={tokens}
        title={t('Doc. por Auditar')}
        value={dashboard ? String(dashboard.pendingDocumentsToVerify) : '0'}
        unit="Doctos"
        delta="Opinión 32-D, CSF, Seguridad"
        deltaStatus={dashboard && dashboard.pendingDocumentsToVerify > 0 ? 'warn' : 'ok'}
      />

      <VortexKpiCard
        code="VPT-DCK"
        tokens={tokens}
        title={t('Citas Hoy')}
        value={dashboard ? String(dashboard.scheduledAppointmentsToday) : '0'}
        unit="Slots"
        delta="Slots en muelle"
        deltaStatus="cryo"
      />

      <VortexKpiCard
        code="VPT-PINV"
        tokens={tokens}
        title="Pre-Facturas En Proceso"
        value={dashboard ? String(dashboard.pendingPreInvoices) : '0'}
        unit="Facturas"
        delta="Pre-validadas SAT"
        deltaStatus="cryo"
      />

      <VortexKpiCard
        code="VPT-APP"
        tokens={tokens}
        title={t('Aprobadas CxP Mes')}
        value={`$${dashboard ? dashboard.totalApprovedAmountMonth.toLocaleString('es-MX', { minimumFractionDigits: 2 }) : '0.00'}`}
        unit="MXN"
        delta={`${dashboard ? dashboard.approvedPreInvoicesMonth : 0} facturas autorizadas`}
        deltaStatus="ok"
      />
    </div>
  );
};
