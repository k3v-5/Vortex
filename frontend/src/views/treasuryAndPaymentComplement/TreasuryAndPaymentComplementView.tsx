import React, { useState, useEffect } from 'react';
import {
  CreditCard,
  ArrowDownLeft,
  FileCheck2,
  RefreshCw,
  AlertTriangle,
  CheckCircle2,
  X,
  Building,
} from 'lucide-react';
import { useAuth } from '../../contexts/AuthContext';
import {
  useVortexTheme,
  VortexBlockShell,
  VortexButton,
  VortexTabs,
  VortexSelect,
 useVortexI18n, } from '../../components/vortex';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import { TreasuryAndPaymentComplementViewProps, TreasuryTab } from './types';
import { useTreasuryOperations } from './useTreasuryOperations';
import { useTreasuryForms } from './useTreasuryForms';
import { BankAccountsTab } from './BankAccountsTab';
import { BankMovementsTab } from './BankMovementsTab';
import { PaymentComplementsTab } from './PaymentComplementsTab';
import { TreasuryAndPaymentComplementModals } from './TreasuryAndPaymentComplementModals';

export const TreasuryAndPaymentComplementView: React.FC<TreasuryAndPaymentComplementViewProps> = ({
  companyId: propCompanyId,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();
  const { user, availableCompanies, activeCompanyId: authCompanyId, switchCompany } = useAuth();

  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
    user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );

  const activeCompanyId = propCompanyId || authCompanyId || 1;
  const [activeTab, setActiveTab] = useState<TreasuryTab>('accounts');

  const operations = useTreasuryOperations();
  const forms = useTreasuryForms(activeCompanyId);

  useEffect(() => {
    operations.loadData(activeCompanyId, activeTab);
  }, [activeCompanyId, activeTab]);

  const currentCompany = availableCompanies?.find((c) => c.id === activeCompanyId);

  const companySelectOptions = availableCompanies && availableCompanies.length > 0
    ? availableCompanies.map((c) => ({
        value: c.id,
        label: `${c.id} - ${c.name}`,
      }))
    : [{ value: activeCompanyId, label: `Company ${activeCompanyId}` }];

  const handleCompanyChange = async (val: string | number) => {
    const nextId = Number(val);
    if (switchCompany) {
      await switchCompany(nextId);
    }
  };

  const tabsConfig = [
    {
      id: 'accounts',
      label: 'Cuentas Bancarias y Saldos',
      icon: CreditCard,
      count: operations.accounts.length,
    },
    {
      id: 'movements',
      label: 'Movimientos y Conciliación',
      icon: ArrowDownLeft,
      count: operations.movements.length,
    },
    {
      id: 'complements',
      label: 'Complementos de Pago (REP 2.0)',
      icon: FileCheck2,
      count: operations.complements.length,
    },
  ];

  return (
    <PermissionGuard screenKey="Treasury.BankAccountBrowser">
      <div className="space-y-6">
        <VortexBlockShell
          blockId="blk-treasury"
          code="TR-01"
          title="Tesorería, Cuentas Bancarias y Complementos de Pago SAT (REP 2.0)"
          subtitle={t('Libro mayor operativo de tesorería, conciliación bancaria y emisión de recibos electrónicos de pago SAT CFDI 4.0.')}
          businessRulesKey="Treasury.BankAccount"
          showBusinessRules={true}
          headerExtra={
            <div className="flex items-center gap-2">
              {isPlatformOwner ? (
                <div className="w-72">
                  <VortexSelect
                    value={activeCompanyId}
                    onChange={handleCompanyChange}
                    options={companySelectOptions}
                    size="sm"
                  />
                </div>
              ) : (
                <div
                  className="flex items-center gap-2 px-3 py-1.5 rounded-lg border text-xs"
                  style={{ backgroundColor: tokens.bgSurface, borderColor: tokens.borderDefault }}
                >
                  <Building className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
                  <span className="font-semibold text-[var(--vtx-textPrimary)]">
                    {currentCompany ? `${currentCompany.id} - ${currentCompany.name}` : `Company ${activeCompanyId}`}
                  </span>
                </div>
              )}
              <VortexButton
                variant="secondary"
                icon={RefreshCw}
                onClick={() => operations.loadData(activeCompanyId, activeTab)}
                loading={operations.loading} disabled={operations.loading}
                size="sm"
              >
                
                {t('Sincronizar')}
              </VortexButton>
            </div>
          }
        >
          <div className="space-y-6">
            {operations.errorMsg && (
              <div
                className="p-4 rounded-[6px] border flex items-start gap-3 text-sm"
                style={{
                  backgroundColor: tokens.semanticCritBg,
                  borderColor: tokens.semanticCritBorder,
                  color: tokens.semanticCritText,
                }}
              >
                <AlertTriangle className="w-5 h-5 shrink-0 mt-0.5" />
                <div className="flex-1">
                  <p className="font-semibold">Validation / System Alert</p>
                  <p>{operations.errorMsg}</p>
                </div>
                <VortexButton
                  variant="ghost"
                  size="xs"
                  onClick={() => operations.setErrorMsg(null)}
                  className="opacity-70 hover:opacity-100 !p-1"
                  icon={X}
                />
              </div>
            )}

            {operations.successMsg && (
              <div
                className="p-4 rounded-[6px] border flex items-start gap-3 text-sm"
                style={{
                  backgroundColor: tokens.semanticOkBg,
                  borderColor: tokens.semanticOkBorder,
                  color: tokens.semanticOkText,
                }}
              >
                <CheckCircle2 className="w-5 h-5 shrink-0 mt-0.5" />
                <div className="flex-1">{operations.successMsg}</div>
                <VortexButton
                  variant="ghost"
                  size="xs"
                  onClick={() => operations.setSuccessMsg(null)}
                  className="opacity-70 hover:opacity-100 !p-1"
                  icon={X}
                />
              </div>
            )}

            <VortexTabs
              tabs={tabsConfig}
              activeTab={activeTab}
              onChangeTab={(id) => setActiveTab(id as TreasuryTab)}
            />

            {activeTab === 'accounts' && (
              <BankAccountsTab
                tokens={tokens}
                accounts={operations.accounts}
                accountHealthMap={operations.accountHealthMap}
                onOpenCreateModal={() => {
                  forms.resetNewAccount(activeCompanyId);
                  forms.setShowCreateAccountModal(true);
                }}
                onOpenAccountDetails={async (id) => {
                  const ok = await operations.openAccountDetails(id);
                  if (ok) forms.setShowAccountDetailModal(true);
                }}
              />
            )}

            {activeTab === 'movements' && (
              <BankMovementsTab
                tokens={tokens}
                movements={operations.movements}
                searchMovement={forms.searchMovement}
                setSearchMovement={forms.setSearchMovement}
                movementTypeFilter={forms.movementTypeFilter}
                setMovementTypeFilter={forms.setMovementTypeFilter}
                reconciledFilter={forms.reconciledFilter}
                setReconciledFilter={forms.setReconciledFilter}
                onOpenCreateMovementModal={() => {
                  const defaultAccId = operations.accounts.length > 0 ? operations.accounts[0].id : 0;
                  forms.resetNewMovement(activeCompanyId, defaultAccId);
                  forms.setShowCreateMovementModal(true);
                }}
                onReconcileMovement={(m) => {
                  forms.resetReconcileData();
                  forms.setMovementToReconcile(m);
                  forms.setShowReconcileModal(true);
                }}
                onOpenMovementDetails={async (id) => {
                  const ok = await operations.openMovementDetails(id);
                  if (ok) forms.setShowMovementDetailModal(true);
                }}
              />
            )}

            {activeTab === 'complements' && (
              <PaymentComplementsTab
                tokens={tokens}
                complements={operations.complements}
                complementStatusFilter={forms.complementStatusFilter}
                setComplementStatusFilter={forms.setComplementStatusFilter}
                onOpenCreateComplementModal={() => {
                  forms.resetNewComplement(activeCompanyId);
                  forms.setShowCreateComplementModal(true);
                }}
                onStampComplement={(id) => operations.handleStampComplement(id, activeCompanyId)}
                onCancelComplement={(id) => operations.handleCancelComplement(id, activeCompanyId)}
                onOpenComplementDetails={async (id) => {
                  const ok = await operations.openComplementDetails(id);
                  if (ok) forms.setShowComplementDetailModal(true);
                }}
              />
            )}
          </div>
        </VortexBlockShell>

        <TreasuryAndPaymentComplementModals
          tokens={tokens}
          loading={operations.loading}
          // Accounts
          showCreateAccountModal={forms.showCreateAccountModal}
          onCloseCreateAccountModal={() => forms.setShowCreateAccountModal(false)}
          newAccount={forms.newAccount}
          setNewAccount={forms.setNewAccount}
          onCreateAccount={(e) => {
            e?.preventDefault();
            operations.handleCreateAccount(forms.newAccount, activeCompanyId, () => {
              forms.setShowCreateAccountModal(false);
            });
          }}
          showAccountDetailModal={forms.showAccountDetailModal}
          onCloseAccountDetailModal={() => forms.setShowAccountDetailModal(false)}
          selectedAccount={operations.selectedAccount}
          // Movements
          accounts={operations.accounts}
          showCreateMovementModal={forms.showCreateMovementModal}
          onCloseCreateMovementModal={() => forms.setShowCreateMovementModal(false)}
          newMovement={forms.newMovement}
          setNewMovement={forms.setNewMovement}
          onCreateMovement={(e) => {
            e?.preventDefault();
            operations.handleCreateMovement(forms.newMovement, activeCompanyId, () => {
              forms.setShowCreateMovementModal(false);
            });
          }}
          showReconcileModal={forms.showReconcileModal}
          onCloseReconcileModal={() => {
            forms.setShowReconcileModal(false);
            forms.setMovementToReconcile(null);
          }}
          movementToReconcile={forms.movementToReconcile}
          reconcileData={forms.reconcileData}
          setReconcileData={forms.setReconcileData}
          onReconcileSubmit={(e) => {
            e?.preventDefault();
            operations.handleReconcileSubmit(
              forms.movementToReconcile,
              forms.reconcileData,
              activeCompanyId,
              () => {
                forms.setShowReconcileModal(false);
                forms.setMovementToReconcile(null);
              }
            );
          }}
          showMovementDetailModal={forms.showMovementDetailModal}
          onCloseMovementDetailModal={() => forms.setShowMovementDetailModal(false)}
          selectedMovement={operations.selectedMovement}
          // Complements
          showCreateComplementModal={forms.showCreateComplementModal}
          onCloseCreateComplementModal={() => forms.setShowCreateComplementModal(false)}
          newComplement={forms.newComplement}
          setNewComplement={forms.setNewComplement}
          onCreateComplement={(e) => {
            e?.preventDefault();
            operations.handleCreateComplement(forms.newComplement, activeCompanyId, () => {
              forms.setShowCreateComplementModal(false);
            });
          }}
          showComplementDetailModal={forms.showComplementDetailModal}
          onCloseComplementDetailModal={() => forms.setShowComplementDetailModal(false)}
          selectedComplement={operations.selectedComplement}
          onStampComplement={(id) => operations.handleStampComplement(id, activeCompanyId)}
        />
      </div>
    </PermissionGuard>
  );
};
