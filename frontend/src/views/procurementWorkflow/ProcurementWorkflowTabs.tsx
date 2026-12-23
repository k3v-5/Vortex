import React, { useState, useMemo } from 'react';
import {
  ShoppingCart,
  Search,
  Receipt,
  CreditCard,
  ShieldCheck,
  Layers,
  FileText,
} from 'lucide-react';
import {
  useVortexTheme,
  VortexButton,
  VortexTabs,
  VortexEnterpriseDataGrid,
  VortexSpinner,
  VortexInput,
  VortexSelect,
 useVortexI18n, } from '../../components/vortex';
import { DynamicBrowserGrid } from '../../components/modular/DynamicBrowserGrid';
import { LookupPicker } from '../../components/modular/LookupPicker';
import type {
  ProcurementPurchaseOrderDto,
  ProcurementVendorInvoiceDto,
  ProcurementPurchasePaymentDto,
  ProcurementVendorPriceListDto,
  ProcurementWarrantyProviderDto,
  LookupItem,
} from '../../types/modular-engine';
import type { ProcurementWorkflowTabId } from './types';
import { useProcurementColumns } from './procurementColumns';

interface ProcurementWorkflowTabsProps {
  activeTab: ProcurementWorkflowTabId;
  setActiveTab: (tab: ProcurementWorkflowTabId) => void;
  loading: boolean;
  orders: ProcurementPurchaseOrderDto[];
  invoices: ProcurementVendorInvoiceDto[];
  payments: ProcurementPurchasePaymentDto[];
  priceLists: ProcurementVendorPriceListDto[];
  warrantyProviders: ProcurementWarrantyProviderDto[];
  companyId: number;
  searchTerm: string;
  setSearchTerm: (term: string) => void;
  onOpenApproval: (order: ProcurementPurchaseOrderDto) => void;
  onConfirmPayment: (paymentId: number) => void;
  onOpenWarrantyModal: () => void;
}

export const ProcurementWorkflowTabs: React.FC<ProcurementWorkflowTabsProps> = ({
  activeTab,
  setActiveTab,
  loading,
  orders,
  invoices,
  payments,
  priceLists,
  warrantyProviders,
  companyId,
  searchTerm,
  setSearchTerm,
  onOpenApproval,
  onConfirmPayment,
  onOpenWarrantyModal,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();
  const [selectedBrowserKey, setSelectedBrowserKey] = useState('brw-autoriza-orden-compra');
  const [selectedLookupKey, setSelectedLookupKey] = useState('pick-fechas-orden-compra');
  const [pickedLookupItem, setPickedLookupItem] = useState<LookupItem | null>(null);

  const {
    orderColumns,
    invoiceColumns,
    paymentColumns,
    priceListColumns,
    warrantyColumns,
  } = useProcurementColumns({
    onOpenApproval,
    onConfirmPayment,
  });

  const filteredOrders = useMemo(() => {
    if (!searchTerm.trim()) return orders;
    const term = searchTerm.toLowerCase();
    return orders.filter(
      (o) =>
        o.orderFolio?.toLowerCase().includes(term) ||
        o.vendorName?.toLowerCase().includes(term) ||
        o.destinationName?.toLowerCase().includes(term)
    );
  }, [orders, searchTerm]);

  return (
    <div className="space-y-4">
      <VortexTabs
        tabs={[
          { id: 'orders', label: 'Órdenes de Compra', icon: ShoppingCart, badge: orders.length },
          { id: 'invoices', label: 'Facturas de Proveedores', icon: Receipt, badge: invoices.length },
          { id: 'payments', label: 'Programación de Pagos', icon: CreditCard, badge: payments.length },
          { id: 'price-lists', label: 'Listas de Precios', icon: Layers, badge: priceLists.length },
          { id: 'warranty', label: 'Pólizas de Garantía', icon: ShieldCheck, badge: warrantyProviders.length },
          { id: 'browsers', label: 'Consultas & Reportes', icon: FileText },
          { id: 'lookups', label: 'Búsquedas de Catálogo', icon: Search },
        ]}
        activeTab={activeTab}
        onChangeTab={(tabId) => setActiveTab(tabId as ProcurementWorkflowTabId)}
      />

      {activeTab === 'orders' && (
        <div className="p-4 space-y-4">
          <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-3">
            <div className="w-full sm:w-80">
              <VortexInput
                tokens={tokens}
                size="sm"
                leadingIcon={Search}
                placeholder={t('Buscar por folio, proveedor o taller...')}
                value={searchTerm}
                onChange={(val) => setSearchTerm(val)}
              />
            </div>
          </div>

          {loading ? (
            <div className="py-12 flex justify-center">
              <VortexSpinner size="lg" />
            </div>
          ) : (
            <VortexEnterpriseDataGrid
              data={filteredOrders}
              columns={orderColumns}
              title="Órdenes de Compra"
              subtitle="Seguimiento de compras, partidas e impuestos"
            />
          )}
        </div>
      )}

      {activeTab === 'invoices' && (
        <div className="p-4 space-y-4">
          {loading ? (
            <div className="py-12 flex justify-center">
              <VortexSpinner size="lg" />
            </div>
          ) : (
            <VortexEnterpriseDataGrid
              data={invoices}
              columns={invoiceColumns}
              title={t('Facturas Fiscales de Proveedores')}
              subtitle={t('Cotejo de CFDI 4.0 con órdenes de compra')}
            />
          )}
        </div>
      )}

      {activeTab === 'payments' && (
        <div className="p-4 space-y-4">
          {loading ? (
            <div className="py-12 flex justify-center">
              <VortexSpinner size="lg" />
            </div>
          ) : (
            <VortexEnterpriseDataGrid
              data={payments}
              columns={paymentColumns}
              title="Programación de Pagos en Tesorería"
              subtitle={t('Dispersión SPEI y confirmación bancaria')}
            />
          )}
        </div>
      )}

      {activeTab === 'price-lists' && (
        <div className="p-4 space-y-4">
          {loading ? (
            <div className="py-12 flex justify-center">
              <VortexSpinner size="lg" />
            </div>
          ) : (
            <VortexEnterpriseDataGrid
              data={priceLists}
              columns={priceListColumns}
              title={t('Listas de Precios y Convenios')}
              subtitle={t('Acuerdos comerciales y tabuladores de refacciones')}
            />
          )}
        </div>
      )}

      {activeTab === 'warranty' && (
        <div className="p-4 space-y-4">
          <div className="flex justify-between items-center mb-2">
            <span className="text-xs text-[var(--vtx-textMuted)]">Pólizas y coberturas de garantía por fabricante</span>
            <VortexButton
              variant="secondary"
              size="sm"
              onClick={onOpenWarrantyModal}
              icon={ShieldCheck}
            >
              Registrar Póliza
            </VortexButton>
          </div>
          {loading ? (
            <div className="py-12 flex justify-center">
              <VortexSpinner size="lg" />
            </div>
          ) : (
            <VortexEnterpriseDataGrid
              data={warrantyProviders}
              columns={warrantyColumns}
              title="Proveedores y Pólizas de Garantía"
              subtitle={t('Coberturas de fabricante en partes críticas y mano de obra')}
            />
          )}
        </div>
      )}

      {activeTab === 'browsers' && (
        <div className="p-4 space-y-4">
          <div className="flex items-center gap-4 flex-wrap bg-[var(--vtx-bgElevated)] p-3 rounded-lg border border-[var(--vtx-borderStrong)]">
            <span className="text-xs font-semibold text-[var(--vtx-textSecondary)]">Seleccionar Reporte:</span>
            <VortexSelect
              tokens={tokens}
              size="sm"
              value={selectedBrowserKey}
              onChange={(val) => setSelectedBrowserKey(val)}
              className="w-auto"
            >
              <option value="brw-autoriza-orden-compra">Autorización de Órdenes de Compra</option>
              <option value="brw-partidas-ordenes-compra">Partidas Detalladas de Órdenes de Compra</option>
              <option value="brw-requisicion-a-orden-compra">Conversión de Requisición a Orden de Compra</option>
              <option value="brw-productos-autorizacion">Productos e Insumos por Autorizar</option>
              <option value="brw-reporte-compras-master">Reporte Maestro de Compras</option>
              <option value="brw-reporte-pagos-compras-confirmacion">Confirmación de Pagos en Tesorería</option>
              <option value="brw-pedidos-despachados-sin-oc">Despachos Sin Orden de Compra</option>
              <option value="brw-autorizacion-generica">Motor Genérico de Firmas y Aprobaciones</option>
            </VortexSelect>
          </div>

          <DynamicBrowserGrid browserKey={selectedBrowserKey} companyId={companyId} />
        </div>
      )}

      {activeTab === 'lookups' && (
        <div className="p-4 space-y-4">
          <div className="flex items-center gap-4 flex-wrap bg-[var(--vtx-bgElevated)] p-3 rounded-lg border border-[var(--vtx-borderStrong)]">
            <span className="text-xs font-semibold text-[var(--vtx-textSecondary)]">Catálogo:</span>
            <VortexSelect
              tokens={tokens}
              size="sm"
              value={selectedLookupKey}
              onChange={(val) => setSelectedLookupKey(val)}
              className="w-auto"
            >
              <option value="pick-fechas-orden-compra">Periodos de Órdenes de Compra</option>
              <option value="pick-pagos-compras">Pagos Aplicados a Compras</option>
              <option value="pick-producto-autorizar">Artículos por Autorizar</option>
              <option value="pick-proveedores-garantia">Proveedores con Póliza de Garantía</option>
              <option value="pick-proveedores-urea">Proveedores de Urea / Químicos</option>
              <option value="pick-tesoreria-pagos-compras">Tesorería para Pagos a Compras</option>
              <option value="pick-orden-compra-factura">Vinculación de OC a Factura</option>
            </VortexSelect>
          </div>

          <div className="max-w-md">
            <LookupPicker
              lookupKey={selectedLookupKey}
              value={pickedLookupItem?.id || ''}
              onSelect={(item: LookupItem | null) => setPickedLookupItem(item)}
              label="Búsqueda interactiva en catálogo"
              placeholder={t('Escriba para filtrar catálogo...')}
              companyId={companyId}
            />
          </div>

          {pickedLookupItem && (
            <div className="p-3 bg-[var(--vtx-semanticCryoBg)] border border-[var(--vtx-semanticCryoBorder)] rounded-lg text-xs space-y-1">
              <div className="font-semibold text-[var(--vtx-semanticCryoText)]">{t('Elemento Seleccionado:')}</div>
              <div className="text-[var(--vtx-textPrimary)]">
                <span className="font-mono text-[var(--vtx-semanticCryoText)]">ID: {pickedLookupItem.id}</span> — {pickedLookupItem.description}
              </div>
            </div>
          )}
        </div>
      )}
    </div>
  );
};
