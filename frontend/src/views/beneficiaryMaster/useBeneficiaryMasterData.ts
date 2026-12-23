import { useState, useEffect, useMemo, useCallback } from 'react';
import { api } from '../../api/client';
import type { BeneficiaryMasterDto } from '../../types/modular-engine';
import type { BeneficiaryKpis } from './types';

export function useBeneficiaryMasterData(
  selectedCompanyId: number,
  searchTerm: string,
  statusFilter: string
) {
  const [beneficiaries, setBeneficiaries] = useState<BeneficiaryMasterDto[]>([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const fetchBeneficiaries = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      const res = await api.beneficiaries.getBeneficiaries(
        selectedCompanyId,
        searchTerm.trim() || undefined,
        statusFilter || undefined,
        1,
        50
      );
      if (res && res.items) {
        setBeneficiaries(res.items);
      }
    } catch (err: any) {
      setError(err?.message || 'Error al cargar padrón de beneficiarios.');
    } finally {
      setLoading(false);
    }
  }, [selectedCompanyId, searchTerm, statusFilter]);

  useEffect(() => {
    fetchBeneficiaries();
  }, [fetchBeneficiaries]);

  const refreshSelectedBeneficiary = async (id: number): Promise<BeneficiaryMasterDto | null> => {
    try {
      const res = await api.beneficiaries.getById(id, selectedCompanyId);
      if (res) {
        setBeneficiaries((prev) => prev.map((b) => (b.id === id ? res : b)));
        return res;
      }
    } catch (err: any) {
      setError(err?.message || 'Error al actualizar detalle del beneficiario.');
    }
    return null;
  };

  const kpis: BeneficiaryKpis = useMemo(() => {
    const total = beneficiaries.length;
    const active = beneficiaries.filter((b) => b.status === 'ACTIVO').length;
    const carriers = beneficiaries.filter((b) => b.isCarrierPartner).length;
    const allAccounts = beneficiaries.flatMap((b) => b.bankAccounts);
    const verifiedAccounts = allAccounts.filter((a) => a.verificationStatus === 'VERIFICADA').length;
    const satCompliant = beneficiaries.filter((b) => b.fiscalProfile?.hasPositiveOpinion32D).length;

    return { total, active, carriers, verifiedAccounts, satCompliant };
  }, [beneficiaries]);

  const allBankAccounts = useMemo(() => {
    return beneficiaries.flatMap((b) =>
      b.bankAccounts.map((a) => ({
        ...a,
        beneficiaryCode: b.beneficiaryCode,
        beneficiaryName: b.legalName,
        beneficiaryTaxId: b.taxId,
      }))
    );
  }, [beneficiaries]);

  const allDocuments = useMemo(() => {
    return beneficiaries.flatMap((b) =>
      b.documents.map((d) => ({
        ...d,
        beneficiaryCode: b.beneficiaryCode,
        beneficiaryName: b.legalName,
      }))
    );
  }, [beneficiaries]);

  return {
    beneficiaries,
    loading,
    error,
    setError,
    kpis,
    allBankAccounts,
    allDocuments,
    fetchBeneficiaries,
    refreshSelectedBeneficiary,
  };
}
