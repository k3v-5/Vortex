import React from 'react';
import {
  VortexBlockShell,
  VortexSpinner,
  VortexEmptyState,
  VortexEnterpriseDataGrid,
  VortexDataTable,
  type VortexDataTableColumn,
 useVortexI18n, } from '../../components/vortex';
import type { VortexGridColumnConfig } from '../../components/vortex/VortexEnterpriseDataGrid';
import type {
  ShippingOrderPricingItemData,
  ShippingOrderPricingHistoryData,
} from '../../types/modular-engine';

export interface ShippingOrderSpecializedPricingTabProps {
  loading: boolean;
  pricingItems: ShippingOrderPricingItemData[];
  pricingHistory: ShippingOrderPricingHistoryData[];
  pricingItemsColumns: VortexGridColumnConfig<ShippingOrderPricingItemData>[];
  pricingHistoryColumns: VortexDataTableColumn<ShippingOrderPricingHistoryData>[];
}

export const ShippingOrderSpecializedPricingTab: React.FC<ShippingOrderSpecializedPricingTabProps> = ({
  loading,
  pricingItems,
  pricingHistory,
  pricingItemsColumns,
  pricingHistoryColumns,
}) => {
  const { t } = useVortexI18n();
  return (
    <div style={{ display: 'flex', flexDirection: 'column', gap: 20 }}>
      <VortexBlockShell
        title={t('Desglose de Tarifas e Importes por Pedido')}
        subtitle={t('Conceptos de flete, maniobras, cruces internacionales, sobrepeso, custodias y tarifas especiales B1')}
      >
        {loading ? (
          <div style={{ padding: 48, display: 'flex', justifyContent: 'center' }}>
            <VortexSpinner />
          </div>
        ) : pricingItems.length === 0 ? (
          <VortexEmptyState
            title="Sin conceptos tarifarios"
            description="Seleccione un pedido para ver y ajustar su desglose de importes."
          />
        ) : (
          <VortexEnterpriseDataGrid
            data={pricingItems}
            columns={pricingItemsColumns}
            rowKey="id"
          />
        )}
      </VortexBlockShell>

      <VortexBlockShell
        title={t('Bitácora de Ajustes y Modificaciones Tarifarias')}
        subtitle="Trazabilidad estricta de cambios a importes de pedidos con usuario autorizador y justificación de negocio"
      >
        <VortexDataTable
          columns={pricingHistoryColumns}
          data={pricingHistory}
          emptyMessage="No se han registrado modificaciones a las tarifas de los pedidos seleccionados."
        />
      </VortexBlockShell>
    </div>
  );
};
