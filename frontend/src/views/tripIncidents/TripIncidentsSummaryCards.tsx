import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import type { TripIncidentsDashboardSummaryDto } from '../../types/modular-engine';

export interface TripIncidentsSummaryCardsProps {
  summary: TripIncidentsDashboardSummaryDto | null;
}

export const TripIncidentsSummaryCards: React.FC<TripIncidentsSummaryCardsProps> = ({ summary }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-2 md:grid-cols-4 lg:grid-cols-8 gap-3">
      <VortexKpiCard
        code="INC-01"
        title="Total Incidencias"
        value={summary?.totalIncidents ?? 0}
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="INC-02"
        title={t('Abiertas / Activas')}
        value={summary?.activeOpenIncidents ?? 0}
        deltaStatus="crit"
      />
      <VortexKpiCard
        code="INC-03"
        title="Severidad Crítica"
        value={summary?.criticalSeverityIncidents ?? 0}
        deltaStatus="crit"
      />
      <VortexKpiCard
        code="INC-04"
        title="Severidad Alta"
        value={summary?.highSeverityIncidents ?? 0}
        deltaStatus="warn"
      />
      <VortexKpiCard
        code="INC-05"
        title={t('Demora Promedio')}
        value={`${summary?.averageDelayMinutes ?? 0} min`}
        deltaStatus="warn"
      />
      <VortexKpiCard
        code="INC-06"
        title="Pendientes Acuse"
        value={summary?.customerNotificationsPendingAck ?? 0}
        deltaStatus="warn"
      />
      <VortexKpiCard
        code="INC-07"
        title={t('Costo Proyectado')}
        value={`$${(summary?.totalEstimatedEconomicCost ?? 0).toLocaleString('es-MX', { maximumFractionDigits: 0 })}`}
        deltaStatus="crit"
      />
      <VortexKpiCard
        code="INC-08"
        title="Resueltas"
        value={summary?.resolvedIncidentsCount ?? 0}
        deltaStatus="ok"
      />
    </div>
  );
};
