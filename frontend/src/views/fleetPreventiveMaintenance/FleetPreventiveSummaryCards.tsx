import React from 'react';
import { PreventiveMaintenanceKpiDto } from '../../types/modular-engine';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';

interface FleetPreventiveSummaryCardsProps {
  kpis: PreventiveMaintenanceKpiDto | null;
}

export const FleetPreventiveSummaryCards: React.FC<FleetPreventiveSummaryCardsProps> = ({ kpis }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-2 md:grid-cols-4 gap-4">
      <VortexKpiCard
        code="KPI-PM-01"
        title="Unidades en Servicio"
        value={kpis?.totalActiveVehicles ?? 0}
        delta={`${kpis?.upToDateVehicles ?? 0} al corriente`}
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-PM-02"
        title="Servicios Próximos"
        value={kpis?.dueSoonVehicles ?? 0}
        delta={`${kpis?.overdueVehicles ?? 0} vencidos`}
        deltaStatus={(kpis?.overdueVehicles ?? 0) > 0 ? 'crit' : 'warn'}
      />
      <VortexKpiCard
        code="KPI-PM-03"
        title={t('Citas Programadas')}
        value={kpis?.activeWorkshopAppointments ?? 0}
        delta={`${kpis?.pendingFaultNotices ?? 0} avisos de falla`}
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-PM-04"
        title="Órdenes a Facturar"
        value={`$${(kpis?.pendingBillableOrdersTotalAmount ?? 0).toLocaleString('es-MX', { maximumFractionDigits: 0 })}`}
        delta={`${kpis?.pendingBillableOrdersCount ?? 0} órdenes a terceros`}
        deltaStatus="ok"
      />
    </div>
  );
};
