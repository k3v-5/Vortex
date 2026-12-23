import React, { useEffect } from 'react';
import {
  VortexButton,
  VortexBlockShell,
  VortexSpinner,
  VortexErrorState,
 useVortexI18n, } from '../components/vortex';
import { getActiveCompanyId } from '../api/client';
import { RefreshCw } from 'lucide-react';
import {
  useFleetWarrantyState,
  useFleetWarrantyOperations,
  FleetWarrantySummaryCards,
  FleetWarrantyTabs,
  FleetWarrantyModals,
  FleetWarrantyAgreementAndPartModals,
} from './fleetWarrantiesDealers';

export interface FleetWarrantiesAndDealersViewProps {
  companyId?: number;
}

export const FleetWarrantiesAndDealersView: React.FC<FleetWarrantiesAndDealersViewProps> = ({
  companyId,
}) => {
  const { t } = useVortexI18n();
  const activeCompanyId = companyId ?? getActiveCompanyId();
  const state = useFleetWarrantyState();
  const ops = useFleetWarrantyOperations(state, activeCompanyId);

  useEffect(() => {
    ops.loadData();
  }, [ops.loadData]);

  return (
    <VortexBlockShell
      title={t('Garantías OEM y Red de Concesionarios')}
      subtitle={t('Gestión integral de pólizas de fabricante, reclamos de garantía, convenios SLA, refacciones recuperadas y trazabilidad por VIN')}
      businessRulesKey="Fleet.FleetWarrantiesAndDealers"
      showBusinessRules={true}
      headerExtra={
        <VortexButton
          variant="secondary"
          size="sm"
          onClick={ops.loadData}
          loading={state.loading}
          icon={RefreshCw}
        >
          
          {t('Actualizar')}
        </VortexButton>
      }
    >
      <div className="p-4 space-y-6">
        {state.error && (
          <VortexErrorState
            title={t('Error en Garantías OEM')}
            message={state.error}
            onRetry={ops.loadData}
          />
        )}
        {state.loading && !state.kpis ? (
          <div className="flex justify-center items-center py-24">
            <VortexSpinner size="lg" label="Cargando información de garantías y distribuidores..." />
          </div>
        ) : (
          <>
            <FleetWarrantySummaryCards kpis={state.kpis} />
            <FleetWarrantyTabs state={state} />
          </>
        )}

        <FleetWarrantyModals state={state} ops={ops} />
        <FleetWarrantyAgreementAndPartModals state={state} ops={ops} />
      </div>
    </VortexBlockShell>
  );
};

export default FleetWarrantiesAndDealersView;
