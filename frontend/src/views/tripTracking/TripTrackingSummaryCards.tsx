import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { TripTrackingDashboardSummaryDto } from '../../types/modular-engine';

export interface TripTrackingSummaryCardsProps {
  summary: TripTrackingDashboardSummaryDto;
}

export const TripTrackingSummaryCards: React.FC<TripTrackingSummaryCardsProps> = ({ summary }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-2 md:grid-cols-4 gap-3">
      <VortexKpiCard
        code="KPI-TRK-ACTIVE"
        title={t('Viajes Activos')}
        value={summary.totalActiveTrips}
      />
      <VortexKpiCard
        code="KPI-TRK-TRANSIT"
        title={t('En Tránsito')}
        value={summary.inTransitTrips}
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="KPI-TRK-DELAY"
        title={t('Con Retraso')}
        value={summary.delayedTrips}
        deltaStatus={summary.delayedTrips > 0 ? 'warn' : 'ok'}
      />
      <VortexKpiCard
        code="KPI-TRK-PANIC"
        title={t('Pánico / Crítico')}
        value={summary.highRiskOrPanicTrips}
        deltaStatus={summary.highRiskOrPanicTrips > 0 ? 'crit' : 'ok'}
      />
      <VortexKpiCard
        code="KPI-TRK-DEV"
        title={t('Desvíos Ruta')}
        value={summary.routeDeviationTrips}
        deltaStatus={summary.routeDeviationTrips > 0 ? 'warn' : 'ok'}
      />
      <VortexKpiCard
        code="KPI-TRK-DONE"
        title={t('Concluidos Hoy')}
        value={summary.completedTodayTrips}
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-TRK-SPD"
        title={t('Velocidad Prom.')}
        value={summary.averageFleetSpeedKph}
        unit="km/h"
      />
      <VortexKpiCard
        code="KPI-TRK-SLA"
        title={t('Cumplimiento SLA')}
        value={`${summary.onTimeDeliveryPercentage}%`}
        deltaStatus="ok"
      />
    </div>
  );
};
