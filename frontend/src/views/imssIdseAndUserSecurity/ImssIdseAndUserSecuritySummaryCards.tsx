import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import type { ImssIdseSummaryKpiDto } from './imssIdseAndUserSecurityTypes';

interface ImssIdseAndUserSecuritySummaryCardsProps {
  kpis: ImssIdseSummaryKpiDto | null;
}

export const ImssIdseAndUserSecuritySummaryCards: React.FC<ImssIdseAndUserSecuritySummaryCardsProps> = ({ kpis }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-6 gap-4">
      <VortexKpiCard
        code="IDSE-01"
        title={t('Altas Pendientes')}
        value={kpis?.totalAltasPendientes?.toString() || '0'}
        delta="Tipo 08 (IDSE)"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="IDSE-02"
        title={t('Bajas Pendientes')}
        value={kpis?.totalBajasPendientes?.toString() || '0'}
        delta="Tipo 02 (IDSE)"
        deltaStatus="warn"
      />
      <VortexKpiCard
        code="IDSE-03"
        title={t('Modificaciones Salario')}
        value={kpis?.totalModificacionesPendientes?.toString() || '0'}
        delta="Tipo 07 (IDSE)"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="IDSE-04"
        title={t('Lotes DISPMAG')}
        value={kpis?.totalLotesGenerados?.toString() || '0'}
        delta="Listos para IDSE"
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="IDSE-05"
        title="Usuarios Activos"
        value={kpis?.totalUsuariosActivos?.toString() || '0'}
        delta="Perfiles autorizados"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="IDSE-06"
        title="Reportes Cron"
        value={kpis?.totalReportesProgramados?.toString() || '0'}
        delta="Automatizaciones activas"
        deltaStatus="cryo"
      />
    </div>
  );
};
