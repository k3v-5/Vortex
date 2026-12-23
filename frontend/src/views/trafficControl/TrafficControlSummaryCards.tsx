import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { TrafficControlKpiDto } from '../../types/modular-engine';

interface TrafficControlSummaryCardsProps {
  kpis: TrafficControlKpiDto | null;
}

export const TrafficControlSummaryCards: React.FC<TrafficControlSummaryCardsProps> = ({ kpis }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-6 gap-4">
      <VortexKpiCard
        code="ACT-01"
        title="Viajes Activos"
        value={kpis?.activeTripsInTransit ?? 0}
        delta="En ruta"
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="DLY-02"
        title="Viajes con Retraso"
        value={kpis?.delayedTripsCount ?? 0}
        delta="Demora activa"
        deltaStatus="warn"
      />
      <VortexKpiCard
        code="ALT-03"
        title={t('Alertas Críticas')}
        value={kpis?.activeCriticalAlerts ?? 0}
        delta="Atención prioritaria"
        deltaStatus="crit"
      />
      <VortexKpiCard
        code="PNT-04"
        title="Puntualidad en Ruta"
        value={`${kpis?.onTimeArrivalRatePercent ?? 100}%`}
        delta="Cumplimiento citas"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="RMB-05"
        title="Reembarques Activos"
        value={kpis?.scheduledReShipments ?? 0}
        delta="Transbordos"
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="POD-06"
        title="PODs Pendientes"
        value={kpis?.pendingPodAudits ?? 0}
        delta="Por auditar"
        deltaStatus="warn"
      />
    </div>
  );
};
