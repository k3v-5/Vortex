import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import type { HumanResourcesDashboardSummaryDto } from './humanResourcesTypes';

interface HumanResourcesSummaryCardsProps {
  summary: HumanResourcesDashboardSummaryDto | null;
}

export function HumanResourcesSummaryCards({ summary }: HumanResourcesSummaryCardsProps) {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-6 gap-4">
      <VortexKpiCard
        code="KPI-HR-BALANCES"
        title="Personal con Saldo"
        value={summary?.totalEmployeesWithVacationBalance || 0}
        delta="Registrados en nómina"
      />
      <VortexKpiCard
        code="KPI-HR-REQUESTS"
        title="Solicitudes Pendientes"
        value={summary?.totalPendingVacationRequests || 0}
        delta="En validación gerencial"
      />
      <VortexKpiCard
        code="KPI-HR-ON-VACATION"
        title={t('En Vacaciones Hoy')}
        value={summary?.totalEmployeesCurrentlyOnVacation || 0}
        delta="En goce efectivo"
      />
      <VortexKpiCard
        code="KPI-HR-INCIDENTS"
        title={t('Incidencias Mes')}
        value={summary?.totalIncidentsReportedThisMonth || 0}
        delta={`${summary?.totalUnjustifiedAbsencesThisMonth || 0} faltas`}
      />
      <VortexKpiCard
        code="KPI-HR-DISABILITIES"
        title={t('Incapacidades IMSS')}
        value={summary?.totalActiveMedicalDisabilities || 0}
        delta="Certificados activos"
      />
      <VortexKpiCard
        code="KPI-HR-AVAILABILITY"
        title={t('Disponibilidad Plantilla')}
        value={`${summary?.staffOperationalAvailabilityPercentage || 100}%`}
        delta="Capacidad operativa activa"
      />
    </div>
  );
}
