import React, { useEffect, useMemo } from 'react';
import { getActiveCompanyId } from '../api/client';
import {
  VortexBlockShell,
  VortexButton,
  VortexSpinner,
  VortexErrorState, useVortexI18n,
} from '../components/vortex';
import {
  useWarehouseInventoryState,
  useWarehouseInventoryOperations,
  WarehouseInventorySummaryCards,
  WarehouseInventoryTabs,
  WarehouseInventoryModals,
  getStoreColumns,
  getStockColumns,
  getInboundColumns,
  getOutboundColumns,
  getAuditColumns,
  getKardexColumns,
  getExpressColumns,
  getTransferColumns,
  getCyclicColumns,
  getReconcileColumns,
} from './warehouseInventory';
import { RefreshCw } from 'lucide-react';

export interface WarehouseInventoryViewProps {
  companyId?: number;
}

export const WarehouseInventoryView: React.FC<WarehouseInventoryViewProps> = ({
  companyId: initialCompanyId = getActiveCompanyId(),
}) => {
  const { t } = useVortexI18n();
  const companyId = initialCompanyId || getActiveCompanyId();
  const state = useWarehouseInventoryState(companyId);
  const operations = useWarehouseInventoryOperations(companyId, state);

  const {
    loading,
    selectedStoreId,
    activeTab,
    setShowConfirmTransferModal,
    setSelectedTransferForConfirm,
    reconcileCounts,
    dashboard,
    kpi106,
  } = state;

  useEffect(() => {
    operations.loadData();
    state.setNewStoreForm((prev) => ({ ...prev, companyId }));
    state.setNewStockForm((prev) => ({ ...prev, companyId }));
    state.setNewInboundForm((prev) => ({ ...prev, companyId }));
    state.setNewOutboundForm((prev) => ({ ...prev, companyId }));
    state.setNewAuditForm((prev) => ({ ...prev, companyId }));
  }, [companyId, selectedStoreId, activeTab]);

  const onConfirmTransfer = (transfer: any) => {
    setSelectedTransferForConfirm(transfer);
    setShowConfirmTransferModal(true);
  };

  const storeColumns = useMemo(() => getStoreColumns(), []);
  const stockColumns = useMemo(() => getStockColumns(), []);
  const inboundColumns = useMemo(
    () => getInboundColumns(operations.handleReceiveAndStock),
    [operations.handleReceiveAndStock]
  );
  const outboundColumns = useMemo(
    () => getOutboundColumns(operations.handleAuthorizeAndDispatch),
    [operations.handleAuthorizeAndDispatch]
  );
  const auditColumns = useMemo(
    () => getAuditColumns(operations.openReconcileModal),
    [operations.openReconcileModal]
  );
  const kardexColumns = useMemo(() => getKardexColumns(), []);
  const expressColumns = useMemo(() => getExpressColumns(), []);
  const transferColumns = useMemo(
    () => getTransferColumns(onConfirmTransfer),
    [onConfirmTransfer]
  );
  const cyclicColumns = useMemo(() => getCyclicColumns(), []);
  const reconcileColumns = useMemo(
    () => getReconcileColumns(reconcileCounts, operations.handleCountChange),
    [reconcileCounts, operations.handleCountChange]
  );

  return (
    <VortexBlockShell
      title={t('Almacenes & Existencias de Refacciones')}
      subtitle={t('Control de inventarios, vales express a taller, traspasos inter-bodegas y conteos físicos')}
    >
      <div className="space-y-4">
        <div className="flex items-center justify-between">
          <div className="text-xs text-[var(--vtx-textMuted)] font-medium">
            Monitoreo en tiempo real de valuación, ubicaciones físicas y existencias operativas
          </div>
          <VortexButton
            variant="secondary"
            icon={RefreshCw}
            onClick={() => operations.loadData()}
          >
            
            {t('Actualizar')}
          </VortexButton>
        </div>

        {(state.error || state.actionError) && (
          <VortexErrorState
            title={t('Error en Almacenes e Inventarios')}
            message={state.error || state.actionError || ''}
            onRetry={() => {
              state.setError(null);
              state.setActionError(null);
              operations.loadData();
            }}
          />
        )}

        {loading && !dashboard ? (
          <div className="py-12 flex justify-center">
            <VortexSpinner size="lg" />
          </div>
        ) : (
          <>
            <WarehouseInventorySummaryCards dashboard={dashboard} kpi106={kpi106} />

            <WarehouseInventoryTabs
              state={state}
              expressColumns={expressColumns}
              transferColumns={transferColumns}
              cyclicColumns={cyclicColumns}
              storeColumns={storeColumns}
              stockColumns={stockColumns}
              inboundColumns={inboundColumns}
              outboundColumns={outboundColumns}
              auditColumns={auditColumns}
              kardexColumns={kardexColumns}
            />

            <WarehouseInventoryModals
              state={state}
              reconcileColumns={reconcileColumns}
              operations={operations}
            />
          </>
        )}
      </div>
    </VortexBlockShell>
  );
};

export default WarehouseInventoryView;
