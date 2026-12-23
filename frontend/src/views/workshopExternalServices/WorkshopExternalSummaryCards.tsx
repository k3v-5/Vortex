import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { WorkshopExternalDashboardSummaryDto } from '../../types/modular-engine';

interface SummaryCardsProps {
  dashboard: WorkshopExternalDashboardSummaryDto | null;
}

export const WorkshopExternalSummaryCards: React.FC<SummaryCardsProps> = ({ dashboard }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 md:grid-cols-4 gap-4">
      <VortexKpiCard
        code="WKS-EXT"
        title="Órdenes en Taller Externo"
        value={dashboard ? dashboard.activeInOutsideShop : 0}
        delta={dashboard ? `${dashboard.pendingApprovalOrders} pendientes` : undefined}
      />

      <VortexKpiCard
        code="WKS-APT"
        title={t('Citas de Bahía Programadas')}
        value={dashboard ? dashboard.scheduledAppointmentsCount : 0}
        delta="Bahías reservadas"
      />

      <VortexKpiCard
        code="WKS-OVD"
        title="Preventivos Vencidos Críticos"
        value={dashboard ? dashboard.overduePreventativesCount : 0}
        delta={dashboard ? `${dashboard.criticalDispatchBlockedUnits} bloqueados` : undefined}
      />

      <VortexKpiCard
        code="WKS-CST"
        title={t('Costo Mensual Mtto Externo')}
        value={dashboard ? `$${dashboard.monthlyExternalMaintenanceCostMxn.toLocaleString('es-MX', { maximumFractionDigits: 0 })}` : '$0'}
        delta="Gasto acumulado MXN"
      />
    </div>
  );
};
