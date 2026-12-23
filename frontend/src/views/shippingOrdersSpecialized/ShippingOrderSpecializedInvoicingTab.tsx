import React from 'react';
import { Search } from 'lucide-react';
import {
  VortexBlockShell,
  VortexButton,
  VortexInput,
  VortexSpinner,
  VortexEmptyState,
  VortexEnterpriseDataGrid,
 useVortexI18n, } from '../../components/vortex';
import type { VortexGridColumnConfig } from '../../components/vortex/VortexEnterpriseDataGrid';
import type { PendingInvoicingOrderSummaryData } from '../../types/modular-engine';

export interface ShippingOrderSpecializedInvoicingTabProps {
  loading: boolean;
  searchTerm: string;
  onSearchChange: (value: string) => void;
  onSearchSubmit: () => void;
  pendingOrders: PendingInvoicingOrderSummaryData[];
  columns: VortexGridColumnConfig<PendingInvoicingOrderSummaryData>[];
}

export const ShippingOrderSpecializedInvoicingTab: React.FC<ShippingOrderSpecializedInvoicingTabProps> = ({
  loading,
  searchTerm,
  onSearchChange,
  onSearchSubmit,
  pendingOrders,
  columns,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexBlockShell
      title={t('Conciliación de Pedidos Pendientes de Facturar')}
      subtitle="Resumen de despachos concluidos con importes activos listos para timbrado o generación de factura comercial"
      headerExtra={
        <div style={{ display: 'flex', gap: 8, alignItems: 'center' }}>
          <div style={{ width: 260 }}>
            <VortexInput
              placeholder={t('Buscar por folio, cliente o RFC...')}
              value={searchTerm}
              onChange={onSearchChange}
              onKeyDown={(e) => e.key === 'Enter' && onSearchSubmit()}
            />
          </div>
          <VortexButton variant="secondary" size="sm" icon={Search} onClick={onSearchSubmit}>
            
            {t('Filtrar')}
          </VortexButton>
        </div>
      }
    >
      {loading ? (
        <div style={{ padding: 48, display: 'flex', justifyContent: 'center' }}>
          <VortexSpinner />
        </div>
      ) : pendingOrders.length === 0 ? (
        <VortexEmptyState
          title="Sin pedidos pendientes de facturar"
          description="No hay pedidos activos que requieran facturación inmediata."
        />
      ) : (
        <VortexEnterpriseDataGrid
          data={pendingOrders}
          columns={columns}
          rowKey="shippingOrderId"
        />
      )}
    </VortexBlockShell>
  );
};
