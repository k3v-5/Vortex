import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { BankingKpiSummaryDto } from '../../types/modular-engine';
import { formatCurrency } from './bankingColumns';

interface BankingSummaryCardsProps {
  kpis: BankingKpiSummaryDto | null;
}

export const BankingSummaryCards = ({ kpis }: BankingSummaryCardsProps) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-6 gap-4">
      <VortexKpiCard
        code="LIQ-MXN"
        title={t('Liquidez MXN')}
        value={kpis ? formatCurrency(kpis.totalLiquidityMxn, 'MXN') : '$0.00'}
        delta="Saldo disponible"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="LIQ-USD"
        title={t('Liquidez USD')}
        value={kpis ? formatCurrency(kpis.totalLiquidityUsd, 'USD') : '$0.00'}
        delta="Cruces Binacionales"
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="ACC-ACT"
        title={t('Cuentas Activas')}
        value={kpis?.totalActiveAccounts || 0}
        delta="Cuentas corporativas"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="SAT-BNK"
        title={t('Bancos SAT')}
        value={kpis?.totalInstitutions || 0}
        delta="Instituciones registradas"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="REC-ACT"
        title="Conciliaciones"
        value={kpis?.activeReconciliationsCount || 0}
        delta="Periodos abiertos"
        deltaStatus="warn"
      />
      <VortexKpiCard
        code="REC-PEN"
        title="Sin Conciliar"
        value={kpis?.unreconciledMovementsCount || 0}
        delta="Partidas en tránsito"
        deltaStatus="crit"
      />
    </div>
  );
};
