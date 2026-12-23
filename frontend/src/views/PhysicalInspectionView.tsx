import React from 'react';
import { RefreshCw } from 'lucide-react';
import { getActiveCompanyId } from '../api/client';
import { PermissionGuard } from '../components/auth/PermissionGuard';
import {
  VortexBlockShell,
  VortexButton,
  VortexErrorState, useVortexI18n,
} from '../components/vortex';
import {
  usePhysicalInspectionState,
  usePhysicalInspectionOperations,
  PhysicalInspectionSummaryCards,
  PhysicalInspectionTabs,
  PhysicalInspectionModal,
  PhysicalInspectionPreTripModal,
  PhysicalInspectionDetailModal,
} from './physicalInspection';

export interface PhysicalInspectionViewProps {
  companyId?: number;
}

export const PhysicalInspectionView: React.FC<PhysicalInspectionViewProps> = ({
  companyId = getActiveCompanyId(),
}) => {
  const { t } = useVortexI18n();
  const state = usePhysicalInspectionState(companyId);
  const {
    kpis,
    loading,
    selectedInspectionDetail,
    setSelectedInspectionDetail,
  } = state;
  const {
    loadData,
    handleCreateInspection,
    handleCreatePreTrip,
    handleVerifyTirePressure,
  } = usePhysicalInspectionOperations(state);

  return (
    <PermissionGuard screenKey="Fleet.Nom068physicalmechanicalinspectionManagement">
      <VortexBlockShell
        blockId="blk-physicalinspection"
        code="FLT-19"
        title={t('Inspección Físico-Mecánica-SCT y NOM-035-SCT')}
        subtitle={t('Dictámenes Periciales de Seguridad Vial, Checklists Pre-Viaje, 54 Puntos Críticos y Bloqueo Operativo de Despacho')}
        businessRulesKey="Fleet.PhysicalInspection"
        showBusinessRules={true}
        headerExtra={
          <VortexButton
            variant="ghost"
            size="sm"
            icon={RefreshCw}
            onClick={loadData}
            loading={loading}
            title={t('Actualizar datos')}
          >
            
            {t('Actualizar')}
          </VortexButton>
        }
      >
        <div className="p-4 space-y-6">
          {state.error && (
            <VortexErrorState
              title={t('Error en Inspección Físico-Mecánica')}
              message={state.error}
              onRetry={loadData}
            />
          )}

          <PhysicalInspectionSummaryCards kpis={kpis} />

          <PhysicalInspectionTabs
            state={state}
            onVerifyTirePressure={handleVerifyTirePressure}
          />

          <PhysicalInspectionModal
            state={state}
            onSubmit={handleCreateInspection}
          />

          <PhysicalInspectionPreTripModal
            state={state}
            onSubmit={handleCreatePreTrip}
          />

          <PhysicalInspectionDetailModal
            selectedInspection={selectedInspectionDetail}
            onClose={() => setSelectedInspectionDetail(null)}
          />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};

export default PhysicalInspectionView;
