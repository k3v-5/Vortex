import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import type { FuelDieselDashboardSummary } from '../../types/modular-engine';

interface FuelDieselAuditSummaryCardsProps {
  dashboard: FuelDieselDashboardSummary | null;
}

export const FuelDieselAuditSummaryCards: React.FC<FuelDieselAuditSummaryCardsProps> = ({ dashboard }) => {
  const { t } = useVortexI18n();
  if (!dashboard) return null;

  return (
    <div className="grid grid-cols-2 md:grid-cols-4 gap-4">
      <VortexKpiCard
        code="KPI-VCH"
        title="Vales Activos"
        value={dashboard.totalActiveVouchersCount}
        delta={`Autorizados: ${dashboard.totalAuthorizedLiters.toLocaleString()} L`}
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-LIT"
        title={t('Litros Despachados')}
        value={`${dashboard.totalDispensedLiters.toLocaleString()} L`}
        delta={`Gasto: $${dashboard.totalFuelExpenditureMxn.toLocaleString()} MXN`}
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-KML"
        title="Rendimiento Flota"
        value={`${dashboard.averageKmPerLiter.toFixed(2)} km/L`}
        delta={`Precio Pond.: $${dashboard.currentAveragePricePerLiter.toFixed(2)}/L`}
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-THEFT"
        title={t('Alertas de Ordeña')}
        value={dashboard.criticalTheftAnomaliesCount}
        delta={`Pendientes Doble Firma: ${dashboard.pendingDualApprovalVouchersCount}`}
        deltaStatus={dashboard.criticalTheftAnomaliesCount > 0 ? 'crit' : 'ok'}
      />
    </div>
  );
};
