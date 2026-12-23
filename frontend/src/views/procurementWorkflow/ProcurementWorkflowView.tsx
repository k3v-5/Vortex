import React, { useState } from 'react';
import { RefreshCw, Receipt, Layers, Plus, Building } from 'lucide-react';
import {
  VortexButton,
  VortexBlockShell,
  VortexSelect,
  VortexErrorState,
 useVortexI18n, } from '../../components/vortex';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import type { ProcurementWorkflowTabId, ProcurementWorkflowViewProps } from './types';
import { useProcurementWorkflowData } from './useProcurementWorkflowData';
import { useProcurementWorkflowOperations } from './useProcurementWorkflowOperations';
import { ProcurementSummaryCards } from './ProcurementSummaryCards';
import { ProcurementWorkflowTabs } from './ProcurementWorkflowTabs';
import { ProcurementModals } from './ProcurementModals';

export const ProcurementWorkflowView: React.FC<ProcurementWorkflowViewProps> = ({
  companyId: propCompanyId,
}) => {
  const { t } = useVortexI18n();
  const [activeTab, setActiveTab] = useState<ProcurementWorkflowTabId>('orders');

  const {
    selectedCompanyId,
    setSelectedCompanyId,
    companyOptions,
    isPlatformOwner,
    loading,
    error,
    setError,
    kpis,
    orders,
    invoices,
    payments,
    priceLists,
    warrantyProviders,
    bankAccounts,
    searchTerm,
    setSearchTerm,
    loadData,
  } = useProcurementWorkflowData(propCompanyId);

  const ops = useProcurementWorkflowOperations({
    selectedCompanyId,
    loadData,
    setError,
  });

  return (
    <PermissionGuard screenKey="Fleet.ProcurementWorkflowManagement">
      <VortexBlockShell
        blockId="blk-procurementworkflow"
        code="PUR-08"
        title={t('Ciclo Integral de Compras y Abastecimiento')}
        subtitle={t('Gestión corporativa de órdenes de compra, autorización escalonada por monto, facturas SAT y programación de pagos')}
        businessRulesKey="Procurement.Workflow"
        headerExtra={
          <div className="flex items-center gap-3 flex-wrap">
            {isPlatformOwner ? (
              <div className="w-80">
                <VortexSelect
                  size="sm"
                  value={String(selectedCompanyId)}
                  onChange={(val) => setSelectedCompanyId(Number(val))}
                  options={companyOptions}
                />
              </div>
            ) : (
              <div className="flex items-center gap-2 px-3 py-1.5 rounded-xl border text-xs bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderStrong)]">
                <Building className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
                <span className="font-semibold text-[var(--vtx-textPrimary)]">
                  {companyOptions.find((c) => c.value === String(selectedCompanyId))?.label || `Empresa ${selectedCompanyId}`}
                </span>
              </div>
            )}

            <VortexButton
              variant="secondary"
              size="sm"
              onClick={loadData}
              icon={RefreshCw}
            >
              
              {t('Refrescar')}
            </VortexButton>
            <VortexButton
              variant="secondary"
              size="sm"
              onClick={() => ops.setIsInvoiceModalOpen(true)}
              icon={Receipt}
            >
              Recepción Factura
            </VortexButton>
            <VortexButton
              variant="secondary"
              size="sm"
              onClick={() => ops.setIsPriceListModalOpen(true)}
              icon={Layers}
            >
              Nueva Lista Precios
            </VortexButton>
            <VortexButton
              variant="primary"
              size="sm"
              onClick={() => ops.setIsOrderModalOpen(true)}
              icon={Plus}
            >
              Nueva Orden de Compra
            </VortexButton>
          </div>
        }
      >
        <div className="p-4 space-y-6">
          {error && (
            <VortexErrorState
              title={t('Error en Ciclo de Compras')}
              message={error}
              onRetry={loadData}
            />
          )}

          <ProcurementSummaryCards kpis={kpis} />

          <ProcurementWorkflowTabs
            activeTab={activeTab}
            setActiveTab={setActiveTab}
            loading={loading}
            orders={orders}
            invoices={invoices}
            payments={payments}
            priceLists={priceLists}
            warrantyProviders={warrantyProviders}
            companyId={selectedCompanyId}
            searchTerm={searchTerm}
            setSearchTerm={setSearchTerm}
            onOpenApproval={(order) => {
              ops.setSelectedOrder(order);
              ops.setIsApprovalModalOpen(true);
            }}
            onConfirmPayment={ops.handleConfirmPayment}
            onOpenWarrantyModal={() => ops.setIsWarrantyModalOpen(true)}
          />

          <ProcurementModals ops={ops} bankAccounts={bankAccounts} />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};

export default ProcurementWorkflowView;
