import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { CargoInsuranceDashboardSummaryDto } from '../../types/modular-engine';
import { formatCurrency } from './cargoInsuranceColumns';

interface CargoInsuranceSummaryCardsProps {
  summary: CargoInsuranceDashboardSummaryDto | null;
}

export const CargoInsuranceSummaryCards: React.FC<CargoInsuranceSummaryCardsProps> = ({ summary }) => {
  const { t } = useVortexI18n();
  if (!summary) return null;

  return (
    <div className="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-6 gap-4">
      <VortexKpiCard
        code="INS-01"
        title="Pólizas Vigentes"
        value={summary.activePoliciesCount}
        delta="100% asegurada"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="INS-02"
        title="Siniestros Activos"
        value={summary.activeSiniestrosCount}
        delta="En peritaje"
        deltaStatus="warn"
      />
      <VortexKpiCard
        code="INS-03"
        title="Reclamos Carga"
        value={summary.pendingClaimsCount}
        delta="En trámite"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="INS-04"
        title={t('Monto Reclamado')}
        value={formatCurrency(summary.totalClaimedAmount)}
        delta="Mercancía"
        deltaStatus="crit"
      />
      <VortexKpiCard
        code="INS-05"
        title={t('Indemnizado Cobrado')}
        value={formatCurrency(summary.totalIndemnifiedRecoveredAmount)}
        delta="SPEI conciliado"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="INS-06"
        title="Siniestralidad Flota"
        value={`${summary.fleetLossRatioPercent.toFixed(1)}%`}
        delta="Loss Ratio Anual"
        deltaStatus="ok"
      />
    </div>
  );
};
