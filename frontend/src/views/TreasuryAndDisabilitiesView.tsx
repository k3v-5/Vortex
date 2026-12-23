import React from 'react';
import {
  VortexButton,
  VortexTabs,
  VortexErrorState, useVortexI18n,
} from '../components/vortex';
import { PermissionGuard } from '../components/auth/PermissionGuard';
import {
  Landmark,
  Scale,
  TrendingUp,
  FileCode2,
  Stethoscope,
  RefreshCw,
  CheckCircle2,
} from 'lucide-react';
import {
  useTreasuryAndDisabilitiesState,
  useTreasuryAndDisabilitiesOperations,
  TreasuryAndDisabilitiesSummaryCards,
  TreasuryAndDisabilitiesAccountsTab,
  TreasuryAndDisabilitiesOtherTabs,
  TreasuryAndDisabilitiesAccountAndMovementModals,
  TreasuryAndDisabilitiesBatchAndBudgetModals,
  TreasuryAndDisabilitiesLayoutAndDisabilityModals,
} from './treasuryAndDisabilities';

export const TreasuryAndDisabilitiesView: React.FC = () => {
  const { t: vt } = useVortexI18n();
  const state = useTreasuryAndDisabilitiesState();
  const operations = useTreasuryAndDisabilitiesOperations(state);

  const {
    activeTab,
    setActiveTab,
    loading,
    kpis,
    accounts,
    selectedAccountId,
    movements,
    loadingMovements,
    reconciliationBatches,
    cashFlowBudgets,
    layouts,
    disabilities,
    showCreateAccountModal,
    setShowCreateAccountModal,
    showTransferModal,
    setShowTransferModal,
    showNewMovementModal,
    setShowNewMovementModal,
    showCreateBatchModal,
    setShowCreateBatchModal,
    showApproveBatchModal,
    setShowApproveBatchModal,
    setSelectedBatchId,
    showCashFlowModal,
    setShowCashFlowModal,
    showGenerateLayoutModal,
    setShowGenerateLayoutModal,
    showDisperseLayoutModal,
    setShowDisperseLayoutModal,
    setSelectedLayoutId,
    showRegisterDisabilityModal,
    setShowRegisterDisabilityModal,
    showSuaModal,
    setShowSuaModal,
    setSelectedDisabilityId,
    createAccountForm,
    setCreateAccountForm,
    transferForm,
    setTransferForm,
    movementForm,
    setMovementForm,
    batchForm,
    setBatchForm,
    approveBatchForm,
    setApproveBatchForm,
    cashFlowForm,
    setCashFlowForm,
    layoutForm,
    setLayoutForm,
    disperseLayoutForm,
    setDisperseLayoutForm,
    disabilityForm,
    setDisabilityForm,
    suaForm,
    setSuaForm,
    actionMessage,
    setActionMessage,
  } = state;

  const {
    loadInitialData,
    handleAccountSelect,
    handleCreateAccount,
    handleTransfer,
    handleNewMovement,
    handleCreateBatch,
    handleApproveBatch,
    handleUpsertCashFlow,
    handleGenerateLayout,
    handleDisperseLayout,
    handleRegisterDisability,
    handleRegisterSua,
  } = operations;

  return (
    <PermissionGuard screenKey="Treasury.WorkermedicaldisabilityV2Management">
      <div className="space-y-6">
        <div className="flex flex-col md:flex-row md:items-center md:justify-between gap-4">
          <div>
            <h1 className="text-2xl font-bold tracking-tight text-[var(--vtx-textPrimary)]">
              Tesorería, Conciliación Bancaria & Incapacidades
            </h1>
            <p className="text-sm text-[var(--vtx-textSecondary)] mt-1">
              Gestión centralizada de cuentas bancarias corporativas, traspasos interbancarios, conciliación manual, flujo de efectivo y dictámenes médicos IMSS.
            </p>
          </div>
          <div className="flex items-center gap-2">
            <VortexButton
              variant="secondary"
              size="sm"
              icon={RefreshCw}
              onClick={loadInitialData}
              loading={loading} disabled={loading}
            >
              
              {vt('Actualizar')}
            </VortexButton>
          </div>
        </div>

        {actionMessage && actionMessage.isError ? (
          <VortexErrorState
            title={vt('Error en Tesorería y Conciliación')}
            message={actionMessage.text}
            onRetry={loadInitialData}
          />
        ) : actionMessage ? (
          <div className="p-4 rounded-lg flex items-center justify-between text-sm bg-[var(--vtx-semanticOkBg)] border border-[var(--vtx-semanticOkBorder)] text-[var(--vtx-semanticOkText)]">
            <div className="flex items-center gap-2">
              <CheckCircle2 className="w-5 h-5" />
              <span>{actionMessage.text}</span>
            </div>
            <VortexButton
              variant="ghost"
              size="xs"
              onClick={() => setActionMessage(null)}
            >
              
              {vt('Cerrar')}
            </VortexButton>
          </div>
        ) : null}

        <TreasuryAndDisabilitiesSummaryCards
          kpis={kpis}
          accountsCount={accounts.length}
          disabilitiesCount={disabilities.length}
        />

        <VortexTabs
          tabs={[
            { id: 'accounts', label: 'Cuentas & Movimientos', icon: Landmark },
            { id: 'reconciliation', label: 'Conciliación Bancaria Manual', icon: Scale },
            { id: 'cashFlow', label: 'Flujo de Efectivo', icon: TrendingUp },
            { id: 'layouts', label: 'Layouts de Dispersión', icon: FileCode2 },
            { id: 'disabilities', label: 'Incapacidades Médicas IMSS', icon: Stethoscope },
          ]}
          activeTab={activeTab}
          onChange={(t: string) => setActiveTab(t as any)}
        />

        {activeTab === 'accounts' ? (
          <TreasuryAndDisabilitiesAccountsTab
            accounts={accounts}
            selectedAccountId={selectedAccountId}
            movements={movements}
            loadingMovements={loadingMovements}
            onAccountSelect={handleAccountSelect}
            onNewAccount={() => setShowCreateAccountModal(true)}
            onTransfer={() => {
              if (accounts.length >= 2) {
                setTransferForm((prev) => ({
                  ...prev,
                  sourceAccountId: accounts[0].id,
                  destinationAccountId: accounts[1].id,
                }));
              }
              setShowTransferModal(true);
            }}
            onNewMovement={() => {
              if (selectedAccountId) {
                setMovementForm((prev) => ({ ...prev, corporateBankAccountId: selectedAccountId }));
              }
              setShowNewMovementModal(true);
            }}
          />
        ) : (
          <TreasuryAndDisabilitiesOtherTabs
            activeTab={activeTab}
            reconciliationBatches={reconciliationBatches}
            cashFlowBudgets={cashFlowBudgets}
            layouts={layouts}
            disabilities={disabilities}
            onOpenCreateBatch={() => {
              if (accounts.length > 0) {
                setBatchForm((prev) => ({ ...prev, corporateBankAccountId: accounts[0].id }));
              }
              setShowCreateBatchModal(true);
            }}
            onOpenApproveBatch={(batchId) => {
              setSelectedBatchId(batchId);
              setShowApproveBatchModal(true);
            }}
            onOpenCashFlow={() => setShowCashFlowModal(true)}
            onOpenGenerateLayout={() => {
              if (accounts.length > 0) {
                setLayoutForm((prev) => ({
                  ...prev,
                  corporateBankAccountId: accounts[0].id,
                  movementIds: movements.slice(0, 5).map((m) => m.id),
                }));
              }
              setShowGenerateLayoutModal(true);
            }}
            onOpenDisperseLayout={(layoutId) => {
              setSelectedLayoutId(layoutId);
              setDisperseLayoutForm((prev) => ({ ...prev, layoutBatchId: layoutId }));
              setShowDisperseLayoutModal(true);
            }}
            onOpenRegisterDisability={() => setShowRegisterDisabilityModal(true)}
            onOpenRegisterSua={(disabilityId) => {
              setSelectedDisabilityId(disabilityId);
              setSuaForm((prev) => ({ ...prev, disabilityId }));
              setShowSuaModal(true);
            }}
          />
        )}

        <TreasuryAndDisabilitiesAccountAndMovementModals
          accounts={accounts}
          showCreateAccountModal={showCreateAccountModal}
          onCloseCreateAccountModal={() => setShowCreateAccountModal(false)}
          createAccountForm={createAccountForm}
          setCreateAccountForm={setCreateAccountForm}
          handleCreateAccount={handleCreateAccount}
          showTransferModal={showTransferModal}
          onCloseTransferModal={() => setShowTransferModal(false)}
          transferForm={transferForm}
          setTransferForm={setTransferForm}
          handleTransfer={handleTransfer}
          showNewMovementModal={showNewMovementModal}
          onCloseNewMovementModal={() => setShowNewMovementModal(false)}
          movementForm={movementForm}
          setMovementForm={setMovementForm}
          handleNewMovement={handleNewMovement}
        />

        <TreasuryAndDisabilitiesBatchAndBudgetModals
          accounts={accounts}
          showCreateBatchModal={showCreateBatchModal}
          onCloseCreateBatchModal={() => setShowCreateBatchModal(false)}
          batchForm={batchForm}
          setBatchForm={setBatchForm}
          handleCreateBatch={handleCreateBatch}
          showApproveBatchModal={showApproveBatchModal}
          onCloseApproveBatchModal={() => setShowApproveBatchModal(false)}
          approveBatchForm={approveBatchForm}
          setApproveBatchForm={setApproveBatchForm}
          handleApproveBatch={handleApproveBatch}
          showCashFlowModal={showCashFlowModal}
          onCloseCashFlowModal={() => setShowCashFlowModal(false)}
          cashFlowForm={cashFlowForm}
          setCashFlowForm={setCashFlowForm}
          handleUpsertCashFlow={handleUpsertCashFlow}
        />

        <TreasuryAndDisabilitiesLayoutAndDisabilityModals
          accounts={accounts}
          showGenerateLayoutModal={showGenerateLayoutModal}
          onCloseGenerateLayoutModal={() => setShowGenerateLayoutModal(false)}
          layoutForm={layoutForm}
          setLayoutForm={setLayoutForm}
          handleGenerateLayout={handleGenerateLayout}
          showDisperseLayoutModal={showDisperseLayoutModal}
          onCloseDisperseLayoutModal={() => setShowDisperseLayoutModal(false)}
          disperseLayoutForm={disperseLayoutForm}
          setDisperseLayoutForm={setDisperseLayoutForm}
          handleDisperseLayout={handleDisperseLayout}
          showRegisterDisabilityModal={showRegisterDisabilityModal}
          onCloseRegisterDisabilityModal={() => setShowRegisterDisabilityModal(false)}
          disabilityForm={disabilityForm}
          setDisabilityForm={setDisabilityForm}
          handleRegisterDisability={handleRegisterDisability}
          showSuaModal={showSuaModal}
          onCloseSuaModal={() => setShowSuaModal(false)}
          suaForm={suaForm}
          setSuaForm={setSuaForm}
          handleRegisterSua={handleRegisterSua}
        />
      </div>
    </PermissionGuard>
  );
};

export default TreasuryAndDisabilitiesView;
