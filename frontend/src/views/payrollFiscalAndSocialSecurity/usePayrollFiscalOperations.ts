import { useState, useEffect, useMemo } from 'react';
import { api, getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import {
  TaxWithholdingBracketDto,
  UpsertTaxBracketRequest,
  SocialSecurityRateDto,
  UpdateSocialSecurityRateRequest,
  CanacarTariffDto,
  StatutoryReferenceDto,
  UpsertStatutoryReferenceRequest,
  SeniorityFactorDto,
  BimonthlyVariableSbcDto,
  CalculateBimonthlyVariabilityRequest,
  ApplyBimonthlySbcRequest,
  SuaMovementDto,
  GenerateSuaMovementBatchRequest,
  SuaBatchExportResultDto,
  SalaryCalculatorRequest,
  SalaryCalculationBreakdownDto,
  PayrollFiscalKpiSummaryDto
} from '../../types/modular-engine';
import { PayrollFiscalTabId, FeedbackMessage } from './types';

export function usePayrollFiscalOperations(propCompanyId?: number) {
  const { user, availableCompanies, switchCompany } = useAuth();
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(propCompanyId || getActiveCompanyId() || 1);
  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
      user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );

  useEffect(() => {
    if (propCompanyId) setSelectedCompanyId(propCompanyId);
  }, [propCompanyId]);

  const dynamicCompanyOptions = useMemo(
    () => availableCompanies.map((c) => ({ value: String(c.id), label: `${c.id} - ${c.name}` })),
    [availableCompanies]
  );

  const activeCompanyLabel = useMemo(
    () => availableCompanies.find((c) => c.id === selectedCompanyId)?.name || `Empresa #${selectedCompanyId}`,
    [availableCompanies, selectedCompanyId]
  );

  const handleCompanyChange = (newCompanyId: number) => {
    setSelectedCompanyId(newCompanyId);
    setActiveCompanyId(newCompanyId);
    switchCompany(newCompanyId);
  };

  const [activeTab, setActiveTab] = useState<PayrollFiscalTabId>('isr');
  const [loading, setLoading] = useState<boolean>(true);
  const [feedbackMessage, setFeedbackMessage] = useState<FeedbackMessage | null>(null);
  const [kpis, setKpis] = useState<PayrollFiscalKpiSummaryDto | null>(null);

  const [taxBrackets, setTaxBrackets] = useState<TaxWithholdingBracketDto[]>([]);
  const [selectedPeriodicity, setSelectedPeriodicity] = useState<string>('');
  const [bracketSearch, setBracketSearch] = useState<string>('');
  const [isBracketModalOpen, setIsBracketModalOpen] = useState<boolean>(false);
  const [bracketForm, setBracketForm] = useState<UpsertTaxBracketRequest>({
    fiscalYear: 2026,
    bracketType: 'ISR',
    periodicity: '',
    lowerLimit: 0,
    upperLimit: 0,
    fixedFee: 0,
    overLimitPercentage: 0,
    employmentSubsidyAmount: 0,
    notes: ''
  });

  const [imssRates, setImssRates] = useState<SocialSecurityRateDto[]>([]);
  const [isRateModalOpen, setIsRateModalOpen] = useState<boolean>(false);
  const [selectedRateForEdit, setSelectedRateForEdit] = useState<SocialSecurityRateDto | null>(null);
  const [rateEditForm, setRateEditForm] = useState<UpdateSocialSecurityRateRequest>({
    employerRatePercentage: 0,
    employeeRatePercentage: 0,
    riskPremiumRate: 0
  });

  const [canacarTariffs, setCanacarTariffs] = useState<CanacarTariffDto[]>([]);
  const [seniorityFactors, setSeniorityFactors] = useState<SeniorityFactorDto[]>([]);
  const [statutoryRefs, setStatutoryRefs] = useState<StatutoryReferenceDto[]>([]);
  const [isRefModalOpen, setIsRefModalOpen] = useState<boolean>(false);
  const [refForm, setRefForm] = useState<UpsertStatutoryReferenceRequest>({
    fiscalYear: 2026,
    referenceTypeCode: '',
    referenceName: '',
    dailyAmount: 0,
    monthlyAmount: 0,
    annualAmount: 0,
    effectiveDateUtc: ''
  });

  const [selectedBimester, setSelectedBimester] = useState<number>(1);
  const [variabilityRecords, setVariabilityRecords] = useState<BimonthlyVariableSbcDto[]>([]);
  const [cryptoTokenInput, setCryptoTokenInput] = useState<string>('');
  const [isApplyVariabilityModalOpen, setIsApplyVariabilityModalOpen] = useState<boolean>(false);

  const [suaMovements, setSuaMovements] = useState<SuaMovementDto[]>([]);
  const [selectedSuaType, setSelectedSuaType] = useState<string>('08');
  const [generatedSuaBatch, setGeneratedSuaBatch] = useState<SuaBatchExportResultDto | null>(null);
  const [isSuaBatchModalOpen, setIsSuaBatchModalOpen] = useState<boolean>(false);

  const [calculatorForm, setCalculatorForm] = useState<SalaryCalculatorRequest>({
    grossSalary: 0,
    periodicity: '',
    seniorityYears: 1,
    calculateGrossUp: false,
    targetNetSalary: 0,
    companyId: selectedCompanyId
  });
  const [calculationResult, setCalculationResult] = useState<SalaryCalculationBreakdownDto | null>(null);

  const filteredTaxBrackets = useMemo(() => {
    return taxBrackets.filter(
      (b) =>
        bracketSearch === '' ||
        b.bracketType.toLowerCase().includes(bracketSearch.toLowerCase()) ||
        b.lowerLimit.toString().includes(bracketSearch)
    );
  }, [taxBrackets, bracketSearch]);

  const loadAllData = async () => {
    setLoading(true);
    try {
      const [kpiRes, bracketsRes, ratesRes, canacarRes, factorsRes, refsRes, varRes, suaRes] = await Promise.all([
        api.payrollFiscal.getDashboardSummary(selectedCompanyId),
        api.payrollFiscal.getTaxBrackets(selectedCompanyId, 2026, undefined, selectedPeriodicity),
        api.payrollFiscal.getSocialSecurityRates(selectedCompanyId, 2026),
        api.payrollFiscal.getCanacarTariffs(selectedCompanyId, 2026),
        api.payrollFiscal.getSeniorityFactors(selectedCompanyId, 2026),
        api.payrollFiscal.getStatutoryReferences(selectedCompanyId, 2026),
        api.payrollFiscal.getBimonthlyVariability(selectedCompanyId, 2026, selectedBimester),
        api.payrollFiscal.getSuaMovements(selectedCompanyId, undefined, undefined)
      ]);

      setKpis(kpiRes);
      setTaxBrackets(bracketsRes);
      setImssRates(ratesRes);
      setCanacarTariffs(canacarRes);
      setSeniorityFactors(factorsRes);
      setStatutoryRefs(refsRes);
      setVariabilityRecords(varRes);
      setSuaMovements(suaRes);

      const initialCalc = await api.payrollFiscal.calculateSalaryTaxes({
        ...calculatorForm,
        companyId: selectedCompanyId
      });
      setCalculationResult(initialCalc);
    } catch (err: any) {
      setFeedbackMessage({ type: 'error', text: err.message || 'Error cargando datos de tablas fiscales.' });
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    setActiveCompanyId(selectedCompanyId);
    loadAllData();
  }, [selectedCompanyId]);

  const handlePeriodicityChange = async (p: string) => {
    setSelectedPeriodicity(p);
    try {
      const res = await api.payrollFiscal.getTaxBrackets(selectedCompanyId, 2026, undefined, p);
      setTaxBrackets(res);
    } catch (err: any) {
      setFeedbackMessage({ type: 'error', text: err.message || 'Error al filtrar periodicidad.' });
    }
  };

  const handleBimesterChange = async (b: number) => {
    setSelectedBimester(b);
    try {
      const res = await api.payrollFiscal.getBimonthlyVariability(selectedCompanyId, 2026, b);
      setVariabilityRecords(res);
    } catch (err: any) {
      setFeedbackMessage({ type: 'error', text: err.message || 'Error al cambiar de bimestre.' });
    }
  };

  const handleSeedDefaultTables = async () => {
    setLoading(true);
    try {
      await api.payrollFiscal.seedDefaultTables(selectedCompanyId, 2026);
      setFeedbackMessage({ type: 'success', text: 'Tablas oficiales SAT 2026 / IMSS re-sincronizadas exitosamente.' });
      await loadAllData();
    } catch (err: any) {
      setFeedbackMessage({ type: 'error', text: err.message || 'Error re-sincronizando tablas.' });
    } finally {
      setLoading(false);
    }
  };

  const handleSaveTaxBracket = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.payrollFiscal.upsertTaxBracket(selectedCompanyId, bracketForm);
      setFeedbackMessage({ type: 'success', text: 'Rango de retención fiscal guardado correctamente.' });
      setIsBracketModalOpen(false);
      const res = await api.payrollFiscal.getTaxBrackets(selectedCompanyId, 2026, undefined, selectedPeriodicity);
      setTaxBrackets(res);
    } catch (err: any) {
      setFeedbackMessage({ type: 'error', text: err.message || 'Error al guardar rango fiscal.' });
    }
  };

  const handleSaveSocialSecurityRate = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedRateForEdit) return;
    try {
      await api.payrollFiscal.updateSocialSecurityRate(selectedCompanyId, selectedRateForEdit.id, rateEditForm);
      setFeedbackMessage({ type: 'success', text: `Tasa ${selectedRateForEdit.insuranceBranchCode} actualizada.` });
      setIsRateModalOpen(false);
      const res = await api.payrollFiscal.getSocialSecurityRates(selectedCompanyId, 2026);
      setImssRates(res);
    } catch (err: any) {
      setFeedbackMessage({ type: 'error', text: err.message || 'Error al actualizar tasa IMSS.' });
    }
  };

  const handleSaveStatutoryRef = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.payrollFiscal.upsertStatutoryReference(selectedCompanyId, refForm);
      setFeedbackMessage({ type: 'success', text: `Referencia legal ${refForm.referenceTypeCode} actualizada.` });
      setIsRefModalOpen(false);
      const res = await api.payrollFiscal.getStatutoryReferences(selectedCompanyId, 2026);
      setStatutoryRefs(res);
    } catch (err: any) {
      setFeedbackMessage({ type: 'error', text: err.message || 'Error al guardar valor de referencia.' });
    }
  };

  const handleCalculateVariability = async () => {
    setLoading(true);
    try {
      const payload: CalculateBimonthlyVariabilityRequest = {
        fiscalYear: 2026,
        bimesterNumber: selectedBimester,
        employeeIds: null
      };
      const res = await api.payrollFiscal.calculateBimonthlyVariability(selectedCompanyId, payload);
      setVariabilityRecords(res);
      setFeedbackMessage({ type: 'success', text: `Variabilidad del Bimestre ${selectedBimester} calculada para ${res.length} trabajadores.` });
    } catch (err: any) {
      setFeedbackMessage({ type: 'error', text: err.message || 'Error al calcular variabilidad.' });
    } finally {
      setLoading(false);
    }
  };

  const handleApplyVariability = async () => {
    setLoading(true);
    try {
      const recordIds = variabilityRecords.map(r => r.id);
      const payload: ApplyBimonthlySbcRequest = {
        bimesterRecordIds: recordIds,
        cryptoToken: cryptoTokenInput.trim() ? cryptoTokenInput.trim() : null
      };
      const res = await api.payrollFiscal.applyBimonthlySbc(selectedCompanyId, payload);
      setFeedbackMessage({ type: 'success', text: `SBC actualizado con éxito para ${res.appliedCount} trabajadores. Se generaron movimientos SUA.` });
      setIsApplyVariabilityModalOpen(false);
      setCryptoTokenInput('');
      await loadAllData();
    } catch (err: any) {
      setFeedbackMessage({ type: 'error', text: err.message || 'Error aplicando variación de salario.' });
    } finally {
      setLoading(false);
    }
  };

  const handleGenerateSuaBatch = async () => {
    setLoading(true);
    try {
      const pendingMovs = suaMovements.filter(m => m.movementTypeCode === selectedSuaType && m.exportStatus === 'Pending');
      if (pendingMovs.length === 0) {
        setFeedbackMessage({ type: 'error', text: `No hay movimientos tipo '${selectedSuaType}' pendientes de exportación.` });
        setLoading(false);
        return;
      }

      const payload: GenerateSuaMovementBatchRequest = {
        movementTypeCode: selectedSuaType,
        employeeIds: pendingMovs.map(m => m.employeeId),
        movementDateUtc: new Date().toISOString(),
        cryptoToken: cryptoTokenInput.trim() ? cryptoTokenInput.trim() : null
      };

      const batch = await api.payrollFiscal.generateSuaBatch(selectedCompanyId, payload);
      setGeneratedSuaBatch(batch);
      setIsSuaBatchModalOpen(true);
      setFeedbackMessage({ type: 'success', text: `Lote SUA ${batch.movementBatchFolio} generado con ${batch.totalMovements} registros.` });
      await loadAllData();
    } catch (err: any) {
      setFeedbackMessage({ type: 'error', text: err.message || 'Error generando lote SUA.' });
    } finally {
      setLoading(false);
    }
  };

  const handleCalculateTaxes = async () => {
    try {
      const res = await api.payrollFiscal.calculateSalaryTaxes({
        ...calculatorForm,
        companyId: selectedCompanyId
      });
      setCalculationResult(res);
    } catch (err: any) {
      setFeedbackMessage({ type: 'error', text: err.message || 'Error calculando retenciones.' });
    }
  };

  return {
    isPlatformOwner,
    companyId: selectedCompanyId,
    dynamicCompanyOptions,
    activeCompanyLabel,
    handleCompanyChange,
    activeTab,
    setActiveTab,
    loading,
    feedbackMessage,
    setFeedbackMessage,
    kpis,
    taxBrackets,
    filteredTaxBrackets,
    selectedPeriodicity,
    bracketSearch,
    setBracketSearch,
    isBracketModalOpen,
    setIsBracketModalOpen,
    bracketForm,
    setBracketForm,
    imssRates,
    isRateModalOpen,
    setIsRateModalOpen,
    selectedRateForEdit,
    setSelectedRateForEdit,
    rateEditForm,
    setRateEditForm,
    canacarTariffs,
    seniorityFactors,
    statutoryRefs,
    isRefModalOpen,
    setIsRefModalOpen,
    refForm,
    setRefForm,
    selectedBimester,
    variabilityRecords,
    cryptoTokenInput,
    setCryptoTokenInput,
    isApplyVariabilityModalOpen,
    setIsApplyVariabilityModalOpen,
    suaMovements,
    selectedSuaType,
    setSelectedSuaType,
    generatedSuaBatch,
    isSuaBatchModalOpen,
    setIsSuaBatchModalOpen,
    calculatorForm,
    setCalculatorForm,
    calculationResult,
    handlePeriodicityChange,
    handleBimesterChange,
    handleSeedDefaultTables,
    handleSaveTaxBracket,
    handleSaveSocialSecurityRate,
    handleSaveStatutoryRef,
    handleCalculateVariability,
    handleApplyVariability,
    handleGenerateSuaBatch,
    handleCalculateTaxes,
  };
}
