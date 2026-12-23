import React from 'react';
import { RefreshCw } from 'lucide-react';
import { getActiveCompanyId } from '../api/client';
import {
  VortexBlockShell,
  VortexButton,
  VortexErrorState, useVortexI18n,
} from '../components/vortex';
import {
  usePreTripInspectionState,
  usePreTripInspectionOperations,
  PreTripInspectionSummaryCards,
  PreTripInspectionTabs,
  PreTripInspectionModals,
} from './preTripInspection';

export interface PreTripInspectionViewProps {
  companyId?: number;
}

export const PreTripInspectionView: React.FC<PreTripInspectionViewProps> = ({
  companyId = getActiveCompanyId(),
}) => {
  const { t } = useVortexI18n();
  const selectedCompanyId = companyId || getActiveCompanyId();
  const state = usePreTripInspectionState(selectedCompanyId);
  const operations = usePreTripInspectionOperations({ selectedCompanyId, state });

  const {
    loading,
    summary,
    inspections,
    securityInspections,
  } = state;

  const { loadAllData } = operations;

  const approvedCount = inspections.filter(i => i.dispatchReleaseApproved).length;
  const blockedCount = inspections.filter(i => !i.dispatchReleaseApproved).length;
  const workOrdersCount = inspections.filter(i => i.requiresWorkOrder).length;

  return (
    <VortexBlockShell
      blockId="blk-pretripinspection"
      code="FLT-21"
      title={t('Inspección Pre-Viaje y Checklist Seguridad')}
      subtitle={t('Inspección 360° Físico-Mecánica-SCT-2014, protocolo de seguridad 17 puntos Seguridad/BASC y liberación de despacho')}
      businessRulesKey="Fleet.PreTripInspection"
      headerExtra={
        <VortexButton
          variant="secondary"
          size="sm"
          icon={RefreshCw}
          loading={loading}
          onClick={loadAllData}
          title={t('Actualizar datos')}
        >
          
          {t('Actualizar')}
        </VortexButton>
      }
    >
      <div className="p-4 space-y-6">
        {(state.error || state.actionError) && (
          <VortexErrorState
            title={t('Error en Inspección Pre-Viaje')}
            message={state.error || state.actionError || ''}
            onRetry={() => {
              state.setError(null);
              state.setActionError(null);
              loadAllData();
            }}
          />
        )}

        <PreTripInspectionSummaryCards
          summary={summary}
          inspectionsCount={inspections.length}
          approvedCount={approvedCount}
          blockedCount={blockedCount}
          ctpatCount={securityInspections.length}
          workOrdersCount={workOrdersCount}
        />

        <PreTripInspectionTabs state={state} />

        <PreTripInspectionModals state={state} operations={operations} />
      </div>
    </VortexBlockShell>
  );
};

export default PreTripInspectionView;
