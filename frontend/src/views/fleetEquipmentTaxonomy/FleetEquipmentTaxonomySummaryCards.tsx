import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { FleetEquipmentTaxonomyKpis } from '../../types/modular-engine';

export interface FleetEquipmentTaxonomySummaryCardsProps {
  kpis: FleetEquipmentTaxonomyKpis | null;
}

export const FleetEquipmentTaxonomySummaryCards: React.FC<FleetEquipmentTaxonomySummaryCardsProps> = ({ kpis }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-6 gap-4">
      <VortexKpiCard
        code="KPI-TAX-01"
        title={t('Fabricantes OEM')}
        value={kpis ? kpis.totalManufacturers.toString() : '0'}
        delta="100% Homologados"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-TAX-02"
        title={t('Marcas Homologadas')}
        value={kpis ? kpis.totalActiveBrands.toString() : '0'}
        delta="Clase 8 & Trailers"
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="KPI-TAX-03"
        title={t('Modelos Vehiculares')}
        value={kpis ? kpis.totalVehicleModels.toString() : '0'}
        delta="Config. Ingeniería"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-TAX-04"
        title={t('Familias de Refacciones')}
        value={kpis ? kpis.totalProductFamilies.toString() : '0'}
        delta="Almacén & Taller"
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="KPI-TAX-05"
        title="Series de Chasis"
        value={kpis ? kpis.totalActiveSeries.toString() : '0'}
        delta="Trazabilidad WMI"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-TAX-06"
        title={t('Clasificación Cargas & NOM')}
        value={kpis ? (kpis.totalCargoTypes + kpis.totalVehicleConfigs).toString() : '0'}
        delta="NOM-012 SCT"
        deltaStatus="ok"
      />
    </div>
  );
};
