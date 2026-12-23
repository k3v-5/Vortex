import React, { useEffect } from 'react';
import { RefreshCw, CheckCircle2 } from 'lucide-react';
import { getActiveCompanyId } from '../api/client';
import {
  VortexBlockShell,
  VortexButton,
  VortexErrorState, useVortexI18n,
} from '../components/vortex';
import {
  useFleetEquipmentTaxonomyState,
  useFleetEquipmentTaxonomyOperations,
  FleetEquipmentTaxonomySummaryCards,
  FleetEquipmentTaxonomyTabs,
  FleetEquipmentTaxonomyOemModals,
  FleetEquipmentTaxonomyModelAndFamilyModals,
  FleetEquipmentTaxonomySeriesAndSerialModals,
  FleetEquipmentTaxonomyCargoAndFuelModals,
} from './fleetEquipmentTaxonomy';

export interface FleetEquipmentTaxonomyViewProps {
  companyId?: number;
}

export const FleetEquipmentTaxonomyView: React.FC<FleetEquipmentTaxonomyViewProps> = ({
  companyId = getActiveCompanyId(),
}) => {
  const { t } = useVortexI18n();
  const selectedCompanyId = companyId || getActiveCompanyId();
  const state = useFleetEquipmentTaxonomyState(selectedCompanyId);
  const operations = useFleetEquipmentTaxonomyOperations(state, selectedCompanyId);

  useEffect(() => {
    operations.loadData();
  }, [selectedCompanyId]);

  return (
    <VortexBlockShell
      blockId="blk-fleettaxonomy"
      code="FLT-03"
      title="Taxonomía Maestra de Flota, Equipos y Refacciones"
      subtitle={t('Ingeniería y Mantenimiento · Catálogo Canónico de Fabricantes OEM, Marcas Homologadas, Familias y Normativas NOM-012')}
      businessRulesKey="Fleet.EquipmentTaxonomy"
      showBusinessRules={true}
      headerExtra={
        <div className="flex items-center gap-3">
          <VortexButton
            variant="secondary"
            size="sm"
            onClick={operations.loadData}
            loading={state.loading}
            icon={RefreshCw}
          >
            
            {t('Actualizar')}
          </VortexButton>
        </div>
      }
    >
      <div className="p-4 space-y-6">
        {state.error && (
          <VortexErrorState
            title={t('Error en Taxonomía Maestra de Flota')}
            message={state.error}
            onRetry={operations.loadData}
          />
        )}

        {state.successMessage && (
          <div className="p-4 bg-[var(--vtx-semanticOkBg)] border-l-4 border-[var(--vtx-semanticOkBorder)] rounded-r-lg flex items-center gap-3 text-[var(--vtx-semanticOkText)]">
            <CheckCircle2 className="w-5 h-5 flex-shrink-0" />
            <span className="text-sm">{state.successMessage}</span>
            <VortexButton
              variant="ghost"
              size="xs"
              onClick={() => state.setSuccessMessage(null)}
              className="ml-auto text-xs text-[var(--vtx-semanticOkText)] hover:underline"
            >
              
              {t('Descartar')}
            </VortexButton>
          </div>
        )}

        <FleetEquipmentTaxonomySummaryCards kpis={state.kpis} />

        <FleetEquipmentTaxonomyTabs state={state} />

        <FleetEquipmentTaxonomyOemModals state={state} operations={operations} />

        <FleetEquipmentTaxonomyModelAndFamilyModals state={state} operations={operations} />

        <FleetEquipmentTaxonomySeriesAndSerialModals state={state} operations={operations} />

        <FleetEquipmentTaxonomyCargoAndFuelModals state={state} operations={operations} />
      </div>
    </VortexBlockShell>
  );
};

export default FleetEquipmentTaxonomyView;
