import { useState, useEffect, useCallback } from 'react';
import { api } from '../../api/client';
import type {
  BillingKpisSummaryDto,
  CfdiBillingDocumentSummaryDto,
  CfdiCartaPorteSupplementDto,
  CfdiRetentionPaymentSummaryDto,
  CfdiCancellationRequestDto,
  CfdiCatalogUsoDto,
} from '../../types/modular-engine';

export function useBillingAndCfdiData(activeCompanyId: number) {
  const [loading, setLoading] = useState<boolean>(false);
  const [feedback, setFeedback] = useState<{ message: string; type: 'success' | 'error' } | null>(null);

  const [kpis, setKpis] = useState<BillingKpisSummaryDto | null>(null);
  const [documents, setDocuments] = useState<CfdiBillingDocumentSummaryDto[]>([]);
  const [cartaPorteList, setCartaPorteList] = useState<CfdiCartaPorteSupplementDto[]>([]);
  const [retentionsList, setRetentionsList] = useState<CfdiRetentionPaymentSummaryDto[]>([]);
  const [cancellationsList, setCancellationsList] = useState<CfdiCancellationRequestDto[]>([]);
  const [usoCfdiList, setUsoCfdiList] = useState<CfdiCatalogUsoDto[]>([]);

  const [searchTerm, setSearchTerm] = useState<string>('');
  const [statusFilter, setStatusFilter] = useState<string>('');

  const loadData = useCallback(async () => {
    setLoading(true);
    try {
      const [kpisRes, docsRes, cpRes, retRes, cancRes, usosRes] = await Promise.all([
        api.billingCfdi.getKpis(activeCompanyId),
        api.billingCfdi.getDocuments({
          companyId: activeCompanyId,
          estadoTimbrado: statusFilter || undefined,
          searchTerm: searchTerm || undefined,
        }),
        api.billingCfdi.getCartaPorteSupplements({
          companyId: activeCompanyId,
          searchTerm: searchTerm || undefined,
        }),
        api.billingCfdi.getRetentions({ companyId: activeCompanyId }),
        api.billingCfdi.getCancellations({ companyId: activeCompanyId }),
        api.billingCfdi.getUsoCfdiCatalog(),
      ]);

      setKpis(kpisRes);
      setDocuments(docsRes.items);
      setCartaPorteList(cpRes.items);
      setRetentionsList(retRes.items);
      setCancellationsList(cancRes.items);
      setUsoCfdiList(usosRes);
    } catch (err: unknown) {
      const errorMsg = err instanceof Error ? err.message : 'Error desconocido al cargar datos fiscales';
      setFeedback({ message: errorMsg, type: 'error' });
    } finally {
      setLoading(false);
    }
  }, [activeCompanyId, statusFilter, searchTerm]);

  useEffect(() => {
    loadData();
  }, [activeCompanyId, statusFilter]);

  return {
    loading,
    feedback,
    setFeedback,
    kpis,
    documents,
    cartaPorteList,
    retentionsList,
    cancellationsList,
    usoCfdiList,
    searchTerm,
    setSearchTerm,
    statusFilter,
    setStatusFilter,
    loadData,
  };
}
