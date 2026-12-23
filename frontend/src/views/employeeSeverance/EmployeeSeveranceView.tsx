import React, { useState, useEffect } from 'react';
import {
  FileText,
  Calculator,
  Building,
  ShieldCheck,
  RefreshCw,
  Scale,
  FileCheck,
  CheckCircle,
} from 'lucide-react';
import { getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import {
  VortexBlockShell,
  VortexSelect,
  VortexButton,
  VortexErrorState,
  VortexTabs, useVortexI18n,
} from '../../components/vortex';
import { useEmployeeSeveranceData } from './useEmployeeSeveranceData';
import { useEmployeeSeveranceOperations } from './useEmployeeSeveranceOperations';
import { EmployeeSeveranceSummaryCards } from './EmployeeSeveranceSummaryCards';
import { EmployeeSeveranceTabs } from './EmployeeSeveranceTabs';
import { EmployeeSeveranceDetailModal } from './EmployeeSeveranceDetailModal';
import { EmployeeSeveranceActionModals } from './EmployeeSeveranceActionModals';
import { getSettlementColumns, formatCurrency } from './employeeSeveranceColumns';

interface EmployeeSeveranceViewProps {
  companyId?: number;
}

export const EmployeeSeveranceView: React.FC<EmployeeSeveranceViewProps> = ({
  companyId = getActiveCompanyId(),
}) => {
  const { t } = useVortexI18n();
  const { user, availableCompanies } = useAuth();
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(
    companyId || getActiveCompanyId() || 1
  );
  const [activeTab, setActiveTab] = useState<
    'settlements' | 'calculator' | 'approvals' | 'agreements' | 'causes'
  >('settlements');

  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
      user?.roles?.some(
        (r: string) =>
          r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN'
      )
  );

  const companyOptions =
    availableCompanies.length > 0
      ? availableCompanies.map((c) => ({
          value: String(c.id),
          label: `${c.id} - ${c.name}`,
        }))
      : [{ value: String(selectedCompanyId), label: `Empresa ${selectedCompanyId}` }];

  const handleCompanyChange = (newCompanyId: number) => {
    setSelectedCompanyId(newCompanyId);
    setActiveCompanyId(newCompanyId);
  };

  useEffect(() => {
    if (companyId) {
      setSelectedCompanyId(companyId);
    }
  }, [companyId]);

  const {
    loading,
    setLoading,
    notification,
    summary,
    settlements,
    separationCauses,
    loadData,
    showNotification,
  } = useEmployeeSeveranceData(selectedCompanyId);

  const ops = useEmployeeSeveranceOperations(
    selectedCompanyId,
    settlements,
    loadData,
    showNotification,
    setLoading,
    setActiveTab
  );

  const tabs = [
    {
      id: 'settlements',
      code: 'SET',
      label: 'Bandeja de Finiquitos & Liquidaciones',
      icon: FileText,
      badge: settlements.length,
    },
    {
      id: 'calculator',
      code: 'CAL',
      label: 'Cálculo & Simulación LFT',
      icon: Calculator,
    },
    {
      id: 'approvals',
      code: 'APP',
      label: 'Aprobaciones & Vo.Bo. Legal',
      icon: ShieldCheck,
      badge:
        summary && summary.pendingApprovalCount + summary.pendingLegalCount > 0
          ? summary.pendingApprovalCount + summary.pendingLegalCount
          : undefined,
    },
    {
      id: 'agreements',
      code: 'AGR',
      label: 'Convenios Conciliatorios CFCRL',
      icon: Scale,
    },
    {
      id: 'causes',
      code: 'CAU',
      label: 'Catálogo de Causas LFT',
      icon: FileCheck,
    },
  ];

  const settlementColumns = getSettlementColumns({
    onViewDetail: (item) => {
      ops.setSelectedSettlement(item);
      ops.setShowDetailModal(true);
    },
    onOpenDeduction: (item) => ops.handleOpenDeductionModal(item),
    onOpenDisburse: (item) => ops.handleOpenDisburseModal(item),
    onOpenAgreement: (item) => ops.handleOpenAgreementModal(item),
  });

  return (
    <PermissionGuard screenKey="Payroll.EmployeeSeveranceManagement">
      <VortexBlockShell
        blockId="blk-employeeseverance"
        code="PAY-07"
        title={t('Finiquitos, Liquidaciones LFT y Convenios CFCRL')}
        subtitle="Nómina y Relaciones Laborales · Indemnizaciones Constitucionales LFT Art. 47-50, Retención ISR Art. 96 y Ratificación Laboral"
        businessRulesKey="Payroll.EmployeeSeverance"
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
                  {companyOptions.find((c) => c.value === String(selectedCompanyId))?.label ||
                    `Empresa ${selectedCompanyId}`}
                </span>
              </div>
            )}
            <VortexButton
              variant="secondary"
              size="sm"
              icon={RefreshCw}
              onClick={loadData}
              loading={loading} disabled={loading}
            >
              
              {t('Actualizar')}
            </VortexButton>
          </div>
        }
      >
        <div className="p-4 space-y-6">
          {notification && notification.type === 'error' && (
            <VortexErrorState
              title={t('Error en Finiquitos y Liquidaciones')}
              message={notification.message}
              onRetry={loadData}
            />
          )}
          {notification && notification.type === 'success' && (
            <div className="p-4 rounded-xl flex items-center gap-3 text-sm font-medium shadow-sm border bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border-[var(--vtx-semanticOkBorder)]">
              <CheckCircle className="w-5 h-5 text-[var(--vtx-semanticOkText)]" />
              <span>{notification.message}</span>
            </div>
          )}

          <EmployeeSeveranceSummaryCards
            summary={summary}
            formatCurrency={formatCurrency}
          />

          <VortexTabs
            tabs={tabs}
            activeTab={activeTab}
            onChange={(tabId) => setActiveTab(tabId as any)}
          />

          <EmployeeSeveranceTabs
            activeTab={activeTab}
            setActiveTab={setActiveTab}
            loading={loading}
            settlements={settlements}
            filteredSettlements={ops.filteredSettlements}
            separationCauses={separationCauses}
            settlementColumns={settlementColumns}
            searchTerm={ops.searchTerm}
            setSearchTerm={ops.setSearchTerm}
            statusFilter={ops.statusFilter}
            setStatusFilter={ops.setStatusFilter}
            terminationTypeFilter={ops.terminationTypeFilter}
            setTerminationTypeFilter={ops.setTerminationTypeFilter}
            calcForm={ops.calcForm}
            setCalcForm={ops.setCalcForm}
            simulationResult={ops.simulationResult}
            onSimulateCalculation={ops.handleSimulateCalculation}
            onSaveCalculation={ops.handleSaveCalculation}
            onApprove={ops.handleApprove}
            onRatifyAgreement={ops.handleRatifyAgreement}
          />
        </div>

        <EmployeeSeveranceDetailModal
          isOpen={ops.showDetailModal}
          onClose={() => ops.setShowDetailModal(false)}
          selectedSettlement={ops.selectedSettlement}
          onRemoveDeduction={ops.handleRemoveDeduction}
        />

        <EmployeeSeveranceActionModals
          loading={loading}
          selectedSettlement={ops.selectedSettlement}
          showDeductionModal={ops.showDeductionModal}
          onCloseDeduction={() => ops.setShowDeductionModal(false)}
          deductionForm={ops.deductionForm}
          setDeductionForm={ops.setDeductionForm}
          onAddDeduction={ops.handleAddDeduction}
          showDisburseModal={ops.showDisburseModal}
          onCloseDisburse={() => ops.setShowDisburseModal(false)}
          disburseForm={ops.disburseForm}
          setDisburseForm={ops.setDisburseForm}
          onConfirmDisburse={ops.handleConfirmDisburse}
          showAgreementModal={ops.showAgreementModal}
          onCloseAgreement={() => ops.setShowAgreementModal(false)}
          agreementForm={ops.agreementForm}
          setAgreementForm={ops.setAgreementForm}
          onScheduleAgreement={ops.handleScheduleAgreement}
        />
      </VortexBlockShell>
    </PermissionGuard>
  );
};
