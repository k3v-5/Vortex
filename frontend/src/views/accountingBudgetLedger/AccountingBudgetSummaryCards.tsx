import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { AccountingBudgetAndXmlLedgerSummaryDto } from '../../types/modular-engine';
import { formatCurrency } from './accountingBudgetColumns';

interface AccountingBudgetSummaryCardsProps {
  summary: AccountingBudgetAndXmlLedgerSummaryDto | null;
}

export const AccountingBudgetSummaryCards: React.FC<AccountingBudgetSummaryCardsProps> = ({ summary }) => {
  const { t } = useVortexI18n();
  if (!summary) return null;

  return (
    <div className="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-6 gap-3">
      <VortexKpiCard
        code="KPI-ACC-BUDGET"
        title="Presupuesto Anual"
        value={formatCurrency(summary.totalAnnualBudgetAllocated)}
        delta="Total autorizado"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-ACC-YTD"
        title={t('Ejercido YTD')}
        value={formatCurrency(summary.totalBudgetExecutedYtd)}
        delta="Gasto acumulado"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-ACC-GLOBAL"
        title={t('% Avance Global')}
        value={`${summary.globalExecutionPercentage.toFixed(1)}%`}
        delta="Tasa de consumo"
        deltaStatus={summary.globalExecutionPercentage > 100 ? 'crit' : 'ok'}
      />
      <VortexKpiCard
        code="KPI-ACC-PERIODS"
        title="Periodos Abiertos"
        value={String(summary.openFiscalPeriodsCount)}
        delta="Habilitados para captura"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-ACC-XML"
        title="XML 1.3 SAT"
        value={String(summary.satXmlSubmissionsCount)}
        delta="Envíos validados"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-ACC-BATCHES"
        title={t('Lotes Pólizas')}
        value={String(summary.policyRegenerationBatchesCount)}
        delta="Regeneraciones exitosas"
        deltaStatus="ok"
      />
    </div>
  );
};
