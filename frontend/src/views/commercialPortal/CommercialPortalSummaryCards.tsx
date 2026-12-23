import React from 'react';
import { CommercialPortalSummaryKpisDto } from '../../types/modular-engine';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';

interface CommercialPortalSummaryCardsProps {
  kpis: CommercialPortalSummaryKpisDto | null;
}

export const CommercialPortalSummaryCards: React.FC<CommercialPortalSummaryCardsProps> = ({ kpis }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-5 gap-4">
      <VortexKpiCard
        code="B2B-01"
        title={t('Cuentas Comerciales')}
        value={kpis?.totalActiveAccountsCount ?? 0}
        delta="Clientes y Proveedores"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="B2B-02"
        title="Usuarios Portal"
        value={kpis?.totalPortalUsersCount ?? 0}
        delta="Acceso B2B Activo"
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="B2B-03"
        title={t('Evidencias e-POD')}
        value={kpis?.totalEvidencesRegisteredCount ?? 0}
        delta="Acuses Criptográficos"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="B2B-04"
        title={t('Incidencias Abiertas')}
        value={kpis?.openIncidentsCount ?? 0}
        delta="Reclamaciones B2B"
        deltaStatus={(kpis?.openIncidentsCount ?? 0) > 0 ? 'warn' : 'ok'}
      />
      <VortexKpiCard
        code="B2B-05"
        title={t('Cartera por Cobrar')}
        value={`$${(kpis?.totalReceivablesBalance ?? 0).toLocaleString('es-MX', { minimumFractionDigits: 2, maximumFractionDigits: 2 })}`}
        delta={`Vencido: $${(kpis?.totalOverdueBalance ?? 0).toLocaleString('es-MX', { minimumFractionDigits: 2, maximumFractionDigits: 2 })}`}
        deltaStatus={(kpis?.totalOverdueBalance ?? 0) > 0 ? 'warn' : 'ok'}
      />
    </div>
  );
};
