import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { AccountsPayableDashboardSummary } from '../../types/modular-engine';

export interface AccountsPayableSummaryCardsProps {
  summary: AccountsPayableDashboardSummary | null;
}

export const AccountsPayableSummaryCards: React.FC<AccountsPayableSummaryCardsProps> = ({ summary }) => {
  const { t } = useVortexI18n();

  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
      <VortexKpiCard
        code="KPI-AP-01"
        title={t('accountsPayable.kpi.balance', 'Saldo Pendiente CXP')}
        value={`$${(summary?.totalAccountsPayableBalanceMxn ?? 0).toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
        delta={`${summary?.totalPendingInvoicesCount ?? 0} pendientes`}
        deltaStatus="warn"
      />
      <VortexKpiCard
        code="KPI-AP-02"
        title={t('accountsPayable.kpi.activeContrarecibos', 'Contra-Recibos Activos')}
        value={`${summary?.activeContraRecibosCount ?? 0} lotes`}
        delta={`$${(summary?.totalScheduledPaymentsMxn ?? 0).toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-AP-03"
        title={t('accountsPayable.kpi.satRetentions', 'Retención IVA Flete (4%)')}
        value="4% IVA Fletes"
        delta="Art. 1-A LIVA"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-AP-04"
        title={t('accountsPayable.kpi.overdue', 'Facturas Vencidas')}
        value={`${summary?.totalOverdueInvoicesCount ?? 0}`}
        delta={`$${(summary?.totalOverdueBalanceMxn ?? 0).toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
        deltaStatus={summary?.totalOverdueInvoicesCount ? 'crit' : 'ok'}
      />
    </div>
  );
};
