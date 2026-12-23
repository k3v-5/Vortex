import { useState, useEffect, useCallback } from 'react';
import { api, setActiveCompanyId } from '../../api/client';
import {
  EmployeeSocialSecurityProfileDto,
  SocialSecurityMovementDto,
  ImssMedicalDisabilityDto,
  InfonavitLoanRetentionDto,
  FonacotRetentionCreditDto,
  SocialSecurityTaxReportDto,
  SocialSecurityMetricsSummaryDto,
} from './employeeSocialSecurityTypes';

export function useEmployeeSocialSecurityData(selectedCompanyId: number) {
  const [loading, setLoading] = useState<boolean>(false);
  const [statusMessage, setStatusMessage] = useState<{ type: 'success' | 'error'; text: string } | null>(null);

  const [metrics, setMetrics] = useState<SocialSecurityMetricsSummaryDto>({
    totalAffiliatedWorkers: 0,
    pendingIdseMovementsCount: 0,
    activeMedicalDisabilitiesCount: 0,
    totalMonthlyImssEstimatedQuota: 0,
    activeInfonavitCreditsCount: 0,
    activeFonacotCreditsCount: 0,
  });

  const [profiles, setProfiles] = useState<EmployeeSocialSecurityProfileDto[]>([]);
  const [movements, setMovements] = useState<SocialSecurityMovementDto[]>([]);
  const [disabilities, setDisabilities] = useState<ImssMedicalDisabilityDto[]>([]);
  const [infonavitRetentions, setInfonavitRetentions] = useState<InfonavitLoanRetentionDto[]>([]);
  const [fonacotCredits, setFonacotCredits] = useState<FonacotRetentionCreditDto[]>([]);
  const [taxReports, setTaxReports] = useState<SocialSecurityTaxReportDto[]>([]);

  const fetchData = useCallback(async () => {
    try {
      setLoading(true);
      setStatusMessage(null);

      const [metricsRes, profilesRes, movementsRes, disabilitiesRes, infonavitRes, fonacotRes, reportsRes] =
        await Promise.all([
          api.getSocialSecurityMetrics(selectedCompanyId),
          api.getSocialSecurityProfiles(selectedCompanyId),
          api.getSocialSecurityMovements(selectedCompanyId),
          api.getSocialSecurityDisabilities(selectedCompanyId),
          api.getInfonavitRetentions(selectedCompanyId),
          api.getFonacotCredits(selectedCompanyId),
          api.getSocialSecurityTaxReports(selectedCompanyId),
        ]);

      if (metricsRes) setMetrics(metricsRes);
      if (profilesRes) setProfiles(profilesRes);
      if (movementsRes) setMovements(movementsRes);
      if (disabilitiesRes) setDisabilities(disabilitiesRes);
      if (infonavitRes) setInfonavitRetentions(infonavitRes);
      if (fonacotRes) setFonacotCredits(fonacotRes);
      if (reportsRes) setTaxReports(reportsRes);
    } catch (err: any) {
      setStatusMessage({ type: 'error', text: err?.message || 'Error al sincronizar datos de seguridad social' });
    } finally {
      setLoading(false);
    }
  }, [selectedCompanyId]);

  useEffect(() => {
    setActiveCompanyId(selectedCompanyId);
    fetchData();
  }, [selectedCompanyId, fetchData]);

  return {
    loading,
    setLoading,
    statusMessage,
    setStatusMessage,
    metrics,
    profiles,
    movements,
    disabilities,
    infonavitRetentions,
    fonacotCredits,
    taxReports,
    fetchData,
  };
}
