import React from 'react';
import { Warehouse, Plus, RefreshCw, DoorOpen } from 'lucide-react';
import { VortexButton, VortexSelect, VortexErrorState, useVortexI18n } from '../components/vortex';
import {
  useYardDockGateControlState,
  useYardDockGateControlOperations,
  YardDockGateControlSummaryCards,
  YardDockGateControlTabs,
  YardDockGateControlModals,
  YardDockGateControlColumnCallbacks
} from './yardDockGateControl';

export const YardDockGateControlView: React.FC = () => {
  const { t } = useVortexI18n();
  const state = useYardDockGateControlState();
  const operations = useYardDockGateControlOperations(state);

  const callbacks: YardDockGateControlColumnCallbacks = {
    onOpenSealModal: (log) => {
      state.setSealForm((prev) => ({
        ...prev,
        gateAccessLogId: log.id,
        trailerNumber: log.trailer1Number || log.unitEconomicNumber
      }));
      state.setShowSealModal(true);
    },
    onOpenAuditSealModal: (seal) => {
      state.setSelectedSealForAudit(seal);
      state.setShowAuditSealModal(true);
    }
  };

  return (
    <div className="p-6 space-y-6 max-w-7xl mx-auto">
      <div className="flex flex-col md:flex-row md:items-center justify-between gap-4 border-b border-[var(--vtx-borderDefault)] pb-5">
        <div>
          <div className="flex items-center gap-3">
            <div className="p-2.5 rounded-lg bg-[var(--vtx-bgSubtle)] text-[var(--vtx-accentPrimary)]">
              <Warehouse className="w-7 h-7" />
            </div>
            <div>
              <h1 className="text-2xl font-bold text-[var(--vtx-textPrimary)]">
                Control de Patios, Andenes & Casetas de Vigilancia
              </h1>
              <p className="text-sm text-[var(--vtx-textSecondary)]">
                Asignación de rampas, bitácora de acceso, auditoría de sellos fiscales SAT/CBP y monitoreo de demoras
              </p>
            </div>
          </div>
        </div>

        <div className="flex items-center gap-3 flex-wrap">
          <div className="w-64">
            <VortexSelect
              value={state.selectedLocationId || ''}
              onChange={(val) => state.setSelectedLocationId(Number(val))}
              options={state.locations.map((loc) => ({
                value: loc.id,
                label: `${loc.name} (${loc.code})`
              }))}
            />
          </div>

          <VortexButton
            variant="secondary"
            icon={Plus}
            onClick={() => state.setShowLocationModal(true)}
          >
            Nuevo Patio
          </VortexButton>

          <VortexButton
            variant="secondary"
            icon={RefreshCw}
            onClick={operations.loadData}
          >
            
            {t('Actualizar')}
          </VortexButton>

          <VortexButton
            variant="primary"
            icon={DoorOpen}
            onClick={() => {
              state.setGateMovementType(0);
              state.setShowGateModal(true);
            }}
          >
            Registrar Entrada
          </VortexButton>
        </div>
      </div>

      {state.error && (
        <VortexErrorState
          title={t('Error en Control de Patios y Andenes')}
          message={state.error}
          onRetry={operations.loadData}
        />
      )}

      <YardDockGateControlSummaryCards summary={state.summary} />

      <YardDockGateControlTabs state={state} callbacks={callbacks} />

      <YardDockGateControlModals state={state} operations={operations} />
    </div>
  );
};
