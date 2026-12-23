import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { BankingTreasuryDashboardSummary } from '../../types/modular-engine';

interface BankingTreasurySummaryCardsProps {
  dashboard: BankingTreasuryDashboardSummary | null;
}

export const BankingTreasurySummaryCards: React.FC<BankingTreasurySummaryCardsProps> = ({ dashboard }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
      <VortexKpiCard
        code="SAL-LIB"
        title="Saldo Total en Libros"
        value={`$${(dashboard?.totalBookBalanceMxn ?? 0).toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
        delta={`${dashboard?.totalActiveBankAccounts ?? 0} cuentas activas`}
        deltaStatus="ok"
      />

      <VortexKpiCard
        code="SAL-BAN"
        title="Saldo en Bancos (Extractos)"
        value={`$${(dashboard?.totalStatementBalanceMxn ?? 0).toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
        delta="Corte mensual verificado"
        deltaStatus="ok"
      />

      <VortexKpiCard
        code="POR-CON"
        title="Por Conciliar"
        value={`${dashboard?.pendingMovementsToReconcileCount ?? 0} partidas`}
        delta={`$${(dashboard?.pendingMovementsAmount ?? 0).toLocaleString('es-MX', { minimumFractionDigits: 2 })} en tránsito`}
        deltaStatus="warn"
      />

      <VortexKpiCard
        code="BEN-LAY"
        title={t('Beneficiarios y Layouts')}
        value={`${dashboard?.activeBeneficiaryAccountsCount ?? 0} cuentas`}
        delta={`${dashboard?.generatedLayoutsCount ?? 0} dispersiones generadas`}
        deltaStatus="ok"
      />
    </div>
  );
};
