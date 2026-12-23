import React, { useState, useEffect } from 'react';
import { RefreshCw, Building } from 'lucide-react';
import { getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import {
  AccountingPeriodDto,
  InProcessAccountingVoucherDto,
  CorporateExpenseCardDto,
} from '../../types/modular-engine';
import {
  VortexBlockShell,
  VortexSelect,
  VortexButton,
  VortexErrorState, useVortexI18n,
} from '../../components/vortex';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import { useErpAccountingData } from './useErpAccountingData';
import { useErpAccountingForms } from './useErpAccountingForms';
import { useErpAccountingOperations } from './useErpAccountingOperations';
import { ErpAccountingSummaryCards } from './ErpAccountingSummaryCards';
import { ErpAccountingTabs } from './ErpAccountingTabs';
import { ErpAccountingSapAndPeriodModals } from './ErpAccountingSapAndPeriodModals';
import { ErpAccountingVoucherAndBudgetModals } from './ErpAccountingVoucherAndBudgetModals';
import { ErpAccountingTransferAndCardModals } from './ErpAccountingTransferAndCardModals';
import { ErpAccountingModalsState } from './erpAccountingTypes';

interface ErpAccountingAndFinancialViewProps {
  companyId?: number;
}

export const ErpAccountingAndFinancialView: React.FC<ErpAccountingAndFinancialViewProps> = ({
  companyId = getActiveCompanyId(),
}) => {
  const { t } = useVortexI18n();
  const { user, availableCompanies } = useAuth();
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(companyId || getActiveCompanyId());
  const [activeTab, setActiveTab] = useState<string>('conceptos_sap');

  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
    user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );

  const companyOptions = (availableCompanies || []).map((c) => ({
    value: String(c.id),
    label: `${c.id} - ${c.name}`,
  }));

  const handleCompanyChange = (newCompanyId: number) => {
    setSelectedCompanyId(newCompanyId);
    setActiveCompanyId(newCompanyId);
  };

  useEffect(() => {
    if (companyId) {
      setSelectedCompanyId(companyId);
    }
  }, [companyId]);

  useEffect(() => {
    setActiveCompanyId(selectedCompanyId);
  }, [selectedCompanyId]);

  const {
    loading,
    error,
    setError,
    kpis,
    sapConcepts,
    periods,
    vouchers,
    budgets,
    transfers,
    cutoffs,
    agingBalances,
    expenseCards,
    loadData,
  } = useErpAccountingData(selectedCompanyId);

  const forms = useErpAccountingForms();

  const [isSapModalOpen, setIsSapModalOpen] = useState<boolean>(false);
  const [isPeriodModalOpen, setIsPeriodModalOpen] = useState<boolean>(false);
  const [isClosePeriodModalOpen, setIsClosePeriodModalOpen] = useState<boolean>(false);
  const [isVoucherModalOpen, setIsVoucherModalOpen] = useState<boolean>(false);
  const [isPostVoucherModalOpen, setIsPostVoucherModalOpen] = useState<boolean>(false);
  const [isBudgetModalOpen, setIsBudgetModalOpen] = useState<boolean>(false);
  const [isTransferModalOpen, setIsTransferModalOpen] = useState<boolean>(false);
  const [isCutoffModalOpen, setIsCutoffModalOpen] = useState<boolean>(false);
  const [isAgingModalOpen, setIsAgingModalOpen] = useState<boolean>(false);
  const [isCardModalOpen, setIsCardModalOpen] = useState<boolean>(false);
  const [isAssignCardModalOpen, setIsAssignCardModalOpen] = useState<boolean>(false);

  const [selectedPeriod, setSelectedPeriod] = useState<AccountingPeriodDto | null>(null);
  const [selectedVoucher, setSelectedVoucher] = useState<InProcessAccountingVoucherDto | null>(null);
  const [selectedCard, setSelectedCard] = useState<CorporateExpenseCardDto | null>(null);

  const modalsState: ErpAccountingModalsState = {
    isSapModalOpen, setIsSapModalOpen,
    isPeriodModalOpen, setIsPeriodModalOpen,
    isClosePeriodModalOpen, setIsClosePeriodModalOpen,
    isVoucherModalOpen, setIsVoucherModalOpen,
    isPostVoucherModalOpen, setIsPostVoucherModalOpen,
    isBudgetModalOpen, setIsBudgetModalOpen,
    isTransferModalOpen, setIsTransferModalOpen,
    isCutoffModalOpen, setIsCutoffModalOpen,
    isAgingModalOpen, setIsAgingModalOpen,
    isCardModalOpen, setIsCardModalOpen,
    isAssignCardModalOpen, setIsAssignCardModalOpen,
    selectedPeriod, setSelectedPeriod,
    selectedVoucher, setSelectedVoucher,
    selectedCard, setSelectedCard,
  };

  const operations = useErpAccountingOperations(selectedCompanyId, modalsState, forms, loadData, setError);

  return (
    <PermissionGuard screenKey="Treasury.LogisticsagingbalanceitemManagement">
      <VortexBlockShell
        blockId="blk-erpaccountingandfinancial"
        code="TRZ-12"
        title={t('Integración Contable ERP / SAP y Gestión Financiera')}
        subtitle="Tesorería y Contabilidad General · Mapeo de Cuentas Mayores SAP S/4HANA, Períodos Contables, Pólizas, Presupuesto y Transferencias"
        businessRulesKey="Treasury.LogisticsagingbalanceitemManagement"
        showBusinessRules={true}
        headerExtra={
          <div className="flex items-center gap-3">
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
                  {companyOptions.find((c) => c.value === String(selectedCompanyId))?.label || 'Vortex Transportes'}
                </span>
              </div>
            )}

            <VortexButton
              variant="secondary"
              size="md"
              onClick={loadData}
              icon={RefreshCw}
              loading={loading}
            >
              
              {t('Actualizar')}
            </VortexButton>
          </div>
        }
      >
        <div className="p-4 space-y-6">
          {error && (
            <VortexErrorState
              title={t('Error en Integración Contable ERP/SAP')}
              message={error}
              onRetry={loadData}
            />
          )}

          <ErpAccountingSummaryCards kpis={kpis} />

          <ErpAccountingTabs
            activeTab={activeTab}
            setActiveTab={setActiveTab}
            sapConcepts={sapConcepts}
            periods={periods}
            vouchers={vouchers}
            budgets={budgets}
            transfers={transfers}
            cutoffs={cutoffs}
            agingBalances={agingBalances}
            expenseCards={expenseCards}
            modals={modalsState}
          />
        </div>

        <ErpAccountingSapAndPeriodModals
          modals={modalsState}
          forms={forms}
          onCreateSapConcept={operations.handleCreateSapConcept}
          onCreatePeriod={operations.handleCreatePeriod}
          onClosePeriod={operations.handleClosePeriod}
        />

        <ErpAccountingVoucherAndBudgetModals
          modals={modalsState}
          forms={forms}
          onCreateVoucher={operations.handleCreateVoucher}
          onPostVoucher={operations.handlePostVoucher}
          onCreateBudget={operations.handleCreateBudget}
        />

        <ErpAccountingTransferAndCardModals
          modals={modalsState}
          forms={forms}
          onExecuteTransfer={operations.handleExecuteTransfer}
          onCreateCutoff={operations.handleCreateCutoff}
          onRegisterAging={operations.handleRegisterAging}
          onCreateCard={operations.handleCreateCard}
          onAssignCard={operations.handleAssignCard}
        />
      </VortexBlockShell>
    </PermissionGuard>
  );
};

export default ErpAccountingAndFinancialView;
