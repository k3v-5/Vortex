import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import {
  ImssAffiliationSummaryDto,
  ImssAffiliationMovementDto,
  EmployeeMedicalDisabilityDto,
  OperatorSalaryCategoryDto,
  AlimonyPensionOrderDto,
} from '../../types/modular-engine';

interface ImssLaborAffiliationSummaryCardsProps {
  summary: ImssAffiliationSummaryDto | null;
  movements: ImssAffiliationMovementDto[];
  disabilities: EmployeeMedicalDisabilityDto[];
  salaryCategories: OperatorSalaryCategoryDto[];
  alimonyOrders: AlimonyPensionOrderDto[];
}

export function ImssLaborAffiliationSummaryCards({
  summary,
  movements,
  disabilities,
  salaryCategories,
  alimonyOrders,
}: ImssLaborAffiliationSummaryCardsProps) {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-5 gap-4">
      <VortexKpiCard
        code="IMS-01"
        title={t('Movimientos IMSS')}
        value={summary?.totalMovements ?? movements.length}
        delta="Auditoría IDSE"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="IMS-02"
        title="Pendientes IDSE"
        value={summary?.pendingMovements ?? movements.filter((x) => x.status === 'PENDIENTE').length}
        delta={summary?.pendingMovements ? 'Por transmitir' : 'Al día'}
        deltaStatus={summary?.pendingMovements ? 'warn' : 'ok'}
      />
      <VortexKpiCard
        code="IMS-03"
        title={t('Incapacidades Activas')}
        value={summary?.activeDisabilities ?? disabilities.length}
        delta="Subsidio LFT"
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="IMS-04"
        title="Tabuladores Operador"
        value={summary?.totalSalaryCategories ?? salaryCategories.length}
        delta="Categorías activas"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="IMS-05"
        title="Pensiones Judiciales"
        value={summary?.activeAlimonyOrders ?? alimonyOrders.length}
        delta="Mandatos activos"
        deltaStatus="cryo"
      />
    </div>
  );
}
