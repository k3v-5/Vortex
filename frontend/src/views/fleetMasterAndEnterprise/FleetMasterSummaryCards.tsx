import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { UnitSummary } from '../../types/modular-engine';

export interface FleetMasterSummaryCardsProps {
  units: UnitSummary[];
}

export const FleetMasterSummaryCards: React.FC<FleetMasterSummaryCardsProps> = ({ units }) => {
  const { t } = useVortexI18n();
  const total = units.length;
  const available = units.filter((u) => u.status === 'DISPONIBLE').length;
  const inTransit = units.filter((u) => u.status === 'EN_RUTA').length;
  const tractors = units.filter((u) => u.unitType === 'TRACTOCAMION').length;

  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
      <VortexKpiCard
        code="KPI-TOTAL-UNITS"
        title="Total de Unidades"
        value={String(total)}
        unit="Vehículos"
        delta="Flota registrada"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-AVAIL-UNITS"
        title="Disponibles"
        value={String(available)}
        unit="Tractos"
        delta="Listas para despacho"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-IN-TRANSIT"
        title={t('En Ruta / Viaje')}
        value={String(inTransit)}
        unit="Viajes"
        delta="Operaciones activas"
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="KPI-TRACTORS"
        title="Tractocamiones"
        value={String(tractors)}
        unit="T3S2"
        delta="Equipo carretero"
        deltaStatus="ok"
      />
    </div>
  );
};
