import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import type {
  UniformMetricsSummaryDto,
  UniformPpeItemDto,
  EmployeeUniformProfileDto,
  UniformIssuanceOrderDto,
  UniformInventoryItemDto,
} from './employeeUniformTypes';

interface EmployeeUniformSummaryCardsProps {
  metrics: UniformMetricsSummaryDto | null;
  items: UniformPpeItemDto[];
  profiles: EmployeeUniformProfileDto[];
  orders: UniformIssuanceOrderDto[];
  inventory: UniformInventoryItemDto[];
}

export function EmployeeUniformSummaryCards({
  metrics,
  items,
  profiles,
  orders,
  inventory,
}: EmployeeUniformSummaryCardsProps) {
  const { t } = useVortexI18n();
  const lowStockCount = metrics?.lowStockAlertCount ?? inventory.filter((i) => i.needsReorder).length;
  const payrollPending = metrics?.totalPayrollDeductionPending ?? 0;

  return (
    <div className="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-6 gap-4">
      <VortexKpiCard
        code="KPI-UNI-01"
        title={t('Catálogo Maestro')}
        value={metrics?.totalCatalogItems ?? items.length}
        delta="Prendas / EPP activos"
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="KPI-UNI-02"
        title="Perfiles de Tallas"
        value={metrics?.totalActiveProfiles ?? profiles.length}
        delta="Colaboradores registrados"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-UNI-03"
        title={t('Dotaciones Mes')}
        value={metrics?.totalIssuancesThisMonth ?? orders.length}
        delta="Órdenes emitidas"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-UNI-04"
        title="Prendas Entregadas"
        value={metrics?.totalPiecesDelivered ?? 0}
        delta="Piezas en operación"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-UNI-05"
        title={t('Alerta de Reorden')}
        value={lowStockCount}
        delta="Prendas con stock bajo"
        deltaStatus={lowStockCount > 0 ? 'warn' : 'ok'}
      />
      <VortexKpiCard
        code="KPI-UNI-06"
        title={t('Deducción Finiquito')}
        value={`$${payrollPending.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
        delta="Retenciones por faltante"
        deltaStatus={payrollPending > 0 ? 'crit' : 'ok'}
      />
    </div>
  );
}
