import { useState, useEffect, useMemo, useCallback } from 'react';
import { api, getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import {
  CommercialLitigationCase,
  PrecautionaryEmbargoAsset,
  RestructuredDebtAgreement,
  PromissoryNoteInstallment,
  UncollectibleDebtWriteOff,
  LegalDebtCollectionKpis,
} from '../../types/modular-engine';

export function useLegalDebtCollectionData(initialCompanyId?: number) {
  const { user, availableCompanies } = useAuth();
  const [companyId, setCompanyId] = useState<number>(initialCompanyId || getActiveCompanyId());

  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
    user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );

  const companyOptions = useMemo(() => {
    if (availableCompanies && availableCompanies.length > 0) {
      return availableCompanies.map((c) => ({
        value: String(c.id),
        label: `${c.id} - ${c.name}`,
      }));
    }
    return [
      { value: String(companyId), label: `Empresa ${companyId}` },
    ];
  }, [availableCompanies, companyId]);

  const activeCompanyName = useMemo(() => {
    const found = availableCompanies?.find((c) => c.id === companyId);
    return found ? `${found.id} - ${found.name}` : `Empresa ${companyId}`;
  }, [availableCompanies, companyId]);

  const handleCompanyChange = (newCompanyId: number) => {
    setCompanyId(newCompanyId);
    setActiveCompanyId(newCompanyId);
  };

  useEffect(() => {
    if (initialCompanyId && initialCompanyId !== companyId) {
      setCompanyId(initialCompanyId);
    }
  }, [initialCompanyId]);

  const [kpis, setKpis] = useState<LegalDebtCollectionKpis>({
    totalDebtInLitigationMxn: 0,
    totalOverdueDebtAbove90DaysMxn: 0,
    activeLitigationCasesCount: 0,
    activePrecautionaryEmbargoesCount: 0,
    activeDebtAgreementsCount: 0,
    totalRecoveredLitigationAmountMxn: 0,
    totalWrittenOffAmountMxn: 0,
    litigationRecoveryRatePercentage: 0,
  });

  const [litigationCases, setLitigationCases] = useState<CommercialLitigationCase[]>([]);
  const [embargoes, setEmbargoes] = useState<PrecautionaryEmbargoAsset[]>([]);
  const [agreements, setAgreements] = useState<RestructuredDebtAgreement[]>([]);
  const [selectedAgreement, setSelectedAgreement] = useState<RestructuredDebtAgreement | null>(null);
  const [installments, setInstallments] = useState<PromissoryNoteInstallment[]>([]);
  const [writeOffs, setWriteOffs] = useState<UncollectibleDebtWriteOff[]>([]);
  const [feedbackMsg, setFeedbackMsg] = useState<{ type: 'success' | 'error'; text: string } | null>(null);
  const [loading, setLoading] = useState<boolean>(false);

  const selectAgreement = useCallback(async (agr: RestructuredDebtAgreement) => {
    setSelectedAgreement(agr);
    try {
      const instData = await api.legalDebtCollection.getAgreementInstallmentsPaged(agr.id, { page: 1, pageSize: 50 });
      if (instData && instData.items) {
        setInstallments(instData.items);
      }
    } catch (e: unknown) {
      setFeedbackMsg({
        type: 'error',
        text: e instanceof Error ? e.message : 'Error al cargar pagarés',
      });
    }
  }, []);

  const loadData = useCallback(async () => {
    setLoading(true);
    try {
      const kpisData = await api.legalDebtCollection.getKpis(companyId);
      if (kpisData) setKpis(kpisData);

      const casesData = await api.legalDebtCollection.getLitigationCasesPaged({ companyId, page: 1, pageSize: 50 });
      if (casesData && casesData.items) {
        setLitigationCases(casesData.items);
      }

      const embData = await api.legalDebtCollection.getEmbargoesPaged({ companyId, page: 1, pageSize: 50 });
      if (embData && embData.items) {
        setEmbargoes(embData.items);
      }

      const agrData = await api.legalDebtCollection.getDebtAgreementsPaged({ companyId, page: 1, pageSize: 50 });
      if (agrData && agrData.items) {
        setAgreements(agrData.items);
        if (agrData.items.length > 0) {
          selectAgreement(agrData.items[0]);
        }
      }

      const wrtData = await api.legalDebtCollection.getDebtWriteOffsPaged({ companyId, page: 1, pageSize: 50 });
      if (wrtData && wrtData.items) {
        setWriteOffs(wrtData.items);
      }
    } catch (err: unknown) {
      setFeedbackMsg({
        type: 'error',
        text: err instanceof Error ? err.message : 'Error al cargar datos de cobranza judicial',
      });
    } finally {
      setLoading(false);
    }
  }, [companyId, selectAgreement]);

  useEffect(() => {
    setActiveCompanyId(companyId);
    loadData();
  }, [companyId, loadData]);

  return {
    companyId,
    isPlatformOwner,
    companyOptions,
    activeCompanyName,
    handleCompanyChange,
    kpis,
    litigationCases,
    embargoes,
    agreements,
    selectedAgreement,
    installments,
    writeOffs,
    feedbackMsg,
    setFeedbackMsg,
    loading,
    loadData,
    selectAgreement,
  };
}
