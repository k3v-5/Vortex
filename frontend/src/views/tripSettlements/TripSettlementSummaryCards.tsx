import React from 'react';
import { VortexKpiCard, type VortexThemeTokens, useVortexI18n } from '../../components/vortex';

interface TripSettlementSummaryCardsProps {
  tokens: VortexThemeTokens;
  metrics: {
    totalDispersible: number;
    pendingReviewCount: number;
    lashersReceiptsCount: number;
    treasuryLayoutsCount: number;
  };
}

export const TripSettlementSummaryCards: React.FC<TripSettlementSummaryCardsProps> = ({
  tokens,
  metrics,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
      <VortexKpiCard
        code="KPI-SETTL-DISPERS"
        tokens={tokens}
        title={t('Monto a Dispersar')}
        value={`$${(metrics.totalDispersible / 1000).toFixed(1)}k`}
        unit="MXN"
        delta="Autorizadas"
        deltaStatus="ok"
        spark={[30, 45, 60, 75, 85, 95]}
      />
      <VortexKpiCard
        code="KPI-SETTL-REVIEW"
        tokens={tokens}
        title={t('Liquidaciones en Revisión')}
        value={metrics.pendingReviewCount.toString()}
        unit="Borradores"
        delta="Pendiente firma"
        deltaStatus="warn"
        spark={[10, 15, 20, 15, 12, 10]}
      />
      <VortexKpiCard
        code="KPI-SETTL-LASHERS"
        tokens={tokens}
        title="Recibos de Maniobristas"
        value={metrics.lashersReceiptsCount.toString()}
        unit="Maniobras"
        delta="Semana actual"
        deltaStatus="ok"
        spark={[15, 25, 35, 45, 55, 65]}
      />
      <VortexKpiCard
        code="KPI-SETTL-LAYOUTS"
        tokens={tokens}
        title="Layouts de Tesorería"
        value={metrics.treasuryLayoutsCount.toString()}
        unit="Archivos"
        delta="Auditados MD5"
        deltaStatus="ok"
        spark={[5, 10, 15, 20, 25, 30]}
      />
    </div>
  );
};
