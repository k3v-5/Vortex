import React from 'react';
import { TripLogisticsSummaryDto } from '../../types/modular-engine';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';

export interface TripLogisticsSummaryCardsProps {
  summary: TripLogisticsSummaryDto | null;
  masterLogsCount: number;
  activeInTransitCount: number;
  lashingsCount: number;
  emptyLegsCount: number;
}

export const TripLogisticsSummaryCards: React.FC<TripLogisticsSummaryCardsProps> = ({
  summary,
  masterLogsCount,
  activeInTransitCount,
  lashingsCount,
  emptyLegsCount,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-5 gap-4">
      <VortexKpiCard
        code="TRP-01"
        title={t('Bitácoras Totales')}
        value={summary?.totalMasterLogs ?? masterLogsCount}
        delta="+8% mensual"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="TRP-02"
        title={t('En Tránsito Activas')}
        value={summary?.activeInTransitLogs ?? activeInTransitCount}
        delta="En tiempo"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="TRP-03"
        title={t('Cuadrillas de Amarre')}
        value={summary?.totalCargoLashings ?? lashingsCount}
        delta="Asegurado"
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="TRP-04"
        title="Tramos en Vacío"
        value={summary?.totalEmptyLegs ?? emptyLegsCount}
        delta="Auditado"
        deltaStatus="warn"
      />
      <VortexKpiCard
        code="TRP-05"
        title={t('Diesel Conciliado (L)')}
        value={`${(summary?.totalConciliatedLiters ?? 0).toLocaleString()} L`}
        delta="Tolerancia 5%"
        deltaStatus="ok"
      />
    </div>
  );
};
