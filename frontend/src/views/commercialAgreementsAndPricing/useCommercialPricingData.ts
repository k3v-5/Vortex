import { useState, useEffect, useCallback } from 'react';
import { api } from '../../api/client';
import {
  PricingAgreementKpisDto,
  CommercialFreightAgreementDto,
  FreightPricingQuoteDto,
  ManueverChargeTariffDto,
} from '../../types/modular-engine';

export function useCommercialPricingData(selectedCompanyId: number) {
  const [kpis, setKpis] = useState<PricingAgreementKpisDto>({
    activeCommercialAgreementsCount: 0,
    pendingQuotesCount: 0,
    acceptedQuotesThisMonthCount: 0,
    averageProfitMarginPercent: 0,
    totalAgreedPipelineAmount: 0,
  });

  const [agreements, setAgreements] = useState<CommercialFreightAgreementDto[]>([]);
  const [quotes, setQuotes] = useState<FreightPricingQuoteDto[]>([]);
  const [manuevers, setManuevers] = useState<ManueverChargeTariffDto[]>([]);
  const [isLoading, setIsLoading] = useState<boolean>(false);
  const [error, setError] = useState<string | null>(null);

  const loadData = useCallback(async () => {
    setIsLoading(true);
    setError(null);
    try {
      const [kpiRes, agRes, qtRes, mnRes] = await Promise.allSettled([
        api.commercialAgreementsPricing.getKpis(),
        api.commercialAgreementsPricing.getAgreements(),
        api.commercialAgreementsPricing.getQuotes(),
        api.commercialAgreementsPricing.getManueverTariffs(),
      ]);

      if (kpiRes.status === 'fulfilled' && kpiRes.value) setKpis(kpiRes.value);
      if (agRes.status === 'fulfilled' && agRes.value) setAgreements(agRes.value);
      if (qtRes.status === 'fulfilled' && qtRes.value) setQuotes(qtRes.value);
      if (mnRes.status === 'fulfilled' && mnRes.value) setManuevers(mnRes.value);
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al cargar datos comerciales y convenios');
    } finally {
      setIsLoading(false);
    }
  }, []);

  useEffect(() => {
    loadData();
  }, [loadData, selectedCompanyId]);

  return {
    kpis,
    agreements,
    quotes,
    manuevers,
    isLoading,
    error,
    setError,
    loadData,
  };
}
