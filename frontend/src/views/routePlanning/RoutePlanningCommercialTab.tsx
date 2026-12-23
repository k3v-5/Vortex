import React from 'react';
import {
  VortexButton,
  VortexDataTable,
  VortexDataTableColumn
} from '../../components/vortex';
import { ClientCommercialRouteDto } from '../../types/modular-engine';

interface RoutePlanningCommercialTabProps {
  commercialRoutes: ClientCommercialRouteDto[];
  columns: VortexDataTableColumn<ClientCommercialRouteDto>[];
  onNewCommercial: () => void;
}

export const RoutePlanningCommercialTab: React.FC<RoutePlanningCommercialTabProps> = ({
  commercialRoutes,
  columns,
  onNewCommercial,
}) => {
  return (
    <div className="mt-6 bg-[var(--vtx-bgSurface)] rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm overflow-hidden">
      <div className="p-4 border-b border-[var(--vtx-borderDefault)] flex justify-between items-center bg-[var(--vtx-bgElevated)]">
        <div>
          <h2 className="font-semibold text-[var(--vtx-textPrimary)]">Convenios Comerciales y Esquemas Tarifarios</h2>
          <p className="text-xs text-[var(--vtx-textMuted)]">
            Acuerdos de Shuttles Industriales y Transporte de Personal por Cliente / Planta
          </p>
        </div>
        <VortexButton onClick={onNewCommercial}>
          + Nuevo Convenio Comercial
        </VortexButton>
      </div>

      <VortexDataTable
        data={commercialRoutes}
        columns={columns}
        emptyMessage="No hay convenios comerciales activos registrados."
      />
    </div>
  );
};
