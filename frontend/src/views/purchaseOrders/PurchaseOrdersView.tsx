import React, { useState, useEffect } from 'react';
import { Plus, RefreshCw, Building } from 'lucide-react';
import { setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import {
  VortexButton,
  VortexBlockShell,
  VortexTabs,
  VortexErrorState,
 useVortexI18n, } from '../../components/vortex';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import { PurchaseOrdersViewProps } from './types';
import { PURCHASE_ORDER_TABS } from './purchaseOrdersBadges';
import { usePurchaseOrdersOperations } from './usePurchaseOrdersOperations';
import { PurchaseOrdersTable } from './PurchaseOrdersTable';
import { PurchaseOrderDetailModal } from './PurchaseOrderDetailModal';
import { CreatePurchaseOrderModal } from './CreatePurchaseOrderModal';

export const PurchaseOrdersView: React.FC<PurchaseOrdersViewProps> = ({
  companyId: propCompanyId,
}) => {
  const { t } = useVortexI18n();
  const { user, availableCompanies, switchCompany } = useAuth();
  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
      user?.roles?.some(
        (r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN'
      )
  );

  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(
    propCompanyId || user?.activeCompanyId || 1
  );
  const companyId = selectedCompanyId;

  const handleCompanyChange = (newCompanyId: number) => {
    setSelectedCompanyId(newCompanyId);
    setActiveCompanyId(newCompanyId);
    if (switchCompany) {
      switchCompany(newCompanyId);
    }
  };

  useEffect(() => {
    if (propCompanyId && propCompanyId !== selectedCompanyId) {
      setSelectedCompanyId(propCompanyId);
    }
  }, [propCompanyId, selectedCompanyId]);

  useEffect(() => {
    setActiveCompanyId(selectedCompanyId);
  }, [selectedCompanyId]);

  const ops = usePurchaseOrdersOperations(companyId);

  const currentCompanyName =
    availableCompanies?.find((c) => c.id === companyId)?.name || `Empresa ${companyId}`;

  return (
    <PermissionGuard screenKey="Workshop.PurchaseOrderBrowser">
      <VortexBlockShell
        blockId="blk-purchase-orders"
        code="PUR-09"
        title="Órdenes de Compra y Abastecimiento"
        subtitle={t('Flujos de adquisición, recepción en almacén, seguimiento de proveedores y autorizaciones presupuestales')}
        businessRulesKey="Procurement.PurchaseOrders"
        headerExtra={
          <div className="flex items-center gap-3">
            {isPlatformOwner && availableCompanies && availableCompanies.length > 1 ? (
              <div className="flex items-center gap-1 bg-[color:var(--vtx-bgElevated)] px-3 py-1.5 rounded-lg border border-[color:var(--vtx-borderDefault)] text-xs font-mono">
                <Building className="w-4 h-4 text-[color:var(--vtx-textMuted)]" />
                <span className="text-[color:var(--vtx-textMuted)] mr-1">{t('Empresa:')}</span>
                <span className="font-bold text-[color:var(--vtx-textPrimary)] mr-2">
                  {currentCompanyName}
                </span>
                <div className="flex items-center gap-1">
                  {availableCompanies.map((comp) => (
                    <VortexButton
                      key={comp.id}
                      variant={companyId === comp.id ? 'primary' : 'ghost'}
                      size="xs"
                      onClick={() => handleCompanyChange(comp.id)}
                    >
                      {comp.name ? comp.name.substring(0, 3).toUpperCase() : `E${comp.id}`}
                    </VortexButton>
                  ))}
                </div>
              </div>
            ) : (
              <div className="flex items-center gap-2 px-3 py-1.5 rounded-xl border text-xs bg-[color:var(--vtx-bgElevated)] border-[color:var(--vtx-borderDefault)]">
                <Building className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
                <span className="font-semibold text-[color:var(--vtx-textPrimary)]">
                  {currentCompanyName}
                </span>
              </div>
            )}

            <VortexButton
              variant="secondary"
              size="sm"
              onClick={ops.fetchOrders}
              loading={ops.isLoading} disabled={ops.isLoading}
              icon={RefreshCw}
            >
              
              {t('Actualizar')}
            </VortexButton>
            <VortexButton
              variant="primary"
              size="sm"
              onClick={() => ops.setIsCreateOpen(true)}
              icon={Plus}
            >
              Nueva Orden de Compra
            </VortexButton>
          </div>
        }
      >
        <div className="p-4 space-y-6">
          {ops.actionError && (
            <VortexErrorState
              title={t('Error en Orden de Compra')}
              message={ops.actionError}
              onRetry={() => ops.setActionError(null)}
              onDismiss={() => ops.setActionError(null)}
            />
          )}

          {ops.actionSuccess && (
            <div className="p-3 bg-[var(--vtx-semanticOkBg)] border border-[var(--vtx-semanticOkBorder)] rounded-lg flex items-center justify-between text-[var(--vtx-semanticOkText)] text-sm">
              <span>{ops.actionSuccess}</span>
              <VortexButton
                variant="ghost"
                size="xs"
                onClick={() => ops.setActionSuccess(null)}
              >
                
                {t('Cerrar')}
              </VortexButton>
            </div>
          )}

          <VortexTabs
            tabs={PURCHASE_ORDER_TABS}
            activeTab={ops.selectedStatus}
            onChange={ops.setSelectedStatus}
          />

          <PurchaseOrdersTable
            orders={ops.orders}
            isLoading={ops.isLoading}
            error={ops.error}
            onRetry={ops.fetchOrders}
            onOpenDetail={ops.handleOpenDetail}
          />

          <PurchaseOrderDetailModal
            selectedOrder={ops.selectedOrder}
            onClose={() => ops.setSelectedOrder(null)}
            isActionLoading={ops.isActionLoading}
            isAddItemOpen={ops.isAddItemOpen}
            setIsAddItemOpen={ops.setIsAddItemOpen}
            itemForm={ops.itemForm}
            setItemForm={ops.setItemForm}
            onAuthorize={ops.handleAuthorize}
            onReceive={ops.handleReceive}
            onCancel={ops.handleCancel}
            onAddItem={ops.handleAddItem}
          />

          <CreatePurchaseOrderModal
            isOpen={ops.isCreateOpen}
            onClose={() => ops.setIsCreateOpen(false)}
            isSubmitting={ops.isSubmitting}
            companyId={companyId}
            createForm={ops.createForm}
            setCreateForm={ops.setCreateForm}
            onSubmit={ops.handleCreateSubmit}
          />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};

export default PurchaseOrdersView;
