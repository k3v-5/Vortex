import React from 'react';
import {
  ShieldCheck,
  ArrowRightLeft,
  Plus,
  RefreshCw,
} from 'lucide-react';
import { useAuth } from '../contexts/AuthContext';
import {
  VortexButton,
  VortexBlockShell,
  VortexSelect,
  VortexErrorState,
 useVortexI18n, } from '../components/vortex';
import {
  useTerminalYardControlState,
  useTerminalYardControlOperations,
  TerminalYardControlSummaryCards,
  TerminalYardControlTabs,
  TerminalYardControlModals,
} from './terminalYardControl';

export interface TerminalYardControlViewProps {
  companyId?: number;
}

export const TerminalYardControlView: React.FC<TerminalYardControlViewProps> = () => {
  const { t } = useVortexI18n();
  const { user } = useAuth();
  const actorName = user?.fullName || user?.username || '';
  const state = useTerminalYardControlState(actorName);
  const operations = useTerminalYardControlOperations(state, actorName);

  return (
    <VortexBlockShell
      blockId="blk-terminalyardcontrol"
      code="YRD-01"
      title={t('Control Operativo de Patios, Bahías y Caseta de Acceso')}
      subtitle={t('Gestión de Patios y Terminales · Control Gate In / Gate Out, Acomodo Spotting de Hostler y Checklist Físico-Mecánico Seguridad')}
      businessRulesKey="Yard.TerminalYardControl"
      showBusinessRules={true}
      headerExtra={
        <div className="flex flex-wrap items-center gap-3">
          <div className="w-56">
            <VortexSelect
              size="sm"
              value={state.selectedFacilityId ? String(state.selectedFacilityId) : ''}
              onChange={(val) => state.setSelectedFacilityId(Number(val))}
              options={state.facilities.map(fac => ({
                value: String(fac.id),
                label: `${fac.code} - ${fac.name}`
              }))}
            />
          </div>

          <VortexButton
            variant="secondary"
            size="sm"
            onClick={operations.loadTabData}
            icon={RefreshCw}
          >
            {state.refreshing ? 'Sincronizando...' : 'Actualizar'}
          </VortexButton>

          <VortexButton
            variant="primary"
            size="sm"
            onClick={() => state.setShowGateModal(true)}
            icon={ShieldCheck}
          >
            Acceso Caseta
          </VortexButton>

          <VortexButton
            variant="secondary"
            size="sm"
            onClick={() => state.setShowSpottingModal(true)}
            icon={ArrowRightLeft}
          >
            Nueva Maniobra
          </VortexButton>

          <VortexButton
            variant="ghost"
            size="sm"
            onClick={() => state.setShowFacilityModal(true)}
            icon={Plus}
          >
            Nuevo Patio
          </VortexButton>
        </div>
      }
    >
      <div className="p-4 space-y-6">
        {state.error && (
          <VortexErrorState
            title={t('Error en Control de Patios')}
            message={state.error}
            onRetry={operations.loadTabData}
          />
        )}

        <TerminalYardControlSummaryCards kpis={state.kpis} />

        <TerminalYardControlTabs
          activeTab={state.activeTab}
          setActiveTab={state.setActiveTab}
          searchTerm={state.searchTerm}
          setSearchTerm={state.setSearchTerm}
          selectedSpotTypeFilter={state.selectedSpotTypeFilter}
          setSelectedSpotTypeFilter={state.setSelectedSpotTypeFilter}
          selectedSpotOccupancyFilter={state.selectedSpotOccupancyFilter}
          setSelectedSpotOccupancyFilter={state.setSelectedSpotOccupancyFilter}
          selectedGateTypeFilter={state.selectedGateTypeFilter}
          setSelectedGateTypeFilter={state.setSelectedGateTypeFilter}
          selectedMovementStatusFilter={state.selectedMovementStatusFilter}
          setSelectedMovementStatusFilter={state.setSelectedMovementStatusFilter}
          facilities={state.facilities}
          parkingSpots={state.parkingSpots}
          gateEvents={state.gateEvents}
          spottingMovements={state.spottingMovements}
          expenses={state.expenses}
          onSelectFacility={(facId) => {
            state.setSelectedFacilityId(facId);
            state.setActiveTab('spots');
          }}
          onToggleSpotStatus={operations.handleSpotStatusToggle}
          onShowGateDetail={(evt) => {
            state.setSelectedGateEventForDetail(evt);
            state.setShowChecklistDetailModal(true);
          }}
          onStartSpotting={operations.handleStartSpotting}
          onCompleteSpotting={(move) => {
            state.setSelectedMovementForCompletion(move);
            state.setCompletionForm({
              movementId: move.id,
              finalOdometer: undefined,
              observations: ''
            });
            state.setShowCompleteModal(true);
          }}
          onExpenseForMove={(move) => {
            state.setExpenseForm(prev => ({
              ...prev,
              yardSpottingMovementId: move.id
            }));
            state.setShowExpenseModal(true);
          }}
          onOpenFacilityModal={() => state.setShowFacilityModal(true)}
          onOpenSpotModal={() => state.setShowSpotModal(true)}
          onOpenGateModal={() => state.setShowGateModal(true)}
          onOpenSpottingModal={() => state.setShowSpottingModal(true)}
          onOpenExpenseModal={() => state.setShowExpenseModal(true)}
        />
      </div>

      <TerminalYardControlModals
        state={state}
        operations={operations}
      />
    </VortexBlockShell>
  );
};

export default TerminalYardControlView;
