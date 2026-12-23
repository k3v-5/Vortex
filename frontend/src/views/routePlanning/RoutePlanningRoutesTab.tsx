import React from 'react';
import {
  VortexButton,
  VortexDataTable,
  VortexDataTableColumn
} from '../../components/vortex';
import { MasterRouteDto } from '../../types/modular-engine';

interface RoutePlanningRoutesTabProps {
  routes: MasterRouteDto[];
  columns: VortexDataTableColumn<MasterRouteDto>[];
  onNewRoute: () => void;
}

export const RoutePlanningRoutesTab: React.FC<RoutePlanningRoutesTabProps> = ({
  routes,
  columns,
  onNewRoute,
}) => {
  return (
    <div className="mt-6 bg-[var(--vtx-bgSurface)] rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm overflow-hidden">
      <div className="p-4 border-b border-[var(--vtx-borderDefault)] flex justify-between items-center bg-[var(--vtx-bgElevated)]">
        <div>
          <h2 className="font-semibold text-[var(--vtx-textPrimary)]">Catálogo de Rutas Maestras</h2>
          <p className="text-xs text-[var(--vtx-textMuted)]">
            Definición de origen, destino, kilometraje oficial, casetas y sellado criptográfico
          </p>
        </div>
        <VortexButton onClick={onNewRoute}>
          + Nueva Ruta Maestra
        </VortexButton>
      </div>

      <VortexDataTable
        data={routes}
        columns={columns}
        emptyMessage="No hay rutas maestras registradas. Cree la primera para comenzar."
      />
    </div>
  );
};
