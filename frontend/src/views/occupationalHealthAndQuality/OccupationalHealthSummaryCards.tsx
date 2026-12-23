import { VortexKpiCard } from '../../components/vortex';
import { HealthAndQualityKpiSummaryDto } from '../../types/modular-engine';

interface OccupationalHealthSummaryCardsProps {
  kpis: HealthAndQualityKpiSummaryDto | null;
}

export const OccupationalHealthSummaryCards = ({
  kpis,
}: OccupationalHealthSummaryCardsProps) => (
  <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-6 gap-4">
    <VortexKpiCard
      code="EVAL"
      title="Evaluaciones Clínicas"
      value={kpis?.totalClinicalEvaluationsCount || 0}
      delta="Historial acumulado"
      deltaStatus="ok"
    />
    <VortexKpiCard
      code="APTO"
      title="Operadores Aptos"
      value={kpis?.fitDriversCount || 0}
      delta="Aptitud certificada"
      deltaStatus="ok"
    />
    <VortexKpiCard
      code="SEGUIM"
      title="No Aptos Temporales"
      value={kpis?.temporaryUnfitDriversCount || 0}
      delta="En seguimiento médico"
      deltaStatus="warn"
    />
    <VortexKpiCard
      code="INDICE"
      title="Tasa de Aptitud"
      value={`${kpis?.driverFitnessRatePercentage || 100}%`}
      delta="Cumplimiento SICT / STPS"
      deltaStatus="ok"
    />
    <VortexKpiCard
      code="CURSOS"
      title="Cursos Activos"
      value={kpis?.activeTrainingCoursesCount || 0}
      delta="Plan anual de capacitación"
      deltaStatus="ok"
    />
    <VortexKpiCard
      code="ALUMN"
      title="Colaboradores Inscritos"
      value={kpis?.enrolledWorkersCount || 0}
      delta="En proceso formativo"
      deltaStatus="ok"
    />
  </div>
);
