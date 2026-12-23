import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import type { ToolEquipmentSummaryKpisDto } from './employeeToolAssignmentTypes';

interface SummaryCardsProps {
  kpis: ToolEquipmentSummaryKpisDto;
}

export function EmployeeToolAssignmentSummaryCards({ kpis }: SummaryCardsProps) {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-6 gap-3">
      <VortexKpiCard
        code="KPI-TOOL-01"
        title={t('Catálogo Activo')}
        value={kpis.totalRegisteredItems}
        unit="artículos"
        delta={`${kpis.totalCategories} categorías`}
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-TOOL-02"
        title={t('En Almacén')}
        value={kpis.totalAvailableItems}
        unit="disponibles"
        delta="Listos para asignar"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-TOOL-03"
        title="Resguardos Vigentes"
        value={kpis.totalActiveAssignments}
        unit="responsivas"
        delta="Activas"
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="KPI-TOOL-04"
        title={t('Artículos Extraviados')}
        value={kpis.totalMissingItems}
        unit="faltantes"
        delta={kpis.totalMissingItems > 0 ? 'En nómina' : 'Sin faltantes'}
        deltaStatus={kpis.totalMissingItems > 0 ? 'warn' : 'ok'}
      />
      <VortexKpiCard
        code="KPI-TOOL-05"
        title={t('Auditorías Observadas')}
        value={kpis.totalPendingAudits}
        unit="no conformes"
        delta="Inspecciones cabina"
        deltaStatus={kpis.totalPendingAudits > 0 ? 'crit' : 'ok'}
      />
      <VortexKpiCard
        code="KPI-TOOL-06"
        title={t('Deducciones Nómina')}
        value={`$${kpis.totalPayrollDeductionsAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
        unit="cobrado"
        delta="Por reposición"
        deltaStatus="ok"
      />
    </div>
  );
}
