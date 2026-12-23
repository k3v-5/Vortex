import React from 'react';
import { ShieldCheck } from 'lucide-react';
import { VortexButton, useVortexI18n } from '../../components/vortex';
import { OperationalRouteDto } from '../../types/modular-engine';

export interface RouteOperationsSelectedRouteHeaderProps {
  selectedRoute: OperationalRouteDto;
  onCertify: () => void;
}

export const RouteOperationsSelectedRouteHeader: React.FC<RouteOperationsSelectedRouteHeaderProps> = ({
  selectedRoute,
  onCertify,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded-xl p-5 shadow-sm">
      <div className="flex flex-col md:flex-row justify-between items-start md:items-center gap-3 border-b border-[var(--vtx-borderDefault)] pb-4">
        <div>
          <div className="flex items-center gap-2">
            <span className="text-lg font-bold text-[var(--vtx-textPrimary)]">{selectedRoute.name}</span>
            <span className="text-xs font-mono bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] px-2 py-0.5 rounded border border-[var(--vtx-semanticCryoBorder)] font-bold">
              {selectedRoute.routeCode}
            </span>
            {selectedRoute.sctAuthorizedRouteCode && (
              <span className="text-xs font-mono bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] px-2 py-0.5 rounded border border-[var(--vtx-semanticOkBorder)] font-semibold">
                SCT: {selectedRoute.sctAuthorizedRouteCode}
              </span>
            )}
          </div>
          <div className="text-xs text-[var(--vtx-textMuted)] mt-1">
            {selectedRoute.description || 'Sin descripción detallada.'}
          </div>
        </div>

        <div className="flex items-center gap-2">
          <VortexButton
            variant="success"
            size="sm"
            onClick={onCertify}
          >
            <ShieldCheck className="w-4 h-4 mr-1.5" />
            Certificar Sello Criptográfico
          </VortexButton>
        </div>
      </div>

      <div className="grid grid-cols-2 md:grid-cols-4 gap-4 mt-4 text-xs">
        <div>
          <span className="text-[var(--vtx-textMuted)]">{t('Origen:')}</span>
          <div className="font-semibold text-[var(--vtx-textPrimary)] mt-0.5">{selectedRoute.originLocationName}</div>
        </div>
        <div>
          <span className="text-[var(--vtx-textMuted)]">{t('Destino:')}</span>
          <div className="font-semibold text-[var(--vtx-textPrimary)] mt-0.5">{selectedRoute.destinationLocationName}</div>
        </div>
        <div>
          <span className="text-[var(--vtx-textMuted)]">Distancia Oficial:</span>
          <div className="font-semibold text-[var(--vtx-textPrimary)] mt-0.5">{selectedRoute.distanceKm} km</div>
        </div>
        <div>
          <span className="text-[var(--vtx-textMuted)]">Tiempo Estimado:</span>
          <div className="font-semibold text-[var(--vtx-textPrimary)] mt-0.5">{selectedRoute.estimatedTransitHours} horas</div>
        </div>
        <div>
          <span className="text-[var(--vtx-textMuted)]">Peaje Estándar:</span>
          <div className="font-semibold text-[var(--vtx-textPrimary)] mt-0.5">${selectedRoute.standardTollCost.toLocaleString()} MXN</div>
        </div>
        <div>
          <span className="text-[var(--vtx-textMuted)]">Peaje Full:</span>
          <div className="font-semibold text-[var(--vtx-textPrimary)] mt-0.5">${selectedRoute.fullTollCost.toLocaleString()} MXN</div>
        </div>
        <div>
          <span className="text-[var(--vtx-textMuted)]">Tipo de Ruta:</span>
          <div className="font-semibold text-[var(--vtx-textPrimary)] mt-0.5">{selectedRoute.routeType}</div>
        </div>
        <div>
          <span className="text-[var(--vtx-textMuted)]">Certificación / Sello:</span>
          <div
            className="font-mono text-[10px] text-[var(--vtx-semanticWarnText)] truncate mt-0.5 bg-[var(--vtx-semanticWarnBg)] px-1 py-0.5 rounded border border-[var(--vtx-semanticWarnBorder)]"
            title={selectedRoute.digitalSealSha256 ?? 'Sin Sello'}
          >
            {selectedRoute.digitalSealSha256 ? `${selectedRoute.digitalSealSha256.slice(0, 18)}...` : 'Pendiente'}
          </div>
        </div>
      </div>
    </div>
  );
};
