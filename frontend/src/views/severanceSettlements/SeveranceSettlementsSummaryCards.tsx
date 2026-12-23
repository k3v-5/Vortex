import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { SeveranceKpiSummaryDto } from '../../types/modular-engine';

interface SeveranceSettlementsSummaryCardsProps {
  kpis: SeveranceKpiSummaryDto | null;
}

export const SeveranceSettlementsSummaryCards: React.FC<SeveranceSettlementsSummaryCardsProps> = ({ kpis }) => {
  const { t } = useVortexI18n();
  if (!kpis) return null;

  return (
    <div className="grid grid-cols-2 md:grid-cols-4 lg:grid-cols-7 gap-3">
      <VortexKpiCard
        code="PAY-01"
        title="Calculados"
        value={kpis.totalSettlementsCalculated}
        delta="Expedientes"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="PAY-02"
        title="Autorizados"
        value={kpis.totalSettlementsAuthorized}
        delta="Gobernanza Auditoría"
        deltaStatus="warn"
      />
      <VortexKpiCard
        code="PAY-03"
        title="Dispersados"
        value={kpis.totalSettlementsDisbursed}
        delta="Pagados SPEI"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="PAY-04"
        title="Timbrados CFDI"
        value={kpis.totalSettlementsStamped}
        delta="SAT Nómina 4.0"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="PAY-05"
        title={t('Neto Fiscal')}
        value={`$${kpis.totalDisbursedFiscalAmount.toLocaleString('es-MX', { minimumFractionDigits: 0, maximumFractionDigits: 0 })}`}
        delta="Total Pagado"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="PAY-06"
        title={t('ISR Retenido')}
        value={`$${kpis.totalRetainedIsrAmount.toLocaleString('es-MX', { minimumFractionDigits: 0, maximumFractionDigits: 0 })}`}
        delta="Art. 95/96 LISR"
        deltaStatus="crit"
      />
      <VortexKpiCard
        code="PAY-07"
        title={t('Bajas Pendientes')}
        value={kpis.pendingTerminationRequestsCount}
        delta="Checklist activos"
        deltaStatus={kpis.pendingTerminationRequestsCount > 0 ? 'warn' : 'ok'}
      />
    </div>
  );
};
