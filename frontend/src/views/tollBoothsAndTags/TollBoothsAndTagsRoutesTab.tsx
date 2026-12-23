import React from 'react';
import { Plus, MapPin } from 'lucide-react';
import { VortexButton, VortexStatusBadge } from '../../components/vortex';
import { TollRouteConfigDto } from '../../types/modular-engine';

interface TollBoothsAndTagsRoutesTabProps {
  routes: TollRouteConfigDto[];
  onOpenCreateRouteModal: () => void;
}

export const TollBoothsAndTagsRoutesTab: React.FC<TollBoothsAndTagsRoutesTabProps> = ({
  routes,
  onOpenCreateRouteModal,
}) => {
  return (
    <div className="space-y-4">
      <div className="flex justify-between items-center">
        <h2 className="text-lg font-bold text-[var(--vtx-textPrimary)]">Configuración de Rutas y Matriz de Costos de Peaje</h2>
        <VortexButton
          onClick={onOpenCreateRouteModal}
          variant="primary"
          icon={Plus}
        >
          Nueva Ruta
        </VortexButton>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
        {routes.map((r) => (
          <div key={r.id} className="bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded-xl p-5 shadow-sm space-y-3">
            <div className="flex justify-between items-start">
              <div>
                <span className="font-mono text-xs text-[var(--vtx-semanticCryoText)] font-bold">{r.routeCode}</span>
                <h3 className="font-bold text-base text-[var(--vtx-textPrimary)]">{r.routeName}</h3>
              </div>
              <VortexStatusBadge status={r.status} />
            </div>

            <div className="flex items-center gap-2 text-sm text-[var(--vtx-textSecondary)]">
              <MapPin className="w-4 h-4 text-[var(--vtx-textMuted)]" />
              <span>{r.originCity} &rarr; {r.destinationCity}</span>
              <span className="text-[var(--vtx-textMuted)]">({r.totalDistanceKm} km)</span>
            </div>

            <div className="border-t border-[var(--vtx-borderDefault)] pt-3 grid grid-cols-2 gap-2 text-sm">
              <div className="bg-[var(--vtx-bgElevated)] p-2.5 rounded-lg">
                <div className="text-xs text-[var(--vtx-textMuted)] font-medium">Peaje Esperado C5 (Sencillo)</div>
                <div className="text-base font-bold text-[var(--vtx-semanticCryoText)] mt-0.5">${r.expectedTollCostC5.toFixed(2)}</div>
              </div>
              <div className="bg-[var(--vtx-semanticCryoBg)] p-2.5 rounded-lg">
                <div className="text-xs text-[var(--vtx-semanticCryoText)] font-medium">Peaje Esperado C9 (Full)</div>
                <div className="text-base font-bold text-[var(--vtx-semanticCryoText)] mt-0.5">${r.expectedTollCostC9.toFixed(2)}</div>
              </div>
            </div>
          </div>
        ))}
      </div>
    </div>
  );
};
