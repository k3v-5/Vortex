import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { TrailerInterchangeSummaryDto } from '../../types/modular-engine';

interface TrailerInterchangeSummaryCardsProps {
  summary: TrailerInterchangeSummaryDto | null;
  formatCurrency: (amount: number) => string;
}

export const TrailerInterchangeSummaryCards: React.FC<TrailerInterchangeSummaryCardsProps> = ({
  summary,
  formatCurrency
}) => {
  const { t } = useVortexI18n();
  if (!summary) return null;

  return (
    <div className="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-6 gap-3">
      <VortexKpiCard
        code="KPI-EIR-01"
        title={t('En Patio')}
        value={summary.totalTrailersInYard}
        unit="remolques"
      />
      <VortexKpiCard
        code="KPI-EIR-02"
        title={t('Intercambios Hoy')}
        value={summary.interchangesTodayCount}
        unit="movimientos"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-EIR-03"
        title={t('Daños Críticos')}
        value={summary.pendingDamagesCount}
        unit="TIR pendientes"
        deltaStatus={summary.pendingDamagesCount > 0 ? 'crit' : 'ok'}
      />
      <VortexKpiCard
        code="KPI-EIR-04"
        title={t('En Demoras')}
        value={summary.trailersInDemurrageCount}
        unit="remolques"
        deltaStatus={summary.trailersInDemurrageCount > 0 ? 'warn' : 'ok'}
      />
      <VortexKpiCard
        code="KPI-EIR-05"
        title="Total Demoras"
        value={formatCurrency(summary.totalAccumulatedDemurrageUsd)}
        unit="USD"
      />
      <VortexKpiCard
        code="KPI-EIR-06"
        title={t('Líneas Activas')}
        value={summary.activeTrailerLinesCount}
        unit="líneas"
      />
    </div>
  );
};
