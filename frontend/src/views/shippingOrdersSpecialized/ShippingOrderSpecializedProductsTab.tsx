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
import type { ShippingOrderSpecializedProductData } from '../../types/modular-engine';

export interface ShippingOrderSpecializedProductsTabProps {
  loading: boolean;
  products: ShippingOrderSpecializedProductData[];
  columns: VortexGridColumnConfig<ShippingOrderSpecializedProductData>[];
  onOpenAddProduct: () => void;
}

export const ShippingOrderSpecializedProductsTab: React.FC<ShippingOrderSpecializedProductsTabProps> = ({
  loading,
  products,
  columns,
  onOpenAddProduct,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexBlockShell
      title={t('Mercancías Especializadas y Especificaciones Regulatorias')}
      subtitle={t('Control de productos transportados con cumplimiento SAT, COFEPRIS, tránsitos internacionales IMMEX y cisternas químicas')}
      headerExtra={
        <VortexButton
          variant="primary"
          size="sm"
          icon={Plus}
          onClick={onOpenAddProduct}
        >
          Nuevo Producto
        </VortexButton>
      }
    >
      {loading ? (
        <div style={{ padding: 48, display: 'flex', justifyContent: 'center' }}>
          <VortexSpinner />
        </div>
      ) : products.length === 0 ? (
        <VortexEmptyState
          title="Sin productos especializados"
          description="No hay mercancías cargadas en los pedidos actuales."
        />
      ) : (
        <VortexEnterpriseDataGrid
          data={products}
          columns={columns}
          rowKey="id"
        />
      )}
    </VortexBlockShell>
  );
};
