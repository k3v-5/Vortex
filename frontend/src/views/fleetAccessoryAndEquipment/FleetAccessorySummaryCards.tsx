import React from 'react';
import { AccessoryDashboardKpiDto } from '../../types/modular-engine';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';

export interface FleetAccessorySummaryCardsProps {
  kpis: AccessoryDashboardKpiDto | null;
}

export const FleetAccessorySummaryCards: React.FC<FleetAccessorySummaryCardsProps> = ({ kpis }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-6 gap-4">
      <VortexKpiCard
        code="EQP-01"
        title={t('Catálogo Maestro')}
        value={kpis?.totalAccessoriesInCatalog ?? 0}
        delta="Accesorios registrados"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="EQP-02"
        title={t('Asignados Activos')}
        value={kpis?.activeAssignmentsCount ?? 0}
        delta="Resguardos vigentes"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="EQP-03"
        title={t('En Almacén')}
        value={kpis?.inWarehouseAvailableCount ?? 0}
        delta="Disponibles"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="EQP-04"
        title={t('Mtto / Calibración')}
        value={kpis?.damagedOrPendingCalibrationCount ?? 0}
        delta="En revisión"
        deltaStatus={kpis?.damagedOrPendingCalibrationCount ? 'warn' : 'ok'}
      />
      <VortexKpiCard
        code="EQP-05"
        title={t('Desvíos Físico-Mecánica')}
        value={kpis?.nom068NonCompliantUnitsCount ?? 0}
        delta="No conformidades"
        deltaStatus={kpis?.nom068NonCompliantUnitsCount ? 'crit' : 'ok'}
      />
      <VortexKpiCard
        code="EQP-06"
        title="Valor Resguardado"
        value={`$${(kpis?.totalPatrimonialValueMxn ?? 0).toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
        delta="MXN Patrimonial"
        deltaStatus="ok"
      />
    </div>
  );
};
