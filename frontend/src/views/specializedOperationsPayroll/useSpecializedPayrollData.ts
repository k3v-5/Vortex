import { useState, useEffect, useCallback } from 'react';
import { api, setActiveCompanyId } from '../../api/client';
import {
  SpecializedOperationsKpiSummaryDto,
  OperatorSchoolPeriodDto,
  OperatorSchoolTariffDto,
  OperatorSchoolReceiptDto,
  CargoLashingPeriodDto,
  CargoLashingTariffDto,
  CargoLashingReceiptDto,
  SpecializedBonusRuleDto,
  CorporateBenefitPackageDto,
  FleetGroupDeductionDto,
  ExtraordinaryReceiptDto,
} from '../../types/modular-engine';

export function useSpecializedPayrollData(selectedCompanyId: number) {
  const [loading, setLoading] = useState<boolean>(true);
  const [feedbackMessage, setFeedbackMessage] = useState<{ type: 'success' | 'error'; text: string } | null>(null);

  const [kpis, setKpis] = useState<SpecializedOperationsKpiSummaryDto | null>(null);

  const [cadetPeriods, setCadetPeriods] = useState<OperatorSchoolPeriodDto[]>([]);
  const [selectedCadetPeriodId, setSelectedCadetPeriodId] = useState<number | null>(null);
  const [cadetTariffs, setCadetTariffs] = useState<OperatorSchoolTariffDto[]>([]);
  const [cadetReceipts, setCadetReceipts] = useState<OperatorSchoolReceiptDto[]>([]);

  const [lashingPeriods, setLashingPeriods] = useState<CargoLashingPeriodDto[]>([]);
  const [selectedLashingPeriodId, setSelectedLashingPeriodId] = useState<number | null>(null);
  const [lashingTariffs, setLashingTariffs] = useState<CargoLashingTariffDto[]>([]);
  const [lashingReceipts, setLashingReceipts] = useState<CargoLashingReceiptDto[]>([]);

  const [bonuses, setBonuses] = useState<SpecializedBonusRuleDto[]>([]);
  const [benefitPackages, setBenefitPackages] = useState<CorporateBenefitPackageDto[]>([]);
  const [fleetDeductions, setFleetDeductions] = useState<FleetGroupDeductionDto[]>([]);
  const [extraordinaryReceipts, setExtraordinaryReceipts] = useState<ExtraordinaryReceiptDto[]>([]);

  const loadAllData = useCallback(async () => {
    setLoading(true);
    try {
      const [kpiRes, cPeriodsRes, cTariffsRes, lPeriodsRes, lTariffsRes, bRes, benRes, dedRes, extRes] =
        await Promise.all([
          api.specializedOperationsPayroll.getDashboardSummary(selectedCompanyId),
          api.specializedOperationsPayroll.getEscuelitaPeriods(selectedCompanyId, 2026),
          api.specializedOperationsPayroll.getEscuelitaTariffs(selectedCompanyId, 2026),
          api.specializedOperationsPayroll.getAmarradoresPeriods(selectedCompanyId, 2026),
          api.specializedOperationsPayroll.getAmarradoresTariffs(selectedCompanyId, 2026),
          api.specializedOperationsPayroll.getBonuses(selectedCompanyId),
          api.specializedOperationsPayroll.getBenefits(selectedCompanyId),
          api.specializedOperationsPayroll.getFleetDeductions(selectedCompanyId),
          api.specializedOperationsPayroll.getExtraordinaryReceipts(selectedCompanyId),
        ]);

      setKpis(kpiRes);
      setCadetPeriods(cPeriodsRes);
      setCadetTariffs(cTariffsRes);
      setLashingPeriods(lPeriodsRes);
      setLashingTariffs(lTariffsRes);
      setBonuses(bRes);
      setBenefitPackages(benRes);
      setFleetDeductions(dedRes);
      setExtraordinaryReceipts(extRes);

      if (cPeriodsRes.length > 0) {
        const firstCPeriod = cPeriodsRes[0].id;
        setSelectedCadetPeriodId(firstCPeriod);
        const cReceipts = await api.specializedOperationsPayroll.getEscuelitaReceipts(selectedCompanyId, firstCPeriod);
        setCadetReceipts(cReceipts);
      } else {
        setSelectedCadetPeriodId(null);
        setCadetReceipts([]);
      }

      if (lPeriodsRes.length > 0) {
        const firstLPeriod = lPeriodsRes[0].id;
        setSelectedLashingPeriodId(firstLPeriod);
        const lReceipts = await api.specializedOperationsPayroll.getAmarradoresReceipts(selectedCompanyId, firstLPeriod);
        setLashingReceipts(lReceipts);
      } else {
        setSelectedLashingPeriodId(null);
        setLashingReceipts([]);
      }
    } catch (err: any) {
      setFeedbackMessage({
        type: 'error',
        text: err.message || 'Error cargando nómina operativa especializada.',
      });
    } finally {
      setLoading(false);
    }
  }, [selectedCompanyId]);

  const handleCadetPeriodSelect = useCallback(
    async (periodId: number) => {
      setSelectedCadetPeriodId(periodId);
      try {
        const recs = await api.specializedOperationsPayroll.getEscuelitaReceipts(selectedCompanyId, periodId);
        setCadetReceipts(recs);
      } catch (err: any) {
        setFeedbackMessage({ type: 'error', text: err.message || 'Error cargando recibos de escuelita.' });
      }
    },
    [selectedCompanyId]
  );

  const handleLashingPeriodSelect = useCallback(
    async (periodId: number) => {
      setSelectedLashingPeriodId(periodId);
      try {
        const recs = await api.specializedOperationsPayroll.getAmarradoresReceipts(selectedCompanyId, periodId);
        setLashingReceipts(recs);
      } catch (err: any) {
        setFeedbackMessage({ type: 'error', text: err.message || 'Error cargando recibos de amarradores.' });
      }
    },
    [selectedCompanyId]
  );

  useEffect(() => {
    setActiveCompanyId(selectedCompanyId);
    loadAllData();
  }, [selectedCompanyId, loadAllData]);

  return {
    loading,
    feedbackMessage,
    setFeedbackMessage,
    kpis,
    cadetPeriods,
    setCadetPeriods,
    selectedCadetPeriodId,
    setSelectedCadetPeriodId,
    cadetTariffs,
    cadetReceipts,
    setCadetReceipts,
    lashingPeriods,
    setLashingPeriods,
    selectedLashingPeriodId,
    setSelectedLashingPeriodId,
    lashingTariffs,
    lashingReceipts,
    setLashingReceipts,
    bonuses,
    setBonuses,
    benefitPackages,
    setBenefitPackages,
    fleetDeductions,
    setFleetDeductions,
    extraordinaryReceipts,
    setExtraordinaryReceipts,
    loadAllData,
    handleCadetPeriodSelect,
    handleLashingPeriodSelect,
  };
}
