import React, { useState } from 'react';
import {
  Calculator,
  Calendar,
  FileCode,
  RefreshCw,
  Sliders,
  DollarSign,
  Building
} from 'lucide-react';
import { useAuth } from '../../contexts/AuthContext';
import {
  VortexBlockShell,
  VortexButton,
  VortexTabs,
  VortexSelect,
  VortexErrorState,
 useVortexI18n, } from '../../components/vortex';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import { AccountingBudgetAndXmlLedgerViewProps, AccountingBudgetTabKey } from './types';
import { useAccountingBudgetData } from './useAccountingBudgetData';
import { useAccountingBudgetOperations } from './useAccountingBudgetOperations';
import { AccountingBudgetSummaryCards } from './AccountingBudgetSummaryCards';
import { AccountingBudgetTabsContent } from './AccountingBudgetTabsContent';
import { AccountingBudgetModals } from './AccountingBudgetModals';

export const AccountingBudgetAndXmlLedgerView: React.FC<AccountingBudgetAndXmlLedgerViewProps> = ({ companyId }) => {
  const { t } = useVortexI18n();
  const { user, availableCompanies, switchCompany } = useAuth();
  const [activeTab, setActiveTab] = useState<AccountingBudgetTabKey>('budgets');

  const {
    selectedCompanyId,
    setSelectedCompanyId,
    loading,
    error,
    setError,
    searchTerm,
    setSearchTerm,
    summary,
    filteredBudgets,
    periods,
    parameters,
    contributionMappings,
    xmlSubmissions,
    regenerationBatches,
    fetchData,
  } = useAccountingBudgetData(companyId);

  const ops = useAccountingBudgetOperations(selectedCompanyId, fetchData, setError);

  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
    user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );

  const dynamicCompanyOptions = (availableCompanies || []).map((c) => ({
    value: c.id,
    label: `${c.id} - ${c.name}`,
  }));

  const activeCompanyName = availableCompanies?.find((c) => c.id === selectedCompanyId)?.name || 'Vortex Transportes';

  return (
    <PermissionGuard screenKey="Master.AccountingBudgetAndXmlLedgerManagement">
      <VortexBlockShell
        blockId="blk-accountingbudgetandxmlledger"
        code="MST-01"
        title="Presupuestos Contables, Balanzas y Contabilidad Electrónica SAT"
        subtitle={t('Contabilidad y Gobernanza Fiscal · Balanzas Mensuales, Catálogo de Cuentas Anexo 24, Presupuestos y Pólizas Automáticas')}
        businessRulesKey="Master.AccountingBudgetAndXmlLedger"
        showBusinessRules={true}
      >
        <div className="p-4 space-y-6">
          <div className="flex flex-col sm:flex-row justify-between items-start sm:items-center gap-4 bg-[var(--vtx-bgSurface)] p-6 rounded-2xl border border-[var(--vtx-borderDefault)] shadow-xs">
            <div>
              <div className="flex items-center gap-2">
                {loading && (
                  <span className="text-xs font-medium px-2 py-0.5 rounded-full bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)] animate-pulse">
                    Sincronizando...
                  </span>
                )}
              </div>
              <h1 className="text-2xl font-black text-[var(--vtx-textPrimary)] mt-2 flex items-center gap-2.5">
                <Calculator className="w-7 h-7 text-[var(--vtx-semanticCryoText)]" />
                Presupuesto Contable, Periodos y Contabilidad Electrónica SAT
              </h1>
              <p className="text-xs text-[var(--vtx-textMuted)] mt-1 max-w-3xl">
                Control presupuestal mensual/anual por centro de costos, candados de cierre contable por módulo,
                emisión de archivos XML 1.3 SAT Anexo 24 y motor de regeneración de pólizas con partida doble.
              </p>
            </div>

            <div className="flex items-center gap-3 w-full sm:w-auto">
              {isPlatformOwner && dynamicCompanyOptions.length > 0 ? (
                <div className="w-72">
                  <VortexSelect
                    size="sm"
                    value={selectedCompanyId}
                    onChange={(val) => {
                      const id = Number(val);
                      setSelectedCompanyId(id);
                      switchCompany(id);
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
                icon={RefreshCw}
                onClick={() => fetchData()}
              >
                
                {t('Actualizar')}
              </VortexButton>
            </div>
          </div>

          {error && (
            <VortexErrorState
              title={t('Error en Presupuestos y Contabilidad')}
              message={error}
              onRetry={() => fetchData()}
            />
          )}

          <AccountingBudgetSummaryCards summary={summary} />

          <VortexTabs
            tabs={[
              { id: 'budgets', label: 'Presupuestos Anuales & Mensuales', icon: DollarSign },
              { id: 'periods', label: 'Periodos Contables & Candados', icon: Calendar },
              { id: 'satXml', label: 'Contabilidad Electrónica XML 1.3 SAT', icon: FileCode },
              { id: 'batches', label: 'Regeneración & Lotes de Pólizas', icon: RefreshCw },
              { id: 'config', label: 'Parámetros & Aportaciones Patronales', icon: Sliders },
            ]}
            activeTab={activeTab}
            onChange={(tabId) => setActiveTab(tabId as AccountingBudgetTabKey)}
          />

          <AccountingBudgetTabsContent
            activeTab={activeTab}
            searchTerm={searchTerm}
            setSearchTerm={setSearchTerm}
            filteredBudgets={filteredBudgets}
            periods={periods}
            parameters={parameters}
            contributionMappings={contributionMappings}
            xmlSubmissions={xmlSubmissions}
            regenerationBatches={regenerationBatches}
            onOpenBudgetModal={() => ops.setShowBudgetModal(true)}
            onOpenPeriodModal={() => ops.setShowPeriodModal(true)}
            onOpenXmlModal={() => ops.setShowXmlModal(true)}
            onOpenBatchModal={() => ops.setShowBatchModal(true)}
            onOpenMappingModal={() => ops.setShowMappingModal(true)}
            onPreviewXml={(item) => ops.setSelectedXmlPreview(item)}
          />

          <AccountingBudgetModals
            showBudgetModal={ops.showBudgetModal}
            setShowBudgetModal={ops.setShowBudgetModal}
            budgetForm={ops.budgetForm}
            setBudgetForm={ops.setBudgetForm}
            handleCreateBudget={ops.handleCreateBudget}
            showPeriodModal={ops.showPeriodModal}
            setShowPeriodModal={ops.setShowPeriodModal}
            periodForm={ops.periodForm}
            setPeriodForm={ops.setPeriodForm}
            handleUpsertPeriod={ops.handleUpsertPeriod}
            showMappingModal={ops.showMappingModal}
            setShowMappingModal={ops.setShowMappingModal}
            mappingForm={ops.mappingForm}
            setMappingForm={ops.setMappingForm}
            handleCreateMapping={ops.handleCreateMapping}
            showXmlModal={ops.showXmlModal}
            setShowXmlModal={ops.setShowXmlModal}
            xmlForm={ops.xmlForm}
            setXmlForm={ops.setXmlForm}
            handleGenerateXml={ops.handleGenerateXml}
            showBatchModal={ops.showBatchModal}
            setShowBatchModal={ops.setShowBatchModal}
            batchForm={ops.batchForm}
            setBatchForm={ops.setBatchForm}
            handleExecuteBatch={ops.handleExecuteBatch}
            selectedXmlPreview={ops.selectedXmlPreview}
            setSelectedXmlPreview={ops.setSelectedXmlPreview}
          />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};
