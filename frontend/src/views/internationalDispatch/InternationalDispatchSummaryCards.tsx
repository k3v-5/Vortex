import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import type { InternationalDispatchSummaryDto } from '../../types/modular-engine';

export interface InternationalDispatchSummaryCardsProps {
  summary: InternationalDispatchSummaryDto | null;
}

export const InternationalDispatchSummaryCards: React.FC<InternationalDispatchSummaryCardsProps> = ({ summary }) => {
  const { t } = useVortexI18n();
  if (!summary) return null;

  return (
    <div className="grid grid-cols-2 md:grid-cols-4 lg:grid-cols-7 gap-3">
      <VortexKpiCard
        code="CRSS-ACT"
        title={t('Cruces Activos')}
        value={summary.totalActiveCrossings}
      />
      <VortexKpiCard
        code="CRSS-INSP"
        title={t('En Inspección')}
        value={summary.pendingCustomsInspectionCount}
      />
      <VortexKpiCard
        code="CRSS-COMP"
        title={t('Completados Hoy')}
        value={summary.completedTodayCount}
      />
      <VortexKpiCard
        code="CRSS-DRY"
        title={t('Cruces en Falso')}
        value={summary.dryRunsCount}
      />
      <VortexKpiCard
        code="VOUCH-PEND"
        title="Vales Pendientes"
        value={summary.pendingVouchersCount}
      />
      <VortexKpiCard
        code="VOUCH-AMT"
        title="Vales Mes (USD)"
        value={`$${summary.totalVouchersAmountMonth.toLocaleString()}`}
      />
      <VortexKpiCard
        code="REC-PEND"
        title={t('Conciliaciones Pendientes')}
        value={summary.pendingReconciliationsCount}
      />
    </div>
  );
};
