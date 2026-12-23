import { useState, useEffect, useCallback, useMemo } from 'react';
import { api, getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import {
  CrossBorderForeignTradeKpiDto,
  ForeignTradeCustomsDeclarationDto,
  CrossBorderTariffClassificationItemDto,
  ForeignTradeCommercialInvoiceDto,
  CrossBorderCarrierInterchangeDto,
  CustomsBrokerAgencyRecordDto,
  CrossBorderReceivableAccountDto,
} from '../../types/modular-engine';
import { CrossBorderTabId, CompanyOption } from './crossBorderTypes';

export function useCrossBorderData(initialCompanyId?: number) {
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
    return [];
  }, [availableCompanies]);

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

  const [activeTab, setActiveTab] = useState<CrossBorderTabId>('pedimentos_aduanales');
  const [loading, setLoading] = useState<boolean>(true);
  const [kpis, setKpis] = useState<CrossBorderForeignTradeKpiDto | null>(null);

  const [declarations, setDeclarations] = useState<ForeignTradeCustomsDeclarationDto[]>([]);
  const [declarationFilter, setDeclarationFilter] = useState<string>('');

  const [tariffs, setTariffs] = useState<CrossBorderTariffClassificationItemDto[]>([]);
  const [tariffFilter, setTariffFilter] = useState<string>('');

  const [invoices, setInvoices] = useState<ForeignTradeCommercialInvoiceDto[]>([]);
  const [invoiceFilter, setInvoiceFilter] = useState<string>('');

  const [interchanges, setInterchanges] = useState<CrossBorderCarrierInterchangeDto[]>([]);
  const [interchangeFilter, setInterchangeFilter] = useState<string>('');

  const [agencies, setAgencies] = useState<CustomsBrokerAgencyRecordDto[]>([]);
  const [agencyFilter, setAgencyFilter] = useState<string>('');

  const [receivables, setReceivables] = useState<CrossBorderReceivableAccountDto[]>([]);
  const [receivableFilter, setReceivableFilter] = useState<string>('');
  const [error, setError] = useState<string | null>(null);

  const loadData = useCallback(async () => {
    try {
      setLoading(true);
      setError(null);
      const targetCompanyId = selectedCompanyId || getActiveCompanyId();
      const [kpiRes, decRes, tarRes, invRes, intRes, agcRes, recRes] = await Promise.all([
        api.crossBorder.getKpis(targetCompanyId),
        api.crossBorder.getDeclarations(targetCompanyId, declarationFilter),
        api.crossBorder.getTariffs(targetCompanyId, tariffFilter),
        api.crossBorder.getInvoices(targetCompanyId, invoiceFilter),
        api.crossBorder.getInterchanges(targetCompanyId, interchangeFilter),
        api.crossBorder.getAgencies(targetCompanyId, agencyFilter),
        api.crossBorder.getReceivables(targetCompanyId, receivableFilter),
      ]);
      setKpis(kpiRes);
      setDeclarations(decRes);
      setTariffs(tarRes);
      setInvoices(invRes);
      setInterchanges(intRes);
      setAgencies(agcRes);
      setReceivables(recRes);
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al cargar datos de comercio exterior');
    } finally {
      setLoading(false);
    }
  }, [selectedCompanyId, declarationFilter, tariffFilter, invoiceFilter, interchangeFilter, agencyFilter, receivableFilter]);

  useEffect(() => {
    loadData();
  }, [loadData]);

  return {
    selectedCompanyId,
    handleCompanyChange,
    companyOptions,
    isPlatformOwner,
    activeTab,
    setActiveTab,
    loading,
    kpis,
    loadData,
    declarations,
    declarationFilter,
    setDeclarationFilter,
    tariffs,
    tariffFilter,
    setTariffFilter,
    invoices,
    invoiceFilter,
    setInvoiceFilter,
    interchanges,
    interchangeFilter,
    setInterchangeFilter,
    agencies,
    agencyFilter,
    setAgencyFilter,
    receivables,
    receivableFilter,
    setReceivableFilter,
    error,
    setError,
  };
}

export type CrossBorderDataState = ReturnType<typeof useCrossBorderData>;
