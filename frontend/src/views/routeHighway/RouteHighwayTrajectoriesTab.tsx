import React, { useMemo } from 'react';
import { Plus, Navigation } from 'lucide-react';
import { VortexButton, VortexDataTable } from '../../components/vortex';
import {
  RouteTrajectoryGeometryDto,
  RouteMapCheckpointDto,
} from '../../types/modular-engine';
import {
  getTrajectoryColumns,
  getCheckpointColumns,
} from './routeHighwayColumns';

export interface RouteHighwayTrajectoriesTabProps {
  trajectories: RouteTrajectoryGeometryDto[];
  checkpoints: RouteMapCheckpointDto[];
  onNewTrajectory: () => void;
  onNewCheckpoint: () => void;
}

export const RouteHighwayTrajectoriesTab: React.FC<RouteHighwayTrajectoriesTabProps> = ({
  trajectories,
  checkpoints,
  onNewTrajectory,
  onNewCheckpoint,
}) => {
  const trajectoryColumns = useMemo(() => getTrajectoryColumns(), []);
  const checkpointColumns = useMemo(() => getCheckpointColumns(), []);

  return (
    <div className="space-y-6">
      <div className="flex flex-col sm:flex-row items-stretch sm:items-center justify-between gap-4">
        <div>
          <h3 className="text-base font-semibold text-[var(--vtx-textPrimary)]">
            Cartografía Satelital y Puntos de Control (Checkpoints)
          </h3>
          <p className="text-xs text-[var(--vtx-textMuted)]">
            Monitoreo en tiempo real de paradas seguras, geocercas de desvío y trayectorias viales de despacho
          </p>
        </div>
        <div className="flex items-center gap-2">
          <VortexButton variant="secondary" onClick={onNewTrajectory}>
            <Navigation className="w-4 h-4 mr-2" />
            Registrar Trayectoria
          </VortexButton>
          <VortexButton variant="primary" onClick={onNewCheckpoint}>
            <Plus className="w-4 h-4 mr-2" />
            Nuevo Checkpoint
          </VortexButton>
        </div>
      </div>

      <div className="border border-[var(--vtx-borderDefault)] rounded-lg bg-[var(--vtx-bgSurface)] overflow-hidden shadow-sm">
        <div className="p-3 bg-[var(--vtx-bgElevated)] border-b border-[var(--vtx-borderDefault)] flex items-center justify-between">
          <span className="font-semibold text-sm text-[var(--vtx-textSecondary)]">Trayectorias Satelitales Registradas</span>
          <span className="text-xs text-[var(--vtx-textMuted)]">{trajectories.length} geometrías</span>
        </div>
        <VortexDataTable
          columns={trajectoryColumns}
          data={trajectories}
          emptyText="No se han trazado geometrías satelitales adicionales para estos tramos."
          rowKey="id"
        />
      </div>

      <div className="border border-[var(--vtx-borderDefault)] rounded-lg bg-[var(--vtx-bgSurface)] overflow-hidden shadow-sm">
        <div className="p-3 bg-[var(--vtx-bgElevated)] border-b border-[var(--vtx-borderDefault)] flex items-center justify-between">
          <span className="font-semibold text-sm text-[var(--vtx-textSecondary)]">Puntos de Control Georreferenciados en Ruta</span>
          <span className="text-xs text-[var(--vtx-textMuted)]">{checkpoints.length} puntos activos</span>
        </div>
        <VortexDataTable
          columns={checkpointColumns}
          data={checkpoints}
          emptyText="No hay checkpoints registrados"
          rowKey="id"
        />
      </div>
    </div>
  );
};
