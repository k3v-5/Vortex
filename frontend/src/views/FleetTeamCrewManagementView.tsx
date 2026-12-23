import React, { useEffect } from 'react';
import { getActiveCompanyId } from '../api/client';
import {
  VortexButton,
  VortexSpinner,
  VortexBlockShell,
  VortexErrorState, useVortexI18n,
} from '../components/vortex';
import {
  RotateCw,
  Plus,
} from 'lucide-react';
import {
  useFleetTeamCrewState,
  useFleetTeamCrewOperations,
  FleetTeamCrewSummaryCards,
  FleetTeamCrewTabs,
  FleetTeamCrewModals,
  FleetTeamCrewStatusAndForeignModals,
  initialTeamForm,
} from './fleetTeamCrew';

export interface FleetTeamCrewManagementViewProps {
  companyId?: number;
}

export const FleetTeamCrewManagementView: React.FC<FleetTeamCrewManagementViewProps> = ({
  companyId = getActiveCompanyId(),
}) => {
  const { t } = useVortexI18n();
  const state = useFleetTeamCrewState();
  const ops = useFleetTeamCrewOperations(state, companyId);

  useEffect(() => {
    ops.loadData();
  }, [companyId]);

  return (
    <VortexBlockShell
      blockId="blk-fleetteamcrewmanagement"
      code="FLT-07"
      title="Tripulaciones y Flota Operativa"
      subtitle="Operaciones de Flota · Conducción en Pareja (Team Driving), Relevos Horas de Servicio / Regulación Vial HOS, Estatus y Unidades Transfer"
      businessRulesKey="Fleet.FleetTeamCrewManagement"
      showBusinessRules={true}
      headerExtra={
        <div className="flex items-center gap-3 w-full md:w-auto">
          <VortexButton
            variant="secondary"
            size="sm"
            onClick={ops.loadData}
            loading={state.loading}
            icon={RotateCw}
          >
            
            {t('Actualizar')}
          </VortexButton>

          <VortexButton
            variant="primary"
            size="sm"
            onClick={() => {
              state.setTeamForm(initialTeamForm);
              state.setIsTeamModalOpen(true);
            }}
            icon={Plus}
          >
            Nueva Tripulación
          </VortexButton>
        </div>
      }
    >
      <div className="p-4 space-y-6">
        {(state.error || state.actionError) && (
          <VortexErrorState
            title={t('Error en Tripulaciones y Flota Operativa')}
            message={state.error || state.actionError || ''}
            onRetry={() => {
              state.setError(null);
              state.setActionError(null);
              ops.loadData();
            }}
          />
        )}
        <FleetTeamCrewSummaryCards summary={state.summary} />

        {state.loading ? (
          <div className="flex justify-center items-center p-16">
            <VortexSpinner />
          </div>
        ) : (
          <FleetTeamCrewTabs state={state} ops={ops} />
        )}

        <FleetTeamCrewModals state={state} ops={ops} />
        <FleetTeamCrewStatusAndForeignModals state={state} ops={ops} />
      </div>
    </VortexBlockShell>
  );
};
