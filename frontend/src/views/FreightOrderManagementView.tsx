import React, { useEffect, useMemo } from 'react';
import {
  VortexBlockShell,
  VortexButton,
  VortexTabs,
 useVortexI18n, } from '../components/vortex';
import {
  Plus as PlusIcon,
  RefreshCw as RefreshCwIcon,
  CheckCircle2 as CheckCircleIcon,
  AlertTriangle as AlertTriangleIcon,
} from 'lucide-react';

import { useFreightOrderState } from './freightOrders/useFreightOrderState';
import { useFreightOrderOperations } from './freightOrders/useFreightOrderOperations';
import { FreightOrderSummaryCards } from './freightOrders/FreightOrderSummaryCards';
import { FreightOrderOrdersTab } from './freightOrders/FreightOrderOrdersTab';
import { FreightOrderAssignmentTab } from './freightOrders/FreightOrderAssignmentTab';
import { FreightOrderDispatchTab } from './freightOrders/FreightOrderDispatchTab';
import { FreightOrderInvoicingTab } from './freightOrders/FreightOrderInvoicingTab';
import { FreightOrderCloningTab } from './freightOrders/FreightOrderCloningTab';
import { FreightOrderDetailTab } from './freightOrders/FreightOrderDetailTab';
import { FreightOrderModals } from './freightOrders/FreightOrderModals';

import {
  getOrdersColumns,
  getPendingDispatchColumns,
  getPendingInvoicingColumns,
  getCloningLogsColumns,
} from './freightOrders/freightOrderColumns';
import {
  getOrderProductsColumns,
  getOrderChargesColumns,
} from './freightOrders/freightOrderDetailColumns';

export interface FreightOrderManagementViewProps {
  companyId?: number;
}

export const FreightOrderManagementView: React.FC<FreightOrderManagementViewProps> = ({ companyId }) => {
  const { t } = useVortexI18n();
  const state = useFreightOrderState(companyId);
  const {
    activeCompanyId,
    setActiveCompanyId,
    activeTab,
    setActiveTab,
    loading,
    message,
    summary,
    orders,
    pendingAssignmentOrders,
    pendingDispatchOrders,
    pendingInvoicingOrders,
    cloningLogs,
    selectedOrder,
    setSelectedOrder,
    filterText,
    setFilterText,
    statusFilter,
    setStatusFilter,
    setShowCreateModal,
    setShowConfirmModal,
    setShowAssignModal,
    setShowDeliverModal,
    setShowInvoiceModal,
    setShowCloneModal,
    setShowAddProductModal,
    setShowAddChargeModal,
    setShowAddAttachmentModal,
    assignForm,
    setAssignForm,
    deliverForm,
    setDeliverForm,
    cloneForm,
    setCloneForm,
    setInvoiceForm,
  } = state;

  const operations = useFreightOrderOperations(state);
  const { loadData, handleDeleteProduct, handleMarkInTransit } = operations;

  useEffect(() => {
    if (companyId && companyId !== activeCompanyId) {
      setActiveCompanyId(companyId);
    }
  }, [companyId, activeCompanyId, setActiveCompanyId]);

  useEffect(() => {
    loadData();
  }, [loadData]);

  const ordersColumns = useMemo(
    () =>
      getOrdersColumns(
        (o) => {
          setSelectedOrder(o);
          setActiveTab('detalle');
        },
        (o) => {
          setSelectedOrder(o);
          setShowConfirmModal(true);
        },
        (o) => {
          setSelectedOrder(o);
          setAssignForm({ ...assignForm, id: o.id });
          setShowAssignModal(true);
        },
        (o) => {
          setSelectedOrder(o);
          setCloneForm({ ...cloneForm, sourceFreightOrderId: o.id });
          setShowCloneModal(true);
        }
      ),
    [assignForm, cloneForm, setActiveTab, setAssignForm, setCloneForm, setSelectedOrder, setShowAssignModal, setShowCloneModal, setShowConfirmModal]
  );

  const pendingDispatchColumns = useMemo(
    () => getPendingDispatchColumns(handleMarkInTransit),
    [handleMarkInTransit]
  );

  const pendingInvoicingColumns = useMemo(
    () =>
      getPendingInvoicingColumns((pi) => {
        setSelectedOrder(pi);
        setInvoiceForm({
          id: pi.id,
          invoiceUuid: '',
          invoiceFolio: '',
          invoiceDateUtc: new Date().toISOString(),
        });
        setShowInvoiceModal(true);
      }),
    [setInvoiceForm, setSelectedOrder, setShowInvoiceModal]
  );

  const cloningLogsColumns = useMemo(() => getCloningLogsColumns(), []);

  const productsColumns = useMemo(
    () => getOrderProductsColumns(handleDeleteProduct),
    [handleDeleteProduct]
  );

  const chargesColumns = useMemo(() => getOrderChargesColumns(), []);

  return (
    <VortexBlockShell
      title={t('Gestión de Pedidos de Carga & Fletes')}
      subtitle={t('Mesa de asignación, despacho, liquidación fiscal LIVA 1-A y clonación recurrente')}
      headerExtra={
        <div className="flex items-center gap-2">
          <VortexButton
            variant="secondary"
            size="sm"
            icon={RefreshCwIcon}
            onClick={loadData}
            loading={loading} disabled={loading}
          >
            
            {t('Actualizar')}
          </VortexButton>
          <VortexButton
            variant="primary"
            size="sm"
            icon={PlusIcon}
            onClick={() => setShowCreateModal(true)}
          >
            Nuevo Pedido / Booking
          </VortexButton>
        </div>
      }
    >
      <div className="p-4 space-y-6">
        {message && (
          <div
            className={`p-4 rounded-lg flex items-center justify-between border ${
              message.type === 'success'
                ? 'bg-[color:var(--vtx-semanticOkBg)] text-[color:var(--vtx-semanticOkText)] border-[color:var(--vtx-semanticOkBorder)]'
                : 'bg-[color:var(--vtx-semanticCritBg)] text-[color:var(--vtx-semanticCritText)] border-[color:var(--vtx-semanticCritBorder)]'
            }`}
          >
            <div className="flex items-center gap-2">
              {message.type === 'success' ? (
                <CheckCircleIcon className="w-5 h-5 text-[color:var(--vtx-semanticOkText)]" />
              ) : (
                <AlertTriangleIcon className="w-5 h-5 text-[color:var(--vtx-semanticCritText)]" />
              )}
              <span className="text-sm font-medium">{message.text}</span>
            </div>
          </div>
        )}

        <FreightOrderSummaryCards summary={summary} />

        <VortexTabs
          activeTab={activeTab}
          onChange={(tab) => setActiveTab(tab as typeof activeTab)}
          tabs={[
            { id: 'pedidos', label: `Pedidos (${orders.length})` },
            { id: 'asignacion', label: `Mesa de Asignación (${pendingAssignmentOrders.length})` },
            { id: 'despacho', label: `Despacho en Patio (${pendingDispatchOrders.length})` },
            { id: 'facturacion', label: `Por Facturar (${pendingInvoicingOrders.length})` },
            { id: 'clonacion', label: `Clonación Recurrente (${cloningLogs.length})` },
            {
              id: 'detalle',
              label: selectedOrder ? `Detalle (${selectedOrder.folio})` : 'Detalle Integral',
            },
          ]}
        />

        {activeTab === 'pedidos' && (
          <FreightOrderOrdersTab
            orders={orders}
            filterText={filterText}
            setFilterText={setFilterText}
            statusFilter={statusFilter}
            setStatusFilter={setStatusFilter}
            ordersColumns={ordersColumns}
          />
        )}

        {activeTab === 'asignacion' && (
          <FreightOrderAssignmentTab
            pendingAssignmentOrders={pendingAssignmentOrders}
            onOpenAssignModal={(po) => {
              setSelectedOrder(po);
              setAssignForm({ ...assignForm, id: po.id });
              setShowAssignModal(true);
            }}
          />
        )}

        {activeTab === 'despacho' && (
          <FreightOrderDispatchTab
            pendingDispatchOrders={pendingDispatchOrders}
            columns={pendingDispatchColumns}
          />
        )}

        {activeTab === 'facturacion' && (
          <FreightOrderInvoicingTab
            pendingInvoicingOrders={pendingInvoicingOrders}
            columns={pendingInvoicingColumns}
          />
        )}

        {activeTab === 'clonacion' && (
          <FreightOrderCloningTab
            cloningLogs={cloningLogs}
            columns={cloningLogsColumns}
          />
        )}

        {activeTab === 'detalle' && (
          <FreightOrderDetailTab
            selectedOrder={selectedOrder}
            onOpenConfirmModal={() => setShowConfirmModal(true)}
            onOpenAssignModal={() => {
              if (selectedOrder) {
                setAssignForm({ ...assignForm, id: selectedOrder.id });
                setShowAssignModal(true);
              }
            }}
            onOpenDeliverModal={() => {
              if (selectedOrder) {
                setDeliverForm({ ...deliverForm, id: selectedOrder.id });
                setShowDeliverModal(true);
              }
            }}
            onOpenInvoiceModal={() => {
              if (selectedOrder) {
                setInvoiceForm({
                  id: selectedOrder.id,
                  invoiceUuid: '',
                  invoiceFolio: '',
                  invoiceDateUtc: new Date().toISOString(),
                });
                setShowInvoiceModal(true);
              }
            }}
            onOpenAddProductModal={() => setShowAddProductModal(true)}
            onOpenAddChargeModal={() => setShowAddChargeModal(true)}
            onOpenAddAttachmentModal={() => setShowAddAttachmentModal(true)}
            productsColumns={productsColumns}
            chargesColumns={chargesColumns}
          />
        )}
      </div>

      <FreightOrderModals state={state} operations={operations} />
    </VortexBlockShell>
  );
};
