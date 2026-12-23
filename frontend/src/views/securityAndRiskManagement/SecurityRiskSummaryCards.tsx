import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { SecurityRiskDashboardSummary } from '../../types/modular-engine';

interface SecurityRiskSummaryCardsProps {
  summary: SecurityRiskDashboardSummary | null;
}

export const SecurityRiskSummaryCards: React.FC<SecurityRiskSummaryCardsProps> = ({ summary }) => {
  const { t } = useVortexI18n();
  if (!summary) return null;

  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
      <VortexKpiCard
        code="SEC-01"
        title="Siniestros en Trámite"
        value={summary.activeAccidentClaimsCount}
        delta={`${summary.totalSiniestrosYearToDate} siniestros acumulados año`}
        deltaStatus={summary.activeAccidentClaimsCount > 0 ? 'warn' : 'ok'}
      />
      <VortexKpiCard
        code="SEC-02"
        title={t('Costo Acumulado de Siniestros')}
        value={`$${summary.totalClaimsCostMxnYearToDate.toLocaleString('es-MX', { minimumFractionDigits: 0, maximumFractionDigits: 0 })}`}
        delta="Deducibles y reparaciones año"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="SEC-03"
        title={t('Custodias Activas')}
        value={summary.activeEscortMissionsCount}
        delta={`${summary.totalEscortsCompletedMonthToDate} completadas en el mes`}
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="SEC-04"
        title="Paros de Motor Activos"
        value={summary.activeEngineCutBlocksCount}
        delta="Bloqueos IoT remotos"
        deltaStatus={summary.activeEngineCutBlocksCount > 0 ? 'crit' : 'ok'}
      />
    </div>
  );
};
