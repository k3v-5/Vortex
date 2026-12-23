import { useState, useEffect, useCallback } from 'react';
import { api } from '../../api/client';
import {
  CartaPorteDocumentDto,
  CartaPorteDashboardSummaryDto,
  CorporateAddendaLayoutConfigDto,
  ThirdPartyCartaPorteValidationDto,
} from '../../types/modular-engine';

export const useCartaPorteAddendaData = (companyId: number) => {
  const [loading, setLoading] = useState<boolean>(true);
  const [error, setError] = useState<string | null>(null);
  const [dashboard, setDashboard] = useState<CartaPorteDashboardSummaryDto | null>(null);
  const [documents, setDocuments] = useState<CartaPorteDocumentDto[]>([]);
  const [selectedDocument, setSelectedDocument] = useState<CartaPorteDocumentDto | null>(null);
  const [thirdPartyValidations, setThirdPartyValidations] = useState<ThirdPartyCartaPorteValidationDto[]>([]);
  const [addendaLayouts, setAddendaLayouts] = useState<CorporateAddendaLayoutConfigDto[]>([]);
  const [searchTerm, setSearchTerm] = useState<string>('');
  const [statusFilter, setStatusFilter] = useState<string>('');
  const [cfdiTypeFilter, setCfdiTypeFilter] = useState<string>('');

  const loadData = useCallback(async () => {
    setLoading(true);
    try {
      const [dash, docs, tpValidations, layouts] = await Promise.all([
        api.getCartaPorteDashboard(companyId),
        api.getCartaPorteDocuments({
          companyId,
          pageNumber: 1,
          pageSize: 50,
          search: searchTerm,
          status: statusFilter || undefined,
          cfdiType: cfdiTypeFilter || undefined,
        }),
        api.getThirdPartyCartaPorteValidations({ companyId }),
        api.getCorporateAddendaLayouts(companyId),
      ]);

      setDashboard(dash);
      setDocuments(docs.items);
      setThirdPartyValidations(tpValidations.items);
      setAddendaLayouts(layouts);

      if (docs.items.length > 0 && !selectedDocument) {
        setSelectedDocument(docs.items[0]);
      }
    } catch (err: any) {
      setError(err?.message || 'Error al cargar datos de Carta Porte 3.1 & Addendas');
    } finally {
      setLoading(false);
    }
  }, [companyId, searchTerm, statusFilter, cfdiTypeFilter, selectedDocument]);

  useEffect(() => {
    loadData();
  }, [companyId, statusFilter, cfdiTypeFilter]);

  return {
    loading,
    error,
    setError,
    dashboard,
    documents,
    selectedDocument,
    setSelectedDocument,
    thirdPartyValidations,
    addendaLayouts,
    searchTerm,
    setSearchTerm,
    statusFilter,
    setStatusFilter,
    cfdiTypeFilter,
    setCfdiTypeFilter,
    loadData,
  };
};
