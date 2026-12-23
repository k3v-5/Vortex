import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { EquipmentChecklistKpisDto } from './equipmentChecklistTypes';

interface EquipmentChecklistSummaryCardsProps {
  kpis: EquipmentChecklistKpisDto | null;
}

export const EquipmentChecklistSummaryCards: React.FC<EquipmentChecklistSummaryCardsProps> = ({ kpis }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-6 gap-4">
      <VortexKpiCard
        code="KPI-ECL-01"
        title="Plantillas Activas"
        value={kpis?.totalActiveTemplates ?? 0}
        delta="Vigentes"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-ECL-02"
        title={t('Checklists Hoy')}
        value={kpis?.pendingChecklistsToday ?? 0}
        delta="En operación"
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="KPI-ECL-03"
        title="Planes de Acción Abiertos"
        value={kpis?.openActionPlansCount ?? 0}
        delta={kpis?.criticalActionPlansCount ? `${kpis.criticalActionPlansCount} críticos` : 'Atendiendo'}
        deltaStatus={(kpis?.criticalActionPlansCount ?? 0) > 0 ? 'crit' : 'warn'}
      />
      <VortexKpiCard
        code="KPI-ECL-04"
        title={t('Herramientas Disponibles')}
        value={kpis?.availableToolsCount ?? 0}
        delta="En pañol"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-ECL-05"
        title={t('Calibración Vencida')}
        value={kpis?.toolsRequiringCalibrationCount ?? 0}
        delta="Requiere servicio"
        deltaStatus={(kpis?.toolsRequiringCalibrationCount ?? 0) > 0 ? 'crit' : 'ok'}
      />
      <VortexKpiCard
        code="KPI-ECL-06"
        title={t('Contenedores en Patio')}
        value={kpis?.availableYardContainersCount ?? 0}
        delta="Inspeccionados"
        deltaStatus="cryo"
      />
    </div>
  );
};
