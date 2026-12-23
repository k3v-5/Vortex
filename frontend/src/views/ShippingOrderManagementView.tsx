import React, { useMemo, useEffect } from 'react';
import { Plus, RefreshCw, Search } from 'lucide-react';
import { useVortexI18n, VortexBlockShell, VortexButton, VortexTabs, VortexInput, VortexSelect, VortexDataTable } from '../components/vortex';
import { ShippingOrderListDto } from '../types/modular-engine';

import { useShippingOrderState } from './shippingOrders/useShippingOrderState';
import { useShippingOrderOperations } from './shippingOrders/useShippingOrderOperations';
import { ShippingOrderSummaryCards } from './shippingOrders/ShippingOrderSummaryCards';
import { getShippingOrderColumns } from './shippingOrders/shippingOrderColumns';
import { ShippingOrderMatchingTab } from './shippingOrders/ShippingOrderMatchingTab';
import { ShippingOrderMachineryTab } from './shippingOrders/ShippingOrderMachineryTab';
import { ShippingOrderDocumentsTab } from './shippingOrders/ShippingOrderDocumentsTab';
import { ShippingOrderEdiTab } from './shippingOrders/ShippingOrderEdiTab';
import { ShippingOrderDetailPanel } from './shippingOrders/ShippingOrderDetailPanel';
import { ShippingOrderCreateModal } from './shippingOrders/ShippingOrderCreateModal';
import { ShippingOrderAssignModal, ShippingOrderCargoItemModal } from './shippingOrders/ShippingOrderVehicleAndCargoModals';
import { ShippingOrderMachineryModal, ShippingOrderDocumentModal, ShippingOrderSealModal } from './shippingOrders/ShippingOrderMachineryAndDocModals';

const statusFilterOptions = [
  { value: '', label: 'Todos los Estatus' },
  { value: 'PendingAssignment', label: 'Pendiente Asignar' },
  { value: 'Assigned', label: 'Asignado' },
  { value: 'InTransit', label: 'En Ruta' },
  { value: 'Delivered', label: 'Entregado' },
];

export interface ShippingOrderManagementViewProps {
  companyId?: number;
}

export const ShippingOrderManagementView: React.FC<ShippingOrderManagementViewProps> = ({ companyId }) => {
  const { t } = useVortexI18n();
  const state = useShippingOrderState(companyId);
  const ops = useShippingOrderOperations(state);

  const {
    activeCompany,
    setActiveCompany,
    activeTab,
    setActiveTab,
    loading,
    error,
    setError,
    successMsg,
    setSuccessMsg,
    kpis,
    orders,
    pendingOrders,
    selectedOrder,
    searchTerm,
    setSearchTerm,
    statusFilter,
    setStatusFilter,
    showCreateModal,
    setShowCreateModal,
    showAssignModal,
    setShowAssignModal,
    showItemModal,
    setShowItemModal,
    showMachineryModal,
    setShowMachineryModal,
    showDocumentModal,
    setShowDocumentModal,
    showEdiModal,
    setShowEdiModal,
    showSealModal,
    setShowSealModal,
    newOrderForm,
    setNewOrderForm,
    assignForm,
    setAssignForm,
    cargoItemForm,
    setCargoItemForm,
    machineryForm,
    setMachineryForm,
    uploadDocForm,
    setUploadDocForm,
    ediForm,
    setEdiForm,
  } = state;

  const {
    loadData,
    loadOrderDetail,
    handleCreateOrder,
    handleAssignVehicle,
    handleReleaseAssignment,
    handleAddCargoItem,
    handleRemoveCargoItem,
    handleUpsertMachinery,
    handleUploadDocument,
    handleIngestEdi,
    handleEdi990,
  } = ops;

  useEffect(() => {
    if (companyId && companyId !== activeCompany) {
      setActiveCompany(companyId);
    }
  }, [companyId]);

  useEffect(() => {
    loadData();
  }, [activeCompany, statusFilter]);

  const orderColumns = useMemo(
    () =>
      getShippingOrderColumns(
        (order: ShippingOrderListDto) => {
          loadOrderDetail(order.id);
          setShowAssignModal(true);
        },
        (order: ShippingOrderListDto) => {
          loadOrderDetail(order.id);
        }
      ),
    []
  );

  const tabs = [
    { id: 'orders', label: 'Pedidos de Carga & Solicitudes' },
    { id: 'matching', label: `Mesa de Asignación de Tráfico (${pendingOrders.length})`, badge: pendingOrders.length > 0 ? pendingOrders.length : undefined },
    { id: 'machinery', label: 'Carga Pesada & Maquinaria' },
    { id: 'documents', label: 'Expediente Documental & Facturas USA' },
    { id: 'edi', label: 'Integración EDI 204 / 990' },
  ];

  return (
    <VortexBlockShell
      blockId="blk-shippingordermanagement"
      code="TRF-01"
      title={t('shippingOrders.title', 'Gestión de Pedidos de Carga y Asignación de Tráfico')}
      subtitle={t('shippingOrders.subtitle', 'Control operativo de pedidos, asignación de flota, expedientes de carga pesada y transacciones EDI 204/990')}
      businessRulesKey="Traffic.ShippingOrderManagement"
      showBusinessRules={true}
      headerExtra={
        <div className="flex items-center gap-3">
          <VortexButton
            variant="secondary"
            size="sm"
            onClick={loadData}
            disabled={loading}
            className="flex items-center gap-1.5"
          >
            <RefreshCw className={`w-3.5 h-3.5 ${loading ? 'animate-spin' : ''}`} />
            
            {t('Actualizar')}
          </VortexButton>

          <VortexButton
            variant="primary"
            size="sm"
            onClick={() => setShowCreateModal(true)}
            className="flex items-center gap-1.5"
          >
            <Plus className="w-3.5 h-3.5" />
            Nuevo Pedido
          </VortexButton>
        </div>
      }
    >
      <div className="p-4 space-y-6">
        {error && (
          <div className="p-4 rounded-xl bg-[var(--vtx-semanticCritBg)] border border-[var(--vtx-semanticCritBorder)] text-[var(--vtx-semanticCritText)] text-sm flex items-center justify-between">
            <div className="flex items-center gap-2">
              <span>⚠️</span> <strong>Atención:</strong> {error}
            </div>
            <VortexButton size="sm" variant="ghost" onClick={() => setError(null)}>✕</VortexButton>
          </div>
        )}

        {successMsg && (
          <div className="p-4 rounded-xl bg-[var(--vtx-semanticOkBg)] border border-[var(--vtx-semanticOkBorder)] text-[var(--vtx-semanticOkText)] text-sm flex items-center justify-between">
            <div className="flex items-center gap-2">
              <span>✅</span> {successMsg}
            </div>
            <VortexButton size="sm" variant="ghost" onClick={() => setSuccessMsg(null)}>✕</VortexButton>
          </div>
        )}

        <ShippingOrderSummaryCards kpis={kpis} />

        <div className="grid grid-cols-1 lg:grid-cols-3 gap-6 items-start">
          <div className="lg:col-span-2 space-y-4">
            <VortexTabs
              tabs={tabs}
              activeTab={activeTab}
              onChange={(tabId) => setActiveTab(tabId as any)}
            />

            {activeTab === 'orders' && (
              <div className="space-y-4">
                <div className="flex flex-col sm:flex-row gap-3">
                  <div className="flex-1 relative">
                    <VortexInput
                      placeholder={t('Buscar por folio, cliente, booking, contenedor o pedido...')}
                      value={searchTerm}
                      onChange={(val) => setSearchTerm(val)}
                      onKeyDown={(e) => e.key === 'Enter' && loadData()}
                    />
                    <Search className="w-4 h-4 text-[var(--vtx-textMuted)] absolute right-3 top-3 pointer-events-none" />
                  </div>
                  <div className="w-full sm:w-56">
                    <VortexSelect
                      value={statusFilter}
                      options={statusFilterOptions}
                      onChange={(val) => setStatusFilter(String(val))}
                    />
                  </div>
                </div>

                <div className="bg-[var(--vtx-bgElevated)] rounded-2xl border border-[var(--vtx-borderStrong)] p-4">
                  <VortexDataTable
                    columns={orderColumns}
                    data={orders}
                    emptyMessage="No se encontraron pedidos de carga registrados con los filtros aplicados."
                    onRowClick={(row) => loadOrderDetail(row.id)}
                  />
                </div>
              </div>
            )}

            {activeTab === 'matching' && (
              <ShippingOrderMatchingTab
                pendingOrders={pendingOrders}
                onSelectOrderToAssign={(orderId) => {
                  loadOrderDetail(orderId);
                  setShowAssignModal(true);
                }}
              />
            )}

            {activeTab === 'machinery' && (
              <ShippingOrderMachineryTab
                selectedOrder={selectedOrder}
                onOpenMachineryModal={() => setShowMachineryModal(true)}
              />
            )}

            {activeTab === 'documents' && (
              <ShippingOrderDocumentsTab
                selectedOrder={selectedOrder}
                onOpenDocumentModal={() => setShowDocumentModal(true)}
              />
            )}

            {activeTab === 'edi' && (
              <ShippingOrderEdiTab
                selectedOrder={selectedOrder}
                showEdiModal={showEdiModal}
                setShowEdiModal={setShowEdiModal}
                ediForm={ediForm}
                setEdiForm={setEdiForm}
                onIngestEdi={handleIngestEdi}
                onEdi990={handleEdi990}
                loading={loading}
              />
            )}
          </div>

          <ShippingOrderDetailPanel
            selectedOrder={selectedOrder}
            onOpenAssignModal={() => setShowAssignModal(true)}
            onOpenDocumentModal={() => setShowDocumentModal(true)}
            onOpenItemModal={() => setShowItemModal(true)}
            onOpenSealModal={() => setShowSealModal(true)}
            onReleaseAssignment={handleReleaseAssignment}
            onRemoveCargoItem={handleRemoveCargoItem}
          />
        </div>

        <ShippingOrderCreateModal
          isOpen={showCreateModal}
          onClose={() => setShowCreateModal(false)}
          onSubmit={handleCreateOrder}
          form={newOrderForm}
          setForm={setNewOrderForm}
          loading={loading}
        />

        <ShippingOrderAssignModal
          isOpen={showAssignModal}
          onClose={() => setShowAssignModal(false)}
          onSubmit={handleAssignVehicle}
          selectedOrder={selectedOrder}
          form={assignForm}
          setForm={setAssignForm}
          loading={loading}
        />

        <ShippingOrderCargoItemModal
          isOpen={showItemModal}
          onClose={() => setShowItemModal(false)}
          onSubmit={handleAddCargoItem}
          form={cargoItemForm}
          setForm={setCargoItemForm}
          loading={loading}
        />

        <ShippingOrderMachineryModal
          isOpen={showMachineryModal}
          onClose={() => setShowMachineryModal(false)}
          onSubmit={handleUpsertMachinery}
          form={machineryForm}
          setForm={setMachineryForm}
          loading={loading}
        />

        <ShippingOrderDocumentModal
          isOpen={showDocumentModal}
          onClose={() => setShowDocumentModal(false)}
          onSubmit={handleUploadDocument}
          form={uploadDocForm}
          setForm={setUploadDocForm}
          loading={loading}
        />

        <ShippingOrderSealModal
          isOpen={showSealModal}
          onClose={() => setShowSealModal(false)}
          selectedOrder={selectedOrder}
        />
      </div>
    </VortexBlockShell>
  );
};

export default ShippingOrderManagementView;
