import { useState, useEffect, useMemo } from 'react';
import { api, getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import {
  PayrollEnginePeriodDto,
  PayrollEngineReceiptDto,
  PayrollEnginePerceptionCatalogDto,
  PayrollEngineDeductionCatalogDto,
  PayrollEngineDashboardSummaryDto,
  PayrollEngineGrossNetSimulationResponse,
  CreatePayrollEnginePeriodRequest,
  CalculatePayrollEngineReceiptRequest,
  AuthorizePayrollEnginePeriodRequest,
  PayrollPeriodType,
} from '../../types/modular-engine';
import { PayrollManagementTabId, FeedbackMessage } from './types';

export function usePayrollManagementOperations(propCompanyId?: number) {
  const { user, availableCompanies, switchCompany } = useAuth();
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(
    propCompanyId || getActiveCompanyId() || user?.activeCompanyId || 1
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

  const dynamicCompanyOptions = useMemo(
    () => availableCompanies.map((c) => ({ value: String(c.id), label: `${c.id} - ${c.name}` })),
    [availableCompanies]
  );

  const activeCompanyLabel = useMemo(
    () => availableCompanies.find((c) => c.id === companyId)?.name || 'Vortex Transportes',
    [availableCompanies, companyId]
  );

  const handleCompanyChange = (newCompanyId: number) => {
    setSelectedCompanyId(newCompanyId);
    setActiveCompanyId(newCompanyId);
    switchCompany(newCompanyId);
  };

  const [activeTab, setActiveTab] = useState<PayrollManagementTabId>('periodos');
  const [kpis, setKpis] = useState<PayrollEngineDashboardSummaryDto | null>(null);
  const [periods, setPeriods] = useState<PayrollEnginePeriodDto[]>([]);
  const [selectedPeriodId, setSelectedPeriodId] = useState<number | null>(null);
  const [receipts, setReceipts] = useState<PayrollEngineReceiptDto[]>([]);
  const [perceptions, setPerceptions] = useState<PayrollEnginePerceptionCatalogDto[]>([]);
  const [deductions, setDeductions] = useState<PayrollEngineDeductionCatalogDto[]>([]);
  const [loading, setLoading] = useState<boolean>(true);
  const [feedbackMessage, setFeedbackMessage] = useState<FeedbackMessage | null>(null);

  const [showNewPeriodModal, setShowNewPeriodModal] = useState<boolean>(false);
  const [showNewReceiptModal, setShowNewReceiptModal] = useState<boolean>(false);
  const [showAuthorizeModal, setShowAuthorizeModal] = useState<boolean>(false);
  const [selectedReceiptDetail, setSelectedReceiptDetail] = useState<PayrollEngineReceiptDto | null>(null);

  const [newPeriodCode, setNewPeriodCode] = useState<string>('');
  const [newPeriodYear, setNewPeriodYear] = useState<number>(2026);
  const [newPeriodNumber, setNewPeriodNumber] = useState<number>(1);
  const [newPeriodType, setNewPeriodType] = useState<PayrollPeriodType>('Quincenal');
  const [newPeriodStart, setNewPeriodStart] = useState<string>('');
  const [newPeriodEnd, setNewPeriodEnd] = useState<string>('');
  const [newPeriodPayment, setNewPeriodPayment] = useState<string>('');
  const [newPeriodNotes, setNewPeriodNotes] = useState<string>('');

  const [authFirstUser, setAuthFirstUser] = useState<string>('');
  const [authSecondUser, setAuthSecondUser] = useState<string>('');

  const [recEmpNumber, setRecEmpNumber] = useState<string>('');
  const [recEmpName, setRecEmpName] = useState<string>('');
  const [recEmpRfc, setRecEmpRfc] = useState<string>('');
  const [recEmpCurp, setRecEmpCurp] = useState<string>('');
  const [recEmpNss, setRecEmpNss] = useState<string>('');
  const [recPosition, setRecPosition] = useState<string>('Operador Quinta Rueda');
  const [recDepartment, setRecDepartment] = useState<string>('Operaciones y Tráfico');
  const [recDailySalary, setRecDailySalary] = useState<number>(650);
  const [recSeniority, setRecSeniority] = useState<number>(3);
  const [recDaysWorked, setRecDaysWorked] = useState<number>(15);
  const [recBonuses, setRecBonuses] = useState<number>(0);
  const [recOvertime, setRecOvertime] = useState<number>(0);
  const [recDeductions, setRecDeductions] = useState<number>(0);
  const [recBank, setRecBank] = useState<string>('BBVA Bancomer');
  const [recClabe, setRecClabe] = useState<string>('012180001234567890');

  const [simTargetAmount, setSimTargetAmount] = useState<number>(15000);
  const [simIsNetTarget, setSimIsNetTarget] = useState<boolean>(true);
  const [simPeriodType, setSimPeriodType] = useState<PayrollPeriodType>('Quincenal');
  const [simSeniority, setSimSeniority] = useState<number>(2);
  const [simCalculating, setSimCalculating] = useState<boolean>(false);
  const [simResult, setSimResult] = useState<PayrollEngineGrossNetSimulationResponse | null>(null);

  const loadData = async () => {
    setLoading(true);
    try {
      const [kpiRes, perRes, catPerc, catDeduc] = await Promise.all([
        api.getPayrollEngineDashboardSummary(selectedCompanyId),
        api.getPayrollEnginePeriods(selectedCompanyId),
        api.getPayrollEnginePerceptions(selectedCompanyId),
        api.getPayrollEngineDeductions(selectedCompanyId),
      ]);

      setKpis(kpiRes);
      setPeriods(perRes);
      setPerceptions(catPerc);
      setDeductions(catDeduc);

      const activeOrFirstPeriod = perRes.find((p: PayrollEnginePeriodDto) => p.status === 'Borrador' || p.status === 'Calculado') || perRes[0];
      if (activeOrFirstPeriod) {
        setSelectedPeriodId(activeOrFirstPeriod.id);
        const recRes = await api.getPayrollEngineReceiptsByPeriod(activeOrFirstPeriod.id, selectedCompanyId);
        setReceipts(recRes);
      } else {
        setSelectedPeriodId(null);
        setReceipts([]);
      }
    } catch {
      setFeedbackMessage({ type: 'error', text: 'Error al cargar los datos del motor de nómina.' });
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    loadData();
  }, [selectedCompanyId]);

  const handlePeriodChange = async (periodId: number) => {
    setSelectedPeriodId(periodId);
    try {
      const recRes = await api.getPayrollEngineReceiptsByPeriod(periodId, selectedCompanyId);
      setReceipts(recRes);
    } catch {
      setFeedbackMessage({ type: 'error', text: 'Error al consultar recibos del periodo seleccionado.' });
    }
  };

  const handleCreatePeriod = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const payload: CreatePayrollEnginePeriodRequest = {
        periodCode: newPeriodCode,
        fiscalYear: Number(newPeriodYear),
        periodNumber: Number(newPeriodNumber),
        periodType: newPeriodType,
        startDateUtc: new Date(newPeriodStart).toISOString(),
        endDateUtc: new Date(newPeriodEnd).toISOString(),
        paymentDateUtc: new Date(newPeriodPayment).toISOString(),
        notes: newPeriodNotes,
      };
      await api.createPayrollEnginePeriod(payload, selectedCompanyId);
      setShowNewPeriodModal(false);
      setFeedbackMessage({ type: 'success', text: `Periodo ${newPeriodCode} creado exitosamente.` });
      await loadData();
    } catch {
      setFeedbackMessage({ type: 'error', text: 'Error al crear periodo de nómina.' });
    }
  };

  const handleAuthorizePeriod = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedPeriodId) return;
    try {
      const payload: AuthorizePayrollEnginePeriodRequest = {
        authorizedByUser: authFirstUser,
        secondAuthorizedByUser: authSecondUser.trim() || undefined,
      };
      await api.authorizePayrollEnginePeriod(selectedPeriodId, payload, selectedCompanyId);
      setShowAuthorizeModal(false);
      setFeedbackMessage({ type: 'success', text: 'Periodo autorizado formalmente con sello digital Control.' });
      await loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al autorizar periodo.';
      setFeedbackMessage({ type: 'error', text: msg });
    }
  };

  const handleCreateReceipt = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedPeriodId) {
      setFeedbackMessage({ type: 'error', text: 'Seleccione un periodo antes de calcular recibos.' });
      return;
    }
    try {
      const payload: CalculatePayrollEngineReceiptRequest = {
        payrollPeriodId: selectedPeriodId,
        employeeId: 0,
        employeeNumber: recEmpNumber,
        employeeName: recEmpName,
        employeeRfc: recEmpRfc,
        employeeCurp: recEmpCurp,
        employeeNss: recEmpNss,
        jobPosition: recPosition,
        department: recDepartment,
        dailySalary: Number(recDailySalary),
        yearsSeniority: Number(recSeniority),
        daysWorked: Number(recDaysWorked),
        additionalBonuses: Number(recBonuses),
        overtimePay: Number(recOvertime),
        additionalDeductions: Number(recDeductions),
        bankName: recBank,
        bankClabe: recClabe,
      };
      await api.calculatePayrollEngineReceipt(payload, selectedCompanyId);
      setShowNewReceiptModal(false);
      setFeedbackMessage({ type: 'success', text: `Recibo calculado exitosamente para ${recEmpName}.` });
      await loadData();
    } catch {
      setFeedbackMessage({ type: 'error', text: 'Error al calcular recibo. Revise RFC o importes.' });
    }
  };

  const handleStampReceipt = async (receiptId: number) => {
    try {
      const stampRes = await api.stampPayrollEngineReceipt(receiptId, selectedCompanyId);
      setFeedbackMessage({
        type: 'success',
        text: `Recibo timbrado exitosamente ante el SAT (CFDI 4.0 / PAC: ${stampRes.pacProvider}). UUID: ${stampRes.fiscalUuid}`,
      });
      await loadData();
    } catch {
      setFeedbackMessage({ type: 'error', text: 'Error durante el timbrado del recibo fiscal.' });
    }
  };

  const handleStampAll = async () => {
    if (!selectedPeriodId) return;
    try {
      const res = await api.stampAllPayrollEngineReceipts(selectedPeriodId, selectedCompanyId);
      setFeedbackMessage({
        type: 'success',
        text: `Timbrado masivo completado: ${res.stampedReceiptsCount} recibos timbrados ante el SAT.`,
      });
      await loadData();
    } catch {
      setFeedbackMessage({ type: 'error', text: 'Error al timbrar masivamente los recibos.' });
    }
  };

  const handleSimulateGrossNet = async (e: React.FormEvent) => {
    e.preventDefault();
    setSimCalculating(true);
    try {
      const res = await api.simulatePayrollEngineGrossNet(
        {
          targetAmount: Number(simTargetAmount),
          isNetTarget: simIsNetTarget,
          periodType: simPeriodType,
          yearsSeniority: Number(simSeniority),
        },
        selectedCompanyId
      );
      setSimResult(res);
    } catch {
      setFeedbackMessage({ type: 'error', text: 'Error al calcular simulación inversa.' });
    } finally {
      setSimCalculating(false);
    }
  };

  return {
    selectedCompanyId,
    companyId,
    isPlatformOwner,
    dynamicCompanyOptions,
    activeCompanyLabel,
    handleCompanyChange,
    activeTab,
    setActiveTab,
    kpis,
    periods,
    selectedPeriodId,
    setSelectedPeriodId,
    receipts,
    perceptions,
    deductions,
    loading,
    feedbackMessage,
    setFeedbackMessage,
    showNewPeriodModal,
    setShowNewPeriodModal,
    showNewReceiptModal,
    setShowNewReceiptModal,
    showAuthorizeModal,
    setShowAuthorizeModal,
    selectedReceiptDetail,
    setSelectedReceiptDetail,
    newPeriodCode,
    setNewPeriodCode,
    newPeriodYear,
    setNewPeriodYear,
    newPeriodNumber,
    setNewPeriodNumber,
    newPeriodType,
    setNewPeriodType,
    newPeriodStart,
    setNewPeriodStart,
    newPeriodEnd,
    setNewPeriodEnd,
    newPeriodPayment,
    setNewPeriodPayment,
    newPeriodNotes,
    setNewPeriodNotes,
    authFirstUser,
    setAuthFirstUser,
    authSecondUser,
    setAuthSecondUser,
    recEmpNumber,
    setRecEmpNumber,
    recEmpName,
    setRecEmpName,
    recEmpRfc,
    setRecEmpRfc,
    recEmpCurp,
    setRecEmpCurp,
    recEmpNss,
    setRecEmpNss,
    recPosition,
    setRecPosition,
    recDepartment,
    setRecDepartment,
    recDailySalary,
    setRecDailySalary,
    recSeniority,
    setRecSeniority,
    recDaysWorked,
    setRecDaysWorked,
    recBonuses,
    setRecBonuses,
    recOvertime,
    setRecOvertime,
    recDeductions,
    setRecDeductions,
    recBank,
    setRecBank,
    recClabe,
    setRecClabe,
    simTargetAmount,
    setSimTargetAmount,
    simIsNetTarget,
    setSimIsNetTarget,
    simPeriodType,
    setSimPeriodType,
    simSeniority,
    setSimSeniority,
    simCalculating,
    simResult,
    loadData,
    handlePeriodChange,
    handleCreatePeriod,
    handleAuthorizePeriod,
    handleCreateReceipt,
    handleStampReceipt,
    handleStampAll,
    handleSimulateGrossNet,
  };
}
