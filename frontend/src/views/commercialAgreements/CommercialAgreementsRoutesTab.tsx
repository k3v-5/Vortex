import React from 'react';
import { PlusCircle } from 'lucide-react';
import {
  VortexDataTable,
  VortexButton,
  VortexDataTableColumn,
} from '../../components/vortex';
import { VortexThemeTokens } from '../../components/vortex/vortex-tokens';
import { RouteRateItemDto } from '../../types/modular-engine';

interface CommercialAgreementsRoutesTabProps {
  tokens: VortexThemeTokens;
  routes: RouteRateItemDto[];
  columns: VortexDataTableColumn<RouteRateItemDto>[];
  onOpenNewRouteModal: () => void;
}

export const CommercialAgreementsRoutesTab: React.FC<CommercialAgreementsRoutesTabProps> = ({
  tokens,
  routes,
  columns,
  onOpenNewRouteModal,
}) => {
  return (
    <div
      className="p-4 rounded-2xl space-y-4"
      style={{
        background: tokens.bgElevated,
        border: `1px solid ${tokens.borderDefault}`,
      }}
    >
      <div className="flex justify-between items-center">
        <div>
          <h2 className="text-base font-bold" style={{ color: tokens.textPrimary }}>
            Tarifario Comercial por Ruta Punto a Punto
          </h2>
          <p className="text-xs" style={{ color: tokens.textMuted }}>
            Costos estimados, márgenes proyectados y peajes calculados.
          </p>
        </div>
        <VortexButton
          variant="primary"
          size="sm"
          onClick={onOpenNewRouteModal}
        >
          <PlusCircle className="w-3.5 h-3.5 mr-1" />
          Nueva Tarifa de Ruta
        </VortexButton>
      </div>

      <VortexDataTable
        columns={columns}
        data={routes}
        emptyMessage="No hay rutas comercializadas registradas."
      />
    </div>
  );
};
