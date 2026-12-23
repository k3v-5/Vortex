import { useState, useEffect, useCallback, useMemo } from 'react';
import { api, getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import {
  CostAccountingKpiDto,
  CostCenterDto,
  CreateCostCenterRequest,
  AnnualBudgetDto,
  CreateAnnualBudgetRequest,
  BudgetOperationalGoalDto,
  CreateBudgetGoalRequest,
  FinancialRatioAnalysisDto,
  CalculateFinancialRatiosRequest,
  CashFlowForecastScheduleDto,
  CreateCashFlowForecastRequest,
  TaxFuelIepsCostParameterDto,
  CreateTaxFuelIepsCostParameterRequest,
} from '../../types/modular-engine';
import {
  CostAccountingTab,
  initialCostCenterForm,
  initialBudgetForm,
  initialGoalForm,
  initialRatiosForm,
  initialForecastForm,
  initialIepsForm,
} from './costAccountingTypes';
import { useCostAccountingOperations } from './useCostAccountingOperations';

export function useCostAccounting(initialCompanyId?: number) {
  const { user, availableCompanies } = useAuth();
  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
    user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );

  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(
    initialCompanyId || user?.activeCompanyId || getActiveCompanyId() || 1
  );

  const handleCompanyChange = (newCompanyId: number) => {
    setSelectedCompanyId(newCompanyId);
    setActiveCompanyId(newCompanyId);
  };

  useEffect(() => {
    if (initialCompanyId && initialCompanyId !== selectedCompanyId) {
      setSelectedCompanyId(initialCompanyId);
    }
  }, [initialCompanyId, selectedCompanyId]);

  useEffect(() => {
    setActiveCompanyId(selectedCompanyId);
  }, [selectedCompanyId]);

  const [activeTab, setActiveTab] = useState<CostAccountingTab>('centros_costo');
  const [loading, setLoading] = useState<boolean>(true);
  const [error, setError] = useState<string | null>(null);
  const [kpis, setKpis] = useState<CostAccountingKpiDto | null>(null);

  const [costCenters, setCostCenters] = useState<CostCenterDto[]>([]);
  const [showCostCenterModal, setShowCostCenterModal] = useState<boolean>(false);
  const [costCenterForm, setCostCenterForm] = useState<CreateCostCenterRequest>(
    initialCostCenterForm(selectedCompanyId)
  );

  const [annualBudgets, setAnnualBudgets] = useState<AnnualBudgetDto[]>([]);
  const [showBudgetModal, setShowBudgetModal] = useState<boolean>(false);
  const [budgetForm, setBudgetForm] = useState<CreateAnnualBudgetRequest>(
    initialBudgetForm(selectedCompanyId)
  );
  const [selectedBudgetForExecution, setSelectedBudgetForExecution] = useState<AnnualBudgetDto | null>(null);
  const [executionAmount, setExecutionAmount] = useState<number>(0);

  const [budgetGoals, setBudgetGoals] = useState<BudgetOperationalGoalDto[]>([]);
  const [showGoalModal, setShowGoalModal] = useState<boolean>(false);
  const [goalForm, setGoalForm] = useState<CreateBudgetGoalRequest>(
    initialGoalForm(selectedCompanyId)
  );

  const [financialRatios, setFinancialRatios] = useState<FinancialRatioAnalysisDto[]>([]);
  const [showRatiosModal, setShowRatiosModal] = useState<boolean>(false);
  const [ratiosForm, setRatiosForm] = useState<CalculateFinancialRatiosRequest>(
    initialRatiosForm(selectedCompanyId)
  );

  const [cashFlowForecasts, setCashFlowForecasts] = useState<CashFlowForecastScheduleDto[]>([]);
  const [showForecastModal, setShowForecastModal] = useState<boolean>(false);
  const [forecastForm, setForecastForm] = useState<CreateCashFlowForecastRequest>(
    initialForecastForm(selectedCompanyId)
  );
  const [selectedForecastForReconcile, setSelectedForecastForReconcile] = useState<CashFlowForecastScheduleDto | null>(null);
  const [reconcileAmount, setReconcileAmount] = useState<number>(0);
  const [reconcileNotes, setReconcileNotes] = useState<string>('');

  const [taxFuelIeps, setTaxFuelIeps] = useState<TaxFuelIepsCostParameterDto[]>([]);
  const [showIepsModal, setShowIepsModal] = useState<boolean>(false);
  const [iepsForm, setIepsForm] = useState<CreateTaxFuelIepsCostParameterRequest>(
    initialIepsForm(selectedCompanyId)
  );

  const loadData = useCallback(async () => {
    setLoading(true);
    try {
      const [kpiRes, ccRes, budRes, goalRes, ratRes, cfRes, iepsRes] = await Promise.all([
        api.costAccounting.getKpis(selectedCompanyId),
        api.costAccounting.getCostCenters(selectedCompanyId, 1, 50),
        api.costAccounting.getAnnualBudgets(selectedCompanyId, 2026, 1, 50),
        api.costAccounting.getBudgetGoals(selectedCompanyId, 2026, 1, 50),
        api.costAccounting.getFinancialRatios(selectedCompanyId, undefined, 1, 50),
        api.costAccounting.getCashFlowForecasts(selectedCompanyId, undefined, 1, 50),
        api.costAccounting.getTaxFuelIeps(selectedCompanyId, 1, 50),
      ]);

      if (kpiRes) setKpis(kpiRes);
      if (ccRes?.items) setCostCenters(ccRes.items);
      if (budRes?.items) setAnnualBudgets(budRes.items);
      if (goalRes?.items) setBudgetGoals(goalRes.items);
      if (ratRes?.items) setFinancialRatios(ratRes.items);
      if (cfRes?.items) setCashFlowForecasts(cfRes.items);
      if (iepsRes?.items) setTaxFuelIeps(iepsRes.items);
    } catch (err: any) {
      setError(err?.message || 'Error al cargar datos de contabilidad de costos y presupuestos');
    } finally {
      setLoading(false);
    }
  }, [selectedCompanyId]);

  useEffect(() => {
    loadData();
  }, [loadData]);

  const operations = useCostAccountingOperations({
    selectedCompanyId,
    loadData,
    costCenterForm,
    setCostCenterForm,
    setShowCostCenterModal,
    budgetForm,
    setShowBudgetModal,
    selectedBudgetForExecution,
    setSelectedBudgetForExecution,
    executionAmount,
    goalForm,
    setShowGoalModal,
    ratiosForm,
    setShowRatiosModal,
    forecastForm,
    setShowForecastModal,
    selectedForecastForReconcile,
    setSelectedForecastForReconcile,
    reconcileAmount,
    reconcileNotes,
    iepsForm,
    setShowIepsModal,
  });

  const companyOptions = useMemo(() => {
    if (availableCompanies && availableCompanies.length > 0) {
      return availableCompanies.map((c) => ({
        value: String(c.id),
        label: `${c.id} - ${c.name || `Empresa ${c.id}`}`,
      }));
    }
    return [{ value: String(selectedCompanyId), label: `Empresa ${selectedCompanyId}` }];
  }, [availableCompanies, selectedCompanyId]);

  const currentCompanyName = useMemo(() => {
    const found = companyOptions.find((c) => c.value === String(selectedCompanyId));
    return found?.label || `Empresa ${selectedCompanyId}`;
  }, [companyOptions, selectedCompanyId]);

  return {
    isPlatformOwner,
    selectedCompanyId,
    handleCompanyChange,
    companyOptions,
    currentCompanyName,
    activeTab,
    setActiveTab,
    loading,
    error,
    setError,
    kpis,
    loadData,
    costCenters,
    showCostCenterModal,
    setShowCostCenterModal,
    costCenterForm,
    setCostCenterForm,
    annualBudgets,
    showBudgetModal,
    setShowBudgetModal,
    budgetForm,
    setBudgetForm,
    selectedBudgetForExecution,
    setSelectedBudgetForExecution,
    executionAmount,
    setExecutionAmount,
    budgetGoals,
    showGoalModal,
    setShowGoalModal,
    goalForm,
    setGoalForm,
    financialRatios,
    showRatiosModal,
    setShowRatiosModal,
    ratiosForm,
    setRatiosForm,
    cashFlowForecasts,
    showForecastModal,
    setShowForecastModal,
    forecastForm,
    setForecastForm,
    selectedForecastForReconcile,
    setSelectedForecastForReconcile,
    reconcileAmount,
    setReconcileAmount,
    reconcileNotes,
    setReconcileNotes,
    taxFuelIeps,
    showIepsModal,
    setShowIepsModal,
    iepsForm,
    setIepsForm,
    ...operations,
  };
}
