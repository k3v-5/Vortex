import { useState, useEffect, useMemo } from 'react';
import { api, getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import { parseCsvRecords } from '../../utils/csv';
import {
  PayrollCompensationKpiSummary,
  AnnualBonusBatchDto,
  AnnualBonusEmployeeReceiptDto,
  EmploymentSeveranceSettlementDto,
  PayrollScheduledDeductionDto,
  ChildSupportAlimonyRetentionDto,
  PayrollFonacotCreditDto,
  CalculateBonusBatchRequest,
  AdjustBonusReceiptRequest,
  CalculateSeveranceRequest,
  ApproveSeveranceRequest,
  DisperseSeveranceRequest,
  CreateAlimonyRetentionRequest,
  UpdateDeductionBalanceRequest,
  ImportFonacotLayoutRequest,
} from '../../types/modular-engine';

export type PayrollCompensationTabId = 'bonuses' | 'severance' | 'deductions' | 'alimony' | 'fonacot';

export function usePayrollCompensationOperations(propCompanyId?: number) {
  const { user, availableCompanies, switchCompany } = useAuth();
  const [companyId, setCompanyId] = useState<number>(propCompanyId || getActiveCompanyId() || 1);
  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
      user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );

  useEffect(() => {
    if (propCompanyId) setCompanyId(propCompanyId);
  }, [propCompanyId]);

  const dynamicCompanyOptions = useMemo(
    () => availableCompanies.map((c) => ({ value: String(c.id), label: `${c.id} - ${c.name}` })),
    [availableCompanies]
  );

  const activeCompanyLabel = useMemo(
    () => availableCompanies.find((c) => c.id === companyId)?.name || `Empresa #${companyId}`,
    [availableCompanies, companyId]
  );

  const handleCompanyChange = (newCompanyId: number) => {
    setCompanyId(newCompanyId);
    setActiveCompanyId(newCompanyId);
    switchCompany(newCompanyId);
  };

  const [activeTab, setActiveTab] = useState<PayrollCompensationTabId>('bonuses');
  const [loading, setLoading] = useState<boolean>(true);
  const [kpis, setKpis] = useState<PayrollCompensationKpiSummary | null>(null);
  const [bonusBatches, setBonusBatches] = useState<AnnualBonusBatchDto[]>([]);
  const [selectedBatch, setSelectedBatch] = useState<AnnualBonusBatchDto | null>(null);
  const [receipts, setReceipts] = useState<AnnualBonusEmployeeReceiptDto[]>([]);
  const [loadingReceipts, setLoadingReceipts] = useState<boolean>(false);
  const [settlements, setSettlements] = useState<EmploymentSeveranceSettlementDto[]>([]);
  const [deductions, setDeductions] = useState<PayrollScheduledDeductionDto[]>([]);
  const [alimonyList, setAlimonyList] = useState<ChildSupportAlimonyRetentionDto[]>([]);
  const [fonacotCredits, setFonacotCredits] = useState<PayrollFonacotCreditDto[]>([]);

  const [showCalcBonusModal, setShowCalcBonusModal] = useState<boolean>(false);
  const [showAdjustReceiptModal, setShowAdjustReceiptModal] = useState<boolean>(false);
  const [selectedReceipt, setSelectedReceipt] = useState<AnnualBonusEmployeeReceiptDto | null>(null);
  const [showCalcSeveranceModal, setShowCalcSeveranceModal] = useState<boolean>(false);
  const [showApproveSeveranceModal, setShowApproveSeveranceModal] = useState<boolean>(false);
  const [selectedSettlement, setSelectedSettlement] = useState<EmploymentSeveranceSettlementDto | null>(null);
  const [showDisperseSeveranceModal, setShowDisperseSeveranceModal] = useState<boolean>(false);
  const [showAlimonyModal, setShowAlimonyModal] = useState<boolean>(false);
  const [showDeductionBalanceModal, setShowDeductionBalanceModal] = useState<boolean>(false);
  const [showFonacotModal, setShowFonacotModal] = useState<boolean>(false);
  const [fonacotImportFile, setFonacotImportFile] = useState<File | null>(null);
  const [fonacotBatchNumber, setFonacotBatchNumber] = useState<string>('');
  const [fonacotImportError, setFonacotImportError] = useState<string>('');
  const [selectedDeduction, setSelectedDeduction] = useState<PayrollScheduledDeductionDto | null>(null);

  const [calcBonusForm, setCalcBonusForm] = useState<CalculateBonusBatchRequest>({
    fiscalYear: new Date().getFullYear(), calculationType: 1, cutoffDate: new Date().toISOString().split('T')[0], notes: '',
  });
  const [adjustReceiptForm, setAdjustReceiptForm] = useState<{ amount: number; reason: string }>({ amount: 0, reason: '' });
  const [calcSeveranceForm, setCalcSeveranceForm] = useState<CalculateSeveranceRequest>({
    employeeId: 0, employeeNumber: '', employeeName: '', department: '', jobTitle: '', hireDate: '',
    terminationDate: new Date().toISOString().split('T')[0], reason: 1, baseDailySalary: 0, integratedDailySalary: 0,
    loansOrDamagesDeduction: 0, notes: '',
  });
  const [approveSeveranceForm, setApproveSeveranceForm] = useState<{ approvedBy: string; authority: string; actNumber: string }>({
    approvedBy: '', authority: 'Centro Federal de Conciliación y Registro Laboral', actNumber: '',
  });
  const [disperseSeveranceForm, setDisperseSeveranceForm] = useState<{ reference: string }>({ reference: '' });
  const [alimonyForm, setAlimonyForm] = useState<CreateAlimonyRetentionRequest>({
    employeeId: 0, employeeNumber: '', employeeName: '', judicialCourtNumber: '', courtCaseNumber: '',
    beneficiaryName: '', beneficiaryRfc: '', beneficiaryBankName: '', beneficiaryClabe: '',
    retentionType: 3, percentageOrAmount: 0, deductFromAnnualBonus: true, deductFromSeverance: true,
  });
  const [deductionBalanceForm, setDeductionBalanceForm] = useState<{ newBalance: number; scheduledPeriodAmount: number }>({
    newBalance: 0, scheduledPeriodAmount: 0,
  });
  const [feedback, setFeedback] = useState<{ message: string; type: 'success' | 'error' } | null>(null);

  const loadReceipts = async (batchId: number) => {
    try {
      setLoadingReceipts(true);
      const res = await api.payrollCompensation.getBonusReceipts(batchId);
      setReceipts(res.items || []);
    } catch (err: any) {
      setFeedback({ message: err?.message || 'Error al cargar recibos de gratificación.', type: 'error' });
    } finally {
      setLoadingReceipts(false);
    }
  };

  const loadData = async () => {
    try {
      setLoading(true);
      const [kpiRes, batchesRes, sevRes, dedRes, almRes, fonRes] = await Promise.all([
        api.payrollCompensation.getKpis(),
        api.payrollCompensation.getBonusBatches(),
        api.payrollCompensation.getSeveranceSettlements(),
        api.payrollCompensation.getScheduledDeductions(),
        api.payrollCompensation.getAlimonyRetentions(),
        api.payrollCompensation.getFonacotCredits(),
      ]);
      setKpis(kpiRes);
      setBonusBatches(batchesRes.items || []);
      if (batchesRes.items && batchesRes.items.length > 0) {
        setSelectedBatch(batchesRes.items[0]);
        loadReceipts(batchesRes.items[0].id);
      }
      setSettlements(sevRes.items || []);
      setDeductions(dedRes.items || []);
      setAlimonyList(almRes.items || []);
      setFonacotCredits(fonRes.items || []);
    } catch (err: any) {
      setFeedback({ message: 'Error cargando datos de compensación: ' + (err.message || 'Error de red'), type: 'error' });
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => { loadData(); }, [companyId]);

  const handleCalculateBonusBatch = async () => {
    try {
      const res = await api.payrollCompensation.calculateBonusBatch(calcBonusForm);
      setFeedback({ message: `Lote de aguinaldo ${res.batchFolio} calculado exitosamente para ${res.totalEmployees} colaboradores.`, type: 'success' });
      setShowCalcBonusModal(false);
      loadData();
    } catch (err: any) {
      setFeedback({ message: 'Error al calcular lote: ' + (err.message || 'Error'), type: 'error' });
    }
  };

  const handleAuthorizeBatch = async (batchId: number) => {
    try {
      const res = await api.payrollCompensation.authorizeBonusBatch(batchId, user?.fullName || user?.username || '');
      setFeedback({ message: `Lote ${res.batchFolio} autorizado con éxito para emisión y timbrado.`, type: 'success' });
      loadData();
    } catch (err: any) {
      setFeedback({ message: 'Error al autorizar lote: ' + (err.message || 'Error'), type: 'error' });
    }
  };

  const handleStampBatch = async (batchId: number) => {
    try {
      const res = await api.payrollCompensation.stampBonusBatch(batchId);
      setFeedback({ message: `Lote ${res.batchFolio} timbrado con éxito ante el SAT. UUID: ${res.cfdiTimbreUuid}`, type: 'success' });
      loadData();
    } catch (err: any) {
      setFeedback({ message: 'Error al timbrar lote: ' + (err.message || 'Error'), type: 'error' });
    }
  };

  const handleAdjustReceipt = async () => {
    if (!selectedReceipt) return;
    try {
      const req: AdjustBonusReceiptRequest = {
        receiptId: selectedReceipt.id, adjustmentAmount: adjustReceiptForm.amount, adjustmentReason: adjustReceiptForm.reason,
      };
      await api.payrollCompensation.adjustBonusReceipt(selectedReceipt.id, req);
      setFeedback({ message: `Recibo de ${selectedReceipt.employeeName} ajustado con éxito.`, type: 'success' });
      setShowAdjustReceiptModal(false);
      if (selectedBatch) loadReceipts(selectedBatch.id);
    } catch (err: any) {
      setFeedback({ message: 'Error al ajustar recibo: ' + (err.message || 'Error'), type: 'error' });
    }
  };

  const handleCalculateSeverance = async () => {
    try {
      const res = await api.payrollCompensation.calculateSeverance(calcSeveranceForm);
      setFeedback({ message: `Finiquito ${res.settlementFolio} para ${res.employeeName} calculado por $${res.netPayableAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })} MXN.`, type: 'success' });
      setShowCalcSeveranceModal(false);
      loadData();
    } catch (err: any) {
      setFeedback({ message: 'Error al calcular finiquito: ' + (err.message || 'Error'), type: 'error' });
    }
  };

  const handleApproveSeverance = async () => {
    if (!selectedSettlement) return;
    try {
      const req: ApproveSeveranceRequest = {
        settlementId: selectedSettlement.id, approvedBy: approveSeveranceForm.approvedBy,
        legalAuthority: approveSeveranceForm.authority, ratificationActNumber: approveSeveranceForm.actNumber,
      };
      const res = await api.payrollCompensation.approveSeverance(selectedSettlement.id, req);
      setFeedback({ message: `Finiquito ${res.settlementFolio} ratificado y aprobado legalmente.`, type: 'success' });
      setShowApproveSeveranceModal(false);
      loadData();
    } catch (err: any) {
      setFeedback({ message: 'Error al aprobar finiquito: ' + (err.message || 'Error'), type: 'error' });
    }
  };

  const handleDisperseSeverance = async () => {
    if (!selectedSettlement) return;
    try {
      const req: DisperseSeveranceRequest = {
        settlementId: selectedSettlement.id, bankDispersalReference: disperseSeveranceForm.reference,
      };
      const res = await api.payrollCompensation.disperseSeverance(selectedSettlement.id, req);
      setFeedback({ message: `Finiquito ${res.settlementFolio} dispersado exitosamente vía SPEI.`, type: 'success' });
      setShowDisperseSeveranceModal(false);
      loadData();
    } catch (err: any) {
      setFeedback({ message: 'Error al dispersar finiquito: ' + (err.message || 'Error'), type: 'error' });
    }
  };

  const handleCreateAlimony = async () => {
    try {
      const res = await api.payrollCompensation.createAlimonyRetention(alimonyForm);
      setFeedback({ message: `Retención judicial de pensión ${res.retentionFolio} registrada a favor de ${res.beneficiaryName}.`, type: 'success' });
      setShowAlimonyModal(false);
      loadData();
    } catch (err: any) {
      setFeedback({ message: 'Error al registrar pensión: ' + (err.message || 'Error'), type: 'error' });
    }
  };

  const handleUpdateDeductionBalance = async () => {
    if (!selectedDeduction) return;
    try {
      const req: UpdateDeductionBalanceRequest = {
        deductionId: selectedDeduction.id, newBalance: deductionBalanceForm.newBalance,
        scheduledPeriodAmount: deductionBalanceForm.scheduledPeriodAmount,
      };
      await api.payrollCompensation.updateDeductionBalance(selectedDeduction.id, req);
      setFeedback({ message: `Saldo de deducción ${selectedDeduction.deductionCode} actualizado exitosamente.`, type: 'success' });
      setShowDeductionBalanceModal(false);
      loadData();
    } catch (err: any) {
      setFeedback({ message: 'Error actualizando saldo de deducción: ' + (err.message || 'Error'), type: 'error' });
    }
  };

  const handleImportFonacot = async (e: React.FormEvent) => {
    e.preventDefault();
    setFonacotImportError('');
    if (!fonacotImportFile) { setFonacotImportError('Seleccione el layout oficial FONACOT en formato CSV.'); return; }
    if (!fonacotBatchNumber.trim()) { setFonacotImportError('Ingrese el número de lote del layout FONACOT.'); return; }
    try {
      const records = parseCsvRecords(await fonacotImportFile.text());
      if (records.length === 0) { setFonacotImportError('El archivo no contiene registros.'); return; }
      const req: ImportFonacotLayoutRequest = {
        layoutBatchNumber: fonacotBatchNumber.trim(),
        items: records.map((record) => ({
          creditNumber: record.creditNumber || '', fonacotWorkerId: record.fonacotWorkerId || '', rfc: record.rfc || '',
          employeeName: record.employeeName || '', employeeId: record.employeeId ? Number(record.employeeId) : null,
          monthlyRetentionFee: Number(record.monthlyRetentionFee || 0), termMonths: Number(record.termMonths || 0),
          installmentsPaid: Number(record.installmentsPaid || 0), totalDebt: Number(record.totalDebt || 0),
        })),
      };
      const res = await api.payrollCompensation.importFonacotLayout(req);
      setFeedback({ message: `Cédula de retenciones FONACOT importada con éxito (${res.importedCount} créditos procesados).`, type: 'success' });
      setShowFonacotModal(false);
      setFonacotImportFile(null);
      setFonacotBatchNumber('');
      loadData();
    } catch (err: any) {
      setFonacotImportError(err?.message || 'Error importando layout FONACOT.');
    }
  };

  return {
    companyId, isPlatformOwner, dynamicCompanyOptions, activeCompanyLabel, handleCompanyChange,
    activeTab, setActiveTab, loading, kpis, bonusBatches, selectedBatch, setSelectedBatch,
    receipts, loadingReceipts, loadReceipts, settlements, deductions, alimonyList, fonacotCredits,
    showCalcBonusModal, setShowCalcBonusModal, showAdjustReceiptModal, setShowAdjustReceiptModal,
    selectedReceipt, setSelectedReceipt, showCalcSeveranceModal, setShowCalcSeveranceModal,
    showApproveSeveranceModal, setShowApproveSeveranceModal, selectedSettlement, setSelectedSettlement,
    showDisperseSeveranceModal, setShowDisperseSeveranceModal, showAlimonyModal, setShowAlimonyModal,
    showDeductionBalanceModal, setShowDeductionBalanceModal, showFonacotModal, setShowFonacotModal,
    fonacotImportFile, setFonacotImportFile, fonacotBatchNumber, setFonacotBatchNumber,
    fonacotImportError, setFonacotImportError, selectedDeduction, setSelectedDeduction,
    calcBonusForm, setCalcBonusForm, adjustReceiptForm, setAdjustReceiptForm,
    calcSeveranceForm, setCalcSeveranceForm, approveSeveranceForm, setApproveSeveranceForm,
    disperseSeveranceForm, setDisperseSeveranceForm, alimonyForm, setAlimonyForm,
    deductionBalanceForm, setDeductionBalanceForm, feedback, setFeedback, loadData,
    handleCalculateBonusBatch, handleAuthorizeBatch, handleStampBatch, handleAdjustReceipt,
    handleCalculateSeverance, handleApproveSeverance, handleDisperseSeverance,
    handleCreateAlimony, handleUpdateDeductionBalance, handleImportFonacot,
  };
}
