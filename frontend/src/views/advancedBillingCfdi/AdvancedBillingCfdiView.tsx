import React from 'react';
import { Building, RefreshCw, Plus } from 'lucide-react';
import {
  VortexBlockShell,
  VortexButton,
  VortexSelect,
  VortexErrorState,
 useVortexI18n, } from '../../components/vortex';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import type { AdvancedBillingCfdiViewProps } from './types';
import { useAdvancedBillingData } from './useAdvancedBillingData';
import { useAdvancedBillingOperations } from './useAdvancedBillingOperations';
import { AdvancedBillingSummaryCards } from './AdvancedBillingSummaryCards';
import { AdvancedBillingTabs } from './AdvancedBillingTabs';
import { AdvancedBillingModals } from './AdvancedBillingModals';

export const AdvancedBillingCfdiView: React.FC<AdvancedBillingCfdiViewProps> = ({
  companyId: initialCompanyId,
}) => {
  const { t } = useVortexI18n();
  const data = useAdvancedBillingData(initialCompanyId);
  const ops = useAdvancedBillingOperations({ loadData: data.loadData });

  return (
    <PermissionGuard screenKey="Billing.AdvancedBillingCfdiManagement">
      <VortexBlockShell
        blockId="blk-advancedbillingcfdi"
        code="BIL-01"
        title={t('Facturación Electrónica CFDI 4.0 y Bóveda Fiscal')}
        subtitle={t('Facturación y Cumplimiento Fiscal · Timbrado SAT CFDI 4.0, Retención 4% LIVA, Prefacturación y Cancelaciones')}
        businessRulesKey="Billing.AdvancedBillingCfdi"
        showBusinessRules={true}
        headerExtra={
          <div className="flex flex-wrap items-center gap-3">
            {data.isPlatformOwner ? (
              <div className="w-80">
                <VortexSelect
                  size="sm"
                  value={data.selectedCompanyId}
                  onChange={(val) => data.handleCompanyChange(Number(val))}
                  options={data.companyOptions}
                />
              </div>
            ) : (
              <div className="flex items-center gap-2 px-3 py-1.5 rounded-xl border text-xs bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderStrong)]">
                <Building className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
                <span className="font-semibold text-[var(--vtx-textPrimary)]">
                  {data.companyOptions.find((c) => c.value === data.selectedCompanyId)?.label ||
                    `Empresa ${data.selectedCompanyId}`}
                </span>
              </div>
            )}

            <VortexButton
              variant="secondary"
              size="sm"
              onClick={data.loadData}
              loading={data.isLoading} disabled={data.isLoading}
              icon={RefreshCw}
            >
              
              {t('Actualizar')}
            </VortexButton>

            <VortexButton
              variant="primary"
              size="sm"
              onClick={() => ops.setIsNewInvoiceModalOpen(true)}
              icon={Plus}
            >
              Nueva Prefactura
            </VortexButton>
          </div>
        }
      >
        <div className="p-4 space-y-6">
          {data.error && (
            <VortexErrorState
              title={t('Error en Facturación CFDI 4.0')}
              message={data.error}
              onRetry={data.loadData}
            />
          )}

          {ops.actionMessage && (
            <div
              className={`fixed bottom-6 right-6 z-50 px-4 py-3 rounded-lg border shadow-xl text-sm font-medium transition-all ${
                ops.actionMessage.type === 'success'
                  ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border-[var(--vtx-semanticOkBorder)]'
                  : ops.actionMessage.type === 'error'
                  ? 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border-[var(--vtx-semanticCritBorder)]'
                  : 'bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] border-[var(--vtx-semanticCryoBorder)]'
              }`}
            >
              {ops.actionMessage.text}
            </div>
          )}

          <AdvancedBillingSummaryCards kpis={data.kpis} />

          <AdvancedBillingTabs
            activeTab={data.activeTab}
            setActiveTab={data.setActiveTab}
            isLoading={data.isLoading}
            searchFilter={data.searchFilter}
            setSearchFilter={data.setSearchFilter}
            statusFilter={data.statusFilter}
            setStatusFilter={data.setStatusFilter}
            filteredInvoices={data.filteredInvoices}
            pendingOrders={data.pendingOrders}
            vaultDocs={data.vaultDocs}
            cancellations={data.cancellations}
            conceptGroups={data.conceptGroups}
            clientFrequencies={data.clientFrequencies}
            setIsUploadVaultModalOpen={ops.setIsUploadVaultModalOpen}
            setIsNewGroupModalOpen={ops.setIsNewGroupModalOpen}
            setIsNewFrequencyModalOpen={ops.setIsNewFrequencyModalOpen}
            onStampInvoice={ops.handleStampInvoice}
            onOpenAddOrdersModal={ops.handleOpenAddOrdersModal}
            onReleaseInvoice={ops.handleReleaseInvoice}
            onOpenCancelModal={ops.handleOpenCancelModal}
          />

          <AdvancedBillingModals
            isNewInvoiceModalOpen={ops.isNewInvoiceModalOpen}
            setIsNewInvoiceModalOpen={ops.setIsNewInvoiceModalOpen}
            invoiceForm={ops.invoiceForm}
            setInvoiceForm={ops.setInvoiceForm}
            handleCreateInvoice={ops.handleCreateInvoice}
            isCancelModalOpen={ops.isCancelModalOpen}
            setIsCancelModalOpen={ops.setIsCancelModalOpen}
            cancelForm={ops.cancelForm}
            setCancelForm={ops.setCancelForm}
            handleCancelInvoice={ops.handleCancelInvoice}
            isAddOrdersModalOpen={ops.isAddOrdersModalOpen}
            setIsAddOrdersModalOpen={ops.setIsAddOrdersModalOpen}
            orderIdsToAdd={ops.orderIdsToAdd}
            setOrderIdsToAdd={ops.setOrderIdsToAdd}
            handleAddOrders={ops.handleAddOrders}
            isUploadVaultModalOpen={ops.isUploadVaultModalOpen}
            setIsUploadVaultModalOpen={ops.setIsUploadVaultModalOpen}
            vaultForm={ops.vaultForm}
            setVaultForm={ops.setVaultForm}
            handleUploadVault={ops.handleUploadVault}
            isNewGroupModalOpen={ops.isNewGroupModalOpen}
            setIsNewGroupModalOpen={ops.setIsNewGroupModalOpen}
            groupForm={ops.groupForm}
            setGroupForm={ops.setGroupForm}
            handleCreateGroup={ops.handleCreateGroup}
            isNewFrequencyModalOpen={ops.isNewFrequencyModalOpen}
            setIsNewFrequencyModalOpen={ops.setIsNewFrequencyModalOpen}
            frequencyForm={ops.frequencyForm}
            setFrequencyForm={ops.setFrequencyForm}
            handleSetFrequency={ops.handleSetFrequency}
          />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};
