import React, { useMemo } from 'react';
import { Plus } from 'lucide-react';
import { VortexButton, VortexDataTable } from '../../components/vortex';
import {
  RouteSubSegmentDto,
  RouteCheckpointDto,
  RouteGeofenceDto,
  RouteTransitTimeMatrixDto,
  RouteSafetyRestrictionDto,
} from '../../types/modular-engine';
import { RouteOperationsTab } from './useRouteOperationsState';
import { getSubsegmentColumns, getTransitTimeColumns } from './routeOperationsColumns';

export interface RouteOperationsTabsProps {
  activeTab: RouteOperationsTab;
  subsegments: RouteSubSegmentDto[];
  checkpoints: RouteCheckpointDto[];
  geofences: RouteGeofenceDto[];
  transitTimes: RouteTransitTimeMatrixDto[];
  restrictions: RouteSafetyRestrictionDto[];
  onOpenSubsegmentModal: () => void;
  onOpenCheckpointModal: () => void;
  onOpenGeofenceModal: () => void;
  onOpenTransitModal: () => void;
  onOpenRestrictionModal: () => void;
}

export const RouteOperationsTabs: React.FC<RouteOperationsTabsProps> = ({
  activeTab,
  subsegments,
  checkpoints,
  geofences,
  transitTimes,
  restrictions,
  onOpenSubsegmentModal,
  onOpenCheckpointModal,
  onOpenGeofenceModal,
  onOpenTransitModal,
  onOpenRestrictionModal,
}) => {
  const subsegmentColumns = useMemo(() => getSubsegmentColumns(), []);
  const transitTimeColumns = useMemo(() => getTransitTimeColumns(), []);

  return (
    <div className="space-y-6">
      {activeTab === 'subsegments' && (
        <div className="bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded-xl p-5 shadow-sm">
          <div className="flex justify-between items-center mb-4">
            <h3 className="text-sm font-bold uppercase tracking-wider text-[var(--vtx-textSecondary)]">
              Sub-Tramos Carreteros y Trayectorias
            </h3>
            <VortexButton size="sm" onClick={onOpenSubsegmentModal}>
              <Plus className="w-4 h-4 mr-1.5" />
              Agregar Sub-Tramo
            </VortexButton>
          </div>

          <VortexDataTable
            data={subsegments}
            columns={subsegmentColumns}
            emptyMessage="No hay sub-tramos registrados para esta ruta."
          />
        </div>
      )}

      {activeTab === 'checkpoints' && (
        <div className="bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded-xl p-5 shadow-sm">
          <div className="flex justify-between items-center mb-4">
            <h3 className="text-sm font-bold uppercase tracking-wider text-[var(--vtx-textSecondary)]">
              Puntos de Control, Casetas de Cobro y Paraderos Seguros
            </h3>
            <VortexButton size="sm" onClick={onOpenCheckpointModal}>
              <Plus className="w-4 h-4 mr-1.5" />
              Agregar Checkpoint
            </VortexButton>
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            {checkpoints.map((c) => (
              <div key={c.id} className="bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderDefault)] p-3.5 rounded-lg text-xs">
                <div className="flex justify-between items-start">
                  <div>
                    <span className="font-mono text-[var(--vtx-semanticCryoText)] font-bold">{c.checkpointCode}</span>
                    <h4 className="font-semibold text-[var(--vtx-textPrimary)] mt-1 text-sm">{c.name}</h4>
                  </div>
                  <span
                    className={`px-2 py-0.5 rounded text-[10px] font-semibold ${
                      c.checkpointType === 'TollPlaza'
                        ? 'bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] border border-[var(--vtx-semanticCryoBorder)]'
                        : 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)]'
                    }`}
                  >
                    {c.checkpointType}
                  </span>
                </div>

                <div className="mt-2 text-[var(--vtx-textSecondary)] space-y-1">
                  <div>📍 Coordenadas: {c.latitude.toFixed(4)}, {c.longitude.toFixed(4)}</div>
                  <div>⏱️ Estancia Máxima: {c.maxAllowedStayMinutes} min {c.isMandatoryStop ? '(Parada Obligatoria)' : ''}</div>
                  {c.tagIaveIdentifier && (
                    <div>🏷️ TAG IAVE: <span className="font-mono text-[var(--vtx-textPrimary)] font-medium">{c.tagIaveIdentifier}</span></div>
                  )}
                </div>

                <div className="flex flex-wrap gap-1.5 mt-3 pt-2 border-t border-[var(--vtx-borderDefault)]">
                  {c.hasArmedSecurityGuard && (
                    <span className="bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)] border border-[var(--vtx-semanticWarnBorder)] px-1.5 py-0.5 rounded text-[10px]">
                      🛡️ Guardia Armada
                    </span>
                  )}
                  {c.hasCctvSurveillance && (
                    <span className="bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border border-[var(--vtx-semanticCritBorder)] px-1.5 py-0.5 rounded text-[10px]">
                      📹 CCTV 24/7
                    </span>
                  )}
                  {c.hasSafeParking && (
                    <span className="bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)] px-1.5 py-0.5 rounded text-[10px]">
                      🅿️ Estacionamiento Seguro
                    </span>
                  )}
                  {c.hasFuelStation && (
                    <span className="bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] border border-[var(--vtx-semanticCryoBorder)] px-1.5 py-0.5 rounded text-[10px]">
                      ⛽ Diésel Disponible
                    </span>
                  )}
                </div>
              </div>
            ))}
            {checkpoints.length === 0 && (
              <div className="col-span-2 text-center py-8 text-[var(--vtx-textMuted)] text-sm">
                No hay puntos de control ni casetas registradas para esta ruta.
              </div>
            )}
          </div>
        </div>
      )}

      {activeTab === 'geofences' && (
        <div className="bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded-xl p-5 shadow-sm">
          <div className="flex justify-between items-center mb-4">
            <h3 className="text-sm font-bold uppercase tracking-wider text-[var(--vtx-textSecondary)]">
              Geocercas Satelitales GPS y Tolerancias de Desviación
            </h3>
            <VortexButton size="sm" onClick={onOpenGeofenceModal}>
              <Plus className="w-4 h-4 mr-1.5" />
              Configurar Geocerca
            </VortexButton>
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            {geofences.map((g) => (
              <div key={g.id} className="bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderDefault)] p-3.5 rounded-lg text-xs">
                <div className="flex justify-between items-start">
                  <div>
                    <span className="font-mono text-[var(--vtx-semanticCritText)] font-bold">{g.geofenceCode}</span>
                    <h4 className="font-semibold text-[var(--vtx-textPrimary)] mt-1 text-sm">{g.name}</h4>
                  </div>
                  <span className="px-2 py-0.5 rounded text-[10px] font-semibold bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border border-[var(--vtx-semanticCritBorder)]">
                    {g.geofenceType}
                  </span>
                </div>

                <div className="mt-2 text-[var(--vtx-textSecondary)] space-y-1">
                  <div>⭕ Radio: {g.radiusMeters} metros</div>
                  <div>⚠️ Tolerancia Desviación: {g.maxAllowedDeviationMeters} metros</div>
                  <div>🚨 Acción ante Violación: <span className="font-bold text-[var(--vtx-semanticWarnText)]">{g.actionOnDeviation}</span></div>
                </div>

                <div className="mt-2 text-[10px] font-mono text-[var(--vtx-textMuted)] truncate" title={g.polygonCoordinatesGeoJson}>
                  GeoJSON: {g.polygonCoordinatesGeoJson || 'Centro y radio esférico'}
                </div>
              </div>
            ))}
            {geofences.length === 0 && (
              <div className="col-span-2 text-center py-8 text-[var(--vtx-textMuted)] text-sm">
                No hay geocercas satelitales configuradas para esta ruta.
              </div>
            )}
          </div>
        </div>
      )}

      {activeTab === 'transittimes' && (
        <div className="space-y-6">
          <div className="bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded-xl p-5 shadow-sm">
            <div className="flex justify-between items-center mb-4">
              <h3 className="text-sm font-bold uppercase tracking-wider text-[var(--vtx-textSecondary)]">
                Matriz de Tiempos de Tránsito Estándar Horas de Servicio-SCT
              </h3>
              <VortexButton size="sm" onClick={onOpenTransitModal}>
                <Plus className="w-4 h-4 mr-1.5" />
                Agregar Matriz de Tiempos
              </VortexButton>
            </div>

            <VortexDataTable
              data={transitTimes}
              columns={transitTimeColumns}
              emptyMessage="No hay matrices de tiempo configuradas."
            />
          </div>

          <div className="bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded-xl p-5 shadow-sm">
            <div className="flex justify-between items-center mb-4">
              <h3 className="text-sm font-bold uppercase tracking-wider text-[var(--vtx-textSecondary)]">
                Restricciones de Seguridad Vial y Prevención de Riesgos
              </h3>
              <VortexButton size="sm" onClick={onOpenRestrictionModal}>
                <Plus className="w-4 h-4 mr-1.5" />
                Agregar Restricción
              </VortexButton>
            </div>

            <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
              {restrictions.map((r) => (
                <div key={r.id} className="bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderDefault)] p-3.5 rounded-lg text-xs">
                  <div className="flex justify-between items-start">
                    <div>
                      <span className="font-mono text-[var(--vtx-semanticCritText)] font-bold">{r.restrictionCode}</span>
                      <div className="font-semibold text-[var(--vtx-textPrimary)] mt-1">{r.restrictionType}</div>
                    </div>
                    <span className="px-2 py-0.5 rounded text-[10px] font-semibold bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border border-[var(--vtx-semanticCritBorder)]">
                      {r.severityLevel}
                    </span>
                  </div>
                  <p className="mt-2 text-[var(--vtx-textSecondary)] text-xs">{r.description}</p>
                  <div className="flex gap-2 mt-3 pt-2 border-t border-[var(--vtx-borderDefault)]">
                    {r.requiresSecurityEscort && (
                      <span className="bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)] border border-[var(--vtx-semanticWarnBorder)] px-1.5 py-0.5 rounded text-[10px]">
                        🚔 Requiere Escolta
                      </span>
                    )}
                    {r.requiresArmedConvoy && (
                      <span className="bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border border-[var(--vtx-semanticCritBorder)] px-1.5 py-0.5 rounded text-[10px]">
                        🛡️ Custodia Armada
                      </span>
                    )}
                  </div>
                </div>
              ))}
              {restrictions.length === 0 && (
                <div className="col-span-2 text-center py-6 text-[var(--vtx-textMuted)] text-sm">
                  No hay restricciones de seguridad activas en esta ruta.
                </div>
              )}
            </div>
          </div>
        </div>
      )}
    </div>
  );
};
