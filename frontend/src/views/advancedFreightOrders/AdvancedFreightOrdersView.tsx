import React, { useState, useMemo } from 'react';
import {
  FileSpreadsheet,
  Layers,
  Truck,
  DollarSign,
  AlertOctagon,
  Plus,
  RefreshCw,
  Search
} from 'lucide-react';
import { useAuth } from '../../contexts/AuthContext';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import {
  VortexButton,
  VortexTabs,
  VortexSpinner,
  VortexInput,
  VortexSelect,
  VortexErrorState, useVortexI18n } from '../../components/vortex';
import { AdvancedFreightOrdersViewProps, AdvancedFreightOrdersTab } from './types';
import { AdvancedFreightOrderSummaryCards } from './AdvancedFreightOrderSummaryCards';
import { AdvancedFreightOrderTabsContent } from './AdvancedFreightOrderTabsContent';
import { AdvancedFreightOrderModals } from './AdvancedFreightOrderModals';
import { useAdvancedFreightOrderData } from './useAdvancedFreightOrderData';
import { useAdvancedFreightOrderOperations } from './useAdvancedFreightOrderOperations';
import {
  getPendingDispatchColumns,
  getBatchColumns,
  getErrorColumns,
  getLoadPlanColumns,
  getExtraChargeColumns,
  getAuditItemColumns
} from './advancedFreightOrderColumns';

export const AdvancedFreightOrdersView: React.FC<AdvancedFreightOrdersViewProps> = () => {
  const { t } = useVortexI18n();
  const { activeCompanyId, availableCompanies, switchCompany } = useAuth();
  const [activeTab, setActiveTab] = useState<AdvancedFreightOrdersTab>('ediBatches');

  const data = useAdvancedFreightOrderData();
  const ops = useAdvancedFreightOrderOperations(data.loadData, data.selectedBatchId, data.handleSelectBatch, data.setError);

  const companySelectOptions = useMemo(() => {
    return availableCompanies.map((c) => ({
      value: String(c.id),
      label: `${c.id} - ${c.name}`,
    }));
  }, [availableCompanies]);

  const tabs = useMemo(() => [
    { id: 'ediBatches', label: 'Integración EDI / SOIS', icon: FileSpreadsheet, count: data.ediBatches.length },
    { id: 'loadPlans', label: 'Planes Maestros de Carga', icon: Layers, count: data.loadPlans.length },
    { id: 'pendingDispatch', label: 'Pedidos por Asignar', icon: Truck, count: data.pendingDispatch.length },
    { id: 'extraCharges', label: 'Cargos Adicionales', icon: DollarSign, count: data.extraCharges.length },
    { id: 'auditReport', label: 'Auditoría de Despachos', icon: AlertOctagon, count: data.auditItems.length }
  ], [data.ediBatches.length, data.loadPlans.length, data.pendingDispatch.length, data.extraCharges.length, data.auditItems.length]);

  const batchColumns = useMemo(() => getBatchColumns(data.handleSelectBatch), [data.handleSelectBatch]);
  const errorColumns = useMemo(() => getErrorColumns((err) => {
    ops.setSelectedErrorToResolve(err);
    ops.setShowResolveErrorModal(true);
  }), [ops]);
  const loadPlanColumns = useMemo(() => getLoadPlanColumns(
    (plan) => {
      ops.setSelectedPlanForDetails(plan);
      ops.setShowPlanItemsModal(true);
    },
    ops.handleExecutePlan
  ), [ops]);
  const pendingDispatchColumns = useMemo(() => getPendingDispatchColumns(), []);
  const extraChargeColumns = useMemo(() => getExtraChargeColumns((charge) => {
    ops.setSelectedChargeToEvaluate(charge);
    ops.setShowEvaluateChargeModal(true);
  }), [ops]);
  const auditItemColumns = useMemo(() => getAuditItemColumns((item) => {
    ops.setSelectedAuditToRegularize(item);
    ops.setShowRegularizeAuditModal(true);
  }), [ops]);

  return (
    <PermissionGuard screenKey="Master.EditransactionbatchManagement">
      <div className="space-y-6 pb-12">
        <div className="flex flex-col md:flex-row md:items-center justify-between gap-4 border-b border-[var(--vtx-borderDefault)] pb-4">
          <div>
            <h1 className="text-2xl font-bold tracking-tight text-[var(--vtx-textPrimary)]">
              Gestión Integral de Pedidos de Carga Avanzados
            </h1>
            <p className="text-sm text-[var(--vtx-textSecondary)] mt-1">
              Recepción e intercambio EDI 204/214/210, interfaz SOIS, calendarización masiva de embarques y auditoría preventiva de despacho
            </p>
          </div>
          <div className="flex items-center gap-3 flex-wrap">
            {companySelectOptions.length > 1 && (
              <div className="w-72">
                <VortexSelect
                  size="sm"
                  value={String(activeCompanyId)}
                  onChange={(val) => switchCompany(Number(val))}
                  options={companySelectOptions}
                />
              </div>
            )}

            <VortexButton
              variant="secondary"
              size="sm"
              onClick={() => {
                data.setRefreshing(true);
                data.loadData();
              }}
              loading={data.refreshing}
            >
              <RefreshCw className="w-4 h-4 mr-2" />
              
              {t('Actualizar')}
            </VortexButton>

            {activeTab === 'ediBatches' && (
              <VortexButton
                variant="primary"
                size="sm"
                onClick={() => ops.setShowUploadEdiModal(true)}
              >
                <Plus className="w-4 h-4 mr-2" />
                Ingestar Archivo EDI / SOIS
              </VortexButton>
            )}

            {activeTab === 'loadPlans' && (
              <VortexButton
                variant="primary"
                size="sm"
                onClick={() => ops.setShowCreatePlanModal(true)}
              >
                <Plus className="w-4 h-4 mr-2" />
                Nuevo Plan de Carga
              </VortexButton>
            )}

            {activeTab === 'extraCharges' && (
              <VortexButton
                variant="primary"
                size="sm"
                onClick={() => ops.setShowCreateChargeModal(true)}
              >
                <Plus className="w-4 h-4 mr-2" />
                Solicitar Cargo Adicional
              </VortexButton>
            )}

            {activeTab === 'auditReport' && (
              <VortexButton
                variant="primary"
                size="sm"
                onClick={() => ops.setShowRegisterAuditModal(true)}
              >
                <Plus className="w-4 h-4 mr-2" />
                Registrar Hallazgo Operativo
              </VortexButton>
            )}
          </div>
        </div>

        {data.error && (
          <VortexErrorState
            title={t('Error en Pedidos de Carga Avanzados')}
            message={data.error}
            onRetry={data.loadData}
          />
        )}

        <AdvancedFreightOrderSummaryCards kpis={data.kpis} />

        <VortexTabs
          tabs={tabs}
          activeTab={activeTab}
          onChange={(tabId) => {
            setActiveTab(tabId as AdvancedFreightOrdersTab);
            data.setSearchQuery('');
          }}
        />

        {data.loading && !data.refreshing && (
          <div className="flex justify-center p-8">
            <VortexSpinner size="lg" />
          </div>
        )}

        <div className="flex flex-col sm:flex-row items-center justify-between gap-3">
          <div className="w-full sm:w-96">
            <VortexInput
              placeholder={t('Buscar por folio, cliente, referencia o transportista...')}
              value={data.searchQuery}
              onChange={(val) => data.setSearchQuery(val)}
              leadingIcon={Search}
            />
          </div>

          {activeTab === 'ediBatches' && (
            <div className="flex items-center gap-2">
              <span className="text-xs text-[var(--vtx-textSecondary)] whitespace-nowrap">Tipo Transacción:</span>
              <VortexSelect
                ariaLabel="Tipo Transacción"
                value={data.ediFilterType !== undefined ? String(data.ediFilterType) : ''}
                onChange={(val) => data.setEdiFilterType(val ? parseInt(val) : undefined)}
                options={[
                  { value: '', label: 'Todos los tipos' },
                  { value: '204', label: 'EDI 204 (Oferta de Carga)' },
                  { value: '214', label: 'EDI 214 (Estatus de Embarque)' },
                  { value: '210', label: 'EDI 210 (Factura de Flete)' },
                  { value: '900', label: 'SOIS (Intercambio Corporativo)' },
                ]}
              />
            </div>
          )}

          {activeTab === 'extraCharges' && (
            <div className="flex items-center gap-2">
              <span className="text-xs text-[var(--vtx-textSecondary)] whitespace-nowrap">Estatus Cargo:</span>
              <VortexSelect
                ariaLabel="Estatus Cargo"
                value={data.chargeFilterStatus !== undefined ? String(data.chargeFilterStatus) : ''}
                onChange={(val) => data.setChargeFilterStatus(val ? parseInt(val) : undefined)}
                options={[
                  { value: '', label: 'Todos los estatus' },
                  { value: '1', label: 'Solicitado' },
                  { value: '2', label: 'Aprobado' },
                  { value: '3', label: 'Rechazado' },
                  { value: '4', label: 'Facturado' },
                ]}
              />
            </div>
          )}
        </div>

        <AdvancedFreightOrderTabsContent
          activeTab={activeTab}
          selectedBatchId={data.selectedBatchId}
          filteredEdiBatches={data.filteredEdiBatches}
          batchColumns={batchColumns}
          ediErrors={data.ediErrors}
          errorColumns={errorColumns}
          filteredLoadPlans={data.filteredLoadPlans}
          loadPlanColumns={loadPlanColumns}
          pendingDispatch={data.pendingDispatch}
          pendingDispatchColumns={pendingDispatchColumns}
          filteredExtraCharges={data.filteredExtraCharges}
          extraChargeColumns={extraChargeColumns}
          filteredAuditItems={data.filteredAuditItems}
          auditItemColumns={auditItemColumns}
        />

        <AdvancedFreightOrderModals
          showUploadEdiModal={ops.showUploadEdiModal}
          setShowUploadEdiModal={ops.setShowUploadEdiModal}
          uploadEdiForm={ops.uploadEdiForm}
          setUploadEdiForm={ops.setUploadEdiForm}
          handleUploadEdi={ops.handleUploadEdi}
          showResolveErrorModal={ops.showResolveErrorModal}
          setShowResolveErrorModal={ops.setShowResolveErrorModal}
          selectedErrorToResolve={ops.selectedErrorToResolve}
          resolveErrorForm={ops.resolveErrorForm}
          setResolveErrorForm={ops.setResolveErrorForm}
          handleResolveError={ops.handleResolveError}
          showCreatePlanModal={ops.showCreatePlanModal}
          setShowCreatePlanModal={ops.setShowCreatePlanModal}
          createPlanForm={ops.createPlanForm}
          setCreatePlanForm={ops.setCreatePlanForm}
          handleCreatePlan={ops.handleCreatePlan}
          showPlanItemsModal={ops.showPlanItemsModal}
          setShowPlanItemsModal={ops.setShowPlanItemsModal}
          selectedPlanForDetails={ops.selectedPlanForDetails}
          showCreateChargeModal={ops.showCreateChargeModal}
          setShowCreateChargeModal={ops.setShowCreateChargeModal}
          createChargeForm={ops.createChargeForm}
          setCreateChargeForm={ops.setCreateChargeForm}
          handleCreateCharge={ops.handleCreateCharge}
          showEvaluateChargeModal={ops.showEvaluateChargeModal}
          setShowEvaluateChargeModal={ops.setShowEvaluateChargeModal}
          selectedChargeToEvaluate={ops.selectedChargeToEvaluate}
          evaluateChargeForm={ops.evaluateChargeForm}
          setEvaluateChargeForm={ops.setEvaluateChargeForm}
          handleEvaluateCharge={ops.handleEvaluateCharge}
          showRegisterAuditModal={ops.showRegisterAuditModal}
          setShowRegisterAuditModal={ops.setShowRegisterAuditModal}
          registerAuditForm={ops.registerAuditForm}
          setRegisterAuditForm={ops.setRegisterAuditForm}
          handleRegisterAudit={ops.handleRegisterAudit}
          showRegularizeAuditModal={ops.showRegularizeAuditModal}
          setShowRegularizeAuditModal={ops.setShowRegularizeAuditModal}
          selectedAuditToRegularize={ops.selectedAuditToRegularize}
          regularizeAuditForm={ops.regularizeAuditForm}
          setRegularizeAuditForm={ops.setRegularizeAuditForm}
          handleRegularizeAudit={ops.handleRegularizeAudit}
        />
      </div>
    </PermissionGuard>
  );
};

export default AdvancedFreightOrdersView;
