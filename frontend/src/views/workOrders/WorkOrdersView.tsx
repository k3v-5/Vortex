import React, { useMemo } from 'react';
import { Plus, RefreshCw } from 'lucide-react';
import {
  useVortexTheme,
  useVortexI18n,
  VortexButton,
  VortexBlockShell,
  VortexTabs,
  VortexSpinner,
  VortexErrorState,
  VortexEmptyState,
  VortexSelect,
} from '../../components/vortex';
import { useAuth } from '../../contexts/AuthContext';
import type { WorkOrdersViewProps } from './types';
import { useWorkOrdersForms } from './useWorkOrdersForms';
import { useWorkOrdersOperations } from './useWorkOrdersOperations';
import { WorkOrdersTable } from './WorkOrdersTable';
import { WorkOrderDetailModal } from './WorkOrderDetailModal';
import { CreateWorkOrderModal } from './CreateWorkOrderModal';

export const WorkOrdersView: React.FC<WorkOrdersViewProps> = ({
  companyId: propCompanyId,
}) => {
  const { tokens } = useVortexTheme();
  const { t } = useVortexI18n();
  const { activeCompanyId, availableCompanies, switchCompany } = useAuth();
  const companyId = propCompanyId || activeCompanyId || 1;

  const companyOptions = useMemo(() => {
    return availableCompanies.map((c) => ({
      value: String(c.id),
      label: c.name,
    }));
  }, [availableCompanies]);

  const forms = useWorkOrdersForms(companyId);
  const operations = useWorkOrdersOperations({
    companyId,
    forms,
  });

  const tabs = [
    { id: 'ALL', label: t('common.allOrders', 'Todas las Órdenes') },
    { id: 'ABIERTA', label: t('status.open', 'Abierta') },
    { id: 'EN_PROCESO', label: t('status.inProgress', 'En Proceso') },
    { id: 'PENDIENTE_AUTORIZACION', label: t('status.pendingApproval', 'Pendiente de Autorización') },
    { id: 'COMPLETADA', label: t('status.completed', 'Completada') },
    { id: 'CANCELADA', label: t('status.cancelled', 'Cancelada') },
  ];

  return (
    <div className="space-y-6">
      <VortexBlockShell
        blockId="blk-workshop-orders"
        code="WS-01"
        title={t('workOrders.title', 'Taller & Órdenes de Trabajo')}
        subtitle={t(
          'workOrders.subtitle',
          'Mantenimiento preventivo y correctivo, mano de obra, refacciones y autorización presupuestal'
        )}
        businessRulesKey="Workshop.WorkOrder"
        showBusinessRules={true}
        headerExtra={
          <div className="flex flex-wrap items-center gap-2">
            {companyOptions.length > 1 && (
              <div className="w-56">
                <VortexSelect
                  size="sm"
                  label=""
                  value={String(companyId)}
                  onChange={(val) => switchCompany(Number(val))}
                  options={companyOptions}
                />
              </div>
            )}
            <VortexButton
              variant="secondary"
              size="sm"
              onClick={operations.fetchOrders}
              loading={operations.isLoading} disabled={operations.isLoading}
              icon={RefreshCw}
            >
              {t('common.refresh', 'Actualizar')}
            </VortexButton>
            <VortexButton
              variant="primary"
              size="sm"
              targetKey="workshop.wo.btnCreate"
              onClick={() => forms.setIsCreateOpen(true)}
              icon={Plus}
            >
              {t('workOrders.newOrder', 'Nueva Orden de Trabajo')}
            </VortexButton>
          </div>
        }
      />

      {operations.actionError && (
        <VortexErrorState
          title={t('common.error', 'Error en Órdenes de Taller')}
          message={operations.actionError}
          onRetry={() => operations.setActionError(null)}
          onDismiss={() => operations.setActionError(null)}
        />
      )}

      {operations.actionSuccess && (
        <div className="p-3 bg-[var(--vtx-semanticOkBg)] border border-[var(--vtx-semanticOkBorder)] rounded-lg flex items-center justify-between text-[var(--vtx-semanticOkText)] text-sm">
          <span>{operations.actionSuccess}</span>
          <VortexButton
            variant="ghost"
            size="xs"
            onClick={() => operations.setActionSuccess(null)}
          >
            {t('common.close', 'Cerrar')}
          </VortexButton>
        </div>
      )}

      <VortexTabs
        tabs={tabs}
        activeTab={forms.selectedStatus}
        onChange={forms.setSelectedStatus}
      />

      {operations.isLoading ? (
        <div
          style={{
            backgroundColor: tokens.bgSurface,
            borderColor: tokens.borderDefault,
          }}
          className="flex flex-col items-center justify-center p-12 border rounded-xl"
        >
          <VortexSpinner size="md" />
          <p style={{ color: tokens.textSecondary }} className="text-sm mt-3">
            {t('common.loading', 'Cargando órdenes de trabajo...')}
          </p>
        </div>
      ) : operations.error ? (
        <VortexErrorState
          code="ERR-WORKSHOP-01"
          title={t('common.error', 'Error en Órdenes de Taller')}
          message={operations.error}
          onRetry={operations.fetchOrders}
        />
      ) : operations.orders.length === 0 ? (
        <VortexEmptyState
          title={t('workOrders.noOrdersFound', 'No se encontraron órdenes de trabajo')}
          description={t(
            'workOrders.noOrdersDesc',
            'No existen registros que coincidan con la empresa y filtros seleccionados.'
          )}
        />
      ) : (
        <WorkOrdersTable
          orders={operations.orders}
          onOpenDetail={operations.handleOpenDetail}
        />
      )}

      <WorkOrderDetailModal
        order={forms.selectedOrder}
        companyId={companyId}
        forms={forms}
        onClose={() => forms.setSelectedOrder(null)}
        onAuthorize={operations.handleAuthorize}
        onStartExecution={operations.handleStartExecution}
        onUpdateStatus={operations.handleUpdateStatus}
        onAddTask={operations.handleAddTask}
        onAddPart={operations.handleAddPart}
      />

      <CreateWorkOrderModal
        companyId={companyId}
        forms={forms}
        onClose={() => {
          operations.setActionError(null);
          forms.setIsCreateOpen(false);
        }}
        onSubmit={operations.handleCreateSubmit}
      />
    </div>
  );
};
