import React from 'react';
import { Plus, Search, Radio } from 'lucide-react';
import { VortexButton, VortexInput, VortexSelect, useVortexI18n } from '../../components/vortex';
import { OperationalRouteDto } from '../../types/modular-engine';

export interface RouteOperationsRouteListProps {
  routes: OperationalRouteDto[];
  selectedRoute: OperationalRouteDto | null;
  onSelectRoute: (r: OperationalRouteDto) => void;
  searchTerm: string;
  setSearchTerm: (s: string) => void;
  filterSecurityCorridor: boolean | undefined;
  setFilterSecurityCorridor: (v: boolean | undefined) => void;
  onSearch: () => void;
  loading: boolean;
  onOpenNewRoute: () => void;
  onOpenCompliance: () => void;
}

export const RouteOperationsRouteList: React.FC<RouteOperationsRouteListProps> = ({
  routes,
  selectedRoute,
  onSelectRoute,
  searchTerm,
  setSearchTerm,
  filterSecurityCorridor,
  setFilterSecurityCorridor,
  onSearch,
  loading,
  onOpenNewRoute,
  onOpenCompliance,
}) => {
  const { t } = useVortexI18n();
  const filterOptions = [
    { value: 'all', label: 'Todas las Rutas' },
    { value: 'corridor', label: '🛡️ Solo Corredores Seguros' },
    { value: 'standard', label: '🛣️ Rutas Estándar' },
  ];

  return (
    <div className="space-y-4">
      <div className="flex flex-col sm:flex-row items-stretch sm:items-center justify-between gap-3">
        <div className="flex items-center gap-2 flex-1">
          <div className="flex-1">
            <VortexInput
              placeholder={t('Buscar por código, nombre, origen o destino...')}
              value={searchTerm}
              onChange={(val) => setSearchTerm(val)}
              onKeyDown={(e) => e.key === 'Enter' && onSearch()}
            />
          </div>
          <VortexButton size="sm" variant="secondary" onClick={onSearch}>
            <Search className="w-4 h-4" />
          </VortexButton>
          <div className="w-48">
            <VortexSelect
              value={filterSecurityCorridor === undefined ? 'all' : filterSecurityCorridor ? 'corridor' : 'standard'}
              onChange={(val) => {
                setFilterSecurityCorridor(val === 'all' ? undefined : val === 'corridor');
              }}
              options={filterOptions}
            />
          </div>
        </div>

        <div className="flex items-center gap-2">
          <VortexButton
            variant="secondary"
            size="sm"
            onClick={onOpenCompliance}
            disabled={!selectedRoute}
          >
            <Radio className="w-4 h-4 mr-1.5 text-[var(--vtx-semanticCryoText)]" />
            Simular Telemetría
          </VortexButton>
          <VortexButton size="sm" variant="primary" onClick={onOpenNewRoute}>
            <Plus className="w-4 h-4 mr-1.5" />
            Nueva Ruta
          </VortexButton>
        </div>
      </div>

      <div className="bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderDefault)] rounded-xl p-3">
        <h2 className="text-xs font-bold uppercase tracking-wider text-[var(--vtx-textMuted)] mb-2 px-1">
          Rutas en Operación ({routes.length})
        </h2>
        <div className="space-y-2 max-h-[600px] overflow-y-auto pr-1">
          {routes.map((r) => {
            const isSelected = selectedRoute?.id === r.id;
            return (
              <div
                key={r.id}
                onClick={() => onSelectRoute(r)}
                className={`p-3 rounded-lg border transition cursor-pointer ${
                  isSelected
                    ? 'bg-[var(--vtx-semanticCryoBg)] border-[var(--vtx-semanticCryoBorder)] text-[var(--vtx-textPrimary)] shadow-sm'
                    : 'bg-[var(--vtx-bgSurface)] border-[var(--vtx-borderDefault)] text-[var(--vtx-textSecondary)] hover:bg-[var(--vtx-bgElevated)] hover:border-[var(--vtx-borderDefault)]'
                }`}
              >
                <div className="flex items-center justify-between">
                  <span className="font-mono text-xs font-bold px-2 py-0.5 rounded bg-[var(--vtx-bgElevated)] text-[var(--vtx-textPrimary)] border border-[var(--vtx-borderDefault)]">
                    {r.routeCode}
                  </span>
                  {r.isSecurityCorridor && (
                    <span className="text-[10px] bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)] border border-[var(--vtx-semanticWarnBorder)] px-1.5 py-0.5 rounded font-semibold">
                      🛡️ Corredor Seguro
                    </span>
                  )}
                </div>
                <div className="font-semibold text-sm mt-1.5 text-[var(--vtx-textPrimary)]">{r.name}</div>
                <div className="text-xs text-[var(--vtx-textMuted)] mt-1 flex items-center justify-between">
                  <span>📍 {r.originLocationName} → {r.destinationLocationName}</span>
                  <span className="font-mono font-medium text-[var(--vtx-textSecondary)]">{r.distanceKm} km</span>
                </div>
                <div className="text-[11px] text-[var(--vtx-textMuted)] mt-1 flex items-center justify-between">
                  <span>⏱️ ~{r.estimatedTransitHours} hrs</span>
                  <span>Peaje: ${(r.standardTollCost || 0).toLocaleString()} MXN</span>
                </div>
              </div>
            );
          })}
          {routes.length === 0 && !loading && (
            <div className="text-center py-8 text-[var(--vtx-textMuted)] text-sm">
              No hay rutas registradas con los filtros actuales.
            </div>
          )}
        </div>
      </div>
    </div>
  );
};
