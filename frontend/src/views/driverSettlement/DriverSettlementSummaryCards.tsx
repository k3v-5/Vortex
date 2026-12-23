import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { DriverSettlementDashboardSummaryDto } from '../../types/modular-engine';

interface DriverSettlementSummaryCardsProps {
  summary: DriverSettlementDashboardSummaryDto | null;
}

export const DriverSettlementSummaryCards: React.FC<DriverSettlementSummaryCardsProps> = ({ summary }) => {
  const { t } = useVortexI18n();
  if (!summary) return null;

  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
      <VortexKpiCard
        code="KPI-DSV-01"
        title={t('Liquidaciones Activas')}
        value={summary.activeSettlementsCount}
        unit={`${summary.pendingAuthorizationCount} pend`}
      />

      <VortexKpiCard
        code="KPI-DSV-02"
        title={t('Dispersión Neta Mensual')}
        value={`$${summary.totalNetDisbursedMonthAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
        unit="total mensual"
        deltaStatus="ok"
      />

      <VortexKpiCard
        code="KPI-DSV-03"
        title={t('Incentivos Diésel Pagados')}
        value={`$${summary.totalFuelBonusesPaidMonthAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
        unit="bonos diésel"
        deltaStatus="warn"
      />

      <VortexKpiCard
        code="KPI-DSV-04"
        title={t('CFDI Nómina 1.2 Timbrados')}
        value={summary.stampedSettlementsMonthCount}
        unit="timbrados SAT"
        deltaStatus="cryo"
      />
    </div>
  );
};
