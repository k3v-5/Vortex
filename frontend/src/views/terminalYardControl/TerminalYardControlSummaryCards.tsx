import React from 'react';
import { TerminalYardSummaryKpisDto } from '../../types/modular-engine';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';

export interface TerminalYardControlSummaryCardsProps {
  kpis: TerminalYardSummaryKpisDto | null;
}

export const TerminalYardControlSummaryCards: React.FC<TerminalYardControlSummaryCardsProps> = ({ kpis }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-5 gap-4">
      <VortexKpiCard
        code="YRD-01"
        title="Patios Operativos"
        value={kpis?.totalFacilitiesCount ?? 0}
        delta="Activas"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="YRD-02"
        title={t('Capacidad Cajones')}
        value={kpis?.totalCapacitySpots ?? 0}
        delta="Bahías"
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="YRD-03"
        title={t('Cajones Ocupados')}
        value={`${kpis?.occupiedSpotsCount ?? 0} (${kpis?.occupancyRatePercentage?.toFixed(1) ?? 0}%)`}
        delta={kpis && kpis.occupancyRatePercentage > 80 ? 'Alta Ocupación' : 'Ocupación Normal'}
        deltaStatus={kpis && kpis.occupancyRatePercentage > 80 ? 'warn' : 'ok'}
      />
      <VortexKpiCard
        code="YRD-04"
        title={t('Accesos Caseta Hoy')}
        value={kpis?.gateAccessTodayCount ?? 0}
        delta="Eventos Hoy"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="YRD-05"
        title={t('Maniobras Activas')}
        value={kpis?.pendingSpottingMovementsCount ?? 0}
        delta={`Completadas: ${kpis?.completedSpottingMovementsCount ?? 0}`}
        deltaStatus="ok"
      />
    </div>
  );
};
