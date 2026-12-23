import { useState, useEffect, useMemo } from 'react';
import { api, getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { vortexConfirm } from '../../components/vortex';
import { useAuth } from '../../contexts/AuthContext';
import {
  PayrollPeriodSummaryDto,
  PayrollReceiptSummaryDto,
  PayrollReceiptDetailsDto,
  EmployeeLoanSummaryDto,
  PayrollExecutionDashboardSummaryDto,
  CreatePayrollPeriodPayload,
  CalculatePayrollReceiptPayload,
  CreateEmployeeLoanPayload,
} from '../../types/modular-engine';

export type PayrollExecutionTabId = 'receipts' | 'periods' | 'loans';

export const formatPayrollCurrency = (val: number) =>
  new Intl.NumberFormat('es-MX', { style: 'currency', currency: 'MXN' }).format(val);

export function usePayrollExecutionOperations(initialCompanyId?: number) {
  const { user, availableCompanies, switchCompany } = useAuth();
  const [currentCompanyId, setCurrentCompanyId] = useState<number>(initialCompanyId || getActiveCompanyId() || 1);
  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
      user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );

  const dynamicCompanyOptions = useMemo(
    () =>
      availableCompanies.map((c) => ({
        value: String(c.id),
        label: `${c.id} - ${c.name}`,
      })),
    [availableCompanies]
  );

  const activeCompanyLabel = useMemo(
    () =>
      availableCompanies.find((c) => c.id === currentCompanyId)?.name ||
      `Empresa #${currentCompanyId}`,
    [availableCompanies, currentCompanyId]
  );

  useEffect(() => {
    if (initialCompanyId && initialCompanyId !== currentCompanyId) {
      setCurrentCompanyId(initialCompanyId);
    }
  }, [initialCompanyId]);

  useEffect(() => {
    setActiveCompanyId(currentCompanyId);
  }, [currentCompanyId]);

  const handleCompanyChange = (newCompanyId: number) => {
    setCurrentCompanyId(newCompanyId);
    setActiveCompanyId(newCompanyId);
    switchCompany(newCompanyId);
  };

  const [activeTab, setActiveTab] = useState<PayrollExecutionTabId>('receipts');
  const [loading, setLoading] = useState<boolean>(true);
  const [dashboard, setDashboard] = useState<PayrollExecutionDashboardSummaryDto | null>(null);

  const [receipts, setReceipts] = useState<PayrollReceiptSummaryDto[]>([]);
  const [selectedReceipt, setSelectedReceipt] = useState<PayrollReceiptDetailsDto | null>(null);
  const [showCalculateModal, setShowCalculateModal] = useState<boolean>(false);
  const [calculatePayload, setCalculatePayload] = useState<CalculatePayrollReceiptPayload>({
    companyId: currentCompanyId,
    payrollPeriodId: 0,
    employeeId: 0,
    daysWorked: 0,
    kilometersTraveled: 0,
    completedTrips: 2,
    safetyInspectionPassed: true,
    requestedLoanDeduction: 0,
  });

  const [periods, setPeriods] = useState<PayrollPeriodSummaryDto[]>([]);
  const [showCreatePeriodModal, setShowCreatePeriodModal] = useState<boolean>(false);
  const [periodPayload, setPeriodPayload] = useState<CreatePayrollPeriodPayload>({
    companyId: currentCompanyId,
    code: '',
    periodType: 'SEMANAL',
    fiscalYear: 2026,
    periodNumber: 43,
    startDate: new Date().toISOString().split('T')[0],
    endDate: new Date(Date.now() + 6 * 86400000).toISOString().split('T')[0],
    paymentDate: new Date(Date.now() + 6 * 86400000).toISOString().split('T')[0],
  });

  const [loans, setLoans] = useState<EmployeeLoanSummaryDto[]>([]);
  const [showCreateLoanModal, setShowCreateLoanModal] = useState<boolean>(false);
  const [loanPayload, setLoanPayload] = useState<CreateEmployeeLoanPayload>({
    companyId: currentCompanyId,
    employeeId: 0,
    employeeNumber: '',
    employeeName: '',
    loanType: 'PERSONAL',
    principalAmount: 0,
    totalInstallments: 0,
    authorizedBy: '',
  });

  const [notification, setNotification] = useState<{ message: string; type: 'success' | 'error' } | null>(null);

  const showMsg = (message: string, type: 'success' | 'error' = 'success') => {
    setNotification({ message, type });
    setTimeout(() => setNotification(null), 4000);
  };

  const loadAllData = async () => {
    setLoading(true);
    try {
      const [dashData, periodsData, receiptsData, loansData] = await Promise.all([
        api.getPayrollDashboardSummary(currentCompanyId),
        api.getPayrollPeriods(currentCompanyId),
        api.getPayrollReceipts({ companyId: currentCompanyId }),
        api.getEmployeeLoans({ companyId: currentCompanyId }),
      ]);
      setDashboard(dashData);
      setPeriods(periodsData);
      setReceipts(receiptsData);
      setLoans(loansData);
      if (periodsData.length > 0) {
        setCalculatePayload((prev) => ({ ...prev, companyId: currentCompanyId, payrollPeriodId: periodsData[0].id }));
      }
    } catch {
      showMsg('Error al sincronizar datos de nómina', 'error');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    loadAllData();
  }, [currentCompanyId]);

  const handleCalculateReceipt = async () => {
    try {
      await api.calculatePayrollReceipt({ ...calculatePayload, companyId: currentCompanyId });
      showMsg('Recibo de nómina calculado exitosamente.');
      setShowCalculateModal(false);
      loadAllData();
    } catch {
      showMsg('Error al calcular recibo de nómina', 'error');
    }
  };

  const handleAuthorizeReceipt = async (id: number) => {
    try {
      await api.authorizePayrollReceipt(id, user?.fullName || user?.username || '');
      showMsg('Recibo autorizado correctamente para dispersión y timbrado.');
      loadAllData();
    } catch {
      showMsg('Error al autorizar recibo', 'error');
    }
  };

  const handleStampReceipt = async (id: number) => {
    try {
      const stamp = await api.stampPayrollReceipt(id);
      showMsg(`Recibo timbrado ante el SAT con éxito. UUID: ${stamp.uuid.substring(0, 18)}...`);
      loadAllData();
    } catch {
      showMsg('Error al timbrar recibo ante el PAC SAT', 'error');
    }
  };

  const handleViewReceiptDetails = async (id: number) => {
    try {
      const details = await api.getPayrollReceiptById(id);
      setSelectedReceipt(details);
    } catch {
      showMsg('Error al consultar desglose del recibo', 'error');
    }
  };

  const handleCreatePeriod = async () => {
    try {
      await api.createPayrollPeriod({ ...periodPayload, companyId: currentCompanyId });
      showMsg('Periodo de nómina aperturado exitosamente.');
      setShowCreatePeriodModal(false);
      loadAllData();
    } catch {
      showMsg('Error al aperturar periodo de nómina', 'error');
    }
  };

  const handleClosePeriod = async (id: number) => {
    if (!(await vortexConfirm('¿Está seguro de cerrar este periodo de nómina?', { tone: 'danger' }))) return;
    try {
      await api.closePayrollPeriod(id);
      showMsg('Periodo de nómina cerrado y acumulados consolidados.');
      loadAllData();
    } catch {
      showMsg('Error al cerrar periodo', 'error');
    }
  };

  const handleCreateLoan = async () => {
    try {
      await api.createEmployeeLoan({ ...loanPayload, companyId: currentCompanyId });
      showMsg('Préstamo registrado y programado para deducción en nómina.');
      setShowCreateLoanModal(false);
      loadAllData();
    } catch {
      showMsg('Error al registrar préstamo', 'error');
    }
  };

  return {
    currentCompanyId,
    isPlatformOwner,
    dynamicCompanyOptions,
    activeCompanyLabel,
    handleCompanyChange,
    activeTab,
    setActiveTab,
    loading,
    dashboard,
    receipts,
    selectedReceipt,
    setSelectedReceipt,
    showCalculateModal,
    setShowCalculateModal,
    calculatePayload,
    setCalculatePayload,
    periods,
    showCreatePeriodModal,
    setShowCreatePeriodModal,
    periodPayload,
    setPeriodPayload,
    loans,
    showCreateLoanModal,
    setShowCreateLoanModal,
    loanPayload,
    setLoanPayload,
    notification,
    loadAllData,
    handleCalculateReceipt,
    handleAuthorizeReceipt,
    handleStampReceipt,
    handleViewReceiptDetails,
    handleCreatePeriod,
    handleClosePeriod,
    handleCreateLoan,
  };
}
