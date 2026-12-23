import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import type { TrainingMetricsSummaryDto } from './employeeTrainingTypes';

interface EmployeeTrainingSummaryCardsProps {
  metrics: TrainingMetricsSummaryDto;
}

export function EmployeeTrainingSummaryCards({ metrics }: EmployeeTrainingSummaryCardsProps) {
  const { t } = useVortexI18n();
  const currentYear = new Date().getFullYear();

  return (
    <div className="grid grid-cols-2 md:grid-cols-6 gap-3 mb-6">
      <VortexKpiCard
        code="KPI-TRN-01"
        title={t('Cursos Activos')}
        value={metrics.totalScheduledCourses}
        delta="Programados / En curso"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-TRN-02"
        title={t('En Capacitación')}
        value={metrics.totalInTrainingEmployees}
        delta="Colaboradores cursando"
        deltaStatus="warn"
      />
      <VortexKpiCard
        code="KPI-TRN-03"
        title="Operadores Certificados"
        value={metrics.totalCertifiedOperatorsThisYear}
        delta={`DC-3 / Seguridad en ${currentYear}`}
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-TRN-04"
        title={t('"La Escuelita"')}
        value={metrics.totalEscuelitaApprentices}
        delta="Aprendices en programa"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-TRN-05"
        title="Por Vencer (30d)"
        value={metrics.expiringCertificationsIn30Days}
        delta="Alertas de renovación"
        deltaStatus={metrics.expiringCertificationsIn30Days > 0 ? 'crit' : 'ok'}
      />
      <VortexKpiCard
        code="KPI-TRN-06"
        title="Tasa de Aprobación"
        value={`${metrics.overallPassingRatePercentage}%`}
        delta="Estándar institucional"
        deltaStatus="ok"
      />
    </div>
  );
}
