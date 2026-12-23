import React, { useState, useEffect } from 'react';
import {
  Plus,
  RefreshCw,
  Calendar,
  Building,
} from 'lucide-react';
import {
  VortexButton,
  VortexBlockShell,
  VortexTabs,
  VortexSelect,
  VortexErrorState, useVortexI18n,
} from '../../components/vortex';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import { getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import { ElectronicAccountingViewProps, ElectronicAccountingTabType } from './types';
import { ElectronicAccountingSummaryCards } from './ElectronicAccountingSummaryCards';
import { useElectronicAccountingData } from './useElectronicAccountingData';
import { useElectronicAccountingOperations } from './useElectronicAccountingOperations';
import { ElectronicAccountingTabsContent } from './ElectronicAccountingTabsContent';
import { ElectronicAccountingModals } from './ElectronicAccountingModals';

export const ElectronicAccountingView: React.FC<ElectronicAccountingViewProps> = ({
  companyId: propCompanyId = getActiveCompanyId(),
}) => {
  const { t } = useVortexI18n();
  const { user, availableCompanies, switchCompany } = useAuth();
  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
    user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(
    propCompanyId || user?.activeCompanyId || 1
  );

  const companyOptions = (availableCompanies || []).map((c) => ({
    value: String(c.id),
    label: `${c.id} - ${c.name}`,
  }));

  const activeCompanyName =
    availableCompanies?.find((c) => c.id === selectedCompanyId)?.name ||
    'Vortex Transportes';

  const handleCompanyChange = async (newCompanyId: number) => {
    setSelectedCompanyId(newCompanyId);
    setActiveCompanyId(newCompanyId);
    if (switchCompany) {
      await switchCompany(newCompanyId);
    }
  };

  useEffect(() => {
    if (propCompanyId && propCompanyId !== selectedCompanyId) {
      setSelectedCompanyId(propCompanyId);
    }
  }, [propCompanyId]);

  const [activeTab, setActiveTab] = useState<ElectronicAccountingTabType>('chart-of-accounts');
  const [selectedFiscalYear, setSelectedFiscalYear] = useState<number>(new Date().getFullYear());
  const [selectedPeriodNumber, setSelectedPeriodNumber] = useState<number>(new Date().getMonth() + 1);

  const {
    loading,
    error,
    accounts,
    vouchers,
    periods,
    trialBalance,
    xmlBatches,
    summary,
    searchFilter,
    setSearchFilter,
    voucherTypeFilter,
    setVoucherTypeFilter,
    filteredAccounts,
    filteredVouchers,
    loadData,
  } = useElectronicAccountingData(selectedCompanyId, selectedFiscalYear, selectedPeriodNumber);

  const {
    isAccountModalOpen,
    setIsAccountModalOpen,
    isVoucherModalOpen,
    setIsVoucherModalOpen,
    isXmlModalOpen,
    setIsXmlModalOpen,
    selectedVoucherDetail,
    setSelectedVoucherDetail,
    accountForm,
    setAccountForm,
    voucherForm,
    setVoucherForm,
    xmlForm,
    setXmlForm,
    operationError,
    handleCreateAccount,
    handleCreateVoucher,
    handleChangePeriodStatus,
    handleGenerateSatXml,
    downloadXmlContent,
  } = useElectronicAccountingOperations(selectedCompanyId, selectedFiscalYear, selectedPeriodNumber, loadData);

  return (
    <PermissionGuard screenKey="Treasury.ElectronicAccountingManagement">
      <VortexBlockShell
        blockId="blk-electronicaccounting"
        code="TRZ-11"
        title={t('Contabilidad Integral y Pólizas Contables')}
        subtitle="Tesorería y Finanzas · Catálogo de Cuentas Anexo 24 SAT, Pólizas de Diario/Ingresos/Egresos, Balanza de Comprobación y Cierres Contables"
        businessRulesKey="Treasury.ElectronicAccountingManagement"
        showBusinessRules={true}
        headerExtra={
          <div className="flex flex-col sm:flex-row items-end sm:items-center gap-3">
            {isPlatformOwner ? (
              <div className="w-80">
                <VortexSelect
                  size="sm"
                  value={String(selectedCompanyId)}
                  onChange={(val) => handleCompanyChange(Number(val))}
                  options={companyOptions}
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
            <div className="flex items-center gap-2 bg-[var(--vtx-bgSurface)] px-3 py-1.5 rounded-lg border border-[var(--vtx-borderDefault)]">
              <Calendar className="h-4 w-4 text-[var(--vtx-textMuted)]" />
              <VortexSelect
                value={String(selectedFiscalYear)}
                onChange={(val) => setSelectedFiscalYear(Number(val))}
                ariaLabel="Ejercicio Fiscal"
                size="xs"
                options={[2024, 2025, 2026, 2027].map((yr) => ({
                  value: String(yr),
                  label: `Ejercicio ${yr}`,
                }))}
              />
              <span className="text-xs text-[var(--vtx-textMuted)]">|</span>
              <VortexSelect
                value={String(selectedPeriodNumber)}
                onChange={(val) => setSelectedPeriodNumber(Number(val))}
                ariaLabel="Periodo Mensual"
                size="xs"
                options={[
                  ...Array.from({ length: 12 }, (_, i) => i + 1).map((m) => ({
                    value: String(m),
                    label: `Mes ${m.toString().padStart(2, '0')}`,
                  })),
                  { value: '13', label: 'Periodo 13 (Cierre Anual)' },
                ]}
              />
            </div>
            <VortexButton variant="cryo" onClick={() => setIsVoucherModalOpen(true)}>
              <Plus className="h-4 w-4 mr-1.5" />
              Nueva Póliza
            </VortexButton>
            <VortexButton variant="secondary" onClick={loadData}>
              <RefreshCw className="h-4 w-4" />
            </VortexButton>
          </div>
        }
      >
        <div className="p-4 space-y-6">
          {(error || operationError) && (
            <VortexErrorState
              title={t('Error en Contabilidad Electrónica SAT')}
              message={error || operationError || ''}
              onRetry={loadData}
            />
          )}

          <ElectronicAccountingSummaryCards
            summary={summary}
            affectableAccountsCount={accounts.filter((a) => a.isAffectable).length}
            totalVouchersCount={vouchers.length}
            balancedVouchersCount={vouchers.filter((v) => v.isBalanced).length}
            totalDebits={vouchers.reduce((acc, v) => acc + v.totalDebits, 0)}
            xmlBatchesCount={xmlBatches.length}
          />

          <VortexTabs
            tabs={[
              { id: 'chart-of-accounts', label: 'Catálogo de Cuentas' },
              { id: 'journal-vouchers', label: 'Pólizas Contables' },
              { id: 'trial-balance', label: 'Balanza de Comprobación' },
              { id: 'accounting-periods', label: 'Control de Periodos' },
              { id: 'sat-xml', label: 'Contabilidad Electrónica XML' },
              { id: 'browsers-lookups', label: 'Consultas & Selectores' },
            ]}
            activeTab={activeTab}
            onChange={(tabId) => setActiveTab(tabId as ElectronicAccountingTabType)}
          />

          <ElectronicAccountingTabsContent
            activeTab={activeTab}
            loading={loading}
            selectedFiscalYear={selectedFiscalYear}
            selectedPeriodNumber={selectedPeriodNumber}
            searchFilter={searchFilter}
            setSearchFilter={setSearchFilter}
            voucherTypeFilter={voucherTypeFilter}
            setVoucherTypeFilter={setVoucherTypeFilter}
            filteredAccounts={filteredAccounts}
            filteredVouchers={filteredVouchers}
            periods={periods}
            trialBalance={trialBalance}
            xmlBatches={xmlBatches}
            setIsAccountModalOpen={setIsAccountModalOpen}
            setIsVoucherModalOpen={setIsVoucherModalOpen}
            setIsXmlModalOpen={setIsXmlModalOpen}
            setSelectedVoucherDetail={setSelectedVoucherDetail}
            handleChangePeriodStatus={handleChangePeriodStatus}
            downloadXmlContent={downloadXmlContent}
          />

          <ElectronicAccountingModals
            isAccountModalOpen={isAccountModalOpen}
            setIsAccountModalOpen={setIsAccountModalOpen}
            isVoucherModalOpen={isVoucherModalOpen}
            setIsVoucherModalOpen={setIsVoucherModalOpen}
            isXmlModalOpen={isXmlModalOpen}
            setIsXmlModalOpen={setIsXmlModalOpen}
            selectedVoucherDetail={selectedVoucherDetail}
            setSelectedVoucherDetail={setSelectedVoucherDetail}
            accountForm={accountForm}
            setAccountForm={setAccountForm}
            voucherForm={voucherForm}
            setVoucherForm={setVoucherForm}
            xmlForm={xmlForm}
            setXmlForm={setXmlForm}
            accounts={accounts}
            fiscalYear={selectedFiscalYear}
            periodNumber={selectedPeriodNumber}
            handleCreateAccount={handleCreateAccount}
            handleCreateVoucher={handleCreateVoucher}
            handleGenerateSatXml={handleGenerateSatXml}
          />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};
