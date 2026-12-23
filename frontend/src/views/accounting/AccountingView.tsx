import React, { useState } from 'react';
import {
  BookOpen,
  FileSpreadsheet,
  Calendar,
  Receipt,
  RefreshCw,
  Building,
  CheckCircle2,
  XCircle,
  AlertTriangle,
} from 'lucide-react';
import { getActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import {
  VortexBlockShell,
  VortexButton,
  VortexTabs,
  VortexSelect, useVortexI18n,
} from '../../components/vortex';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import { AccountingActiveTab } from './types';
import { useAccountingData } from './useAccountingData';
import { useAccountingOperations } from './useAccountingOperations';
import { AccountingTabsContent } from './AccountingTabsContent';
import { AccountingModals } from './AccountingModals';

interface AccountingViewProps {
  companyId?: number;
}

export const AccountingView: React.FC<AccountingViewProps> = ({ companyId = getActiveCompanyId() }) => {
  const { t } = useVortexI18n();
  const { user, availableCompanies, switchCompany } = useAuth();
  const [currentCompanyId, setCurrentCompanyId] = useState<number>(companyId);
  const [activeTab, setActiveTab] = useState<AccountingActiveTab>('vouchers');
  const [selectedYear, setSelectedYear] = useState<number>(2026);
  const [selectedMonth, setSelectedMonth] = useState<number>(10);
  const [balanceYear, setBalanceYear] = useState<number>(2026);
  const [balanceMonth, setBalanceMonth] = useState<number>(9);
  const [balanceType, setBalanceType] = useState<string>('NORMAL');

  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
    user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );

  const {
    loading,
    setLoading,
    notification,
    clearNotification,
    showMsg,
    vouchers,
    trialBalance,
    setTrialBalance,
    accounts,
    periods,
    loadData,
  } = useAccountingData(currentCompanyId, activeTab, selectedYear, selectedMonth, balanceYear, balanceMonth);

  const ops = useAccountingOperations(
    showMsg,
    loadData,
    setTrialBalance,
    setLoading,
    selectedYear,
    selectedMonth,
    balanceYear,
    balanceMonth,
    balanceType,
    trialBalance
  );

  const dynamicCompanyOptions = (availableCompanies || []).map((c) => ({
    value: c.id,
    label: `${c.id} - ${c.name}`,
  }));

  const activeCompanyName =
    availableCompanies?.find((c) => c.id === currentCompanyId)?.name || '';

  return (
    <PermissionGuard screenKey="Treasury.TrialbalanceManagement">
      <VortexBlockShell
        blockId="blk-accounting"
        code="MST-02"
        title={t('Contabilidad General y Balanza SAT')}
        subtitle={t('Contabilidad y Gobernanza Fiscal · Pólizas Contables con CFDI/SPEI, Balanza Anexo 24 y Control de Periodos Fiscales')}
        businessRulesKey="Master.Accounting"
        showBusinessRules={true}
      >
        <div className="p-4 space-y-6">
          {notification && (
            <div
              className={`p-4 rounded-xl shadow-lg border flex items-center justify-between transition-all ${
                notification.type === 'success'
                  ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border-[var(--vtx-semanticOkBorder)]'
                  : notification.type === 'error'
                  ? 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border-[var(--vtx-semanticCritBorder)]'
                  : 'bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] border-[var(--vtx-semanticCryoBorder)]'
              }`}
            >
              <div className="flex items-center gap-3">
                {notification.type === 'success' && <CheckCircle2 className="w-5 h-5" />}
                {notification.type === 'error' && <XCircle className="w-5 h-5" />}
                {notification.type === 'info' && <AlertTriangle className="w-5 h-5" />}
                <span className="font-medium text-sm">{notification.message}</span>
              </div>
              <VortexButton
                variant="ghost"
                size="xs"
                onClick={clearNotification}
                className="text-[var(--vtx-textPrimary)] hover:text-[var(--vtx-textPrimary)] hover:bg-[var(--vtx-bgSurface)]"
              >
                ✕
              </VortexButton>
            </div>
          )}

          <div className="flex flex-col md:flex-row md:items-center justify-between gap-4 bg-[var(--vtx-bgSurface)] p-6 rounded-2xl shadow-sm border border-[var(--vtx-borderDefault)]">
            <div className="flex items-center gap-4">
              <div className="p-3 bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] rounded-xl">
                <BookOpen className="w-8 h-8" />
              </div>
              <div>
                <h1 className="text-2xl font-bold text-[var(--vtx-textPrimary)]">Contabilidad Electrónica SAT (Anexo 24 RMF)</h1>
                <p className="text-sm text-[var(--vtx-textMuted)]">
                  Catálogo de Cuentas SAT, Balanza Mensual XML 1.3, Pólizas con CFDI/SPEI y Control de Periodos Fiscales.
                </p>
              </div>
            </div>

            <div className="flex items-center gap-3">
              {isPlatformOwner ? (
                <div className="w-80">
                  <VortexSelect
                    size="sm"
                    value={currentCompanyId}
                    onChange={(val) => {
                      const id = Number(val);
                      setCurrentCompanyId(id);
                      if (switchCompany) switchCompany(id);
                    }}
                    options={dynamicCompanyOptions}
                  />
                </div>
              ) : (
                <div className="flex items-center gap-2 px-3 py-1.5 rounded-xl border text-xs bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderStrong)]">
                  <Building className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
                  <span className="font-semibold text-[var(--vtx-textPrimary)]">
                    {activeCompanyName}
                  </span>
                </div>
              )}

              <VortexButton
                variant="secondary"
                size="sm"
                onClick={loadData}
                disabled={loading}
                loading={loading}
                icon={RefreshCw}
                title={t('Refrescar datos')}
              />
            </div>
          </div>

          <VortexTabs
            activeTab={activeTab}
            onChange={(tabId) => setActiveTab(tabId as AccountingActiveTab)}
            tabs={[
              { id: 'vouchers', label: 'Pólizas Contables con Soporte Fiscal', icon: Receipt },
              { id: 'trialBalance', label: 'Balanza de Comprobación (Anexo 24)', icon: FileSpreadsheet },
              { id: 'accounts', label: 'Catálogo de Cuentas y Códigos SAT', icon: BookOpen },
              { id: 'periods', label: 'Control y Cierre de Periodos Fiscales', icon: Calendar },
            ]}
          />

          <AccountingTabsContent
            activeTab={activeTab}
            loading={loading}
            selectedYear={selectedYear}
            setSelectedYear={setSelectedYear}
            selectedMonth={selectedMonth}
            setSelectedMonth={setSelectedMonth}
            vouchers={vouchers}
            onAuditVoucher={ops.handleAuditVoucher}
            onDownloadVouchersXml={ops.handleDownloadVouchersXml}
            onOpenNewVoucherModal={() => ops.setShowVoucherModal(true)}
            balanceYear={balanceYear}
            setBalanceYear={setBalanceYear}
            balanceMonth={balanceMonth}
            setBalanceMonth={setBalanceMonth}
            balanceType={balanceType}
            setBalanceType={setBalanceType}
            trialBalance={trialBalance}
            onGenerateTrialBalance={ops.handleGenerateTrialBalance}
            onDownloadTrialBalanceXml={ops.handleDownloadTrialBalanceXml}
            accounts={accounts}
            onDownloadAccountsCatalogXml={ops.handleDownloadAccountsCatalogXml}
            onOpenNewAccountModal={() => ops.setShowAccountModal(true)}
            periods={periods}
            onOpenReopenModal={() => ops.setShowReopenModal(true)}
            onOpenCloseModal={() => ops.setShowCloseModal(true)}
          />

          <AccountingModals
            showVoucherModal={ops.showVoucherModal}
            setShowVoucherModal={ops.setShowVoucherModal}
            voucherPayload={ops.voucherPayload}
            setVoucherPayload={ops.setVoucherPayload}
            supportType={ops.supportType}
            setSupportType={ops.setSupportType}
            supportUuid={ops.supportUuid}
            setSupportUuid={ops.setSupportUuid}
            supportRfc={ops.supportRfc}
            setSupportRfc={ops.setSupportRfc}
            supportAmount={ops.supportAmount}
            setSupportAmount={ops.setSupportAmount}
            sourceBank={ops.sourceBank}
            setSourceBank={ops.setSourceBank}
            sourceAccount={ops.sourceAccount}
            setSourceAccount={ops.setSourceAccount}
            targetBank={ops.targetBank}
            setTargetBank={ops.setTargetBank}
            targetAccount={ops.targetAccount}
            setTargetAccount={ops.setTargetAccount}
            beneficiaryName={ops.beneficiaryName}
            setBeneficiaryName={ops.setBeneficiaryName}
            handleCreateVoucher={ops.handleCreateVoucher}
            showAccountModal={ops.showAccountModal}
            setShowAccountModal={ops.setShowAccountModal}
            accountPayload={ops.accountPayload}
            setAccountPayload={ops.setAccountPayload}
            handleCreateAccount={ops.handleCreateAccount}
            showCloseModal={ops.showCloseModal}
            setShowCloseModal={ops.setShowCloseModal}
            closePayload={ops.closePayload}
            setClosePayload={ops.setClosePayload}
            handleClosePeriod={ops.handleClosePeriod}
            showReopenModal={ops.showReopenModal}
            setShowReopenModal={ops.setShowReopenModal}
            reopenPayload={ops.reopenPayload}
            setReopenPayload={ops.setReopenPayload}
            reopenUserRole={ops.reopenUserRole}
            setReopenUserRole={ops.setReopenUserRole}
            handleReopenPeriod={ops.handleReopenPeriod}
          />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};
