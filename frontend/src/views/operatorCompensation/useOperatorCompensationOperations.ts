import { useState, useEffect, useCallback, useMemo } from 'react';
import { api, getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import {
  OperatorCompensationDashboardKpis,
  OperatorWageScaleDto,
  OperatorWageMatrixRuleDto,
  OperatorSuaAffiliationMovementDto,
  OperatorDebtBalanceDto,
  TripCompensationResultDto,
} from '../../types/modular-engine';
import {
  createInitialScaleForm,
  createInitialRuleForm,
  createInitialSuaForm,
  createInitialDebtForm,
} from './operatorCompensationInitialForms';

export function useOperatorCompensationOperations(propCompanyId?: number) {
  const { user, availableCompanies, switchCompany } = useAuth();
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(
    propCompanyId || getActiveCompanyId() || 1
  );
  const companyId = selectedCompanyId;

  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
      user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );

  useEffect(() => {
    if (propCompanyId) {
      setSelectedCompanyId(propCompanyId);
    }
  }, [propCompanyId]);

  const handleCompanyChange = (newCompanyId: number) => {
    setSelectedCompanyId(newCompanyId);
    setActiveCompanyId(newCompanyId);
    void switchCompany(newCompanyId);
  };

  const companyOptions = useMemo(
    () =>
      availableCompanies.map((c) => ({
        value: String(c.id),
        label: c.name,
      })),
    [availableCompanies]
  );

  const [activeTab, setActiveTab] = useState<string>('scales');

  const [kpis, setKpis] = useState<OperatorCompensationDashboardKpis | null>(null);
  const [wageScales, setWageScales] = useState<OperatorWageScaleDto[]>([]);
  const [matrixRules, setMatrixRules] = useState<OperatorWageMatrixRuleDto[]>([]);
  const [suaMovements, setSuaMovements] = useState<OperatorSuaAffiliationMovementDto[]>([]);
  const [debts, setDebts] = useState<OperatorDebtBalanceDto[]>([]);

  const [isLoadingKpis, setIsLoadingKpis] = useState<boolean>(false);
  const [isLoadingData, setIsLoadingData] = useState<boolean>(false);
  const [isSubmitting, setIsSubmitting] = useState<boolean>(false);
  const [errorMessage, setErrorMessage] = useState<string | null>(null);
  const [modalError, setModalError] = useState<string | null>(null);
  const clearModalError = () => setModalError(null);

  const [isScaleModalOpen, setIsScaleModalOpenState] = useState<boolean>(false);
  const [isRuleModalOpen, setIsRuleModalOpenState] = useState<boolean>(false);
  const [isSuaModalOpen, setIsSuaModalOpenState] = useState<boolean>(false);
  const [isDebtModalOpen, setIsDebtModalOpenState] = useState<boolean>(false);
  const [isPaymentModalOpen, setIsPaymentModalOpenState] = useState<boolean>(false);

  const setIsScaleModalOpen = (open: boolean) => { setModalError(null); setIsScaleModalOpenState(open); };
  const setIsRuleModalOpen = (open: boolean) => { setModalError(null); setIsRuleModalOpenState(open); };
  const setIsSuaModalOpen = (open: boolean) => { setModalError(null); setIsSuaModalOpenState(open); };
  const setIsDebtModalOpen = (open: boolean) => { setModalError(null); setIsDebtModalOpenState(open); };
  const setIsPaymentModalOpen = (open: boolean) => { setModalError(null); setIsPaymentModalOpenState(open); };
  const [selectedDebtForPayment, setSelectedDebtForPayment] = useState<OperatorDebtBalanceDto | null>(null);
  const [activeBrowserKey, setActiveBrowserKey] = useState<string | null>(null);

  const [simLoadedKm, setSimLoadedKm] = useState<number>(0);
  const [simEmptyKm, setSimEmptyKm] = useState<number>(0);
  const [simIsHazMat, setSimIsHazMat] = useState<boolean>(false);
  const [simIsFullDouble, setSimIsFullDouble] = useState<boolean>(false);
  const [simIsBorderTransfer, setSimIsBorderTransfer] = useState<boolean>(false);
  const [simIsPrimaryOperator, setSimIsPrimaryOperator] = useState<boolean>(true);
  const [simEmployeeId, setSimEmployeeId] = useState<number>(1);
  const [simSelectedScaleId, setSimSelectedScaleId] = useState<number>(0);
  const [simResult, setSimResult] = useState<TripCompensationResultDto | null>(null);

  const [scaleForm, setScaleForm] = useState(() => createInitialScaleForm(selectedCompanyId));
  const [ruleForm, setRuleForm] = useState(() => createInitialRuleForm(selectedCompanyId));
  const [suaForm, setSuaForm] = useState(() => createInitialSuaForm(selectedCompanyId));
  const [debtForm, setDebtForm] = useState(() => createInitialDebtForm(selectedCompanyId));

  const [paymentAmount, setPaymentAmount] = useState<number>(0);
  const [paymentRef, setPaymentRef] = useState<string>('');

  const fetchKpis = useCallback(async () => {
    setIsLoadingKpis(true);
    try {
      const data = await api.operatorCompensation.getKpis(selectedCompanyId);
      setKpis(data);
      setErrorMessage(null);
    } catch (err: unknown) {
      setErrorMessage(err instanceof Error ? err.message : 'Error al cargar KPIs de compensación');
    } finally {
      setIsLoadingKpis(false);
    }
  }, [selectedCompanyId]);

  const fetchData = useCallback(async () => {
    setIsLoadingData(true);
    setErrorMessage(null);
    try {
      const [scalesData, rulesData, suaData, debtsData] = await Promise.all([
        api.operatorCompensation.getWageScales(selectedCompanyId),
        api.operatorCompensation.getMatrixRules({ companyId: selectedCompanyId }),
        api.operatorCompensation.getSuaMovements({ companyId: selectedCompanyId }),
        api.operatorCompensation.getDebts({ companyId: selectedCompanyId }),
      ]);
      setWageScales(scalesData);
      setMatrixRules(rulesData);
      setSuaMovements(suaData);
      setDebts(debtsData);
      if (scalesData.length > 0 && simSelectedScaleId === 0) {
        setSimSelectedScaleId(scalesData[0].id);
      }
    } catch (err: unknown) {
      setErrorMessage(err instanceof Error ? err.message : 'Error al consultar datos de compensación');
    } finally {
      setIsLoadingData(false);
    }
  }, [selectedCompanyId, simSelectedScaleId]);

  useEffect(() => {
    void fetchKpis();
    void fetchData();
  }, [fetchKpis, fetchData]);

  const handleCreateScale = async () => {
    if (!scaleForm.code.trim() || !scaleForm.name.trim()) {
      setModalError('Debe ingresar código y nombre del tabulador.');
      return;
    }
    setIsSubmitting(true);
    setModalError(null);
    try {
      await api.operatorCompensation.createWageScale({ ...scaleForm, companyId: selectedCompanyId });
      setIsScaleModalOpenState(false);
      await fetchKpis();
      await fetchData();
    } catch (err: unknown) {
      setModalError(`Error al registrar tabulador: ${err instanceof Error ? err.message : 'Error desconocido'}`);
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleCreateRule = async () => {
    if (!ruleForm.ruleName.trim()) {
      setModalError('Debe ingresar un nombre descriptivo para la regla.');
      return;
    }
    setIsSubmitting(true);
    setModalError(null);
    try {
      await api.operatorCompensation.createMatrixRule({
        ...ruleForm,
        companyId: selectedCompanyId,
        wageScaleId: simSelectedScaleId || wageScales[0]?.id || 1,
      });
      setIsRuleModalOpenState(false);
      await fetchKpis();
      await fetchData();
    } catch (err: unknown) {
      setModalError(`Error al registrar regla: ${err instanceof Error ? err.message : 'Error desconocido'}`);
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleRegisterSua = async () => {
    setIsSubmitting(true);
    setModalError(null);
    try {
      await api.operatorCompensation.registerSuaMovement({ ...suaForm, companyId: selectedCompanyId });
      setIsSuaModalOpenState(false);
      await fetchKpis();
      await fetchData();
    } catch (err: unknown) {
      setModalError(`Error al registrar movimiento SUA: ${err instanceof Error ? err.message : 'Error desconocido'}`);
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleExportSua = async () => {
    try {
      setErrorMessage(null);
      const ids = suaMovements.map((m) => m.id);
      if (ids.length === 0) {
        setErrorMessage('No hay movimientos registrados para exportar.');
        return;
      }
      const txt = await api.operatorCompensation.exportSuaBatch(selectedCompanyId, ids);
      const blob = new Blob([txt], { type: 'text/plain' });
      const url = URL.createObjectURL(blob);
      const a = document.createElement('a');
      a.href = url;
      a.download = `SUA_MOVIMIENTOS_${new Date().toISOString().split('T')[0]}.txt`;
      a.click();
      URL.revokeObjectURL(url);
      await fetchKpis();
      await fetchData();
    } catch (err: unknown) {
      setErrorMessage(`Error al exportar lote SUA: ${err instanceof Error ? err.message : 'Error desconocido'}`);
    }
  };

  const handleRegisterDebt = async () => {
    if (!debtForm.folioReference.trim()) {
      setModalError('Debe ingresar una referencia de folio.');
      return;
    }
    setIsSubmitting(true);
    setModalError(null);
    try {
      await api.operatorCompensation.registerDebt({ ...debtForm, companyId: selectedCompanyId });
      setIsDebtModalOpenState(false);
      await fetchKpis();
      await fetchData();
    } catch (err: unknown) {
      setModalError(`Error al registrar adeudo: ${err instanceof Error ? err.message : 'Error desconocido'}`);
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleApplyPayment = async () => {
    if (!selectedDebtForPayment || paymentAmount <= 0) {
      setModalError('Ingrese un importe de abono mayor a cero.');
      return;
    }
    setIsSubmitting(true);
    setModalError(null);
    try {
      await api.operatorCompensation.applyDebtPayment({
        companyId: selectedCompanyId,
        debtId: selectedDebtForPayment.id,
        paymentAmount,
        paymentReference: paymentRef,
      });
      setIsPaymentModalOpenState(false);
      setSelectedDebtForPayment(null);
      await fetchKpis();
      await fetchData();
    } catch (err: unknown) {
      setModalError(`Error al registrar abono: ${err instanceof Error ? err.message : 'Error desconocido'}`);
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleCalculateTrip = async () => {
    if (simSelectedScaleId <= 0 && wageScales.length > 0) {
      setSimSelectedScaleId(wageScales[0].id);
    }
    setErrorMessage(null);
    try {
      const res = await api.operatorCompensation.calculateTripPay({
        companyId: selectedCompanyId,
        wageScaleId: simSelectedScaleId || wageScales[0]?.id || 1,
        loadedKilometers: simLoadedKm,
        emptyKilometers: simEmptyKm,
        isHazMat: simIsHazMat,
        isFullDouble: simIsFullDouble,
        isBorderTransfer: simIsBorderTransfer,
        isPrimaryOperator: simIsPrimaryOperator,
        employeeId: simEmployeeId,
      });
      setSimResult(res);
    } catch (err: unknown) {
      setErrorMessage(`Error en simulación de sueldo: ${err instanceof Error ? err.message : 'Error desconocido'}`);
    }
  };

  const handleOpenPaymentModal = (debt: OperatorDebtBalanceDto) => {
    setModalError(null);
    setSelectedDebtForPayment(debt);
    setPaymentAmount(Math.min(debt.balanceRemaining, debt.maxDeductionPerSettlement));
    setIsPaymentModalOpenState(true);
  };

  return {
    companyId,
    selectedCompanyId,
    isPlatformOwner,
    companyOptions,
    handleCompanyChange,
    activeTab,
    setActiveTab,
    kpis,
    wageScales,
    matrixRules,
    suaMovements,
    debts,
    isLoadingKpis,
    isLoadingData,
    isSubmitting,
    errorMessage,
    modalError,
    clearModalError,
    fetchKpis,
    fetchData,
    isScaleModalOpen,
    setIsScaleModalOpen,
    isRuleModalOpen,
    setIsRuleModalOpen,
    isSuaModalOpen,
    setIsSuaModalOpen,
    isDebtModalOpen,
    setIsDebtModalOpen,
    isPaymentModalOpen,
    setIsPaymentModalOpen,
    selectedDebtForPayment,
    activeBrowserKey,
    setActiveBrowserKey,
    simLoadedKm,
    setSimLoadedKm,
    simEmptyKm,
    setSimEmptyKm,
    simIsHazMat,
    setSimIsHazMat,
    simIsFullDouble,
    setSimIsFullDouble,
    simIsBorderTransfer,
    setSimIsBorderTransfer,
    simIsPrimaryOperator,
    setSimIsPrimaryOperator,
    simEmployeeId,
    setSimEmployeeId,
    simSelectedScaleId,
    setSimSelectedScaleId,
    simResult,
    scaleForm,
    setScaleForm,
    ruleForm,
    setRuleForm,
    suaForm,
    setSuaForm,
    debtForm,
    setDebtForm,
    paymentAmount,
    setPaymentAmount,
    paymentRef,
    setPaymentRef,
    handleCreateScale,
    handleCreateRule,
    handleRegisterSua,
    handleExportSua,
    handleRegisterDebt,
    handleApplyPayment,
    handleCalculateTrip,
    handleOpenPaymentModal,
  };
}
