import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { PredictiveMaintenanceSummaryDto } from '../../types/modular-engine';

interface PredictiveMaintenanceSummaryCardsProps {
  summary: PredictiveMaintenanceSummaryDto | null;
}

export const PredictiveMaintenanceSummaryCards: React.FC<PredictiveMaintenanceSummaryCardsProps> = ({ summary }) => {
  const { t } = useVortexI18n();
  if (!summary) return null;

  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
      <VortexKpiCard
        code="MNT-01"
        title="Unidades Bloqueadas"
        value={summary.blockedUnitsCount}
        delta="Torre de Control"
        deltaStatus={summary.blockedUnitsCount > 0 ? 'crit' : 'ok'}
      />
      <VortexKpiCard
        code="MNT-02"
        title={t('Alertas DTC Críticas')}
        value={summary.criticalDtcAlertsCount}
        delta="Lámparas Red Stop"
        deltaStatus={summary.criticalDtcAlertsCount > 0 ? 'crit' : 'ok'}
      />
      <VortexKpiCard
        code="MNT-03"
        title="Servicios Vencidos"
        value={summary.unitsOverdueServiceCount}
        delta={`${summary.unitsUpcomingServiceCount} por vencer`}
        deltaStatus={summary.unitsOverdueServiceCount > 0 ? 'warn' : 'ok'}
      />
      <VortexKpiCard
        code="MNT-04"
        title={t('Flota Urea Crítica')}
        value={summary.fleetLowDefUnitsCount}
        delta={`Promedio ${summary.averageFleetOdometerKm.toLocaleString()} km`}
        deltaStatus={summary.fleetLowDefUnitsCount > 0 ? 'warn' : 'ok'}
      />
    </div>
  );
};
