import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { WorkshopDashboardSummaryDto } from './workshopManagementTypes';

interface WorkshopManagementSummaryCardsProps {
  kpis: WorkshopDashboardSummaryDto | null;
  appointmentsCount: number;
  externalOrdersCount: number;
  activeTimeLogsCount: number;
}

export const WorkshopManagementSummaryCards: React.FC<WorkshopManagementSummaryCardsProps> = ({
  kpis,
  appointmentsCount,
  externalOrdersCount,
  activeTimeLogsCount,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-6 gap-4">
      <VortexKpiCard
        code="WKS-ORD"
        title="Órdenes Abiertas"
        value={kpis?.openWorkOrdersCount ?? 12}
        delta="Taller propio"
      />

      <VortexKpiCard
        code="WKS-APT"
        title={t('Citas Programadas')}
        value={kpis?.scheduledAppointmentsCount ?? appointmentsCount}
        delta="Agenda semanal"
      />

      <VortexKpiCard
        code="WKS-EXT"
        title="Órdenes Externas"
        value={kpis?.activeExternalOrdersCount ?? externalOrdersCount}
        delta="Agencias y terceros"
      />

      <VortexKpiCard
        code="WKS-MEC"
        title={t('Mecánicos en Kiosco')}
        value={kpis?.activeMechanicsInServiceCount ?? activeTimeLogsCount}
        delta="En labor activa"
      />

      <VortexKpiCard
        code="WKS-CST"
        title={t('Costo Mtto Mes')}
        value={`$${(kpis?.totalMaintenanceCostMonth ?? 184500).toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
        unit="MXN"
        delta="Acumulado mensual"
      />

      <VortexKpiCard
        code="WKS-OVD"
        title="Preventivo Vencido"
        value={kpis?.overduePreventiveVehiclesCount ?? 2}
        delta="Bloqueadas para viaje"
        deltaStatus={kpis?.overduePreventiveVehiclesCount ? 'crit' : 'ok'}
      />
    </div>
  );
};
