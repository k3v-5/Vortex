import React from 'react';
import { Plus } from 'lucide-react';
import {
  VortexBlockShell,
  VortexButton,
  VortexSpinner,
  VortexEmptyState,
  VortexEnterpriseDataGrid,
 useVortexI18n, } from '../../components/vortex';
import type { VortexGridColumnConfig } from '../../components/vortex/VortexEnterpriseDataGrid';
import type { OrderPickupStopData } from '../../types/modular-engine';

export interface ShippingOrderSpecializedStopsTabProps {
  loading: boolean;
  pickupStops: OrderPickupStopData[];
  columns: VortexGridColumnConfig<OrderPickupStopData>[];
  onOpenAddStop: () => void;
}

export const ShippingOrderSpecializedStopsTab: React.FC<ShippingOrderSpecializedStopsTabProps> = ({
  loading,
  pickupStops,
  columns,
  onOpenAddStop,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexBlockShell
      title={t('Control de Paradas de Recolección Intermedia (Pickups)')}
      subtitle={t('Gestión de recolecciones multiruta, registro de bultos cargados, evidencias de recepción y sellos de seguridad')}
      headerExtra={
        <VortexButton
          variant="primary"
          size="sm"
          icon={Plus}
          onClick={onOpenAddStop}
        >
          Nueva Parada
        </VortexButton>
      }
    >
      {loading ? (
        <div style={{ padding: 48, display: 'flex', justifyContent: 'center' }}>
          <VortexSpinner />
        </div>
      ) : pickupStops.length === 0 ? (
        <VortexEmptyState
          title="Sin paradas de recolección registradas"
          description="Agregue paradas intermedias para pedidos consolidados o rutas multiruta."
        />
      ) : (
        <VortexEnterpriseDataGrid
          data={pickupStops}
          columns={columns}
          rowKey="id"
        />
      )}
    </VortexBlockShell>
  );
};
