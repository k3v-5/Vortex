import React, { useEffect } from 'react';
import {
  FileCheck2,
  AlertTriangle,
  ArrowRightLeft,
  Container,
  Truck
} from 'lucide-react';
import {
  VortexBlockShell,
  VortexButton,
  VortexTabs,
  VortexSpinner,
  VortexErrorState,
 useVortexI18n, } from '../components/vortex';
import {
  useTrailerInterchangeState,
  useTrailerInterchangeOperations,
  TrailerInterchangeSummaryCards,
  TrailerInterchangeTabs,
  TrailerInterchangeModals
} from './trailerInterchange';

export interface TrailerInterchangeViewProps {
  companyId?: number;
}

export const TrailerInterchangeView: React.FC<TrailerInterchangeViewProps> = ({ companyId }) => {
  const { t } = useVortexI18n();
  const state = useTrailerInterchangeState(companyId);
  const operations = useTrailerInterchangeOperations(state);

  useEffect(() => {
    operations.fetchData();
  }, [state.selectedCompanyId, state.typeFilter]);

  return (
    <VortexBlockShell
      blockId="blk-trailerinterchange"
      code="FLT-22"
      title={t('Intercambio de Remolques, Cajas y Control EIR')}
      subtitle="Operaciones de Flota · Registro de Intercambio EIR/TIR, Remolques Extranjeros, Inspección de Daños y Cobro de Demoras Per Diem"
      businessRulesKey="Fleet.TrailerInterchange"
      showBusinessRules={true}
    >
      <div className="p-4 space-y-6">
        {state.loading && !state.summary && (
          <div className="flex justify-center p-8">
            <VortexSpinner size="lg" />
          </div>
        )}

        {state.error && (
          <VortexErrorState
            title={t('Error en Intercambio de Remolques')}
            message={state.error}
            onRetry={() => {
              state.setError(null);
              operations.fetchData();
            }}
          />
        )}
        {state.successMsg && (
          <div className="p-4 rounded-xl bg-[var(--vtx-semanticOkBg)] border border-[var(--vtx-semanticOkBorder)] text-[var(--vtx-semanticOkText)] text-sm flex items-center justify-between">
            <span>✅ {state.successMsg}</span>
            <VortexButton variant="ghost" size="xs" onClick={() => state.setSuccessMsg(null)}>✕</VortexButton>
          </div>
        )}

        <TrailerInterchangeSummaryCards
          summary={state.summary}
          formatCurrency={operations.formatCurrency}
        />

        <VortexTabs
          activeTab={state.activeTab}
          onChange={(tabId) => state.setActiveTab(tabId as any)}
          tabs={[
            { id: 'interchanges', label: `Intercambios EIR (${state.interchanges.length})`, icon: FileCheck2 },
            { id: 'damages', label: `Inspección de Daños TIR (${state.damages.length})`, icon: AlertTriangle },
            { id: 'yard', label: `Movimientos en Patio & Estadías (${state.yardMovements.length})`, icon: ArrowRightLeft },
            { id: 'lines', label: `Líneas Propietarias & Arrendadoras (${state.trailerLines.length})`, icon: Container },
            { id: 'tractors', label: `Tractos Autorizados EIR (${state.tractors.length})`, icon: Truck },
          ]}
        />

        <TrailerInterchangeTabs
          state={state}
          onCalculateDemurrage={operations.handleCalculateDemurrage}
          formatCurrency={operations.formatCurrency}
        />

        <TrailerInterchangeModals
          state={state}
          onCreateInterchange={operations.handleCreateInterchange}
          onCloseInterchange={operations.handleCloseInterchange}
          onAddDamage={operations.handleAddDamage}
          onRegisterMovement={operations.handleRegisterMovement}
          onCreateLine={operations.handleCreateLine}
          onRegisterTractor={operations.handleRegisterTractor}
          formatCurrency={operations.formatCurrency}
        />
      </div>
    </VortexBlockShell>
  );
};

export default TrailerInterchangeView;
