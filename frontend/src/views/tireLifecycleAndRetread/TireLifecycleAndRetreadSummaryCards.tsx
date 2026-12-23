import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import type { TireLifecycleMetricsDto } from '../../types/modular-engine';

interface TireLifecycleAndRetreadSummaryCardsProps {
  metrics: TireLifecycleMetricsDto | null;
  loading: boolean;
}

export const TireLifecycleAndRetreadSummaryCards: React.FC<TireLifecycleAndRetreadSummaryCardsProps> = ({
  metrics,
  loading
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-2 md:grid-cols-5 gap-4">
      <VortexKpiCard
        code="KPI-LL-01"
        title={t('Montadas en Flota')}
        value={loading ? '...' : (metrics?.mountedTires ?? 0)}
        delta={`${metrics?.averageDepthMm ?? 0} mm prom.`}
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-LL-02"
        title={t('Disponibles Almacén')}
        value={loading ? '...' : (metrics?.inWarehouseTires ?? 0)}
        delta="Listas para montaje"
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="KPI-LL-03"
        title={t('En Renovado (Retread)')}
        value={loading ? '...' : (metrics?.inRetreadTires ?? 0)}
        delta="Plantas certificadas"
        deltaStatus="warn"
      />
      <VortexKpiCard
        code="KPI-LL-04"
        title={t('Alerta Crítica (≤ 3mm)')}
        value={loading ? '...' : (metrics?.criticalTires ?? 0)}
        delta="Retiro inmediato NOM"
        deltaStatus="crit"
      />
      <VortexKpiCard
        code="KPI-LL-05"
        title={t('Bajas a Desecho')}
        value={loading ? '...' : (metrics?.scrappedTires ?? 0)}
        delta="Cascos no aptos"
        deltaStatus="warn"
      />
    </div>
  );
};
