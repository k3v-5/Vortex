import { useState, useEffect, useCallback } from 'react';
import { api, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import {
  CustomerSummary,
  CustomerAgingReportItem,
  AgingSummaryKpis,
  CustomerPaymentApplicationItem,
} from '../../types/modular-engine';
import { CustomerCreditTabId, CustomerCreditState } from './customerCreditTypes';

export const useCustomerCreditData = (initialCompanyId: number): CustomerCreditState => {
  const { availableCompanies } = useAuth();
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(() => {
    if (initialCompanyId) return initialCompanyId;
    if (availableCompanies && availableCompanies.length > 0) return availableCompanies[0].id;
    return 1;
  });

  const [activeTab, setActiveTab] = useState<CustomerCreditTabId>('customers');
  const [loading, setLoading] = useState(false);
  const [errorMsg, setErrorMsg] = useState<string | null>(null);
  const [successMsg, setSuccessMsg] = useState<string | null>(null);

  const [kpis, setKpis] = useState<AgingSummaryKpis | null>(null);
  const [customers, setCustomers] = useState<CustomerSummary[]>([]);
  const [searchFilter, setSearchFilter] = useState('');
  const [onlyBlockedFilter, setOnlyBlockedFilter] = useState(false);
  const [agingReports, setAgingReports] = useState<CustomerAgingReportItem[]>([]);
  const [paymentApplications, setPaymentApplications] = useState<CustomerPaymentApplicationItem[]>([]);

  const handleCompanyChange = (newCompanyId: number) => {
    setSelectedCompanyId(newCompanyId);
    setActiveCompanyId(newCompanyId);
  };

  const loadData = useCallback(async () => {
    setLoading(true);
    setErrorMsg(null);
    try {
      const [custData, agingData, kpiData, payData] = await Promise.all([
        api.getCreditCustomers({
          companyId: selectedCompanyId,
          search: searchFilter,
          onlyBlocked: onlyBlockedFilter,
        }),
        api.getCustomerAgingReport({ companyId: selectedCompanyId }),
        api.getAgingKpis(selectedCompanyId),
        api.getPaymentApplications({ companyId: selectedCompanyId }),
      ]);
      setCustomers(custData);
      setAgingReports(agingData);
      setKpis(kpiData);
      setPaymentApplications(payData);
    } catch (err: any) {
      setErrorMsg(err.message || 'Error al cargar la información de cuentas por cobrar.');
    } finally {
      setLoading(false);
    }
  }, [selectedCompanyId, searchFilter, onlyBlockedFilter]);

  useEffect(() => {
    setActiveCompanyId(selectedCompanyId);
    loadData();
  }, [selectedCompanyId, loadData]);

  const handleSearch = async () => {
    setLoading(true);
    try {
      const data = await api.getCreditCustomers({
        companyId: selectedCompanyId,
        search: searchFilter,
        onlyBlocked: onlyBlockedFilter,
      });
      setCustomers(data);
    } catch (err: any) {
      setErrorMsg(err.message || 'Error al filtrar clientes.');
    } finally {
      setLoading(false);
    }
  };

  return {
    activeTab,
    setActiveTab,
    selectedCompanyId,
    setSelectedCompanyId,
    loading,
    errorMsg,
    setErrorMsg,
    successMsg,
    setSuccessMsg,
    kpis,
    customers,
    searchFilter,
    setSearchFilter,
    onlyBlockedFilter,
    setOnlyBlockedFilter,
    agingReports,
    paymentApplications,
    loadData,
    handleSearch,
    handleCompanyChange,
  };
};
