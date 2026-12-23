import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import type { SpecializedDispatchSummaryDto } from '../../types/modular-engine';

export interface SpecializedDispatchSummaryCardsProps {
  summary: SpecializedDispatchSummaryDto | null;
  loading?: boolean;
}

export const SpecializedDispatchSummaryCards: React.FC<SpecializedDispatchSummaryCardsProps> = ({ summary, loading }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-5 gap-4">
      <VortexKpiCard
        code="KPI-DISP-ACTIVE"
        title={t('Despachos Especializados')}
        value={loading ? '...' : (summary?.totalActiveDispatches ?? 0)}
        delta="En ejecución"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-RET-PEND"
        title="Retornos y Devoluciones"
        value={loading ? '...' : (summary?.pendingReverseLogistics ?? 0)}
        delta="Logística inversa"
        deltaStatus={(summary?.pendingReverseLogistics ?? 0) > 5 ? 'warn' : 'ok'}
      />
      <VortexKpiCard
        code="KPI-HOLD-CLIENT"
        title="Unidades en Patio Cliente"
        value={loading ? '...' : (summary?.unitsHeldAtClients ?? 0)}
        delta={(summary?.totalDemurrageEstimated ?? 0) > 0 ? `$${(summary?.totalDemurrageEstimated ?? 0).toLocaleString()} MXN` : 'Sin estadía'}
        deltaStatus={(summary?.unitsHeldAtClients ?? 0) > 0 ? 'crit' : 'ok'}
      />
      <VortexKpiCard
        code="KPI-MYSCANIA-SYNC"
        title="Telemetría MyScania"
        value={loading ? '...' : (summary?.myScaniaSyncedUnits ?? 0)}
        delta="Enlace satelital"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-RTE-SPECIAL"
        title="Rutas Especiales"
        value={loading ? '...' : (summary?.specialRoutesCount ?? 0)}
        delta="Compensación diesel"
        deltaStatus="ok"
      />
    </div>
  );
};
