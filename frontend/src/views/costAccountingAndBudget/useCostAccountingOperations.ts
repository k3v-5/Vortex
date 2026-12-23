import { useState } from 'react';
import { api } from '../../api/client';
import {
  CreateCostCenterRequest,
  CreateAnnualBudgetRequest,
  AnnualBudgetDto,
  CreateBudgetGoalRequest,
  CalculateFinancialRatiosRequest,
  CreateCashFlowForecastRequest,
  CashFlowForecastScheduleDto,
  CreateTaxFuelIepsCostParameterRequest,
} from '../../types/modular-engine';
import { initialCostCenterForm } from './costAccountingTypes';

interface UseCostAccountingOperationsProps {
  selectedCompanyId: number;
  loadData: () => Promise<void>;
  costCenterForm: CreateCostCenterRequest;
  setCostCenterForm: React.Dispatch<React.SetStateAction<CreateCostCenterRequest>>;
  setShowCostCenterModal: (val: boolean) => void;
  budgetForm: CreateAnnualBudgetRequest;
  setShowBudgetModal: (val: boolean) => void;
  selectedBudgetForExecution: AnnualBudgetDto | null;
  setSelectedBudgetForExecution: (b: AnnualBudgetDto | null) => void;
  executionAmount: number;
  goalForm: CreateBudgetGoalRequest;
  setShowGoalModal: (val: boolean) => void;
  ratiosForm: CalculateFinancialRatiosRequest;
  setShowRatiosModal: (val: boolean) => void;
  forecastForm: CreateCashFlowForecastRequest;
  setShowForecastModal: (val: boolean) => void;
  selectedForecastForReconcile: CashFlowForecastScheduleDto | null;
  setSelectedForecastForReconcile: (f: CashFlowForecastScheduleDto | null) => void;
  reconcileAmount: number;
  reconcileNotes: string;
  iepsForm: CreateTaxFuelIepsCostParameterRequest;
  setShowIepsModal: (val: boolean) => void;
}

export function useCostAccountingOperations({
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
}: UseCostAccountingOperationsProps) {
  const [feedbackMessage, setFeedbackMessage] = useState<{ text: string; type: 'success' | 'error' } | null>(null);

  const showNotification = (text: string, type: 'success' | 'error' = 'success') => {
    setFeedbackMessage({ text, type });
    setTimeout(() => setFeedbackMessage(null), 5000);
  };

  const handleCreateCostCenter = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const created = await api.costAccounting.createCostCenter(
        { ...costCenterForm, companyId: selectedCompanyId },
        selectedCompanyId
      );
      if (created) {
        showNotification(`Centro de costo ${created.code} registrado correctamente.`);
        setShowCostCenterModal(false);
        setCostCenterForm(initialCostCenterForm(selectedCompanyId));
        await loadData();
      }
    } catch (err: any) {
      showNotification(err?.message || 'Error al registrar el centro de costos.', 'error');
    }
  };

  const handleCreateAnnualBudget = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const created = await api.costAccounting.createAnnualBudget(
        { ...budgetForm, companyId: selectedCompanyId },
        selectedCompanyId
      );
      if (created) {
        showNotification(`Partida presupuestal para cuenta ${created.accountCode} registrada correctamente.`);
        setShowBudgetModal(false);
        await loadData();
      }
    } catch (err: any) {
      showNotification(err?.message || 'Error al guardar la partida presupuestal.', 'error');
    }
  };

  const handleRecordBudgetExecution = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedBudgetForExecution) return;
    try {
      const updated = await api.costAccounting.recordBudgetExecution(
        selectedBudgetForExecution.id,
        Number(executionAmount),
        selectedCompanyId
      );
      if (updated) {
        showNotification(`Ejecución de $${Number(executionAmount).toLocaleString()} aplicada a la partida ${updated.accountCode}.`);
        setSelectedBudgetForExecution(null);
        await loadData();
      }
    } catch (err: any) {
      showNotification(err?.message || 'Error al aplicar ejecución presupuestal.', 'error');
    }
  };

  const handleCreateGoal = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const created = await api.costAccounting.createBudgetGoal(
        { ...goalForm, companyId: selectedCompanyId },
        selectedCompanyId
      );
      if (created) {
        showNotification(`Meta operativa ${created.conceptCode} fijada correctamente.`);
        setShowGoalModal(false);
        await loadData();
      }
    } catch (err: any) {
      showNotification(err?.message || 'Error al fijar la meta operativa.', 'error');
    }
  };

  const handleCalculateRatios = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const created = await api.costAccounting.calculateFinancialRatios(
        { ...ratiosForm, companyId: selectedCompanyId },
        selectedCompanyId
      );
      if (created) {
        showNotification(`Razones financieras calculadas con calificación ${created.financialHealthGrade} (${created.fiscalPeriod}).`);
        setShowRatiosModal(false);
        await loadData();
      }
    } catch (err: any) {
      showNotification(err?.message || 'Error al calcular razones financieras.', 'error');
    }
  };

  const handleCreateForecast = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const created = await api.costAccounting.createCashFlowForecast(
        { ...forecastForm, companyId: selectedCompanyId },
        selectedCompanyId
      );
      if (created) {
        showNotification(`Compromiso de ${created.forecastType.toLowerCase()} ${created.forecastFolio} programado con éxito.`);
        setShowForecastModal(false);
        await loadData();
      }
    } catch (err: any) {
      showNotification(err?.message || 'Error al programar flujo de efectivo.', 'error');
    }
  };

  const handleReconcileForecast = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedForecastForReconcile) return;
    try {
      const updated = await api.costAccounting.reconcileCashFlowForecast(
        selectedForecastForReconcile.id,
        {
          forecastId: selectedForecastForReconcile.id,
          companyId: selectedCompanyId,
          actualReceivedAmount: Number(reconcileAmount),
          paymentDateUtc: new Date().toISOString(),
          notes: reconcileNotes,
        },
        selectedCompanyId
      );
      if (updated) {
        showNotification(`Pronóstico ${updated.forecastFolio} conciliado exitosamente.`);
        setSelectedForecastForReconcile(null);
        await loadData();
      }
    } catch (err: any) {
      showNotification(err?.message || 'Error al conciliar flujo.', 'error');
    }
  };

  const handleCreateIeps = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const created = await api.costAccounting.createTaxFuelIeps(
        { ...iepsForm, companyId: selectedCompanyId },
        selectedCompanyId
      );
      if (created) {
        showNotification(`Parámetro IEPS para ${created.fuelTypeDescription} decretado exitosamente.`);
        setShowIepsModal(false);
        await loadData();
      }
    } catch (err: any) {
      showNotification(err?.message || 'Error al registrar parámetro fiscal IEPS.', 'error');
    }
  };

  return {
    feedbackMessage,
    showNotification,
    handleCreateCostCenter,
    handleCreateAnnualBudget,
    handleRecordBudgetExecution,
    handleCreateGoal,
    handleCalculateRatios,
    handleCreateForecast,
    handleReconcileForecast,
    handleCreateIeps,
  };
}
