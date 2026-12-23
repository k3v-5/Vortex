import React, { useEffect } from 'react';
import {
  PlusCircle,
  RefreshCw,
  CheckCircle2,
} from 'lucide-react';
import { getActiveCompanyId } from '../api/client';
import {
  VortexButton,
  VortexBlockShell,
  VortexErrorState, useVortexI18n,
} from '../components/vortex';
import {
  useFleetMasterState,
  useFleetMasterOperations,
  FleetMasterTabs,
  FleetMasterUnitModals,
  FleetMasterCompanyModals,
  FleetMasterTab,
} from './fleetMasterAndEnterprise';

export interface FleetMasterAndEnterpriseViewProps {
  companyId?: number;
  initialTab?: FleetMasterTab;
}

export const FleetMasterAndEnterpriseView: React.FC<FleetMasterAndEnterpriseViewProps> = ({
  companyId = getActiveCompanyId(),
  initialTab = 'units',
}) => {
  const { t } = useVortexI18n();
  const selectedCompanyId = companyId || getActiveCompanyId();
  const state = useFleetMasterState(selectedCompanyId, initialTab);
  const operations = useFleetMasterOperations(state, selectedCompanyId);

  useEffect(() => {
    operations.loadData();
  }, [selectedCompanyId]);

  return (
    <VortexBlockShell
      blockId="blk-fleet-master"
      code="FLT-34"
      title="Padrón Maestro de Flota, Pólizas y Estructura Corporativa"
      subtitle={t('Mesa de Control y Tráfico · Catálogo Maestro de Unidades, Coberturas de Seguro, Cumplimiento SCT NOM-012 / Físico-Mecánica y Razones Sociales')}
      businessRulesKey="Fleet.MasterCatalog"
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
          {state.activeTab === 'units' && (
            <VortexButton
              variant="primary"
              size="sm"
              onClick={() => state.setShowCreateUnitModal(true)}
              icon={PlusCircle}
            >
              Nueva Unidad
            </VortexButton>
          )}
          {operations.canViewCompanies && state.activeTab === 'companies' && (
            <VortexButton
              variant="primary"
              size="sm"
              onClick={() => state.setShowCreateCompanyModal(true)}
              icon={PlusCircle}
            >
              Nueva Empresa
            </VortexButton>
          )}
        </div>
      }
    >
      <div className="p-4 space-y-6">
        {state.errorMsg && (
          <VortexErrorState
            code="ERR-FLEET-MASTER"
            title={t('Error en Catálogo Maestro')}
            message={state.errorMsg}
            onRetry={operations.loadData}
          />
        )}

        {state.successMsg && (
          <div className="p-3.5 border rounded-xl flex items-center justify-between text-xs bg-[var(--vtx-semanticOkBg)] border-[var(--vtx-semanticOkBorder)] text-[var(--vtx-semanticOkText)]">
            <div className="flex items-center gap-2 font-medium">
              <CheckCircle2 className="w-4 h-4 shrink-0" />
              <span>{state.successMsg}</span>
            </div>
            <VortexButton
              type="button"
              variant="ghost"
              size="xs"
              onClick={() => state.setSuccessMsg(null)}
            >
              ✕
            </VortexButton>
          </div>
        )}

        <FleetMasterTabs state={state} operations={operations} />

        <FleetMasterUnitModals state={state} operations={operations} />

        <FleetMasterCompanyModals state={state} operations={operations} />
      </div>
    </VortexBlockShell>
  );
};

export default FleetMasterAndEnterpriseView;
