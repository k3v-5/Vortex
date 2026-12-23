import React from 'react';
import { VortexButton } from '../../components/vortex';
import { Plus } from 'lucide-react';
import type { CrossDockHubConsolidationDto, CrossDockStatus } from '../../types/modular-engine';
import { getCrossDockBadge } from './firstMilePickupColumns';

export interface FirstMilePickupCrossDockTabProps {
  crossDockManifests: CrossDockHubConsolidationDto[];
  onOpenNewModal: () => void;
  onUpdateStatus: (id: number, status: CrossDockStatus) => void;
}

export const FirstMilePickupCrossDockTab: React.FC<FirstMilePickupCrossDockTabProps> = ({
  crossDockManifests,
  onOpenNewModal,
  onUpdateStatus,
}) => {
  return (
    <div className="space-y-4">
      <div className="flex flex-col md:flex-row md:items-center justify-between gap-4">
        <p className="text-sm text-[var(--vtx-textSecondary)]">
          Consolidación de carga LTL en andenes de patios y despacho de rutas troncales entre Hubs logísticos.
        </p>
        <VortexButton
          variant="primary"
          icon={Plus}
          onClick={onOpenNewModal}
        >
          Nuevo Manifiesto Cross-Dock
        </VortexButton>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
        {crossDockManifests.map((cd) => (
          <div key={cd.id} className="border border-[var(--vtx-borderDefault)] rounded-xl p-5 bg-[var(--vtx-bgSurface)] shadow-sm hover:shadow transition-shadow">
            <div className="flex items-center justify-between pb-3 border-b border-[var(--vtx-borderDefault)]">
              <div>
                <span className="text-xs font-bold text-[var(--vtx-semanticCryoText)] font-mono">{cd.hubManifestFolio}</span>
                <h4 className="text-sm font-bold text-[var(--vtx-textPrimary)] mt-0.5">{cd.sourceHubWarehouseName}</h4>
              </div>
              {getCrossDockBadge(cd.status)}
            </div>

            <div className="py-3 space-y-2 text-xs text-[var(--vtx-textSecondary)]">
              <div className="flex items-center justify-between">
                <span className="text-[var(--vtx-textMuted)]">Hub Destino:</span>
                <span className="font-semibold text-[var(--vtx-textPrimary)]">{cd.destinationHubWarehouseName}</span>
              </div>
              <div className="flex items-center justify-between">
                <span className="text-[var(--vtx-textMuted)]">Andén Clasificación / Carga:</span>
                <span className="font-mono text-[var(--vtx-textPrimary)]">{cd.sortingDockNumber} / {cd.outboundLoadingDockNumber}</span>
              </div>
              <div className="flex items-center justify-between">
                <span className="text-[var(--vtx-textMuted)]">Bultos Consolidados:</span>
                <span className="font-semibold text-[var(--vtx-textPrimary)]">{cd.totalConsolidatedPackages} bultos</span>
              </div>
              <div className="flex items-center justify-between">
                <span className="text-[var(--vtx-textMuted)]">Peso Total Consolidado:</span>
                <span className="font-bold text-[var(--vtx-textPrimary)]">{Number(cd.totalConsolidatedWeightKg).toLocaleString()} kg</span>
              </div>
              <div className="flex items-center justify-between">
                <span className="text-[var(--vtx-textMuted)]">Supervisor de Patio:</span>
                <span className="text-[var(--vtx-textPrimary)]">{cd.supervisorEmployeeName}</span>
              </div>
            </div>

            <div className="pt-3 border-t border-[var(--vtx-borderDefault)] flex flex-wrap gap-1.5 justify-end">
              {cd.status === 'SortingInProcess' && (
                <VortexButton
                  size="xs"
                  variant="secondary"
                  onClick={() => onUpdateStatus(cd.id, 'Consolidated')}
                >
                  Marcar Consolidado
                </VortexButton>
              )}
              {cd.status === 'Consolidated' && (
                <VortexButton
                  size="xs"
                  variant="secondary"
                  onClick={() => onUpdateStatus(cd.id, 'LoadedOnTrunk')}
                >
                  Cargar en Troncal
                </VortexButton>
              )}
              {cd.status === 'LoadedOnTrunk' && (
                <VortexButton
                  size="xs"
                  variant="secondary"
                  onClick={() => onUpdateStatus(cd.id, 'DispatchedInTransit')}
                >
                  Despachar en Ruta
                </VortexButton>
              )}
              {cd.status === 'DispatchedInTransit' && (
                <VortexButton
                  size="xs"
                  variant="success"
                  onClick={() => onUpdateStatus(cd.id, 'ReceivedAtDestHub')}
                >
                  Recepción en Destino
                </VortexButton>
              )}
            </div>
          </div>
        ))}
        {crossDockManifests.length === 0 && (
          <div className="col-span-3 text-center py-12 text-[var(--vtx-textMuted)]">
            No hay manifiestos de cross-docking registrados.
          </div>
        )}
      </div>
    </div>
  );
};
