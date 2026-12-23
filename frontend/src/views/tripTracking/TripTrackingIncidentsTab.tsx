import React from 'react';
import { AlertTriangle } from 'lucide-react';
import { VortexButton, VortexEmptyState, useVortexI18n } from '../../components/vortex';
import {
  TripTrackingControlMasterDto,
  TripTrackingIncidentLogDto,
} from '../../types/modular-engine';

export interface TripTrackingIncidentsTabProps {
  trips: TripTrackingControlMasterDto[];
  onOpenResolve: (trip: TripTrackingControlMasterDto, inc: TripTrackingIncidentLogDto) => void;
}

export const TripTrackingIncidentsTab: React.FC<TripTrackingIncidentsTabProps> = ({
  trips,
  onOpenResolve,
}) => {
  const { t: vt } = useVortexI18n();
  const incidents = trips.flatMap((t) =>
    t.incidents.map((i) => ({
      ...i,
      tripFolio: t.folio,
      tractor: t.vehicleEconomicNumber,
      driver: t.employeeFullName,
      parentTrip: t,
    }))
  );

  return (
    <div className="mt-6 bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderStrong)] rounded-xl overflow-hidden">
      <div className="p-4 bg-[var(--vtx-bgSurface)] border-b border-[var(--vtx-borderStrong)] flex items-center justify-between">
        <h3 className="text-sm font-bold text-[var(--vtx-textPrimary)] flex items-center gap-2">
          <AlertTriangle className="w-4 h-4 text-[var(--vtx-semanticCritText)]" />
          Historial de Incidentes, Retenes y Botón de Pánico
        </h3>
      </div>
      <div className="divide-y divide-[var(--vtx-borderDefault)]">
        {incidents.length === 0 ? (
          <div className="p-8">
            <VortexEmptyState
              title={vt('No hay incidentes reportados')}
              description="Actualmente no existen incidentes activos en las bitácoras consultadas."
            />
          </div>
        ) : (
          incidents.map((inc) => (
            <div
              key={inc.id}
              className="p-4 flex flex-col md:flex-row items-start md:items-center justify-between gap-4 hover:bg-[var(--vtx-bgSubtle)]"
            >
              <div>
                <div className="flex items-center gap-2">
                  <span
                    className={`text-[10px] font-bold px-2 py-0.5 rounded ${
                      inc.severity === 'Critica'
                        ? 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]'
                        : inc.severity === 'Alta'
                        ? 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]'
                        : 'bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]'
                    }`}
                  >
                    {inc.severity}
                  </span>
                  <span className="font-mono text-xs font-bold text-[var(--vtx-semanticCryoText)]">{inc.tripFolio}</span>
                  <span className="text-xs text-[var(--vtx-textSecondary)] font-medium">
                    ({inc.driver} - {inc.tractor})
                  </span>
                  <span className="text-xs text-[var(--vtx-textMuted)] font-bold">{inc.incidentType}</span>
                </div>
                <p className="text-xs text-[var(--vtx-textPrimary)] mt-1 font-medium">{inc.description}</p>
                <p className="text-[11px] text-[var(--vtx-textMuted)] mt-0.5">
                  
                  {vt('Ubicación:')} <span className="text-[var(--vtx-textSecondary)]">{inc.locationName || 'En carretera'}</span> |
                  Reportó: <span className="text-[var(--vtx-textSecondary)]">{inc.reportedByUsername}</span> |{' '}
                  {new Date(inc.reportedAtUtc).toLocaleString()}
                </p>
                {inc.isResolved && (
                  <p className="text-[11px] text-[var(--vtx-semanticOkText)] mt-1">
                    ✓ Resuelto por: {inc.resolvedByUsername} ({inc.resolutionNotes})
                  </p>
                )}
              </div>

              {!inc.isResolved && (
                <VortexButton
                  size="xs"
                  variant="success"
                  onClick={() => onOpenResolve(inc.parentTrip, inc)}
                >
                  Resolver Incidente
                </VortexButton>
              )}
            </div>
          ))
        )}
      </div>
    </div>
  );
};
