import React from 'react';
import { YardDashboardKpisDto } from '../../types/modular-engine';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';

interface YardManagementSummaryCardsProps {
  kpis: YardDashboardKpisDto | null;
}

export const YardManagementSummaryCards: React.FC<YardManagementSummaryCardsProps> = ({ kpis }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-6 gap-4">
      <VortexKpiCard
        code="KPI-YMS-01"
        title="Terminales de Patio"
        value={kpis?.totalTerminals || 0}
        delta="100%"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-YMS-02"
        title="Unidades en Patio"
        value={kpis?.activeVehiclesInYard || 0}
        delta="Activas"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-YMS-03"
        title="Ocupación Bahías"
        value={`${kpis?.occupancyRatePercentage || 0}%`}
        delta={`${kpis?.occupiedBays || 0} ocupadas`}
        deltaStatus={kpis && kpis.occupancyRatePercentage > 85 ? 'crit' : 'ok'}
      />
      <VortexKpiCard
        code="KPI-YMS-04"
        title={t('Bahías Libres')}
        value={kpis?.availableBays || 0}
        delta="Disponibles"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-YMS-05"
        title={t('Movimientos Pendientes')}
        value={kpis?.pendingMoveOrders || 0}
        delta="En cola"
        deltaStatus={kpis && kpis.pendingMoveOrders > 0 ? 'warn' : 'ok'}
      />
      <VortexKpiCard
        code="KPI-YMS-06"
        title="Total Vales Maniobra"
        value={`$${(kpis?.issuedVouchersTotalAmount || 0).toLocaleString('es-MX', { maximumFractionDigits: 0 })}`}
        delta={`${kpis?.reconciledInvoicesCount || 0} conciliados`}
        deltaStatus="ok"
      />
    </div>
  );
};
