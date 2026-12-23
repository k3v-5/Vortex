import { useState } from 'react';
import { Landmark, CreditCard, ArrowRightLeft, Scale, Users } from 'lucide-react';
import { useAuth } from '../../contexts/AuthContext';
import {
  VortexBlockShell,
  VortexTabs,
  VortexSelect,
  VortexSpinner,
  VortexErrorState,
 useVortexI18n, } from '../../components/vortex';
import { BankingTab, BankingAndReconciliationViewProps } from './types';
import { useBankingData } from './useBankingData';
import { useBankingOperations } from './useBankingOperations';
import { BankingSummaryCards } from './BankingSummaryCards';
import { BankingAccountsAndMovementsTab } from './BankingAccountsAndMovementsTab';
import { BankingTransfersAndBeneficiariesTab } from './BankingTransfersAndBeneficiariesTab';
import { BankingReconciliationTab } from './BankingReconciliationTab';
import { BankingModals } from './BankingModals';

export const BankingAndReconciliationView = ({ companyId }: BankingAndReconciliationViewProps) => {
  const { t } = useVortexI18n();
  const { user, availableCompanies } = useAuth();
  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
    user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );
  const [activeTab, setActiveTab] = useState<BankingTab>('accounts');

  const {
    selectedCompanyId,
    handleCompanyChange,
    loading,
    error,
    searchTerm,
    setSearchTerm,
    kpis,
    institutions,
    accounts,
    movements,
    transfers,
    periods,
    beneficiaries,
    selectedPeriod,
    statementItems,
    setStatementItems,
    handleSelectPeriod,
    loadData,
  } = useBankingData(companyId);

  const ops = useBankingOperations(selectedCompanyId, selectedPeriod, loadData, setStatementItems);

  const companySelectOptions = (availableCompanies || []).map((c) => ({
    value: c.id.toString(),
    label: `${c.id} - ${c.name}`,
  }));

  const activeCompanyName = availableCompanies?.find((c) => c.id === selectedCompanyId)?.name || `Empresa ${selectedCompanyId}`;

  const tabs = [
    { id: 'accounts', label: 'Cuentas Bancarias', icon: Landmark },
    { id: 'movements', label: 'Movimientos & Libro Mayor', icon: CreditCard },
    { id: 'transfers', label: 'Traspasos Interbancarios', icon: ArrowRightLeft },
    { id: 'reconciliation', label: 'Conciliación Bancaria SAT', icon: Scale },
    { id: 'beneficiaries', label: 'Cuentas Beneficiarios', icon: Users },
  ];

  return (
    <VortexBlockShell
      blockId="blk-bankingandreconciliation"
      code="TRZ-01"
      title="Tesorería, Cuentas & Conciliación Bancaria"
      subtitle={t('Control de cuentas bancarias corporativas, traspasos interbancarios y conciliación de extractos SAT')}
      headerExtra={
        <div className="flex items-center gap-3">
          {isPlatformOwner ? (
            <div className="w-80">
              <VortexSelect
                options={companySelectOptions}
                value={selectedCompanyId.toString()}
                onChange={(val) => handleCompanyChange(parseInt(val, 10) || 1)}
                size="sm"
              />
            </div>
          ) : (
            <div className="px-3 py-1 rounded-lg border border-[var(--vtx-borderStrong)] bg-[var(--vtx-bgElevated)] text-xs text-[var(--vtx-textSecondary)] font-semibold flex items-center gap-2">
              <span className="w-2 h-2 rounded-full bg-[var(--vtx-accentPrimary)]" />
              <span>{activeCompanyName}</span>
            </div>
          )}
        </div>
      }
    >
      <div className="space-y-6">
        {(error || ops.actionError) && (
          <VortexErrorState
            title={t('Error en Cuentas & Conciliación Bancaria')}
            message={error || ops.actionError || ''}
            onRetry={loadData}
          />
        )}

        <BankingSummaryCards kpis={kpis} />

        <VortexTabs
          tabs={tabs}
          activeTab={activeTab}
          onChange={(tabId: string) => setActiveTab(tabId as BankingTab)}
        />

        {loading ? (
          <div className="flex justify-center items-center py-24">
            <VortexSpinner size="lg" />
          </div>
        ) : (
          <>
            {(activeTab === 'accounts' || activeTab === 'movements') && (
              <BankingAccountsAndMovementsTab
                activeTab={activeTab}
                searchTerm={searchTerm}
                setSearchTerm={setSearchTerm}
                accounts={accounts}
                institutions={institutions}
                movements={movements}
                onOpenBankModal={() => ops.setShowBankModal(true)}
                onOpenAccountModal={() => {
                  if (accounts.length > 0 && institutions.length > 0) {
                    ops.setAccountForm((prev) => ({ ...prev, bankId: institutions[0].id }));
                  }
                  ops.setShowAccountModal(true);
                }}
                onOpenMovementModal={() => {
                  if (accounts.length > 0) {
                    ops.setMovementForm((prev) => ({ ...prev, bankAccountId: accounts[0].id }));
                  }
                  ops.setShowMovementModal(true);
                }}
                onTransferAccount={(acc) => {
                  ops.setTransferForm((prev) => ({ ...prev, sourceBankAccountId: acc.id, currency: acc.currency }));
                  ops.setShowTransferModal(true);
                }}
              />
            )}

            {(activeTab === 'transfers' || activeTab === 'beneficiaries') && (
              <BankingTransfersAndBeneficiariesTab
                activeTab={activeTab}
                transfers={transfers}
                beneficiaries={beneficiaries}
                onOpenTransferModal={() => {
                  if (accounts.length >= 2) {
                    ops.setTransferForm({
                      sourceBankAccountId: accounts[0].id,
                      targetBankAccountId: accounts[1].id,
                      amount: 50000,
                      currency: accounts[0].currency,
                      exchangeRate: 1.0,
                      bankFee: 10,
                      concept: 'Traspaso de fondos para tesorería',
                    });
                  }
                  ops.setShowTransferModal(true);
                }}
                onOpenBeneficiaryModal={() => {
                  if (institutions.length > 0) {
                    ops.setBeneficiaryForm((prev) => ({ ...prev, bankId: institutions[0].id }));
                  }
                  ops.setShowBeneficiaryModal(true);
                }}
              />
            )}

            {activeTab === 'reconciliation' && (
              <BankingReconciliationTab
                periods={periods}
                selectedPeriod={selectedPeriod}
                statementItems={statementItems}
                autoRecResult={ops.autoRecResult}
                onSelectPeriod={handleSelectPeriod}
                onOpenPeriodModal={() => {
                  if (accounts.length > 0) {
                    ops.setOpenPeriodForm((prev) => ({ ...prev, bankAccountId: accounts[0].id }));
                  }
                  ops.setShowOpenPeriodModal(true);
                }}
                onOpenImportModal={() => ops.setShowImportModal(true)}
                onOpenClosePeriodModal={() => {
                  if (selectedPeriod) {
                    ops.setClosePeriodForm({ periodId: selectedPeriod.id, supervisorToken: '' });
                    ops.setShowClosePeriodModal(true);
                  }
                }}
                onAutoReconcile={ops.handleAutoReconcile}
              />
            )}
          </>
        )}

        <BankingModals
          showAccountModal={ops.showAccountModal}
          setShowAccountModal={ops.setShowAccountModal}
          showBankModal={ops.showBankModal}
          setShowBankModal={ops.setShowBankModal}
          showMovementModal={ops.showMovementModal}
          setShowMovementModal={ops.setShowMovementModal}
          showTransferModal={ops.showTransferModal}
          setShowTransferModal={ops.setShowTransferModal}
          showOpenPeriodModal={ops.showOpenPeriodModal}
          setShowOpenPeriodModal={ops.setShowOpenPeriodModal}
          showClosePeriodModal={ops.showClosePeriodModal}
          setShowClosePeriodModal={ops.setShowClosePeriodModal}
          showImportModal={ops.showImportModal}
          setShowImportModal={ops.setShowImportModal}
          showBeneficiaryModal={ops.showBeneficiaryModal}
          setShowBeneficiaryModal={ops.setShowBeneficiaryModal}
          accountForm={ops.accountForm}
          setAccountForm={ops.setAccountForm}
          bankForm={ops.bankForm}
          setBankForm={ops.setBankForm}
          movementForm={ops.movementForm}
          setMovementForm={ops.setMovementForm}
          transferForm={ops.transferForm}
          setTransferForm={ops.setTransferForm}
          openPeriodForm={ops.openPeriodForm}
          setOpenPeriodForm={ops.setOpenPeriodForm}
          closePeriodForm={ops.closePeriodForm}
          setClosePeriodForm={ops.setClosePeriodForm}
          beneficiaryForm={ops.beneficiaryForm}
          setBeneficiaryForm={ops.setBeneficiaryForm}
          importRowsText={ops.importRowsText}
          setImportRowsText={ops.setImportRowsText}
          institutions={institutions}
          accounts={accounts}
          onSaveAccount={ops.handleSaveAccount}
          onSaveBank={ops.handleSaveBank}
          onSaveMovement={ops.handleSaveMovement}
          onSaveTransfer={ops.handleSaveTransfer}
          onOpenPeriod={ops.handleOpenPeriod}
          onClosePeriod={ops.handleClosePeriod}
          onImportStatement={ops.handleImportStatement}
          onSaveBeneficiary={ops.handleSaveBeneficiary}
        />
      </div>
    </VortexBlockShell>
  );
};
