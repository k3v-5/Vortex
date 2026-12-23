import { useState, useEffect, useCallback } from 'react';
import { api } from '../../api/client';
import {
  DealerNetworkKpisDto,
  AutomotiveDealerDto,
  DealerClientRelationshipDto,
  DealerTransitUnitDto,
  FreightOrderPricingDto,
  CommercialAgreementPricingDto,
  DirectPaymentAgreementDto,
  LogisticsProjectDto,
  DistributionPlacementOrderDto,
  FreightOrderPricingHistoryDto,
} from '../../types/modular-engine';

export function useDealerNetworkData(selectedCompanyId: number) {
  const [loading, setLoading] = useState<boolean>(false);
  const [error, setError] = useState<string | null>(null);
  const [kpis, setKpis] = useState<DealerNetworkKpisDto | null>(null);
  const [dealers, setDealers] = useState<AutomotiveDealerDto[]>([]);
  const [relationships, setRelationships] = useState<DealerClientRelationshipDto[]>([]);
  const [transitUnits, setTransitUnits] = useState<DealerTransitUnitDto[]>([]);
  const [orderPricings, setOrderPricings] = useState<FreightOrderPricingDto[]>([]);
  const [commercialAgreements, setCommercialAgreements] = useState<CommercialAgreementPricingDto[]>([]);
  const [directPaymentAgreements, setDirectPaymentAgreements] = useState<DirectPaymentAgreementDto[]>([]);
  const [projects, setProjects] = useState<LogisticsProjectDto[]>([]);
  const [placements, setPlacements] = useState<DistributionPlacementOrderDto[]>([]);
  const [pricingHistories, setPricingHistories] = useState<FreightOrderPricingHistoryDto[]>([]);

  const loadData = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      const [
        kpisData,
        dealersData,
        relationshipsData,
        transitsData,
        pricingsData,
        agreementsData,
        directPaymentsData,
        projectsData,
        placementsData,
      ] = await Promise.all([
        api.dealerNetwork.getKpis(selectedCompanyId),
        api.dealerNetwork.getDealers(selectedCompanyId),
        api.dealerNetwork.getRelationships(selectedCompanyId),
        api.dealerNetwork.getTransitUnits(selectedCompanyId),
        api.dealerNetwork.getOrderPricings(selectedCompanyId),
        api.dealerNetwork.getAgreementPricings(selectedCompanyId),
        api.dealerNetwork.getDirectPaymentAgreements(selectedCompanyId),
        api.dealerNetwork.getProjects(selectedCompanyId),
        api.dealerNetwork.getPlacements(selectedCompanyId),
      ]);

      setKpis(kpisData);
      setDealers(dealersData);
      setRelationships(relationshipsData);
      setTransitUnits(transitsData);
      setOrderPricings(pricingsData);
      setCommercialAgreements(agreementsData);
      setDirectPaymentAgreements(directPaymentsData);
      setProjects(projectsData);
      setPlacements(placementsData);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error cargando red de distribución y tarifas.');
    } finally {
      setLoading(false);
    }
  }, [selectedCompanyId]);

  useEffect(() => {
    loadData();
  }, [loadData]);

  return {
    loading,
    error,
    setError,
    kpis,
    dealers,
    relationships,
    transitUnits,
    orderPricings,
    commercialAgreements,
    directPaymentAgreements,
    projects,
    placements,
    pricingHistories,
    setPricingHistories,
    loadData,
  };
}
