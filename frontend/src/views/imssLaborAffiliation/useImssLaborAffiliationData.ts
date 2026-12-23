import { useEffect, useState, useMemo } from 'react';
import { api, getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import {
  ImssAffiliationMovementDto,
  EmployeeMedicalDisabilityDto,
  OperatorSalaryCategoryDto,
  PayrollDeductionConceptDto,
  GroupDeductionRuleDto,
  AlimonyPensionOrderDto,
  ImssAffiliationSummaryDto,
} from '../../types/modular-engine';
import { ImssLaborAffiliationTab } from './imssLaborAffiliationTypes';

export function useImssLaborAffiliationData(initialCompanyId?: number) {
  const { user, availableCompanies } = useAuth();
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(
    initialCompanyId || getActiveCompanyId() || 1
  );

  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
    user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );

  const handleCompanyChange = (id: number) => {
    setSelectedCompanyId(id);
    setActiveCompanyId(id);
  };

  useEffect(() => {
    if (initialCompanyId && initialCompanyId !== selectedCompanyId) {
      setSelectedCompanyId(initialCompanyId);
    }
  }, [initialCompanyId]);

  useEffect(() => {
    setActiveCompanyId(selectedCompanyId);
  }, [selectedCompanyId]);

  const [summary, setSummary] = useState<ImssAffiliationSummaryDto | null>(null);
  const [movements, setMovements] = useState<ImssAffiliationMovementDto[]>([]);
  const [disabilities, setDisabilities] = useState<EmployeeMedicalDisabilityDto[]>([]);
  const [salaryCategories, setSalaryCategories] = useState<OperatorSalaryCategoryDto[]>([]);
  const [deductions, setDeductions] = useState<PayrollDeductionConceptDto[]>([]);
  const [groupRules, setGroupRules] = useState<GroupDeductionRuleDto[]>([]);
  const [alimonyOrders, setAlimonyOrders] = useState<AlimonyPensionOrderDto[]>([]);

  const [isLoading, setIsLoading] = useState<boolean>(true);
  const [error, setError] = useState<string | null>(null);
  const [activeTab, setActiveTab] = useState<ImssLaborAffiliationTab>('movements');
  const [searchFilter, setSearchFilter] = useState<string>('');

  const loadData = async () => {
    try {
      setIsLoading(true);
      setError(null);
      const [sumRes, movRes, disRes, catRes, dedRes, grpRes, almRes] = await Promise.all([
        api.imssAffiliation.getSummary(),
        api.imssAffiliation.getMovements(),
        api.imssAffiliation.getDisabilities(),
        api.imssAffiliation.getSalaryCategories(),
        api.imssAffiliation.getDeductionConcepts(),
        api.imssAffiliation.getGroupDeductionRules(),
        api.imssAffiliation.getAlimonyOrders(),
      ]);

      if (sumRes) setSummary(sumRes);
      if (movRes) setMovements(movRes);
      if (disRes) setDisabilities(disRes);
      if (catRes) setSalaryCategories(catRes);
      if (dedRes) setDeductions(dedRes);
      if (grpRes) setGroupRules(grpRes);
      if (almRes) setAlimonyOrders(almRes);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al cargar datos de afiliación IMSS.');
    } finally {
      setIsLoading(false);
    }
  };

  useEffect(() => {
    loadData();
  }, [selectedCompanyId]);

  const filteredMovements = useMemo(() => movements.filter(
    (m) =>
      m.employeeFullName.toLowerCase().includes(searchFilter.toLowerCase()) ||
      m.employeeCode.toLowerCase().includes(searchFilter.toLowerCase()) ||
      m.nss.includes(searchFilter)
  ), [movements, searchFilter]);

  const filteredDisabilities = useMemo(() => disabilities.filter(
    (d) =>
      d.employeeFullName.toLowerCase().includes(searchFilter.toLowerCase()) ||
      d.certificateFolio.toLowerCase().includes(searchFilter.toLowerCase()) ||
      d.disabilityBranch.toLowerCase().includes(searchFilter.toLowerCase())
  ), [disabilities, searchFilter]);

  const filteredCategories = useMemo(() => salaryCategories.filter(
    (c) =>
      c.categoryCode.toLowerCase().includes(searchFilter.toLowerCase()) ||
      c.categoryName.toLowerCase().includes(searchFilter.toLowerCase())
  ), [salaryCategories, searchFilter]);

  const filteredAlimony = useMemo(() => alimonyOrders.filter(
    (a) =>
      a.employeeFullName.toLowerCase().includes(searchFilter.toLowerCase()) ||
      a.courtFileNumber.toLowerCase().includes(searchFilter.toLowerCase()) ||
      a.beneficiaryName.toLowerCase().includes(searchFilter.toLowerCase())
  ), [alimonyOrders, searchFilter]);

  return {
    selectedCompanyId,
    handleCompanyChange,
    isPlatformOwner,
    availableCompanies,
    summary,
    movements,
    disabilities,
    salaryCategories,
    deductions,
    groupRules,
    alimonyOrders,
    isLoading,
    error,
    setError,
    activeTab,
    setActiveTab,
    searchFilter,
    setSearchFilter,
    filteredMovements,
    filteredDisabilities,
    filteredCategories,
    filteredAlimony,
    loadData,
  };
}
