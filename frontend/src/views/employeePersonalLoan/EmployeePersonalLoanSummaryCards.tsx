import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';

interface EmployeePersonalLoanSummaryCardsProps {
  totalPrincipalActive: number;
  pendingApprovalsCount: number;
  totalRepaidAmount: number;
  totalOutstandingBalance: number;
  pendingAdvancesCount: number;
  settledLoansCount: number;
}

export const EmployeePersonalLoanSummaryCards: React.FC<EmployeePersonalLoanSummaryCardsProps> = ({
  totalPrincipalActive,
  pendingApprovalsCount,
  totalRepaidAmount,
  totalOutstandingBalance,
  pendingAdvancesCount,
  settledLoansCount,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-6 gap-4">
      <VortexKpiCard
        code="KPI-EPL-01"
        title={t('Cartera en Cobro')}
        value={`$${totalPrincipalActive.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
        unit="gestión"
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="KPI-EPL-02"
        title="Por Autorizar"
        value={pendingApprovalsCount}
        unit="pendientes"
        deltaStatus={pendingApprovalsCount > 0 ? 'warn' : 'ok'}
      />
      <VortexKpiCard
        code="KPI-EPL-03"
        title="Amortizado"
        value={`$${totalRepaidAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
        unit="recuperado"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-EPL-04"
        title={t('Saldo Insoluto')}
        value={`$${totalOutstandingBalance.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
        unit="restante"
        deltaStatus="crit"
      />
      <VortexKpiCard
        code="KPI-EPL-05"
        title={t('Anticipos Sueldo')}
        value={pendingAdvancesCount}
        unit="sin viaje"
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="KPI-EPL-06"
        title="Liquidados"
        value={settledLoansCount}
        unit="finiquitados"
        deltaStatus="ok"
      />
    </div>
  );
};
