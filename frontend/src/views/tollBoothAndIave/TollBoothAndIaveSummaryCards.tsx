import React from 'react';
import { TollBoothDashboardMetricsDto } from '../../types/modular-engine';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';

interface TollBoothAndIaveSummaryCardsProps {
  metrics: TollBoothDashboardMetricsDto | null;
}

export const TollBoothAndIaveSummaryCards: React.FC<TollBoothAndIaveSummaryCardsProps> = ({
  metrics,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-6 gap-4">
      <VortexKpiCard
        code="KPI-TBI-01"
        title={t('Casetas Maestras')}
        value={metrics?.totalRegisteredBooths ?? 0}
        unit="casetas"
        delta="Plazas en catálogo"
        deltaStatus="ok"
      />

      <VortexKpiCard
        code="KPI-TBI-02"
        title={t('Cruces del Mes')}
        value={metrics?.totalMonthlyCrossings ?? 0}
        unit="cruces"
        delta="Transacciones de tag"
        deltaStatus="ok"
      />

      <VortexKpiCard
        code="KPI-TBI-03"
        title={t('Gasto Total Peaje')}
        value={`$${(metrics?.totalTollDebitedAmount ?? 0).toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
        delta="Debitado telepeaje"
        deltaStatus="ok"
      />

      <VortexKpiCard
        code="KPI-TBI-04"
        title="Por Conciliar"
        value={metrics?.pendingReconciliationsCount ?? 0}
        unit="cruces"
        delta="Pendientes de cuadre"
        deltaStatus={(metrics?.pendingReconciliationsCount ?? 0) > 0 ? 'warn' : 'ok'}
      />

      <VortexKpiCard
        code="KPI-TBI-05"
        title={t('Auto-Conciliadas')}
        value={metrics?.autoReconciledCount ?? 0}
        unit="cruces"
        delta="Cuadre automático"
        deltaStatus="ok"
      />

      <VortexKpiCard
        code="KPI-TBI-06"
        title={t('Disputas Activas')}
        value={metrics?.activeDisputesCount ?? 0}
        unit="alertas"
        delta={`$${(metrics?.totalDisputedAmount ?? 0).toFixed(2)} reclamado`}
        deltaStatus={(metrics?.activeDisputesCount ?? 0) > 0 ? 'crit' : 'ok'}
      />
    </div>
  );
};
