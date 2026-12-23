import { useState, useEffect } from 'react';
import { api, getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import { parseCsvRecords } from '../../utils/csv';
import {
  PayrollRunKpiSummaryDto,
  PayrollRunHeaderDto,
  PayrollRunReceiptDto,
  PayrollImssVariabilityRecordDto,
  PayrollSuaInfonavitConfrontaDto,
  StatePayrollTaxConfigDto,
  CrossBorderPayrollBatchDto,
  OperatorSalaryBandCategoryDto,
  PayrollCostCenterItemDto,
  ImportSuaConfrontaPayload,
} from '../../types/modular-engine';
import { PayrollRunsAndTaxAuditTabId } from './types';
import { usePayrollRunsForms } from './usePayrollRunsForms';

export function usePayrollRunsAndTaxAuditOperations(propCompanyId?: number) {
  const { user, availableCompanies, switchCompany } = useAuth();
  const forms = usePayrollRunsForms();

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

  const handleCompanyChange = async (newCompanyId: number) => {
    setSelectedCompanyId(newCompanyId);
    setActiveCompanyId(newCompanyId);
    try {
      await switchCompany(newCompanyId);
    } catch {
      // Ignore if offline
    }
    await loadInitialData();
  };

  const [activeTab, setActiveTab] = useState<PayrollRunsAndTaxAuditTabId>('runs');
  const [loading, setLoading] = useState<boolean>(true);
  const [error, setError] = useState<string | null>(null);
  const [kpis, setKpis] = useState<PayrollRunKpiSummaryDto | null>(null);

  const [payrollRuns, setPayrollRuns] = useState<PayrollRunHeaderDto[]>([]);
  const [selectedRun, setSelectedRun] = useState<PayrollRunHeaderDto | null>(null);
  const [receipts, setReceipts] = useState<PayrollRunReceiptDto[]>([]);
  const [loadingReceipts, setLoadingReceipts] = useState<boolean>(false);

  const [variabilityRecords, setVariabilityRecords] = useState<PayrollImssVariabilityRecordDto[]>([]);
  const [varBiMonth, setVarBiMonth] = useState<number>(4);
  const [varYear] = useState<number>(new Date().getFullYear());

  const [confrontaRecords, setConfrontaRecords] = useState<PayrollSuaInfonavitConfrontaDto[]>([]);
  const [confrontaMonth, setConfrontaMonth] = useState<number>(8);
  const [confrontaYear] = useState<number>(new Date().getFullYear());

  const [stateTaxConfigs, setStateTaxConfigs] = useState<StatePayrollTaxConfigDto[]>([]);
  const [costCenters, setCostCenters] = useState<PayrollCostCenterItemDto[]>([]);

  const [crossBorderBatches, setCrossBorderBatches] = useState<CrossBorderPayrollBatchDto[]>([]);
  const [salaryBands, setSalaryBands] = useState<OperatorSalaryBandCategoryDto[]>([]);

  const loadInitialData = async () => {
    setError(null);
    setLoading(true);
    try {
      const [kpiRes, runsRes, taxRes, cbRes, sbRes, ccRes] = await Promise.all([
        api.payrollRuns.getKpiSummary(),
        api.payrollRuns.getPayrollRuns(undefined, 1, 20),
        api.payrollRuns.getStateTaxConfigs(),
        api.payrollRuns.getCrossBorderBatches(undefined, 1, 20),
        api.payrollRuns.getOperatorSalaryBands(),
        api.payrollRuns.getCostCenterDistribution(),
      ]);

      setKpis(kpiRes);
      setPayrollRuns(runsRes.items || []);
      setStateTaxConfigs(taxRes || []);
      setCrossBorderBatches(cbRes.items || []);
      setSalaryBands(sbRes || []);
      setCostCenters(ccRes || []);

      if (runsRes.items && runsRes.items.length > 0) {
        setSelectedRun(runsRes.items[0]);
        loadReceipts(runsRes.items[0].id);
      }
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error cargando datos de nómina');
    } finally {
      setLoading(false);
    }
  };

  const loadReceipts = async (runId: number) => {
    setLoadingReceipts(true);
    try {
      const res = await api.payrollRuns.getReceiptsByRun(runId, undefined, 1, 50);
      setReceipts(res.items || []);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error cargando recibos');
    } finally {
      setLoadingReceipts(false);
    }
  };

  const loadVariability = async () => {
    try {
      const res = await api.payrollRuns.getVariabilityRecords(varYear, varBiMonth, undefined, 1, 50);
      setVariabilityRecords(res.items || []);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error cargando variabilidad');
    }
  };

  const loadConfronta = async () => {
    try {
      const res = await api.payrollRuns.getConfrontaRecords(confrontaYear, confrontaMonth, undefined, 1, 50);
      setConfrontaRecords(res.items || []);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error cargando confronta');
    }
  };

  useEffect(() => {
    loadInitialData();
  }, []);

  useEffect(() => {
    if (activeTab === 'variability') {
      loadVariability();
    } else if (activeTab === 'confronta') {
      loadConfronta();
    }
  }, [activeTab, varBiMonth, varYear, confrontaMonth, confrontaYear]);

  const handleCreateRun = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const res = await api.payrollRuns.createPayrollRun(forms.createRunForm);
      forms.setShowCreateRunModal(false);
      await loadInitialData();
      setSelectedRun(res);
      loadReceipts(res.id);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al crear corrida de nómina');
    }
  };

  const handleCalculateRun = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const res = await api.payrollRuns.calculatePayrollRun(forms.calcRunForm);
      forms.setShowCalculateRunModal(false);
      setSelectedRun(res);
      loadReceipts(res.id);
      loadInitialData();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al calcular corrida de nómina');
    }
  };

  const handleAuthorizeRun = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const res = await api.payrollRuns.authorizePayrollRun(forms.authRunForm);
      forms.setShowAuthorizeRunModal(false);
      setSelectedRun(res);
      loadInitialData();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al autorizar corrida de nómina');
    }
  };

  const handleDisperseRun = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const res = await api.payrollRuns.dispersePayrollRun(forms.disperseRunForm);
      forms.setShowDisperseRunModal(false);
      setSelectedRun(res);
      loadInitialData();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al dispersar corrida de nómina');
    }
  };

  const handleStampReceipt = async (receiptId: number) => {
    try {
      await api.payrollRuns.stampReceiptCfdi(receiptId);
      if (selectedRun) {
        loadReceipts(selectedRun.id);
      }
      loadInitialData();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al timbrar recibo de nómina CFDI');
    }
  };

  const handleRunVariabilityCalc = async () => {
    try {
      await api.payrollRuns.calculateVariability({
        fiscalYear: varYear,
        biMonth: varBiMonth,
        umaDailyValue: 108.57,
      });
      loadVariability();
      loadInitialData();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al calcular variabilidad IMSS');
    }
  };

  const handleImportConfronta = async (e: React.FormEvent) => {
    e.preventDefault();
    forms.setSuaImportError('');
    if (!forms.suaImportFile) {
      forms.setSuaImportError('Seleccione el archivo CSV emitido por SUA / EBA.');
      return;
    }
    if (!forms.employerRegistrationNumber.trim()) {
      forms.setSuaImportError('Ingrese el registro patronal IMSS.');
      return;
    }
    try {
      const records = parseCsvRecords(await forms.suaImportFile.text());
      if (records.length === 0) {
        forms.setSuaImportError('El archivo no contiene registros.');
        return;
      }
      const payload: ImportSuaConfrontaPayload = {
        fiscalYear: confrontaYear,
        monthNumber: confrontaMonth,
        employerRegistrationNumber: forms.employerRegistrationNumber.trim(),
        items: records.map((record) => ({
          employeeId: Number(record.employeeId || 0),
          employeeNumber: record.employeeNumber || '',
          employeeName: record.employeeName || '',
          nss: record.nss || '',
          infonavitCreditNumber: record.infonavitCreditNumber || null,
          internalPayrollAmount: Number(record.internalPayrollAmount || 0),
          suaEmittedAmount: Number(record.suaEmittedAmount || 0),
          imssCedulaAmount: Number(record.imssCedulaAmount || 0),
          infonavitEbaAmount: Number(record.infonavitEbaAmount || 0),
          explanationNotes: record.explanationNotes || '',
        })),
      };
      await api.payrollRuns.importSuaConfronta(payload);
      forms.setShowImportConfrontaModal(false);
      forms.setSuaImportFile(null);
      loadConfronta();
      loadInitialData();
    } catch (err: any) {
      forms.setSuaImportError(err?.message || 'Error al importar la confronta SUA.');
    }
  };

  const handleSaveStateTax = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.payrollRuns.upsertStateTaxConfig(forms.stateTaxForm);
      forms.setShowStateTaxModal(false);
      const res = await api.payrollRuns.getStateTaxConfigs();
      setStateTaxConfigs(res || []);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al guardar configuración de impuesto estatal ISN');
    }
  };

  const handleCreateCrossBorder = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.payrollRuns.generateCrossBorderBatch(forms.crossBorderForm);
      forms.setShowCrossBorderModal(false);
      const res = await api.payrollRuns.getCrossBorderBatches();
      setCrossBorderBatches(res.items || []);
      loadInitialData();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al generar lote de nómina transfronteriza');
    }
  };

  const handleSaveSalaryBand = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.payrollRuns.upsertOperatorSalaryBand(forms.salaryBandForm);
      forms.setShowSalaryBandModal(false);
      const res = await api.payrollRuns.getOperatorSalaryBands();
      setSalaryBands(res || []);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al guardar tabulador salarial de operarios');
    }
  };

  return {
    user,
    companyId,
    availableCompanies,
    isPlatformOwner,
    handleCompanyChange,
    activeTab,
    setActiveTab,
    loading,
    error,
    setError,
    kpis,
    payrollRuns,
    selectedRun,
    setSelectedRun,
    receipts,
    loadingReceipts,
    loadReceipts,
    variabilityRecords,
    varBiMonth,
    setVarBiMonth,
    varYear,
    confrontaRecords,
    confrontaMonth,
    setConfrontaMonth,
    confrontaYear,
    stateTaxConfigs,
    costCenters,
    crossBorderBatches,
    salaryBands,
    showCreateRunModal: forms.showCreateRunModal,
    setShowCreateRunModal: forms.setShowCreateRunModal,
    showCalculateRunModal: forms.showCalculateRunModal,
    setShowCalculateRunModal: forms.setShowCalculateRunModal,
    showAuthorizeRunModal: forms.showAuthorizeRunModal,
    setShowAuthorizeRunModal: forms.setShowAuthorizeRunModal,
    showDisperseRunModal: forms.showDisperseRunModal,
    setShowDisperseRunModal: forms.setShowDisperseRunModal,
    showImportConfrontaModal: forms.showImportConfrontaModal,
    setShowImportConfrontaModal: forms.setShowImportConfrontaModal,
    suaImportFile: forms.suaImportFile,
    setSuaImportFile: forms.setSuaImportFile,
    employerRegistrationNumber: forms.employerRegistrationNumber,
    setEmployerRegistrationNumber: forms.setEmployerRegistrationNumber,
    suaImportError: forms.suaImportError,
    setSuaImportError: forms.setSuaImportError,
    showStateTaxModal: forms.showStateTaxModal,
    setShowStateTaxModal: forms.setShowStateTaxModal,
    showCrossBorderModal: forms.showCrossBorderModal,
    setShowCrossBorderModal: forms.setShowCrossBorderModal,
    showSalaryBandModal: forms.showSalaryBandModal,
    setShowSalaryBandModal: forms.setShowSalaryBandModal,
    createRunForm: forms.createRunForm,
    setCreateRunForm: forms.setCreateRunForm,
    calcRunForm: forms.calcRunForm,
    setCalcRunForm: forms.setCalcRunForm,
    authRunForm: forms.authRunForm,
    setAuthRunForm: forms.setAuthRunForm,
    disperseRunForm: forms.disperseRunForm,
    setDisperseRunForm: forms.setDisperseRunForm,
    stateTaxForm: forms.stateTaxForm,
    setStateTaxForm: forms.setStateTaxForm,
    crossBorderForm: forms.crossBorderForm,
    setCrossBorderForm: forms.setCrossBorderForm,
    salaryBandForm: forms.salaryBandForm,
    setSalaryBandForm: forms.setSalaryBandForm,
    loadInitialData,
    handleCreateRun,
    handleCalculateRun,
    handleAuthorizeRun,
    handleDisperseRun,
    handleStampReceipt,
    handleRunVariabilityCalc,
    handleImportConfronta,
    handleSaveStateTax,
    handleCreateCrossBorder,
    handleSaveSalaryBand,
  };
}
