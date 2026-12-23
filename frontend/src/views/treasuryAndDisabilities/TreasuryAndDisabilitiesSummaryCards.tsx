import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { TreasurySummaryKpiDto } from '../../types/modular-engine';
import { formatCurrency } from './treasuryAndDisabilitiesColumns';

interface Props {
  kpis: TreasurySummaryKpiDto | null;
  accountsCount: number;
  disabilitiesCount: number;
}

export const TreasuryAndDisabilitiesSummaryCards: React.FC<Props> = ({
  kpis,
  accountsCount,
  disabilitiesCount,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-6 gap-4">
      <VortexKpiCard
        code="TRS-01"
        title={t('Cuentas Bancarias')}
        value={kpis?.totalBankAccounts ?? accountsCount}
        unit="cuentas"
        delta="Activas"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="TRS-02"
        title="Saldo Corporativo"
        value={formatCurrency(kpis?.totalCorporateBalanceMxn ?? 0)}
        delta="Disponible"
        deltaStatus="ok"
        spark={[40, 45, 55, 62, 70, 78, 85]}
      />
      <VortexKpiCard
        code="TRS-03"
        title={t('Conciliaciones Pendientes')}
        value={kpis?.pendingReconciliationCount ?? 0}
        unit="lotes"
        delta={(kpis?.pendingReconciliationCount || 0) > 0 ? 'Por cuadrar' : 'Al día'}
        deltaStatus={(kpis?.pendingReconciliationCount || 0) > 0 ? 'warn' : 'ok'}
      />
      <VortexKpiCard
        code="TRS-04"
        title={t('Ingresos Mes')}
        value={formatCurrency(kpis?.currentMonthIncome ?? 0)}
        delta="Cobranza"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="TRS-05"
        title={t('Egresos Mes')}
        value={formatCurrency(kpis?.currentMonthExpense ?? 0)}
        delta="Dispersión"
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="TRS-06"
        title={t('Incapacidades IMSS')}
        value={kpis?.activeDisabilitiesCount ?? disabilitiesCount}
        unit="casos"
        delta="En curso"
        deltaStatus="cryo"
      />
    </div>
  );
};
