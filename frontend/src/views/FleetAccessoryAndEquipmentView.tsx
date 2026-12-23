import React, { useEffect } from 'react';
import {
  RefreshCw,
  AlertCircle,
  CheckCircle2,
} from 'lucide-react';
import { getActiveCompanyId } from '../api/client';
import {
  VortexBlockShell,
  VortexButton, useVortexI18n,
} from '../components/vortex';
import {
  useFleetAccessoryState,
  useFleetAccessoryOperations,
  FleetAccessorySummaryCards,
  FleetAccessoryTabs,
  FleetAccessoryCatalogModal,
  FleetAccessoryAssignmentModal,
  FleetAccessoryTransferAndReturnModals,
  FleetAccessoryInspectionModal,
} from './fleetAccessoryAndEquipment';

export interface FleetAccessoryAndEquipmentViewProps {
  companyId?: number;
}

export const FleetAccessoryAndEquipmentView: React.FC<FleetAccessoryAndEquipmentViewProps> = ({
  companyId = getActiveCompanyId(),
}) => {
  const { t } = useVortexI18n();
  const selectedCompanyId = companyId || getActiveCompanyId();
  const state = useFleetAccessoryState();
  const operations = useFleetAccessoryOperations(state, selectedCompanyId);

  useEffect(() => {
    operations.loadAllData();
  }, [selectedCompanyId]);

  return (
    <VortexBlockShell
      blockId="blk-fleetaccessoryandequipment"
      code="FLT-06"
      title={t('Accesorios y Equipamiento Especial de Flota')}
      subtitle="Operaciones de Flota · Resguardo Patrimonial, Aditamentos en Tractos y Cajas, Cómputo Móvil, Físico-Mecánica y Seguridad"
      businessRulesKey="Fleet.FleetAccessoryAndEquipment"
      showBusinessRules={true}
      headerExtra={
        <div className="flex items-center gap-3">
          <VortexButton
            variant="secondary"
            size="sm"
            onClick={operations.loadAllData}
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
          <div className="p-4 bg-[var(--vtx-semanticCritBg)] border-l-4 border-[var(--vtx-semanticCritBorder)] rounded-r-lg flex items-center gap-3 text-[var(--vtx-semanticCritText)]">
            <AlertCircle className="w-5 h-5 flex-shrink-0" />
            <span className="text-sm">{state.error}</span>
            <VortexButton
              variant="ghost"
              size="xs"
              onClick={() => state.setError(null)}
              className="ml-auto text-xs text-[var(--vtx-semanticCritText)] hover:underline"
            >
              
              {t('Descartar')}
            </VortexButton>
          </div>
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

        <FleetAccessorySummaryCards kpis={state.kpis} />

        <FleetAccessoryTabs
          state={state}
          operations={operations}
          companyId={selectedCompanyId}
        />

        <FleetAccessoryCatalogModal
          isOpen={state.showCreateCatalogModal}
          onClose={() => state.setShowCreateCatalogModal(false)}
          newAccessory={state.newAccessory}
          setNewAccessory={state.setNewAccessory}
          onSubmit={operations.handleCreateAccessory}
        />

        <FleetAccessoryAssignmentModal
          isOpen={state.showAssignModal}
          onClose={() => state.setShowAssignModal(false)}
          catalog={state.catalog}
          newAssignment={state.newAssignment}
          setNewAssignment={state.setNewAssignment}
          onSubmit={operations.handleAssignAccessory}
        />

        <FleetAccessoryTransferAndReturnModals
          showTransferModal={state.showTransferModal}
          selectedAssignmentForTransfer={state.selectedAssignmentForTransfer}
          transferForm={state.transferForm}
          setTransferForm={state.setTransferForm}
          onTransferSubmit={operations.handleTransferAccessory}
          onCloseTransfer={() => state.setShowTransferModal(false)}
          showReturnModal={state.showReturnModal}
          selectedAssignmentForReturn={state.selectedAssignmentForReturn}
          returnForm={state.returnForm}
          setReturnForm={state.setReturnForm}
          onReturnSubmit={operations.handleReturnAccessory}
          onCloseReturn={() => state.setShowReturnModal(false)}
        />

        <FleetAccessoryInspectionModal
          isOpen={state.showInspectionModal}
          onClose={() => state.setShowInspectionModal(false)}
          catalog={state.catalog}
          newInspection={state.newInspection}
          setNewInspection={state.setNewInspection}
          onSubmit={operations.handleRecordInspection}
        />
      </div>
    </VortexBlockShell>
  );
};
