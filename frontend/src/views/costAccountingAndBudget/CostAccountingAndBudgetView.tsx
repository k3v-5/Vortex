import React from 'react';
import {
  VortexButton,
  VortexBlockShell,
  VortexErrorState,
  VortexTabs,
  VortexSelect,
 useVortexI18n, } from '../../components/vortex';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import {
  RefreshCw,
  CheckCircle2,
  TrendingUp,
  Calendar,
  Fuel,
  Building2,
  Scale,
  FileSpreadsheet,
  Building,
} from 'lucide-react';
import { CostAccountingAndBudgetViewProps } from './costAccountingTypes';
import { useCostAccounting } from './useCostAccounting';
import { CostAccountingSummaryCards } from './CostAccountingSummaryCards';
import { CostAccountingCostCentersTab } from './CostAccountingCostCentersTab';
import { CostAccountingAnnualBudgetTab } from './CostAccountingAnnualBudgetTab';
import { CostAccountingGoalsTab } from './CostAccountingGoalsTab';
import { CostAccountingRatiosTab } from './CostAccountingRatiosTab';
import { CostAccountingCashFlowTab } from './CostAccountingCashFlowTab';
import { CostAccountingIepsTab } from './CostAccountingIepsTab';
import { CostAccountingModalsPart1 } from './CostAccountingModalsPart1';
import { CostAccountingModalsPart2 } from './CostAccountingModalsPart2';

export const CostAccountingAndBudgetView: React.FC<CostAccountingAndBudgetViewProps> = ({
  companyId,
}) => {
  const { t } = useVortexI18n();
  const {
    isPlatformOwner,
    selectedCompanyId,
    handleCompanyChange,
    companyOptions,
    currentCompanyName,
    activeTab,
    setActiveTab,
    loading,
    error,
    kpis,
    loadData,
    feedbackMessage,
    costCenters,
    showCostCenterModal,
    setShowCostCenterModal,
    costCenterForm,
    setCostCenterForm,
    handleCreateCostCenter,
    annualBudgets,
    showBudgetModal,
    setShowBudgetModal,
    budgetForm,
    setBudgetForm,
    handleCreateAnnualBudget,
    selectedBudgetForExecution,
    setSelectedBudgetForExecution,
    executionAmount,
    setExecutionAmount,
    handleRecordBudgetExecution,
    budgetGoals,
    showGoalModal,
    setShowGoalModal,
    goalForm,
    setGoalForm,
    handleCreateGoal,
    financialRatios,
    showRatiosModal,
    setShowRatiosModal,
    ratiosForm,
    setRatiosForm,
    handleCalculateRatios,
    cashFlowForecasts,
    showForecastModal,
    setShowForecastModal,
    forecastForm,
    setForecastForm,
    handleCreateForecast,
    selectedForecastForReconcile,
    setSelectedForecastForReconcile,
    reconcileAmount,
    setReconcileAmount,
    reconcileNotes,
    setReconcileNotes,
    handleReconcileForecast,
    taxFuelIeps,
    showIepsModal,
    setShowIepsModal,
    iepsForm,
    setIepsForm,
    handleCreateIeps,
  } = useCostAccounting(companyId);

  const tabsConfig = [
    { id: 'centros_costo', label: 'Centros de Costos', icon: Building2, badge: costCenters.length },
    { id: 'presupuesto_anual', label: 'Presupuesto Anual', icon: FileSpreadsheet, badge: annualBudgets.length },
    { id: 'metas_operativas', label: 'Metas Operativas y KPI', icon: TrendingUp, badge: budgetGoals.length },
    { id: 'razones_financieras', label: 'Razones Financieras', icon: Scale, badge: financialRatios.length },
    { id: 'flujo_efectivo', label: 'Flujo de Efectivo CxC/CxP', icon: Calendar, badge: cashFlowForecasts.length },
    { id: 'costo_ieps', label: 'Estímulo IEPS Combustible', icon: Fuel, badge: taxFuelIeps.length },
  ];

  return (
    <PermissionGuard screenKey="Treasury.CostAccountingAndBudgetManagement">
      <VortexBlockShell
        blockId="blk-costaccountingandbudget"
        code="CST-01"
        title={t('Contabilidad de Costos, Presupuesto Anual y Metas')}
        subtitle={t('Control y asignación de centros de costo, presupuesto anual contable, indicadores financieros, proyecciones de tesorería y estímulos fiscales IEPS')}
        businessRulesKey="Finance.CostAccounting"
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
                  {currentCompanyName}
                </span>
              </div>
            )}
            <VortexButton
              variant="secondary"
              size="sm"
              onClick={() => { loadData(); }}
              disabled={loading}
            >
              <RefreshCw className={`w-4 h-4 mr-1.5 ${loading ? 'animate-spin' : ''}`} />
              
              {t('Actualizar')}
            </VortexButton>
          </div>
        }
      >
        <div className="p-4 space-y-6">
          {error && (
            <VortexErrorState
              title={t('Error en Contabilidad de Costos y Presupuestos')}
              message={error}
              onRetry={loadData}
            />
          )}

          {feedbackMessage && feedbackMessage.type === 'error' && (
            <VortexErrorState
              title={t('Error en Operación de Costos')}
              message={feedbackMessage.text}
              onRetry={loadData}
            />
          )}

          {feedbackMessage && feedbackMessage.type === 'success' && (
            <div className="p-4 rounded-lg flex items-center gap-3 text-sm font-medium bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)]">
              <CheckCircle2 className="w-5 h-5 flex-shrink-0" />
              <span>{feedbackMessage.text}</span>
            </div>
          )}

          <CostAccountingSummaryCards kpis={kpis} />

          <VortexTabs
            activeTab={activeTab}
            onChange={(id) => setActiveTab(id as any)}
            tabs={tabsConfig}
          />

          {activeTab === 'centros_costo' && (
            <CostAccountingCostCentersTab
              loading={loading}
              costCenters={costCenters}
              onNewCostCenter={() => setShowCostCenterModal(true)}
            />
          )}

          {activeTab === 'presupuesto_anual' && (
            <CostAccountingAnnualBudgetTab
              loading={loading}
              annualBudgets={annualBudgets}
              onNewBudget={() => setShowBudgetModal(true)}
              onExecuteBudget={(b) => {
                setSelectedBudgetForExecution(b);
                setExecutionAmount(15000);
              }}
            />
          )}

          {activeTab === 'metas_operativas' && (
            <CostAccountingGoalsTab
              loading={loading}
              budgetGoals={budgetGoals}
              onNewGoal={() => setShowGoalModal(true)}
            />
          )}

          {activeTab === 'razones_financieras' && (
            <CostAccountingRatiosTab
              loading={loading}
              financialRatios={financialRatios}
              onCalculateRatios={() => setShowRatiosModal(true)}
            />
          )}

          {activeTab === 'flujo_efectivo' && (
            <CostAccountingCashFlowTab
              loading={loading}
              cashFlowForecasts={cashFlowForecasts}
              onNewForecast={() => setShowForecastModal(true)}
              onReconcileForecast={(f) => {
                setSelectedForecastForReconcile(f);
                setReconcileAmount(f.expectedAmount);
              }}
            />
          )}

          {activeTab === 'costo_ieps' && (
            <CostAccountingIepsTab
              loading={loading}
              taxFuelIeps={taxFuelIeps}
              onNewIeps={() => setShowIepsModal(true)}
            />
          )}

          <CostAccountingModalsPart1
            showCostCenterModal={showCostCenterModal}
            setShowCostCenterModal={setShowCostCenterModal}
            costCenterForm={costCenterForm}
            setCostCenterForm={setCostCenterForm}
            handleCreateCostCenter={handleCreateCostCenter}
            showBudgetModal={showBudgetModal}
            setShowBudgetModal={setShowBudgetModal}
            budgetForm={budgetForm}
            setBudgetForm={setBudgetForm}
            handleCreateAnnualBudget={handleCreateAnnualBudget}
            selectedBudgetForExecution={selectedBudgetForExecution}
            setSelectedBudgetForExecution={setSelectedBudgetForExecution}
            executionAmount={executionAmount}
            setExecutionAmount={setExecutionAmount}
            handleRecordBudgetExecution={handleRecordBudgetExecution}
          />

          <CostAccountingModalsPart2
            showGoalModal={showGoalModal}
            setShowGoalModal={setShowGoalModal}
            goalForm={goalForm}
            setGoalForm={setGoalForm}
            handleCreateGoal={handleCreateGoal}
            showRatiosModal={showRatiosModal}
            setShowRatiosModal={setShowRatiosModal}
            ratiosForm={ratiosForm}
            setRatiosForm={setRatiosForm}
            handleCalculateRatios={handleCalculateRatios}
            showForecastModal={showForecastModal}
            setShowForecastModal={setShowForecastModal}
            forecastForm={forecastForm}
            setForecastForm={setForecastForm}
            handleCreateForecast={handleCreateForecast}
            selectedForecastForReconcile={selectedForecastForReconcile}
            setSelectedForecastForReconcile={setSelectedForecastForReconcile}
            reconcileAmount={reconcileAmount}
            setReconcileAmount={setReconcileAmount}
            reconcileNotes={reconcileNotes}
            setReconcileNotes={setReconcileNotes}
            handleReconcileForecast={handleReconcileForecast}
            showIepsModal={showIepsModal}
            setShowIepsModal={setShowIepsModal}
            iepsForm={iepsForm}
            setIepsForm={setIepsForm}
            handleCreateIeps={handleCreateIeps}
          />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};
