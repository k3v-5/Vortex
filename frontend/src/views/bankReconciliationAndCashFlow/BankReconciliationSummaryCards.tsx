import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { BankReconciliationDashboardSummary } from '../../types/modular-engine';

interface BankReconciliationSummaryCardsProps {
  dashboard: BankReconciliationDashboardSummary | null;
}

export const BankReconciliationSummaryCards: React.FC<BankReconciliationSummaryCardsProps> = ({
  dashboard,
}) => {
  const { t } = useVortexI18n();
  if (!dashboard) return null;

  const isOptima =
    dashboard.cashFlowLiquidityStatus === 'OPTIMA' ||
    dashboard.cashFlowLiquidityStatus === 'OPTIMO';

  return (
    <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-5 gap-4">
      <VortexKpiCard
        code="KPI-REC-01"
        title={t('Líneas Pendientes de Estado')}
        value={`${dashboard.totalPendingStatementItemsCount} Partidas`}
        delta={`$${dashboard.totalPendingStatementAmountMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })} MXN`}
        deltaStatus="warn"
      />
      <VortexKpiCard
        code="KPI-REC-02"
        title="Saldo Bancario Consolidado"
        value={`$${dashboard.currentConsolidatedBankBalanceMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
        delta={`${dashboard.activeReconciliationRecordsCount} expedientes mensuales`}
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-REC-03"
        title="Saldo en Libros Auxiliares"
        value={`$${dashboard.currentConsolidatedBookBalanceMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
        delta="Balance mayor al corte"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-REC-04"
        title={t('Discrepancia No Conciliada')}
        value={`$${dashboard.totalReconciliationDifferenceMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
        delta={dashboard.totalReconciliationDifferenceMxn === 0 ? 'Cuadratura Exacta 100%' : 'Ajuste pendiente'}
        deltaStatus={dashboard.totalReconciliationDifferenceMxn === 0 ? 'ok' : 'crit'}
      />
      <VortexKpiCard
        code="KPI-REC-05"
        title="Semáforo de Liquidez"
        value={dashboard.cashFlowLiquidityStatus}
        delta={`Reserva: $${dashboard.currentCashReserveMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })} MXN`}
        deltaStatus={isOptima ? 'ok' : 'crit'}
      />
    </div>
  );
};
