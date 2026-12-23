import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { FleetLiveSummary } from './types';

interface TelemetrySummaryCardsProps {
  liveSummary: FleetLiveSummary | null;
}

export const TelemetrySummaryCards: React.FC<TelemetrySummaryCardsProps> = ({
  liveSummary,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-6 gap-4">
      <VortexKpiCard
        code="TEL-01"
        title="Monitored Fleet"
        value={liveSummary?.totalUnitsTracked ?? 0}
        delta="AVL Active"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="TEL-02"
        title="Units in Transit"
        value={liveSummary?.unitsInMotion ?? 0}
        delta="Nominal speed"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="TEL-03"
        title="Stopped / In Yard"
        value={liveSummary?.unitsStopped ?? 0}
        delta="0 km/h"
        deltaStatus="warn"
      />
      <VortexKpiCard
        code="TEL-04"
        title="Panic SOS Alerts"
        value={liveSummary?.activePanicAlerts ?? 0}
        delta="Immediate action"
        deltaStatus={liveSummary?.activePanicAlerts ? 'crit' : 'ok'}
      />
      <VortexKpiCard
        code="TEL-05"
        title="Overspeed Events"
        value={liveSummary?.activeSpeedAlerts ?? 0}
        delta="Over limit"
        deltaStatus={liveSummary?.activeSpeedAlerts ? 'warn' : 'ok'}
      />
      <VortexKpiCard
        code="TEL-06"
        title={t('Low Battery Level')}
        value={liveSummary?.lowBatteryAlerts ?? 0}
        delta="< 11.5V"
        deltaStatus={liveSummary?.lowBatteryAlerts ? 'warn' : 'ok'}
      />
    </div>
  );
};
