import { useState, useEffect, useMemo, useCallback } from 'react';
import { api, getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import type {
  CfdiCartaPorteDocumentDto,
  CartaPorteInstructionLetterDto,
  TransitDamageRecordDto,
  TransitDamageCatalogCodeDto,
} from '../../types/modular-engine';

export function useCfdiCartaPorteData(companyId?: number) {
  const { user, availableCompanies } = useAuth();
  const initialCompany = companyId || user?.activeCompanyId || getActiveCompanyId() || 1;
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(initialCompany);

  const [documents, setDocuments] = useState<CfdiCartaPorteDocumentDto[]>([]);
  const [instructions, setInstructions] = useState<CartaPorteInstructionLetterDto[]>([]);
  const [damages, setDamages] = useState<TransitDamageRecordDto[]>([]);
  const [damageCodes, setDamageCodes] = useState<TransitDamageCatalogCodeDto[]>([]);
  const [loading, setLoading] = useState(false);
  const [searchFilter, setSearchFilter] = useState('');
  const [statusFilter, setStatusFilter] = useState('');

  const [error, setError] = useState<string | null>(null);

  const handleCompanyChange = useCallback((newCompanyId: number) => {
    setSelectedCompanyId(newCompanyId);
    setActiveCompanyId(newCompanyId);
  }, []);

  useEffect(() => {
    if (companyId && companyId !== selectedCompanyId) {
      setSelectedCompanyId(companyId);
    }
  }, [companyId]);

  useEffect(() => {
    setActiveCompanyId(selectedCompanyId);
  }, [selectedCompanyId]);

  const loadData = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      const [docsRes, instRes, damRes, codesRes] = await Promise.all([
        api.cfdiCartaPorte.getDocuments(selectedCompanyId, searchFilter, statusFilter, 1, 50),
        api.cfdiCartaPorte.getInstructionLetters(selectedCompanyId, searchFilter, 1, 50),
        api.cfdiCartaPorte.getTransitDamageRecords(selectedCompanyId, searchFilter, 1, 50),
        api.cfdiCartaPorte.getDamageCatalogCodes(),
      ]);

      if (docsRes?.items) setDocuments(docsRes.items);
      if (instRes?.items) setInstructions(instRes.items);
      if (damRes?.items) setDamages(damRes.items);
      if (codesRes) setDamageCodes(codesRes);
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al cargar datos de Carta Porte';
      setError(msg);
    } finally {
      setLoading(false);
    }
  }, [selectedCompanyId, searchFilter, statusFilter]);

  useEffect(() => {
    loadData();
  }, [loadData]);

  const totalStamped = useMemo(() => documents.filter((d) => d.stampingStatus === 'TIMBRADO').length, [documents]);
  const totalAmountBilled = useMemo(() => documents.reduce((sum, d) => sum + d.totalAmount, 0), [documents]);
  const totalInstructions = useMemo(() => instructions.length, [instructions]);
  const totalDamages = useMemo(() => damages.length, [damages]);

  const companyOptions = useMemo(() => {
    if (availableCompanies && availableCompanies.length > 0) {
      return availableCompanies.map((c) => ({
        value: String(c.id),
        label: `${c.id} - ${c.name}`,
      }));
    }
    return [{ value: String(selectedCompanyId), label: `Empresa ${selectedCompanyId}` }];
  }, [availableCompanies, selectedCompanyId]);

  return {
    selectedCompanyId,
    handleCompanyChange,
    companyOptions,
    documents,
    instructions,
    damages,
    damageCodes,
    loading,
    searchFilter,
    setSearchFilter,
    statusFilter,
    setStatusFilter,
    loadData,
    error,
    setError,
    totalStamped,
    totalAmountBilled,
    totalInstructions,
    totalDamages,
  };
}
