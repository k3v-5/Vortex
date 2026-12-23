import { useState, useEffect, useCallback, useMemo } from 'react';
import { api, getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import {
  CustomerAgreementDashboardSummaryDto,
  CustomerCommercialAgreementDto,
  AgreementRouteTariffDto,
  PartnerCarrierAgreementDto,
  B1FreightSettlementDto,
  DifferentialRateTariffDto,
} from '../../types/modular-engine';
import { CustomerAgreementTab, CompanyOption } from './customerAgreementTypes';

export function useCustomerAgreementData(initialCompanyId?: number) {
  const { user, availableCompanies } = useAuth();
  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
    user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );

  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(
    initialCompanyId || getActiveCompanyId() || 1
  );

  const companyOptions: CompanyOption[] = useMemo(() => {
    if (availableCompanies && availableCompanies.length > 0) {
      return availableCompanies.map((c) => ({
        value: String(c.id),
        label: `${c.id} - ${c.name}`,
      }));
    }
    return [
      { value: String(selectedCompanyId), label: `Empresa ${selectedCompanyId}` },
    ];
  }, [availableCompanies, selectedCompanyId]);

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

  const [activeTab, setActiveTab] = useState<CustomerAgreementTab>('agreements');
  const [loading, setLoading] = useState<boolean>(true);
  const [errorMsg, setErrorMsg] = useState<string | null>(null);
  const [successMsg, setSuccessMsg] = useState<string | null>(null);

  const [summary, setSummary] = useState<CustomerAgreementDashboardSummaryDto | null>(null);
  const [agreements, setAgreements] = useState<CustomerCommercialAgreementDto[]>([]);
  const [routeTariffs, setRouteTariffs] = useState<AgreementRouteTariffDto[]>([]);
  const [partners, setPartners] = useState<PartnerCarrierAgreementDto[]>([]);
  const [settlements, setSettlements] = useState<B1FreightSettlementDto[]>([]);
  const [differentials, setDifferentials] = useState<DifferentialRateTariffDto[]>([]);

  const [searchAgreement, setSearchAgreement] = useState<string>('');
  const [statusFilter, setStatusFilter] = useState<string>('');

  const loadAllData = useCallback(async () => {
    setLoading(true);
    setErrorMsg(null);
    try {
      const [sum, agrs, tarrs, parts, setts, diffs] = await Promise.all([
        api.customerAgreements.getDashboard(),
        api.customerAgreements.getAgreements(statusFilter || undefined, searchAgreement || undefined),
        api.customerAgreements.getRouteTariffs(),
        api.customerAgreements.getPartners(),
        api.customerAgreements.getSettlements(),
        api.customerAgreements.getDifferentials(),
      ]);

      setSummary(sum);
      setAgreements(agrs);
      setRouteTariffs(tarrs);
      setPartners(parts);
      setSettlements(setts);
      setDifferentials(diffs);
    } catch (err: any) {
      setErrorMsg(err.message || 'Error al conectar con el servidor.');
    } finally {
      setLoading(false);
    }
  }, [statusFilter, searchAgreement]);

  useEffect(() => {
    setActiveCompanyId(selectedCompanyId);
    loadAllData();
  }, [loadAllData, selectedCompanyId]);

  return {
    user,
    selectedCompanyId,
    handleCompanyChange,
    companyOptions,
    isPlatformOwner,
    activeTab,
    setActiveTab,
    loading,
    errorMsg,
    setErrorMsg,
    successMsg,
    setSuccessMsg,
    summary,
    agreements,
    routeTariffs,
    partners,
    settlements,
    differentials,
    searchAgreement,
    setSearchAgreement,
    statusFilter,
    setStatusFilter,
    loadAllData,
  };
}

export type CustomerAgreementDataState = ReturnType<typeof useCustomerAgreementData>;
