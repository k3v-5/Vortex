import { useState, useEffect, useCallback } from 'react';
import { api, getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import {
  YearEndBonusCalculationDto,
  PtuProfitSharingCalculationDto,
  EmployeeCourtOrderedAlimonyDto,
  EmployeeFonacotCreditDto,
  FonacotLayoutBatchImportDto,
  PayrollLaborLiabilityProvisionRuleDto,
  StatePayrollTaxRateConfigurationDto,
  SpecializedPayrollKpiSummaryDto
} from '../../types/modular-engine';
import { SpecializedPayrollTab, SpecializedPayrollFeedback } from './specializedPayrollTypes';

export function useSpecializedPayrollData(initialCompanyId?: number) {
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(initialCompanyId || getActiveCompanyId());
  const [fiscalYearFilter, setFiscalYearFilter] = useState<number>(2026);
  const [activeTab, setActiveTab] = useState<SpecializedPayrollTab>('bonus');
  const [searchTerm, setSearchTerm] = useState<string>('');
  const [isLoading, setIsLoading] = useState<boolean>(true);
  const [feedbackMessage, setFeedbackMessage] = useState<SpecializedPayrollFeedback | null>(null);

  const [kpis, setKpis] = useState<SpecializedPayrollKpiSummaryDto | null>(null);
  const [bonusRecords, setBonusRecords] = useState<YearEndBonusCalculationDto[]>([]);
  const [ptuRecords, setPtuRecords] = useState<PtuProfitSharingCalculationDto[]>([]);
  const [alimonyRecords, setAlimonyRecords] = useState<EmployeeCourtOrderedAlimonyDto[]>([]);
  const [fonacotCredits, setFonacotCredits] = useState<EmployeeFonacotCreditDto[]>([]);
  const [fonacotLayouts, setFonacotLayouts] = useState<FonacotLayoutBatchImportDto[]>([]);
  const [provisionRules, setProvisionRules] = useState<PayrollLaborLiabilityProvisionRuleDto[]>([]);
  const [stateTaxRates, setStateTaxRates] = useState<StatePayrollTaxRateConfigurationDto[]>([]);

  const handleCompanyChange = (newCompanyId: number) => {
    setSelectedCompanyId(newCompanyId);
    setActiveCompanyId(newCompanyId);
  };

  useEffect(() => {
    if (initialCompanyId && initialCompanyId !== selectedCompanyId) {
      setSelectedCompanyId(initialCompanyId);
    }
  }, [initialCompanyId]);

  useEffect(() => {
    setActiveCompanyId(selectedCompanyId);
  }, [selectedCompanyId]);

  const loadData = useCallback(async () => {
    setIsLoading(true);
    try {
      const [kpiRes, bonusRes, ptuRes, alimRes, fonaCredRes, fonaLayRes, provRes, taxRes] = await Promise.all([
        api.specializedPayroll.getDashboardSummary(selectedCompanyId),
        api.specializedPayroll.getYearEndBonusRecords(selectedCompanyId, fiscalYearFilter),
        api.specializedPayroll.getPtuRecords(selectedCompanyId, fiscalYearFilter - 1),
        api.specializedPayroll.getCourtOrderedAlimonies(selectedCompanyId),
        api.specializedPayroll.getFonacotCredits(selectedCompanyId),
        api.specializedPayroll.getFonacotLayoutImports(selectedCompanyId),
        api.specializedPayroll.getPayrollProvisionRules(selectedCompanyId),
        api.specializedPayroll.getStateTaxRates(selectedCompanyId)
      ]);

      setKpis(kpiRes);
      setBonusRecords(bonusRes);
      setPtuRecords(ptuRes);
      setAlimonyRecords(alimRes);
      setFonacotCredits(fonaCredRes);
      setFonacotLayouts(fonaLayRes);
      setProvisionRules(provRes);
      setStateTaxRates(taxRes);
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al cargar datos de nómina especializada';
      setFeedbackMessage({ type: 'error', text: msg });
    } finally {
      setIsLoading(false);
    }
  }, [selectedCompanyId, fiscalYearFilter]);

  useEffect(() => {
    loadData();
  }, [loadData]);

  return {
    selectedCompanyId,
    handleCompanyChange,
    fiscalYearFilter,
    setFiscalYearFilter,
    activeTab,
    setActiveTab,
    searchTerm,
    setSearchTerm,
    isLoading,
    feedbackMessage,
    setFeedbackMessage,
    loadData,
    kpis,
    bonusRecords,
    ptuRecords,
    alimonyRecords,
    fonacotCredits,
    fonacotLayouts,
    provisionRules,
    stateTaxRates
  };
}
