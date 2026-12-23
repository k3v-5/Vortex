import { useState, useEffect, useCallback } from 'react';
import { api, getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import {
  CustomerBankDepositDto,
  CustomerPaymentApplicationDto,
  CfdiPaymentComplementRepDto,
  DepositDocumentAttachmentDto,
  PendingInvoiceForPaymentDto,
  CustomerPaymentKpisDto,
} from '../../types/modular-engine';
import { CustomerPaymentRepTab, CustomerPaymentRepState } from './customerPaymentRepTypes';

export function useCustomerPaymentRepData(initialCompanyId: number = getActiveCompanyId()): CustomerPaymentRepState {
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(initialCompanyId);
  const [activeTab, setActiveTab] = useState<CustomerPaymentRepTab>('depositos');
  const [loading, setLoading] = useState<boolean>(true);

  const [kpis, setKpis] = useState<CustomerPaymentKpisDto | null>(null);
  const [deposits, setDeposits] = useState<CustomerBankDepositDto[]>([]);
  const [applications, setApplications] = useState<CustomerPaymentApplicationDto[]>([]);
  const [complements, setComplements] = useState<CfdiPaymentComplementRepDto[]>([]);
  const [pendingInvoices, setPendingInvoices] = useState<PendingInvoiceForPaymentDto[]>([]);
  const [depositDocs, setDepositDocs] = useState<DepositDocumentAttachmentDto[]>([]);

  const [searchTerm, setSearchTerm] = useState<string>('');
  const [statusFilter, setStatusFilter] = useState<string>('');
  const [selectedDepositId, setSelectedDepositId] = useState<number | null>(null);

  const [actionError, setActionError] = useState<string | null>(null);
  const [actionSuccess, setActionSuccess] = useState<string | null>(null);

  const handleCompanyChange = useCallback((id: number) => {
    setSelectedCompanyId(id);
    setActiveCompanyId(id);
  }, []);

  const loadData = useCallback(async () => {
    setLoading(true);
    setActionError(null);
    try {
      const [kpiRes, depRes, appRes, compRes] = await Promise.all([
        api.customerPaymentApplications.getKpis(selectedCompanyId),
        api.customerPaymentApplications.getDeposits(selectedCompanyId, undefined, statusFilter || undefined, searchTerm || undefined),
        api.customerPaymentApplications.getApplications(selectedCompanyId, undefined, undefined, statusFilter || undefined),
        api.customerPaymentApplications.getComplements(selectedCompanyId, undefined, searchTerm || undefined),
      ]);

      setKpis(kpiRes);
      setDeposits(depRes);
      setApplications(appRes);
      setComplements(compRes);

      if (depRes.length > 0) {
        setSelectedDepositId(depRes[0].id);
        const docs = await api.customerPaymentApplications.getDepositDocuments(depRes[0].id, selectedCompanyId);
        setDepositDocs(docs);
      } else {
        setSelectedDepositId(null);
        setDepositDocs([]);
      }
    } catch (err: unknown) {
      setActionError(err instanceof Error ? err.message : 'Error al cargar datos de cobranza.');
    } finally {
      setLoading(false);
    }
  }, [selectedCompanyId, statusFilter, searchTerm]);

  useEffect(() => {
    setActiveCompanyId(selectedCompanyId);
    loadData();
  }, [selectedCompanyId, statusFilter, loadData]);

  const handleSelectDeposit = async (depId: number) => {
    setSelectedDepositId(depId);
    try {
      const docs = await api.customerPaymentApplications.getDepositDocuments(depId, selectedCompanyId);
      setDepositDocs(docs);
    } catch (err: unknown) {
      setActionError(err instanceof Error ? err.message : 'Error al cargar documentos del depósito');
    }
  };

  return {
    selectedCompanyId,
    setSelectedCompanyId,
    handleCompanyChange,
    activeTab,
    setActiveTab,
    loading,
    kpis,
    deposits,
    applications,
    complements,
    pendingInvoices,
    setPendingInvoices,
    depositDocs,
    searchTerm,
    setSearchTerm,
    statusFilter,
    setStatusFilter,
    selectedDepositId,
    setSelectedDepositId,
    handleSelectDeposit,
    actionError,
    setActionError,
    actionSuccess,
    setActionSuccess,
    loadData,
  };
}
