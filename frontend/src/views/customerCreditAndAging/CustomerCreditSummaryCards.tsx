import React from 'react';
import { AgingSummaryKpis } from '../../types/modular-engine';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';

interface CustomerCreditSummaryCardsProps {
  kpis: AgingSummaryKpis | null;
}

export const CustomerCreditSummaryCards: React.FC<CustomerCreditSummaryCardsProps> = ({ kpis }) => {
  const { t } = useVortexI18n();
  if (!kpis) return null;

  const currentPercent =
    kpis.totalPortfolioBalance > 0
      ? Math.round((kpis.totalCurrentAmount / kpis.totalPortfolioBalance) * 100)
      : 100;

  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
      <VortexKpiCard
        code="KPI-AR-01"
        title={t('Cartera Activa Total')}
        value={`$${kpis.totalPortfolioBalance.toLocaleString('en-US', {
          minimumFractionDigits: 2,
          maximumFractionDigits: 2,
        })}`}
        delta={`${kpis.totalCustomersCount} cuentas`}
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-AR-02"
        title="Saldo Corriente (Al Corriente)"
        value={`$${kpis.totalCurrentAmount.toLocaleString('en-US', {
          minimumFractionDigits: 2,
          maximumFractionDigits: 2,
        })}`}
        delta={`${currentPercent}% al corriente`}
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-AR-03"
        title={t('Cartera Vencida (En Mora)')}
        value={`$${kpis.totalOverdueAmount.toLocaleString('en-US', {
          minimumFractionDigits: 2,
          maximumFractionDigits: 2,
        })}`}
        delta={`${kpis.totalOverdueInvoicesCount} facturas vencidas`}
        deltaStatus="warn"
      />
      <VortexKpiCard
        code="KPI-AR-04"
        title={t('Estatus Parada de Crédito')}
        value={`${kpis.blockedCustomersCount} Cuentas`}
        delta="Cuentas con restricción"
        deltaStatus={kpis.blockedCustomersCount > 0 ? 'crit' : 'ok'}
      />
    </div>
  );
};
