import { useState, useEffect, useCallback } from 'react';
import { api, setActiveCompanyId } from '../../api/client';
import {
  SubcontractorCarrierDto,
  SubcontractorBankAccountDto,
  SubcontractorTripAgreementDto,
  SubcontractorTripAdvanceDto,
  SubcontractorDashboardKpisDto,
} from '../../types/modular-engine';

export function useSubcontractorCarrierData(selectedCompanyId: number) {
  const [loading, setLoading] = useState<boolean>(false);
  const [errorMsg, setErrorMsg] = useState<string | null>(null);
  const [successMsg, setSuccessMsg] = useState<string | null>(null);

  const [kpis, setKpis] = useState<SubcontractorDashboardKpisDto | null>(null);
  const [carriers, setCarriers] = useState<SubcontractorCarrierDto[]>([]);
  const [agreements, setAgreements] = useState<SubcontractorTripAgreementDto[]>([]);
  const [advances, setAdvances] = useState<SubcontractorTripAdvanceDto[]>([]);
  const [selectedAgreementId, setSelectedAgreementId] = useState<number | null>(null);

  const [selectedCarrierForBank, setSelectedCarrierForBank] = useState<number | null>(null);
  const [carrierBankAccounts, setCarrierBankAccounts] = useState<SubcontractorBankAccountDto[]>([]);

  const loadData = useCallback(async () => {
    setLoading(true);
    setErrorMsg(null);
    try {
      const [kpiRes, carrierRes, agreementRes] = await Promise.all([
        api.getSubcontractorKpis(selectedCompanyId),
        api.getSubcontractorCarriers(selectedCompanyId),
        api.getSubcontractorTripAgreements(selectedCompanyId),
      ]);
      setKpis(kpiRes);
      setCarriers(carrierRes);
      setAgreements(agreementRes);

      if (agreementRes.length > 0) {
        const firstAgreement = agreementRes[0].id;
        setSelectedAgreementId(firstAgreement);
        const advancesRes = await api.getSubcontractorAdvances(firstAgreement);
        setAdvances(advancesRes);
      } else {
        setSelectedAgreementId(null);
        setAdvances([]);
      }
    } catch (err: any) {
      setErrorMsg(err?.message || 'Error al cargar datos de permisionarios.');
    } finally {
      setLoading(false);
    }
  }, [selectedCompanyId]);

  const handleSelectAgreementForAdvances = useCallback(async (agreementId: number) => {
    setSelectedAgreementId(agreementId);
    try {
      const advs = await api.getSubcontractorAdvances(agreementId);
      setAdvances(advs);
    } catch (err: any) {
      setErrorMsg(err?.message || 'Error al consultar anticipos del convenio.');
    }
  }, []);

  const handleSelectCarrierForBank = useCallback(async (carrierId: number) => {
    setSelectedCarrierForBank(carrierId);
    try {
      const banks = await api.getSubcontractorBankAccounts(carrierId);
      setCarrierBankAccounts(banks);
    } catch (err: any) {
      setErrorMsg(err?.message || 'Error al consultar cuentas bancarias.');
    }
  }, []);

  useEffect(() => {
    setActiveCompanyId(selectedCompanyId);
    loadData();
  }, [selectedCompanyId, loadData]);

  return {
    loading,
    errorMsg,
    setErrorMsg,
    successMsg,
    setSuccessMsg,
    kpis,
    carriers,
    agreements,
    advances,
    setAdvances,
    selectedAgreementId,
    setSelectedAgreementId,
    selectedCarrierForBank,
    setSelectedCarrierForBank,
    carrierBankAccounts,
    loadData,
    handleSelectAgreementForAdvances,
    handleSelectCarrierForBank,
  };
}
