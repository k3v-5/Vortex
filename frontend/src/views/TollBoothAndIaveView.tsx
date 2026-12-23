import React, { useEffect } from 'react';
import {
  CreditCard,
  Truck,
  AlertCircle,
  CheckCircle2,
  Plus,
  RefreshCw,
  FileCheck,
  Send,
  Receipt,
  HelpCircle,
  Grid,
} from 'lucide-react';
import { getActiveCompanyId } from '../api/client';
import { PermissionGuard } from '../components/auth/PermissionGuard';
import {
  VortexBlockShell,
  VortexButton,
  VortexTabs, useVortexI18n,
} from '../components/vortex';
import {
  useTollBoothAndIaveState,
  useTollBoothAndIaveOperations,
  useBoothColumns,
  useTransactionColumns,
  useReconciliationColumns,
  useDisputeColumns,
  useLiquidationColumns,
  TollBoothAndIaveSummaryCards,
  TollBoothAndIaveBoothsTab,
  TollBoothAndIaveTransactionsTab,
  TollBoothAndIaveReconciliationsTab,
  TollBoothAndIaveDisputesTab,
  TollBoothAndIaveLiquidationTab,
  TollBoothAndIaveBrowsersTab,
  TollBoothAndIaveBoothAndBatchModals,
  TollBoothAndIaveTransactionAndCfdiModals,
  TollBoothAndIaveDisputeAndLiquidationModals,
} from './tollBoothAndIave';
import { computeVatAmount } from '../utils/fiscalTaxRates';

export interface TollBoothAndIaveViewProps {
  companyId?: number;
}

export const TollBoothAndIaveView: React.FC<TollBoothAndIaveViewProps> = ({
  companyId: initialCompanyId = getActiveCompanyId(),
}) => {
  const { t } = useVortexI18n();
  const activeCompanyId = initialCompanyId || getActiveCompanyId();
  const state = useTollBoothAndIaveState();
  const operations = useTollBoothAndIaveOperations({ state, companyId: activeCompanyId });

  const {
    activeTab,
    setActiveTab,
    activeBrowserKey,
    setActiveBrowserKey,
    loading,
    error,
    setError,
    successMessage,
    setSuccessMessage,
    metrics,
    booths,
    transactions,
    reconciliations,
    disputes,
    tripAssignments,
    auditLogs,
    boothSearch,
    setBoothSearch,
    concessionaireFilter,
    setConcessionaireFilter,
    transactionStatusFilter,
    setTransactionStatusFilter,
    selectedTripFilter,
    setSelectedTripFilter,
    showCreateBoothModal,
    setShowCreateBoothModal,
    showImportBatchModal,
    setShowImportBatchModal,
    batchImportFile,
    setBatchImportFile,
    batchImportError,
    setBatchImportError,
    showAuthorizeModal,
    setShowAuthorizeModal,
    selectedTransactionForAuth,
    setSelectedTransactionForAuth,
    showReconcileCfdiModal,
    setShowReconcileCfdiModal,
    selectedTransactionForCfdi,
    setSelectedTransactionForCfdi,
    showDisputeModal,
    setShowDisputeModal,
    selectedTransactionForDispute,
    setSelectedTransactionForDispute,
    showResolveDisputeModal,
    setShowResolveDisputeModal,
    selectedDisputeForResolve,
    setSelectedDisputeForResolve,
    showAssignLiquidationModal,
    setShowAssignLiquidationModal,
    selectedTransactionForLiquidation,
    setSelectedTransactionForLiquidation,
    newBooth,
    setNewBooth,
    authPayload,
    setAuthPayload,
    cfdiPayload,
    setCfdiPayload,
    disputePayload,
    setDisputePayload,
    resolveDisputePayload,
    setResolveDisputePayload,
    assignLiquidationPayload,
    setAssignLiquidationPayload,
  } = state;

  const {
    loadData,
    handleCreateBooth,
    handleBatchImport,
    handleAuthorize,
    handleReconcileCfdi,
    handleRegisterDispute,
    handleResolveDispute,
    handleAssignLiquidation,
  } = operations;

  useEffect(() => {
    loadData();
  }, [activeCompanyId, boothSearch, concessionaireFilter, transactionStatusFilter, selectedTripFilter]);

  const boothColumns = useBoothColumns();
  const transactionColumns = useTransactionColumns({
    onAuthorize: (tx) => {
      setSelectedTransactionForAuth(tx);
      setShowAuthorizeModal(true);
    },
    onCfdi: (tx) => {
      setSelectedTransactionForCfdi(tx);
      setCfdiPayload((prev) => ({
        ...prev,
        iaveTagTransactionId: tx.id,
        invoicedAmount: tx.debitedAmount,
        taxAmount: computeVatAmount(tx.debitedAmount),
      }));
      setShowReconcileCfdiModal(true);
    },
    onDispute: (tx) => {
      setSelectedTransactionForDispute(tx);
      setDisputePayload((prev) => ({
        ...prev,
        iaveTagTransactionId: tx.id,
        claimedAmount: tx.debitedAmount,
      }));
      setShowDisputeModal(true);
    },
    onLiquidation: (tx) => {
      setSelectedTransactionForLiquidation(tx);
      setAssignLiquidationPayload((prev) => ({
        ...prev,
        iaveTagTransactionId: tx.id,
        amountApplied: tx.debitedAmount,
      }));
      setShowAssignLiquidationModal(true);
    },
  });

  const reconciliationColumns = useReconciliationColumns();
  const disputeColumns = useDisputeColumns({
    onResolveDispute: (d) => {
      setSelectedDisputeForResolve(d);
      setResolveDisputePayload({
        status: 'ApprovedRefund',
        refundedAmount: d.claimedAmount,
        resolutionNotes: 'Reembolso aceptado por concesionaria carretera.',
      });
      setShowResolveDisputeModal(true);
    },
  });
  const liquidationColumns = useLiquidationColumns();

  const tabs = [
    { id: 'booths', label: `Catálogo de Casetas (${booths.length})`, icon: Receipt },
    { id: 'transactions', label: `Transacciones IAVE/PASE (${transactions.length})`, icon: CreditCard },
    { id: 'reconciliations', label: `Conciliación CFDI 4.0 (${reconciliations.length})`, icon: FileCheck },
    { id: 'disputes', label: `Aclaraciones y Disputas (${disputes.length})`, icon: HelpCircle },
    { id: 'liquidation', label: `Liquidación de Viajes (${tripAssignments.length})`, icon: Truck },
    { id: 'browsers', label: 'Consultas y Reportes de Casetas', icon: Grid },
  ];

  return (
    <PermissionGuard screenKey="Master.TollboothmasterManagement">
      <VortexBlockShell
        blockId="blk-tollboothandiave"
        code="MST-17"
        title={t('Conciliación de Casetas de Peaje y Telepeaje IAVE / Pase')}
        subtitle={t('Gobernanza Maestra y Operaciones · Conciliación de Casetas, Discrepancias de Cruces, Facturación Concesionarias CFDI 4.0 y Aclaraciones')}
        businessRulesKey="Master.TollBoothAndIave"
        showBusinessRules={true}
        headerExtra={
          <div className="flex items-center gap-2">
            <VortexButton
              onClick={loadData}
              loading={loading} disabled={loading}
              variant="secondary"
              size="sm"
              icon={RefreshCw}
            />
            <VortexButton
              onClick={() => setShowCreateBoothModal(true)}
              variant="primary"
              size="sm"
              icon={Plus}
            >
              Nueva Caseta
            </VortexButton>
            <VortexButton
              onClick={() => setShowImportBatchModal(true)}
              variant="success"
              size="sm"
              icon={Send}
            >
              Importar EDI/CSV
            </VortexButton>
          </div>
        }
      >
        <div className="p-4 space-y-6">
          {error && (
            <div className="flex items-center gap-3 bg-[var(--vtx-semanticCritBg)] border border-[var(--vtx-semanticCritBorder)] text-[var(--vtx-semanticCritText)] p-4 rounded-xl text-sm">
              <AlertCircle className="w-5 h-5 flex-shrink-0 text-[var(--vtx-semanticCritText)]" />
              <span>{error}</span>
              <VortexButton variant="ghost" size="sm" onClick={() => setError(null)}>✕</VortexButton>
            </div>
          )}

          {successMessage && (
            <div className="flex items-center gap-3 bg-[var(--vtx-semanticOkBg)] border border-[var(--vtx-semanticOkBorder)] text-[var(--vtx-semanticOkText)] p-4 rounded-xl text-sm">
              <CheckCircle2 className="w-5 h-5 flex-shrink-0 text-[var(--vtx-semanticOkText)]" />
              <span>{successMessage}</span>
              <VortexButton variant="ghost" size="sm" onClick={() => setSuccessMessage(null)}>✕</VortexButton>
            </div>
          )}

          <TollBoothAndIaveSummaryCards metrics={metrics} />

          <VortexTabs
            tabs={tabs}
            activeTab={activeTab}
            onChange={(tabId) => setActiveTab(tabId as any)}
          />

          {activeTab === 'booths' && (
            <TollBoothAndIaveBoothsTab
              booths={booths}
              columns={boothColumns}
              boothSearch={boothSearch}
              setBoothSearch={setBoothSearch}
              concessionaireFilter={concessionaireFilter}
              setConcessionaireFilter={setConcessionaireFilter}
            />
          )}

          {activeTab === 'transactions' && (
            <TollBoothAndIaveTransactionsTab
              transactions={transactions}
              columns={transactionColumns}
              transactionStatusFilter={transactionStatusFilter}
              setTransactionStatusFilter={setTransactionStatusFilter}
            />
          )}

          {activeTab === 'reconciliations' && (
            <TollBoothAndIaveReconciliationsTab
              reconciliations={reconciliations}
              columns={reconciliationColumns}
            />
          )}

          {activeTab === 'disputes' && (
            <TollBoothAndIaveDisputesTab
              disputes={disputes}
              columns={disputeColumns}
            />
          )}

          {activeTab === 'liquidation' && (
            <TollBoothAndIaveLiquidationTab
              tripAssignments={tripAssignments}
              columns={liquidationColumns}
              selectedTripFilter={selectedTripFilter}
              setSelectedTripFilter={setSelectedTripFilter}
              auditLogs={auditLogs}
            />
          )}

          {activeTab === 'browsers' && (
            <TollBoothAndIaveBrowsersTab
              activeBrowserKey={activeBrowserKey}
              setActiveBrowserKey={setActiveBrowserKey}
            />
          )}

          <TollBoothAndIaveBoothAndBatchModals
            showCreateBoothModal={showCreateBoothModal}
            setShowCreateBoothModal={setShowCreateBoothModal}
            newBooth={newBooth}
            setNewBooth={setNewBooth}
            handleCreateBooth={handleCreateBooth}
            loading={loading}
            showImportBatchModal={showImportBatchModal}
            setShowImportBatchModal={setShowImportBatchModal}
            batchImportFile={batchImportFile}
            setBatchImportFile={setBatchImportFile}
            batchImportError={batchImportError}
            setBatchImportError={setBatchImportError}
            handleBatchImport={handleBatchImport}
          />

          <TollBoothAndIaveTransactionAndCfdiModals
            showAuthorizeModal={showAuthorizeModal}
            setShowAuthorizeModal={setShowAuthorizeModal}
            selectedTransactionForAuth={selectedTransactionForAuth}
            authPayload={authPayload}
            setAuthPayload={setAuthPayload}
            handleAuthorize={handleAuthorize}
            loading={loading}
            showReconcileCfdiModal={showReconcileCfdiModal}
            setShowReconcileCfdiModal={setShowReconcileCfdiModal}
            selectedTransactionForCfdi={selectedTransactionForCfdi}
            cfdiPayload={cfdiPayload}
            setCfdiPayload={setCfdiPayload}
            handleReconcileCfdi={handleReconcileCfdi}
          />

          <TollBoothAndIaveDisputeAndLiquidationModals
            showDisputeModal={showDisputeModal}
            setShowDisputeModal={setShowDisputeModal}
            selectedTransactionForDispute={selectedTransactionForDispute}
            disputePayload={disputePayload}
            setDisputePayload={setDisputePayload}
            handleRegisterDispute={handleRegisterDispute}
            showResolveDisputeModal={showResolveDisputeModal}
            setShowResolveDisputeModal={setShowResolveDisputeModal}
            selectedDisputeForResolve={selectedDisputeForResolve}
            resolveDisputePayload={resolveDisputePayload}
            setResolveDisputePayload={setResolveDisputePayload}
            handleResolveDispute={handleResolveDispute}
            showAssignLiquidationModal={showAssignLiquidationModal}
            setShowAssignLiquidationModal={setShowAssignLiquidationModal}
            selectedTransactionForLiquidation={selectedTransactionForLiquidation}
            assignLiquidationPayload={assignLiquidationPayload}
            setAssignLiquidationPayload={setAssignLiquidationPayload}
            handleAssignLiquidation={handleAssignLiquidation}
            loading={loading}
          />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};
