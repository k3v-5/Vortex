import React, { useState, useMemo } from 'react';
import {
  Warehouse,
  RefreshCw,
} from 'lucide-react';
import { useAuth } from '../../contexts/AuthContext';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import {
  VortexButton,
  VortexTabs,
  VortexSelect,
  VortexErrorState,
 useVortexI18n, } from '../../components/vortex';
import { AdvancedInventoryViewProps, AdvancedInventoryTabId } from './types';
import {
  createAuditColumns,
  createTransferColumns,
  ureaColumns,
  criticalItemsColumns,
  kitColumns,
} from './advancedInventoryColumns';
import { AdvancedInventorySummaryCards } from './AdvancedInventorySummaryCards';
import { useAdvancedInventoryData } from './useAdvancedInventoryData';
import { useAdvancedInventoryOperations } from './useAdvancedInventoryOperations';
import { AdvancedInventoryTabsContent } from './AdvancedInventoryTabsContent';
import { AdvancedInventoryModals } from './AdvancedInventoryModals';

export const AdvancedInventoryView: React.FC<AdvancedInventoryViewProps> = ({
  companyId,
}) => {
  const { t } = useVortexI18n();
  const { activeCompanyId, availableCompanies, switchCompany } = useAuth();
  const selectedCompanyId = companyId ?? activeCompanyId;

  const [activeTab, setActiveTab] = useState<AdvancedInventoryTabId>('audits');

  const {
    kpis,
    audits,
    transfers,
    ureaDispersions,
    valuations,
    criticalItems,
    kits,
    selectedAuditForDetails,
    setSelectedAuditForDetails,
    auditDetails,
    isLoadingKpis,
    isLoadingData,
    errorMessage,
    setErrorMessage,
    successMessage,
    setSuccessMessage,
    loadKpis,
    loadTabData,
    handleInspectAudit,
  } = useAdvancedInventoryData(selectedCompanyId, activeTab);

  const operations = useAdvancedInventoryOperations({
    selectedCompanyId,
    setSuccessMessage,
    setErrorMessage,
    loadTabData,
    loadKpis,
    selectedAuditForDetails,
    handleInspectAudit,
  });

  const companySelectOptions = useMemo(() => {
    return availableCompanies.map((c) => ({
      value: String(c.id),
      label: `${c.id} - ${c.name}`,
    }));
  }, [availableCompanies]);

  const auditCols = useMemo(
    () =>
      createAuditColumns({
        onInspectAudit: handleInspectAudit,
        onAddCount: operations.openCountModalForAudit,
        onReconcileAudit: operations.handleReconcileAudit,
        onApplyAdjustment: operations.handleApplyAdjustment,
      }),
    [handleInspectAudit, operations]
  );

  const transferCols = useMemo(
    () =>
      createTransferColumns({
        onConfirmReceive: operations.openReceiveModalForTransfer,
      }),
    [operations]
  );

  const tabs = [
    { id: 'audits', label: 'Inventario Físico / Cíclico' },
    { id: 'transfers', label: 'Traspasos Inter-Almacén' },
    { id: 'urea', label: 'Urea Líquida (AdBlue)' },
    { id: 'valuation', label: 'Valuación & Críticos' },
    { id: 'kits', label: 'Kits de Refacciones' },
    { id: 'reorder-sim', label: 'Simulador Reorden' },
    { id: 'browsers', label: 'Reportes y Consultas de Almacén' },
  ];

  return (
    <PermissionGuard screenKey="Master.AdvancedinventoryphysicalauditBrowser">
      <div className="p-6 space-y-6 bg-[var(--vtx-bgCanvas)] min-h-screen text-[var(--vtx-textPrimary)]">
        <div className="flex flex-col sm:flex-row items-start sm:items-center justify-between gap-4 border-b border-[var(--vtx-borderDefault)] pb-5">
          <div>
            <div className="flex items-center gap-3">
              <Warehouse className="w-8 h-8 text-[var(--vtx-accentPrimary)]" />
              <h1 className="text-2xl font-bold tracking-tight">
                Almacenes Avanzados, Inventario Físico & Traspasos
              </h1>
            </div>
            <p className="text-sm text-[var(--vtx-textMuted)] mt-1">
              Control de inventarios físicos y cíclicos, traspasos inter-almacén, dispensación de Urea Euro 5/6, valuación de stock (CPP/PEPS) y kits de refacciones.
            </p>
          </div>

          <div className="flex items-center gap-3 flex-wrap">
            {companySelectOptions.length > 0 && (
              <div className="w-72">
                <VortexSelect
                  size="sm"
                  value={String(selectedCompanyId)}
                  onChange={(val) => switchCompany(Number(val))}
                  options={companySelectOptions}
                />
              </div>
            )}

            <VortexButton
              variant="secondary"
              size="sm"
              onClick={() => {
                loadKpis();
                loadTabData();
              }}
              loading={isLoadingKpis || isLoadingData}
            >
              <RefreshCw className="w-4 h-4 mr-1.5" />  {t('Refrescar')}
            </VortexButton>
          </div>
        </div>

        {successMessage && (
          <div className="p-4 rounded-lg bg-[var(--vtx-semanticOkBg)] border border-[var(--vtx-semanticOkBorder)] text-[var(--vtx-semanticOkText)] text-sm flex items-center justify-between">
            <span>{successMessage}</span>
            <VortexButton variant="ghost" size="xs" onClick={() => setSuccessMessage(null)}>✕</VortexButton>
          </div>
        )}

        {errorMessage && (
          <VortexErrorState
            title={t('Error en Almacén e Inventarios Avanzados')}
            message={errorMessage}
            onRetry={() => {
              loadKpis();
              loadTabData();
            }}
          />
        )}

        <AdvancedInventorySummaryCards kpis={kpis} isLoading={isLoadingKpis} />

        <VortexTabs
          tabs={tabs}
          activeTab={activeTab}
          onChange={(tabId) => {
            setActiveTab(tabId as AdvancedInventoryTabId);
            setSelectedAuditForDetails(null);
          }}
        />

        <AdvancedInventoryTabsContent
          activeTab={activeTab}
          selectedCompanyId={selectedCompanyId}
          isLoadingData={isLoadingData}
          isSubmitting={operations.isSubmitting}
          audits={audits}
          auditColumns={auditCols}
          selectedAuditForDetails={selectedAuditForDetails}
          setSelectedAuditForDetails={setSelectedAuditForDetails}
          auditDetails={auditDetails}
          onOpenAuditModal={() => operations.setIsAuditModalOpen(true)}
          transfers={transfers}
          transferColumns={transferCols}
          onOpenTransferModal={() => operations.setIsTransferModalOpen(true)}
          ureaDispersions={ureaDispersions}
          ureaColumns={ureaColumns}
          onOpenUreaModal={() => operations.setIsUreaModalOpen(true)}
          valuations={valuations}
          criticalItems={criticalItems}
          criticalItemsColumns={criticalItemsColumns}
          onOpenValuationModal={() => operations.setIsValuationModalOpen(true)}
          kits={kits}
          kitColumns={kitColumns}
          onOpenKitModal={() => operations.setIsKitModalOpen(true)}
          simCurrentStock={operations.simCurrentStock}
          setSimCurrentStock={operations.setSimCurrentStock}
          simMinStock={operations.simMinStock}
          setSimMinStock={operations.setSimMinStock}
          simMaxStock={operations.simMaxStock}
          setSimMaxStock={operations.setSimMaxStock}
          simDailyConsumption={operations.simDailyConsumption}
          setSimDailyConsumption={operations.setSimDailyConsumption}
          simLeadTimeDays={operations.simLeadTimeDays}
          setSimLeadTimeDays={operations.setSimLeadTimeDays}
          simResult={operations.simResult}
          handleSimulateReorder={operations.handleSimulateReorder}
          activeBrowserKey={operations.activeBrowserKey}
          setActiveBrowserKey={operations.setActiveBrowserKey}
        />

        <AdvancedInventoryModals
          selectedCompanyId={selectedCompanyId}
          isSubmitting={operations.isSubmitting}
          modalError={operations.modalError}
          onClearError={operations.clearModalError}
          isAuditModalOpen={operations.isAuditModalOpen}
          setIsAuditModalOpen={operations.setIsAuditModalOpen}
          auditForm={operations.auditForm}
          setAuditForm={operations.setAuditForm}
          handleCreateAudit={operations.handleCreateAudit}
          isCountModalOpen={operations.isCountModalOpen}
          setIsCountModalOpen={operations.setIsCountModalOpen}
          countForm={operations.countForm}
          setCountForm={operations.setCountForm}
          handleRecordCount={operations.handleRecordCount}
          isTransferModalOpen={operations.isTransferModalOpen}
          setIsTransferModalOpen={operations.setIsTransferModalOpen}
          transferForm={operations.transferForm}
          setTransferForm={operations.setTransferForm}
          handleCreateTransfer={operations.handleCreateTransfer}
          isReceiveModalOpen={operations.isReceiveModalOpen}
          setIsReceiveModalOpen={operations.setIsReceiveModalOpen}
          selectedTransferToReceive={operations.selectedTransferToReceive}
          receiveQuantity={operations.receiveQuantity}
          setReceiveQuantity={operations.setReceiveQuantity}
          handleReceiveTransfer={operations.handleReceiveTransfer}
          isUreaModalOpen={operations.isUreaModalOpen}
          setIsUreaModalOpen={operations.setIsUreaModalOpen}
          ureaForm={operations.ureaForm}
          setUreaForm={operations.setUreaForm}
          handleDispatchUrea={operations.handleDispatchUrea}
          isValuationModalOpen={operations.isValuationModalOpen}
          setIsValuationModalOpen={operations.setIsValuationModalOpen}
          valuationForm={operations.valuationForm}
          setValuationForm={operations.setValuationForm}
          handleRunValuation={operations.handleRunValuation}
          isKitModalOpen={operations.isKitModalOpen}
          setIsKitModalOpen={operations.setIsKitModalOpen}
          kitForm={operations.kitForm}
          setKitForm={operations.setKitForm}
          handleCreateKit={operations.handleCreateKit}
        />
      </div>
    </PermissionGuard>
  );
};
